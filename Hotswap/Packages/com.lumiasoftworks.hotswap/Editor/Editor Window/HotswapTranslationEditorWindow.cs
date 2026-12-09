using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[EditorWindowTitle(title = "Hotswap", icon = "Packages/com.azuresoftworks.hotswap/Editor/Icons/HotswapEditorWindowIcon.png")]
	public class HotswapTranslationEditorWindow : EditorWindow
	{
		[SerializeField]
		private VisualTreeAsset UXML = default;

		[MenuItem("Window/Hotswap/Strings and Translations", priority = 3010)]
		public static void ShowHotswapWindow()
		{
			HotswapTranslationEditorWindow window = GetWindow<HotswapTranslationEditorWindow>();
		}

		[MenuItem("Assets/Create/Hotswap/Translation Canon", priority = -1)]
		public static void CreateHotswapCanonDirectly()
		{
			if (!HotswapEditorStatic.EnsureCorpusExists()) { return; }

			string content = JsonUtility.ToJson(HotswapTranslationFileObject.Fresh(HotswapSettingsEditorSingleton.instance.defaultCorpus), true);
			ProjectWindowUtil.CreateAssetWithContent("Language.hstranslation", content);
			// AssetDatabase.Refresh();
		}

		private MultiColumnListView mainListView;
		private Label statusText;
		private ObjectField translationObjectField;
		private ToolbarSearchField searchField;
		private Button newTranslationButton;
		private Button saveTranslationButton;
		private Button syncAllButton;
		private TabView tabView;
		private Tab unusedStringsTab;
		private MultiColumnListView unusedStringsList;
		private Button removeAllUnusedStringsButton;

		private Column translatedTextColumn;

		private int textUndoGroup = -1;

		private HotswapCanon currentEditingCanon = null;
		private string editingAssetPath = null;

		void OnEnable()
		{
			// Texture2D icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Packages/com.azuresoftworks.hotswap/Editor/Icons/HotswapEditorWindowIcon.png");
			// this.titleContent = new GUIContent("Hotswap", icon);
			// this.titleContent = new GUIContent("Hotswap", icon);
			this.minSize = new Vector2(650, 202);

			HotswapEditorStatic.HotswapInvalidated += OnHotswapInvalidate;
			HotswapEditorStatic.HotswapInvalidated += OnHotswapInvalidate;
		}

		public void OnDestroy()
		{
			if (textUndoGroup != -1)
			{
				Undo.CollapseUndoOperations(textUndoGroup);
				textUndoGroup = -1;
			}
			if (currentEditingCanon != null)
				{
					Undo.ClearUndo(currentEditingCanon);
					DestroyImmediate(currentEditingCanon);
					currentEditingCanon = null;
					editingAssetPath = null;
				}
		}

		public void CreateGUI()
		{
			UXML.CloneTree(rootVisualElement);

			mainListView = rootVisualElement.Q<MultiColumnListView>("main-list");
			statusText = rootVisualElement.Q<Label>("status-text");
			translationObjectField = rootVisualElement.Q<ObjectField>("translation-object-field");
			searchField = rootVisualElement.Q<ToolbarSearchField>("search-field");
			newTranslationButton = rootVisualElement.Q<Button>("new-translation-button");
			saveTranslationButton = rootVisualElement.Q<Button>("save-button");
			syncAllButton = rootVisualElement.Q<Button>("sync-all-button");
			tabView = rootVisualElement.Q<TabView>("main-tab-view");
			unusedStringsTab = rootVisualElement.Q<Tab>("unused-strings-tab");
			unusedStringsList = rootVisualElement.Q<MultiColumnListView>("unused-strings-list");
			removeAllUnusedStringsButton = rootVisualElement.Q<Button>("remove-all-unused-strings-button");

			// mainListView.showBorder = true;

			mainListView.columns.Add(new Column
			{
				title = "ID",
				width = 130,
				makeCell = () =>
				{
					var label = new Label();
					label.AddToClassList("list-id-label");
					return label;
				},
				bindCell = (element, index) =>
				{
					Label label = (Label)element;
					var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[index];
					label.text = entry.id.ToString();
					label.tooltip = entry.id.ToString();
				}
			});

			mainListView.columns.Add(new Column
			{
				title = "Original Text",
				width = 250,
				optional = false,
				makeCell = () =>
				{
					var textField = new TextField();
					var container = new VisualElement();

					container.AddToClassList("list-container");
					container.Add(textField);
					container.userData = textField;

					textField.multiline = true;
					textField.textEdition.placeholder = "(empty string)";
					textField.selectAllOnFocus = false;
					textField.AddToClassList("list-original-text-field");

					textField.RegisterCallback<ChangeEvent<string>>((e) =>
					{
						var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[(int)textField.userData];
						HotswapSettingsEditorSingleton.instance.defaultCorpus.UpdateEntryProperly(entry, this, entry => { entry.value = e.newValue; });
						if (textUndoGroup == -1)
						{
							textUndoGroup = Undo.GetCurrentGroup();
						}
					});
					textField.RegisterCallback<FocusOutEvent>(e =>
					{
						if (textUndoGroup == -1) { return; }
						Undo.CollapseUndoOperations(textUndoGroup);
						textUndoGroup = -1;
					});

					return container;
				},
				bindCell = (element, index) =>
				{
					TextField textField = (TextField)(element.userData);
					var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[index];
					textField.userData = index;
					textField.SetValueWithoutNotify(entry.value);
				}
			});

			translatedTextColumn = new Column
			{
				title = "Translation",
				width = 250,
				optional = false,
				visible = false,
				makeCell = () =>
				{
					var textField = new TextField();
					var container = new VisualElement();

					container.AddToClassList("list-container");
					container.Add(textField);
					container.userData = textField;

					textField.multiline = true;
					textField.textEdition.placeholder = "(none)";
					textField.selectAllOnFocus = false;
					textField.AddToClassList("list-translation-field");

					textField.RegisterCallback<ChangeEvent<string>>((e) =>
					{
						var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[(int)textField.userData];
						
						MarkCanonChanged();

						Undo.RecordObject(currentEditingCanon, "Update translation string");

						if (currentEditingCanon.__EDITOR_ONLY_Writable_Entries.ContainsKey(entry.id))
						{
							currentEditingCanon.__EDITOR_ONLY_Writable_Entries[entry.id].value = e.newValue;
						}
						else
						{
							currentEditingCanon.__EDITOR_ONLY_Writable_Entries.Add(entry.id, new HotswapCanon.Entry(entry.id, e.newValue));
						}

						if (textUndoGroup == -1)
						{
							textUndoGroup = Undo.GetCurrentGroup();
						}
					});
					textField.RegisterCallback<FocusOutEvent>(e =>
					{
						if (textUndoGroup == -1) { return; } //Why was this a different value in the BaseField this has no reason to be.
						Undo.CollapseUndoOperations(textUndoGroup);
						textUndoGroup = -1;
					});

					return container;
				},
				bindCell = (element, index) =>
				{
					TextField textField = (TextField)(element.userData);
					var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[index];
					textField.userData = index;
					if (currentEditingCanon.Entries.ContainsKey(entry.id))
					{
						textField.SetValueWithoutNotify(currentEditingCanon.Entries[entry.id].value);
					} else
					{
						textField.SetValueWithoutNotify("");
					}
				}
			};
			mainListView.columns.Add(translatedTextColumn);

			mainListView.columns.Add(new Column
			{
				title = "Comment",
				width = 250 - 80,
				optional = true,
				visible = true,
				makeCell = () =>
				{
					var textField = new TextField();
					var container = new VisualElement();

					container.AddToClassList("list-container");
					container.Add(textField);
					container.userData = textField;

					textField.multiline = true;
					textField.textEdition.placeholder = "(no comment)";
					textField.selectAllOnFocus = false;
					textField.AddToClassList("list-comment-field");

					textField.RegisterCallback<ChangeEvent<string>>((e) =>
					{
						var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[(int)textField.userData];
						HotswapSettingsEditorSingleton.instance.defaultCorpus.UpdateEntryProperly(entry, this, entry => { entry.comment = e.newValue; });
						if (textUndoGroup == -1)
						{
							textUndoGroup = Undo.GetCurrentGroup();
						}
					});
					textField.RegisterCallback<FocusOutEvent>(e =>
					{
						if (textUndoGroup == -1) { return; } //Why was this a different value in the BaseField this has no reason to be.
						Undo.CollapseUndoOperations(textUndoGroup);
						textUndoGroup = -1;
					});

					return container;
				},
				bindCell = (element, index) =>
				{
					TextField textField = (TextField)(element.userData);
					var entry = ((List<HotswapCorpus.Entry>)mainListView.itemsSource)[index];
					textField.userData = index;
					textField.SetValueWithoutNotify(entry.comment);
				}
			});

			mainListView.onAdd = (it) =>
			{
				if (!HotswapEditorStatic.EnsureCorpusExists()) { return; }
				HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateEntry("");
				UpdateStatusText();
				UpdateUnusedStringsTab();
			};

			mainListView.selectionChanged += (it) =>
			{
				mainListView.allowRemove = mainListView.selectedIndex > -1;
			};
			mainListView.allowRemove = mainListView.selectedIndex > -1;
			mainListView.onRemove = (it) =>
			{
				mainListView.allowRemove = mainListView.selectedIndex > -1; //Sometimes unity forgets to call selectionChanged.
				if (!mainListView.allowRemove) { return; }
				HotswapSettingsEditorSingleton.instance.defaultCorpus.DeleteEntry(it.selectedIndex);
				HotswapEditorStatic.Invalidate(this);
				mainListView.RefreshItems();
				UpdateStatusText();
				UpdateUnusedStringsTab();
			};

			mainListView.itemIndexChanged += (oldIndex, newIndex) =>
			{
				EditorUtility.SetDirty(HotswapSettingsEditorSingleton.instance.defaultCorpus);
				Undo.ClearUndo(HotswapSettingsEditorSingleton.instance.defaultCorpus);
			};


			unusedStringsList.columns.Add(new Column
			{
				title = "ID",
				width = 130,
				makeCell = () =>
				{
					var label = new Label();
					label.AddToClassList("list-id-label");
					return label;
				},
				bindCell = (element, index) =>
				{
					Label label = (Label)element;
					var entry = (HotswapCanon.Entry)unusedStringsList.itemsSource[index];
					// textField.userData = index;
					label.text = entry.id.ToString();
					label.tooltip = entry.id.ToString();
				}
			});
			unusedStringsList.columns.Add(new Column
			{
				title = "Translation",
				width = 250,
				optional = false,
				visible = true,
				makeCell = () =>
				{
					var textField = new TextField();
					var container = new VisualElement();

					container.AddToClassList("list-container");
					container.Add(textField);
					container.userData = textField;

					textField.multiline = true;
					textField.textEdition.placeholder = "(empty string)";
					textField.selectAllOnFocus = false;
					textField.AddToClassList("list-translation-field");

					textField.SetEnabled(false);

					return container;
				},
				bindCell = (element, index) =>
				{
					TextField textField = (TextField)(element.userData);
					var entry = (HotswapCanon.Entry)unusedStringsList.itemsSource[index];
					// textField.userData = index;
					textField.SetValueWithoutNotify(entry.value);
				}
			});
			unusedStringsList.columns.Add(new Column
			{
				title = "Tools",
				width = 100,
				optional = false,
				visible = true,
				resizable = false,
				makeCell = () =>
				{
					var container = new VisualElement();

					container.AddToClassList("unused-string-tools");
					// container.userData = textField;

					container.Add(new Button(() =>
					{
						var entry = (HotswapCanon.Entry)unusedStringsList.itemsSource[(int)container.userData];
						currentEditingCanon.__EDITOR_ONLY_Writable_Entries.Remove(entry.id);
						UpdateUnusedStringsTab();
						MarkCanonChanged();
					})
					{
						text = "Remove"
					});
					container.Add(new Button(() =>
					{
						var entry = (HotswapCanon.Entry)unusedStringsList.itemsSource[(int)container.userData];
						HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateEntry(entry.id, "[!] Restored value, original text unknown.");
						HotswapEditorStatic.Invalidate(null);
					})
					{
						text = "Restore"
					});

					return container;
				},
				bindCell = (element, index) =>
				{
					element.userData = index;

					// var entry = (HotswapCanon.Entry)unusedStringsList.itemsSource[index];
					// // textField.userData = index;
					// textField.SetValueWithoutNotify(entry.value);
				}
			});
			unusedStringsList.allowRemove = false;
			unusedStringsList.selectionChanged += (newSelection) =>
			{
				unusedStringsList.allowRemove = newSelection.Any();
			};
			unusedStringsList.onRemove = (it) =>
			{
				foreach (HotswapCanon.Entry entry in unusedStringsList.selectedItems)
				{
					currentEditingCanon.__EDITOR_ONLY_Writable_Entries.Remove(entry.id);
				}
				unusedStringsList.ClearSelection();
				MarkCanonChanged();
				UpdateUnusedStringsTab();
			};
			removeAllUnusedStringsButton.clicked += () =>
			{
				foreach (HotswapCanon.Entry entry in unusedStringsList.itemsSource)
				{
					currentEditingCanon.__EDITOR_ONLY_Writable_Entries.Remove(entry.id);
				}
				unusedStringsList.ClearSelection();
				MarkCanonChanged();
				UpdateUnusedStringsTab();
			};



			UpdateMainList();
			UpdateStatusText();
			UpdateUnusedStringsTab();

			searchField.RegisterCallback<ChangeEvent<string>>(e =>
			{
				UpdateMainList();
				UpdateStatusText();
			});

			rootVisualElement.Q<Button>("hotswap-settings-button").clicked += () =>
			{
				SettingsService.OpenProjectSettings("Project/Hotswap");
			};

			newTranslationButton.clicked += () =>
			{
				if (!HotswapEditorStatic.EnsureCorpusExists()) { return; }

				string newLanguagePath = EditorUtility.SaveFilePanelInProject("Create new translation Canon", "Language", "hstranslation", "");
				if (newLanguagePath == "") { return; }
				
				File.WriteAllText(newLanguagePath, JsonUtility.ToJson(HotswapTranslationFileObject.Fresh(HotswapSettingsEditorSingleton.instance.defaultCorpus), true));
				AssetDatabase.Refresh();
				translationObjectField.value = AssetDatabase.LoadAssetAtPath<HotswapCanon>(newLanguagePath);
			};

			translationObjectField.RegisterCallback<ChangeEvent<Object>>((e) =>
			{
				if (currentEditingCanon != null)
				{
					Undo.ClearUndo(currentEditingCanon);
					DestroyImmediate(currentEditingCanon);
					currentEditingCanon = null;
					editingAssetPath = null;
				}
				if (e.newValue == null)
				{
					translatedTextColumn.visible = false;
					translatedTextColumn.optional = false;
					saveTranslationButton.SetEnabled(false);
					UpdateUnusedStringsTab();
					return;
				}
				currentEditingCanon = ScriptableObject.Instantiate((HotswapCanon)e.newValue); //Clone because the original is read only
				editingAssetPath = AssetDatabase.GetAssetPath(e.newValue);
				translatedTextColumn.visible = true;
				translatedTextColumn.optional = true;
				saveTranslationButton.SetEnabled(true);
				UpdateMainList();
				UpdateStatusText();
				UpdateUnusedStringsTab();
			});

			saveTranslationButton.clicked += () =>
			{
				hasUnsavedChanges = true;
				SaveChanges();
			};

			syncAllButton.clicked += () =>
			{
				if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null) { return; }
				try
				{
					EditorUtility.DisplayProgressBar("Synchronizing Translation Assets", "Collecting...", 0);
					GUID[] guids = AssetDatabase.FindAssetGUIDs($"t:{typeof(HotswapCanon).Name}");
					int count = 0;
					foreach (GUID guid in guids)
					{
						EditorUtility.DisplayProgressBar("Synchronizing Translation Assets", $"Updating {count++}/{guids.Length}", ((float)count)/((float)guids.Length));

						string path = AssetDatabase.GUIDToAssetPath(guid);
						var canon = AssetDatabase.LoadAssetByGUID<HotswapCanon>(guid);
						// Debug.Log(canon);
						var file = HotswapTranslationFileObject.From(HotswapSettingsEditorSingleton.instance.defaultCorpus, canon);
						File.WriteAllText(path, JsonUtility.ToJson(file, true));
					}
					EditorUtility.DisplayProgressBar("Synchronizing Translation Assets", $"Done...", 1);
					EditorUtility.UnloadUnusedAssetsImmediate();

					Debug.Log($"{guids.Length} assets updated.");
				}
				finally
				{
					EditorUtility.ClearProgressBar();
				}
			};

			syncAllButton.SetEnabled(HotswapSettingsEditorSingleton.instance.defaultCorpus != null);
			translationObjectField.SetEnabled(HotswapSettingsEditorSingleton.instance.defaultCorpus != null);
		}

		public void UpdateMainList() //Why is this public again...? I don't remember.
		{
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
			{
				mainListView.itemsSource = new List<HotswapCorpus.Entry>();
				mainListView.Rebuild();
				return;
			}

			if (searchField.value == "" || searchField.value == null)
			{
				mainListView.itemsSource = HotswapSettingsEditorSingleton.instance.defaultCorpus.Entries;
				mainListView.reorderable = true;
			}
			else
			{
				mainListView.itemsSource = HotswapSettingsEditorSingleton.instance.defaultCorpus
					.Search(searchField.value)
					.Select(it => it.entry)
					.ToList();
				mainListView.reorderable = false;
			}
			
			mainListView.RefreshItems();
		}

		public void UpdateStatusText()
		{
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
			{
				statusText.text = "No Corpus set";
				return;
			}

			if (searchField.value == "" || searchField.value == null)
			{
				statusText.text = $"{HotswapSettingsEditorSingleton.instance.defaultCorpus.Entries.Count} strings";
			}
			else
			{
				statusText.text = $"{mainListView.itemsSource.Count} / {HotswapSettingsEditorSingleton.instance.defaultCorpus.Entries.Count} strings";
			}
			
		}

		public void UpdateUnusedStringsTab()
		{
			if (currentEditingCanon == null || HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
			{
				tabView.selectedTabIndex = 0;
				unusedStringsTab.tabHeader.SetEnabled(false);
				tabView.AddToClassList("strip-hidden");
				return;
			}

			var unusedStrings = currentEditingCanon.Entries.Values
				.Where(entry => !HotswapSettingsEditorSingleton.instance.defaultCorpus.Exists(entry.id))
				.ToList();
			
			tabView.RemoveFromClassList("strip-hidden");
			unusedStringsTab.label = $"Unused ({unusedStrings.Count})";

			if (unusedStrings.Count == 0)
			{
				tabView.selectedTabIndex = 0;
				unusedStringsTab.tabHeader.SetEnabled(false);
				return;
			}

			unusedStringsTab.tabHeader.SetEnabled(true);
			unusedStringsList.itemsSource = unusedStrings;
		}

		private void MarkCanonChanged()
		{
			hasUnsavedChanges = true;
			translationObjectField.SetEnabled(false);
			newTranslationButton.SetEnabled(false);
			saveTranslationButton.SetEnabled(true);
			saveTranslationButton.style.unityFontStyleAndWeight = FontStyle.Bold;
		}
		private void ClearCanonChanged()
		{
			hasUnsavedChanges = false;
			translationObjectField.SetEnabled(true);
			newTranslationButton.SetEnabled(true);
			saveTranslationButton.SetEnabled(true);
			saveTranslationButton.style.unityFontStyleAndWeight = FontStyle.Normal;
		}

		private void OnHotswapInvalidate(object sender)
		{
			if (!this.Equals(sender)) { 
				if (syncAllButton == null) { return; } //We aren't actually loaded... :)
				syncAllButton.SetEnabled(HotswapSettingsEditorSingleton.instance.defaultCorpus != null);
				translationObjectField.SetEnabled(HotswapSettingsEditorSingleton.instance.defaultCorpus != null);
				if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null && translationObjectField.value != null) {
					var ok = EditorUtility.DisplayDialog(
						"Default Hotswap Corpus set to nothing while editing translation",
						"This is currently an unsupported and unrecoverable situation. Your unsaved translation changes have been discard.",
						"Oh okay my bad.",
						"That was intentional."
					);
					if (!ok)
					{
						EditorUtility.DisplayDialog(
							"Yeah I'm sure it was.",
							"",
							"Discard changes"
						);
					}
					DiscardChanges(); //Discard changes also sets translationObjectField.value = null
					// translationObjectField.value = null; 
				}
				UpdateMainList(); 
				UpdateStatusText();
				UpdateUnusedStringsTab();
			}
		}


		public override void SaveChanges()
		{
			if (currentEditingCanon == null)
			{
				base.SaveChanges();
				return;
			}

			var file = HotswapTranslationFileObject.From(HotswapSettingsEditorSingleton.instance.defaultCorpus, currentEditingCanon);
			File.WriteAllText(editingAssetPath, JsonUtility.ToJson(file, true));
			AssetDatabase.Refresh();
			newTranslationButton.SetEnabled(true);
			translationObjectField.SetEnabled(true);
			base.SaveChanges();
			ClearCanonChanged();
		}
		public override void DiscardChanges()
		{
			if (currentEditingCanon == null)
			{
				base.DiscardChanges();
				return;
			}
			base.DiscardChanges();
			translationObjectField.value = null;
			ClearCanonChanged();
		}
	}
}