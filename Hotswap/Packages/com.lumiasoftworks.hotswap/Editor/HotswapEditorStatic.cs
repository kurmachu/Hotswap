
using System;
using UnityEditor;
using UnityEngine;

namespace Hotswap.Editor
{
	public static class HotswapEditorStatic
	{
		public static event Action<object> HotswapInvalidated;
		public static void Invalidate(object sender)
		{
			HotswapInvalidated?.Invoke(sender);
		}

		[InitializeOnLoadMethod]
		private static void Initialize()
		{
			Undo.undoRedoPerformed -= OnUndo;
			Undo.undoRedoPerformed += OnUndo;
		}

		private static void OnUndo()
		{
			Invalidate(null);
		}

		public static bool EnsureCorpusExists()
		{
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus != null) { return true; }

			if (!EditorUtility.DisplayDialog("No Corpus Set", "Hotswap collects strings in a Corpus asset. To create a string, you'll need to create a Corpus (Create > Hotswap > Corpus) and assign it as the default from Project Settings > Hotswap.", "Create a default Corpus for me", "Got it"))
			{
				return false;
			}

			var existingCorpora = AssetDatabase.FindAssets("t:HotswapCorpus");
			
			switch (existingCorpora.Length)
			{
				case 0:
					var corpus = ScriptableObject.CreateInstance<HotswapCorpus>();
					AssetDatabase.CreateAsset(corpus, "Assets/Corpus.asset");
					AssetDatabase.SaveAssets();
					HotswapSettingsEditorSingleton.instance.defaultCorpus = corpus;
					HotswapSettingsEditorSingleton.instance.Persist(null);
					Debug.Log("Default Corpus created at Assets/Corpus.asset");
					break;
				case 1:
					string path = AssetDatabase.GUIDToAssetPath(existingCorpora[0]);
					int choice = EditorUtility.DisplayDialogComplex(
						"Existing Corpus Found", 
						$"You already have a Hotswap Corpus at {path}. Would you like to make it default?",
						$"Make {System.IO.Path.GetFileName(path)} the default Corpus",
						"Cancel",
						"Make a new Corpus"
					);
					switch (choice)
					{
						case 0: //Use
							var corpus2 = AssetDatabase.LoadAssetByGUID<HotswapCorpus>(new UnityEditor.GUID(existingCorpora[0]));
							HotswapSettingsEditorSingleton.instance.defaultCorpus = corpus2;
							HotswapSettingsEditorSingleton.instance.Persist(null);
							Debug.Log($"Default Corpus set to {path}");
							break;
						case 1: //Cancel
							return false;
						case 2: //New
							var path2 = AssetDatabase.GenerateUniqueAssetPath("Assets/Corpus.asset");
							var corpus3 = ScriptableObject.CreateInstance<HotswapCorpus>();
							AssetDatabase.CreateAsset(corpus3, path2);
							AssetDatabase.SaveAssets();
							HotswapSettingsEditorSingleton.instance.defaultCorpus = corpus3;
							HotswapSettingsEditorSingleton.instance.Persist(null);
							Debug.Log($"Default Corpus created at {path2}");
							break;
					}
					break;
				default: 
					int choice2 = EditorUtility.DisplayDialogComplex(
						"Existing Corpora Found", 
						"This project already contains several Hotswap Corpus assets, but none are set as default. You can select the default from Project Settings > Hotswap.",
						"Take me to Project Settings",
						"Cancel",
						"Make a new Corpus and assign it as default"
					);
					switch (choice2)
					{
						case 0: //Settings
							SettingsService.OpenProjectSettings("Project/Hotswap");
							return false;
						case 1: //Cancel
							return false;
						case 2: //New
							var path2 = AssetDatabase.GenerateUniqueAssetPath("Assets/Corpus.asset");
							var corpus3 = ScriptableObject.CreateInstance<HotswapCorpus>();
							AssetDatabase.CreateAsset(corpus3, path2);
							AssetDatabase.SaveAssets();
							HotswapSettingsEditorSingleton.instance.defaultCorpus = corpus3;
							HotswapSettingsEditorSingleton.instance.Persist(null);
							Debug.Log($"Default Corpus created at {path2}");
							break;
					}
					break;
			}

			return true;
		}
	}
}