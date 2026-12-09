using System.Collections.Generic;
using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Hotswap.Editor
{
	[ScriptedImporter(version: 1, ext: "hstranslation")]
	public class HotswapTranslationFileScriptedImporter : ScriptedImporter
	{
		public override void OnImportAsset(AssetImportContext ctx)
		{
			HotswapTranslationFileObject file = JsonUtility.FromJson<HotswapTranslationFileObject>(File.ReadAllText(ctx.assetPath));
			Dictionary<TranslationID, HotswapCanon.Entry> importedEntries = new Dictionary<TranslationID, HotswapCanon.Entry>();
			
			foreach (HotswapTranslationFileObject.Entry translationEntry in file.entries)
			{
				if (translationEntry.translation == "") { continue; }
				TranslationID id = System.Guid.Parse(translationEntry.id);
				importedEntries.Add(id, new HotswapCanon.Entry(id, translationEntry.translation));
			}

			var newCanon = ScriptableObject.CreateInstance<HotswapCanon>();
			newCanon.__EDITOR_ONLY_SetEntries(importedEntries);

			ctx.AddObjectToAsset(Path.GetFileNameWithoutExtension(ctx.assetPath), newCanon);
			ctx.SetMainObject(newCanon);
		}
	}
}