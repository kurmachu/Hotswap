
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;

namespace Hotswap.Editor
{
	[Serializable]
	public class HotswapTranslationFileObject
	{
		[Serializable]
		public struct Entry //Basically a Corpus entry but "value" is "original text"
		{
			public string id;
			public string originalText;
			public string translation;
			public string comment;
			public bool formatted;

			public bool Equals(HotswapCorpus.Entry source)
			{
				return id == source.id.ToString() &&
					originalText == source.value &&
					comment == source.comment &&
					formatted == source.formatted;
			}
		}

		public List<Entry> entries;

		public static HotswapTranslationFileObject From(HotswapCorpus corpus, HotswapCanon canon)
		{
			Dictionary<TranslationID, HotswapCanon.Entry> remainingCanonEntries = new Dictionary<TranslationID, HotswapCanon.Entry>(canon.Entries);
			List<Entry> entries = new List<Entry>(Mathf.Max(corpus.Entries.Count, remainingCanonEntries.Count));

			foreach (HotswapCorpus.Entry entry in corpus.Entries)
			{
				var canonTranslationEntry = remainingCanonEntries.GetValueOrDefault(entry.id);

				Entry translationFileSavedEntry = new Entry()
				{
					id = entry.id.ToString(),
					originalText = entry.value,
					translation = (canonTranslationEntry == null) ? "" : canonTranslationEntry.value,
					comment = entry.comment,
					formatted = entry.formatted
				};
				
				entries.Add(translationFileSavedEntry);
				remainingCanonEntries.Remove(entry.id);
			}

			foreach (HotswapCanon.Entry remainingEntry in remainingCanonEntries.Values)
			{
				if (remainingEntry.value == "") { continue; }
				
				Entry translationFileSavedEntry = new Entry()
				{
					id = remainingEntry.id.ToString(),
					originalText = "",
					translation = remainingEntry.value,
					comment = "[!] STRING MISSING IN CORPUS",
					formatted = false
				};
				entries.Add(translationFileSavedEntry);
			}

			return new HotswapTranslationFileObject()
			{
				entries = entries
			};
		}

		public static HotswapTranslationFileObject Fresh(HotswapCorpus corpus)
		{
			List<Entry> entries = new List<Entry>(corpus.Entries.Count);

			foreach (HotswapCorpus.Entry entry in corpus.Entries)
			{
				Entry translationFileSavedEntry = new Entry()
				{
					id = entry.id.ToString(),
					originalText = entry.value,
					translation = "",
					comment = entry.comment,
					formatted = entry.formatted
				};
				
				entries.Add(translationFileSavedEntry);
			}

			return new HotswapTranslationFileObject()
			{
				entries = entries
			};
		}
	}
}