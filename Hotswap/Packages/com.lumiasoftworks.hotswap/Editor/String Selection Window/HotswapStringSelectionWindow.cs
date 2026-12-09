using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	public class HotswapStringSelectionWindow : EditorWindow
	{
		[NonSerialized] public TranslationIDBaseField controlledField;

		[SerializeField] private VisualTreeAsset UXML = default;

		public void OnEnable()
		{
			this.titleContent = new GUIContent("Select String");
			this.minSize = new Vector2(300, 130);
		}

		private Label noResultsLabel;
		private VisualElement buttonsRow;
		private VisualElement noneElement;

		private MultiColumnListView resultsList;
		private ToolbarSearchField searchField;

		public void CreateGUI()
		{
			UXML.CloneTree(rootVisualElement);

			resultsList = rootVisualElement.Q<MultiColumnListView>("results-list");

			{
				noneElement = new VisualElement();
				noneElement.AddToClassList("empty-container");

				noResultsLabel = new Label();
				noResultsLabel.text = "Begin searching to display strings";

				buttonsRow = new VisualElement();
				buttonsRow.AddToClassList("button-row");

				Button showAllButton = new Button();
				showAllButton.text = "Display all";
				showAllButton.clicked += () =>
				{
					resultsList.itemsSource = HotswapSettingsEditorSingleton.instance.defaultCorpus.Entries
						.Select(entry => (entry, true, false, false)).ToList();
				};
				buttonsRow.Add(showAllButton);

				Button setToNoneButton = new Button();
				setToNoneButton.text = "Unset field";
				setToNoneButton.clicked += () =>
				{
					if (controlledField == null) { return; }
					controlledField.value = default;
					Close();
				};
				buttonsRow.Add(setToNoneButton);

				noneElement.Add(noResultsLabel);
				noneElement.Add(buttonsRow);
			}

			resultsList.columns.stretchMode = Columns.StretchMode.GrowAndFill;

			resultsList.columns.Add(new Column
			{
				title = "ID",
				stretchable = false,
				optional = true,
				visible = false,
				width = 100,
				makeCell = () =>
				{
					Label label = new Label();
					label.AddToClassList("result-label");
					return label;
				},
				bindCell = (element, index) =>
				{
					Label label = (Label)element;
					(HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID) result = ((HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID))resultsList.itemsSource[index];
					label.text = result.entry.id.ToString();
					label.SetEnabled(result.forID);
					// label.style.opacity = (result.entry.value == "") ? 0.5f : 1f;
				}
			});

			resultsList.columns.Add(new Column
			{
				title = "Text",
				stretchable = true,
				optional = false,
				makeCell = () =>
				{
					Label label = new Label();
					label.AddToClassList("result-label");
					return label;
				},
				bindCell = (element, index) =>
				{
					Label label = (Label)element;
					(HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID) result = ((HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID))resultsList.itemsSource[index];
					label.text = (result.entry.value == "") ? "(empty string)" : result.entry.value;
					label.SetEnabled(result.forText && result.entry.value != "");
					// label.style.opacity = (result.entry.value == "") ? 0.5f : 1f;
				}
			});
			resultsList.columns.Add(new Column
			{
				title = "Comment",
				stretchable = true,
				optional = true,
				makeCell = () =>
				{
					Label label = new Label();
					label.AddToClassList("result-label");
					return label;
				},
				bindCell = (element, index) =>
				{
					Label label = (Label)element;
					(HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID) result = ((HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID))resultsList.itemsSource[index];
					label.text = (result.entry.comment == "") ? "(no comment)" : result.entry.comment;
					label.SetEnabled(result.forComment && result.entry.comment != "");
					// label.style.opacity = (result.entry.comment == "") ? 0.5f : 1f;
				}
			});

			searchField = rootVisualElement.Q<ToolbarSearchField>("search-bar");
			searchField.RegisterValueChangedCallback(e => //THIS WAS A THING THE WHOLE TIME???????
			{
				if (e.newValue == "")
				{
					resultsList.itemsSource = new List<(HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID)>();
					noResultsLabel.text = "Begin searching to display strings";
					buttonsRow.style.display = DisplayStyle.Flex;
					return;
				}
				resultsList.itemsSource = HotswapSettingsEditorSingleton.instance.defaultCorpus.Search(e.newValue).ToList();
				noResultsLabel.text = "No results";
				buttonsRow.style.display = DisplayStyle.None;
			});

			resultsList.makeNoneElement = () =>
			{
				return noneElement;
			};

			resultsList.selectedIndicesChanged += (items) =>
			{
				if (controlledField == null) { return; }
				if (items.Any())
				{
					controlledField.value = (((HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID))resultsList.itemsSource[items.First()]).entry.id;
				} // ^ Quite possibly the worst line of C# i have ever written I am sorry.
			};

			resultsList.itemsSource = new List<(HotswapCorpus.Entry entry, bool forText, bool forComment, bool forID)>();
			resultsList.Rebuild();
		}

		private void OnFocus()
		{
			searchField.Focus();
		}
	}
}