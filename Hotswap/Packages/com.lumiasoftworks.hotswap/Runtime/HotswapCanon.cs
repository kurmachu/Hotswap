using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using UnityEngine;

namespace Hotswap
{
	public class HotswapCanon : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public class Entry
		{
			public Entry()
			{
				id = System.Guid.NewGuid();
				value = "";
			}

			public Entry(TranslationID id, string value)
			{
				this.id = id;
				this.value = value;
			}
			public TranslationID id;
			public string value;
		}

		[SerializeField] private Entry[] s_entries = Array.Empty<Entry>();
		
		[NonSerialized] private Dictionary<TranslationID, Entry> entries = new Dictionary<TranslationID, Entry>(); //NonSerialized to prevent double-serialization on unity 6.6 which added dictionaries I think.
		public IReadOnlyDictionary<TranslationID, Entry> Entries => entries;

		#if UNITY_EDITOR
		public void __EDITOR_ONLY_SetEntries(Dictionary<TranslationID, Entry> entries)
		{
			this.entries = entries;
		}
		public Dictionary<TranslationID, Entry> __EDITOR_ONLY_Writable_Entries => entries;
		#endif

		public void OnBeforeSerialize()
		{
			s_entries = entries.Select(pair => pair.Value).ToArray();
		}

		public void OnAfterDeserialize()
		{
			entries.Clear();
			foreach (Entry entry in s_entries)
			{
				entries.Add(entry.id, entry);
			}
		}
	}
}