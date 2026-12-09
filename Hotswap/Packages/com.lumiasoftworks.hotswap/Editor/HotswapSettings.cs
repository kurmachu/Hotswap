
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Hotswap.Internal;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace Hotswap.Editor
{
	[FilePath("ProjectSettings/Hotswap.asset", FilePathAttribute.Location.ProjectFolder)]
	public class HotswapSettingsEditorSingleton : ScriptableSingleton<HotswapSettingsEditorSingleton>
	{
		public HotswapCorpus defaultCorpus;

		public void Persist(object sender)
		{
			HotswapEditorStatic.Invalidate(sender);
			Save(true);
		}
	}

	internal static class HotswapSettingsProvider
	{
		[SettingsProvider]
		public static SettingsProvider CreateSettingsProvider()
		{
			var provider = new SettingsProvider("Project/Hotswap", SettingsScope.Project)
			{
				guiHandler = (searchContext) =>
				{
					var settings = HotswapSettingsEditorSingleton.instance;
					EditorGUI.indentLevel++;

					EditorGUI.BeginChangeCheck();

					settings.defaultCorpus = (HotswapCorpus)EditorGUILayout.ObjectField(new GUIContent("Default Corpus"), settings.defaultCorpus, typeof(HotswapCorpus), false);
					
					if (EditorGUI.EndChangeCheck())
					{
						settings.Persist(null);
					}

					EditorGUI.indentLevel--;
				},
				keywords = new HashSet<string>(new[] { "Hotswap", "Default Corpus" })
			};
			return provider;
		}
	}

	internal static class HotswapSettingsEditorPlayModeInitialization
	{
		private static HotswapCanon canonToClean;
		[RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterAssembliesLoaded)]
		private static void Initialize()
		{
			canonToClean = HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateCanon();
			HotswapRuntime.Initialize(canonToClean);
		}

		[InitializeOnLoadMethod]
		private static void RegisterEvent()
		{
			EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
		}
		private static void OnPlayModeStateChanged(PlayModeStateChange state)
		{
			if (state == PlayModeStateChange.ExitingPlayMode)
			{
				if (canonToClean != null)
				{
					ScriptableObject.Destroy(canonToClean); //Leaves a dangling reference in Hotswap itself if domain reload is off, but that's fineeee for now probably.
					canonToClean = null;
				}
			}
		}
	}

	internal class HotswapSettingsRuntimeInitializationInjector : IPreprocessBuildWithReport
	{
		public int callbackOrder => 0;

		public void OnPreprocessBuild(BuildReport report)
		{
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
			{
				return;
			}

			var initializer = ScriptableObject.CreateInstance<HotswapRuntimeInitializationScriptableObject>();
			initializer.defaultCanon = HotswapSettingsEditorSingleton.instance.defaultCorpus.CreateCanon();

			// var rootPath = System.IO.Directory.GetCurrentDirectory();
			// var tempPath = Path.Combine(rootPath, "Temp");
			// var tempHotswapPath = Path.Combine(tempPath, "Hotswap");

			AssetDatabase.CreateAsset(initializer.defaultCanon, "Assets/DefaultCanon.asset");
			AssetDatabase.CreateAsset(initializer, "Assets/HotswapSettingsInitialization.asset");

			var preloadedAssets = PlayerSettings.GetPreloadedAssets().ToList();

			preloadedAssets.RemoveAll(it => it is HotswapRuntimeInitializationScriptableObject);
			preloadedAssets.Add(initializer);

			PlayerSettings.SetPreloadedAssets(preloadedAssets.ToArray());
		}
	}
	internal class HotswapSettingsRuntimeInitializationInjectorCleanup : IPostprocessBuildWithReport
	{
		public int callbackOrder => 0;

		public void OnPostprocessBuild(BuildReport report)
		{
			var preloadedAssets = PlayerSettings.GetPreloadedAssets().ToList();
			preloadedAssets.RemoveAll(it => it is HotswapRuntimeInitializationScriptableObject);
			PlayerSettings.SetPreloadedAssets(preloadedAssets.ToArray());

			if (AssetDatabase.AssetPathExists("Assets/HotswapSettingsInitialization.asset")) {
				AssetDatabase.DeleteAsset("Assets/HotswapSettingsInitialization.asset");
			}
			if (AssetDatabase.AssetPathExists("Assets/DefaultCanon.asset")) {
				AssetDatabase.DeleteAsset("Assets/DefaultCanon.asset");
			}
		}
	}
}