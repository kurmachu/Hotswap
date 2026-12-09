
using UnityEditor;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[CustomEditor(typeof(HotswapCorpus))]
	public class HotswapCorpusCustomEditor : UnityEditor.Editor
	{
		public VisualTreeAsset UXML;

		private VisualElement rootElement;

		private Button openEditorButton;

		public override VisualElement CreateInspectorGUI()
		{
			rootElement = UXML.CloneTree();

			openEditorButton = rootElement.Q<Button>("open-editor-button");
			SetButtonText();

			openEditorButton.clicked += () =>
			{
				if (HotswapSettingsEditorSingleton.instance.defaultCorpus != target)
				{
					HotswapSettingsEditorSingleton.instance.defaultCorpus = (HotswapCorpus)target;
					HotswapSettingsEditorSingleton.instance.Persist(this);
				}
				EditorWindow.GetWindow<HotswapTranslationEditorWindow>();
			};

			rootElement.Q<Button>("open-settings-button").clicked += () =>
			{
				SettingsService.OpenProjectSettings("Project/Hotswap");	
			};

			rootElement.RegisterCallback<AttachToPanelEvent>(e =>
			{
				HotswapEditorStatic.HotswapInvalidated += OnHotswapInvalidate;
			});
			rootElement.RegisterCallback<DetachFromPanelEvent>(e =>
			{
				HotswapEditorStatic.HotswapInvalidated -= OnHotswapInvalidate;
			});

			return rootElement;
		}

		private void OnHotswapInvalidate(object sender)
		{
			SetButtonText();
		}

		private void SetButtonText()
		{
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == target)
			{
				openEditorButton.text = "Edit in Strings and Translations";
			}
			else
			{
				openEditorButton.text = "Set this Corpus as default and open Strings and Translations";
			}
		}
	}
}