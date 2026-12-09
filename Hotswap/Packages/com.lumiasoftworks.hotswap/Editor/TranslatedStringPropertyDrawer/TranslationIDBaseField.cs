using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[UxmlElement]
	public partial class TranslationIDBaseField : BaseField<TranslationID>
	{
		public TranslationIDBaseField() : this(null, new VisualElement()) { }

		private VisualElement root;
		private TextField guidDisplay;
		private Button selectExistingButton;
		private Button createNewButton;
		private Button recreateStringButton;
		private TextField originalTextArea;
		private TextField commentArea;

		private int originalTextUndoGroup = -1;
		private int commentUndoGroup = -1;

		public TranslationIDBaseField(string label, VisualElement visualInput) : base(label, visualInput)
		{
			VisualTreeAsset UXML = AssetDatabase.LoadAssetAtPath<VisualTreeAsset>("Packages/com.azuresoftworks.hotswap/Editor/TranslatedStringPropertyDrawer/TranslationIDBaseField.uxml");
			
			root = UXML.CloneTree();

			visualInput.Add(root);

			root.RegisterCallback<AttachToPanelEvent>(OnMount);
			root.RegisterCallback<DetachFromPanelEvent>(OnUnmount);

			guidDisplay = root.Q<TextField>("guid");
			selectExistingButton = root.Q<Button>("select-existing");
			createNewButton = root.Q<Button>("create-new");
			recreateStringButton = root.Q<Button>("recreate-string");
			originalTextArea = root.Q<TextField>("original-text");
			commentArea = root.Q<TextField>("comment");

			createNewButton.RegisterCallback<ClickEvent>(e => CreateNewString());

			recreateStringButton.RegisterCallback<ClickEvent>(e => RecreateString());

			originalTextArea.RegisterCallback<FocusOutEvent>(e =>
			{
				if (originalTextUndoGroup == -1) { return; }
				Undo.CollapseUndoOperations(originalTextUndoGroup);
				originalTextUndoGroup = -1;
			});
			originalTextArea.RegisterCallback<DetachFromPanelEvent>(e =>
			{
				if (originalTextUndoGroup == -1) { return; }
				Undo.CollapseUndoOperations(originalTextUndoGroup);
				originalTextUndoGroup = -1;
			});
			originalTextArea.RegisterCallback<ChangeEvent<string>>(e =>
			{
				if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null) { return; }
				HotswapSettingsEditorSingleton.instance.defaultCorpus.UpdateEntryProperly(value, this, entry => {entry.value = e.newValue; });
				if (originalTextUndoGroup == -1)
				{
					originalTextUndoGroup = Undo.GetCurrentGroup();
				}
			});

			commentArea.RegisterCallback<FocusOutEvent>(e =>
			{
				if (commentUndoGroup == -1) { return; }
				Undo.CollapseUndoOperations(commentUndoGroup);
				commentUndoGroup = -1;
			});
			commentArea.RegisterCallback<ChangeEvent<string>>(e =>
			{
				if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null) { return; }
				HotswapSettingsEditorSingleton.instance.defaultCorpus.UpdateEntryProperly(value, this, entry => {entry.comment = e.newValue; });
				if (commentUndoGroup == -1)
				{
					commentUndoGroup = Undo.GetCurrentGroup();
				}
			});

			selectExistingButton.clicked += () =>
			{
				HotswapStringSelectionWindow selectionWindow = ScriptableObject.CreateInstance<HotswapStringSelectionWindow>();
				selectionWindow.controlledField = this;
				selectionWindow.ShowAuxWindow();
			};

			Update();
		}

		private void OnMount(AttachToPanelEvent evt)
		{
			HotswapEditorStatic.HotswapInvalidated += OnHotswapInvalidate;
		}
		private void OnUnmount(DetachFromPanelEvent evt)
		{
			HotswapEditorStatic.HotswapInvalidated -= OnHotswapInvalidate;
		}
		private void OnHotswapInvalidate(object sender)
		{
			if (sender != this) { Update(); }
		}

		public override void SetValueWithoutNotify(TranslationID newValue)
		{
			base.SetValueWithoutNotify(newValue);
			Update();
		}

		private void Update()
		{
			var unset = value == default;
			root.EnableInClassList("is-unset", unset);
			selectExistingButton.enabledSelf = HotswapSettingsEditorSingleton.instance.defaultCorpus != null;
			guidDisplay.value = unset ? "" : value.ToString();
			guidDisplay.tooltip = guidDisplay.value;

			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
			{
				root.AddToClassList("is-unset");
				root.RemoveFromClassList("is-not-found");
				originalTextArea.SetValueWithoutNotify("");
				commentArea.SetValueWithoutNotify("");
				return;
			}

			var entry = HotswapSettingsEditorSingleton.instance.defaultCorpus.Lookup(value);
			if (entry != null)
			{
				root.RemoveFromClassList("is-not-found");
				originalTextArea.SetValueWithoutNotify(entry.value);
				commentArea.SetValueWithoutNotify(entry.comment);
			} 
			else
			{
				root.AddToClassList("is-unset");
				root.EnableInClassList("is-not-found", !unset);
				originalTextArea.SetValueWithoutNotify("");
				commentArea.SetValueWithoutNotify("");
			}
		}


		private void CreateNewString()
		{
			if (!HotswapEditorStatic.EnsureCorpusExists()) { return; }

			var entry = HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateEntry("");
			this.value = entry.id;
			HotswapEditorStatic.Invalidate(this);
		}

		private void RecreateString()
		{
			if (!HotswapEditorStatic.EnsureCorpusExists()) { return; }

			var entry = HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateEntry(value, "");
			this.value = entry.id;
			HotswapEditorStatic.Invalidate(null); //We actually want to be invalidated ourselves too
		}
	}
}