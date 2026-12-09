using Hotswap.Internal;
using UnityEditor;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[CustomEditor(typeof(HotswapRuntimeInitializationScriptableObject))]
	public class HotswapRuntimeInitializationScriptableObjectEditor : UnityEditor.Editor
	{
		public VisualTreeAsset UXML;

		public override VisualElement CreateInspectorGUI()
		{
			VisualElement root = UXML.CloneTree();

			root.Q<Button>("the-button").clicked += () =>
			{
				new HotswapSettingsRuntimeInitializationInjectorCleanup().OnPostprocessBuild(null);
			};

			return root;
		}
	}
}