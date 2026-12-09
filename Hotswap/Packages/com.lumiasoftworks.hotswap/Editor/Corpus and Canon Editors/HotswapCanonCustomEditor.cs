
using UnityEditor;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[CustomEditor(typeof(HotswapCanon))]
	public class HotswapCanonCustomEditor : UnityEditor.Editor
	{
		public VisualTreeAsset UXML;

		private VisualElement rootElement;

		public override VisualElement CreateInspectorGUI()
		{
			rootElement = UXML.CloneTree();

			rootElement.Q<Button>("open-editor-button").clicked += () =>
			{
				EditorWindow.GetWindow<HotswapTranslationEditorWindow>();
			};

			return rootElement;
		}
	}
}