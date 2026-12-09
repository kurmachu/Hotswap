using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.Search;
using UnityEngine;

#nullable enable

namespace Hotswap.Editor
{
	[CreateAssetMenu(fileName = "Corpus", menuName = "Hotswap/Hotswap Corpus")]
	public class HotswapCorpus : ScriptableObject, ISerializationCallbackReceiver
	{
		[Serializable]
		public class Entry //TODO: stop letting people have access to these?
		{
			public Entry()
			{
				id = System.Guid.NewGuid();
				value = "";
				comment = "";
				formatted = false;
			}

			public Entry(string value, string comment = "", bool formatted = false)
			{
				this.id = System.Guid.NewGuid();
				this.value = value;
				this.comment = comment;
				this.formatted = formatted;
			}

			public Entry(TranslationID id, string value, string comment = "", bool formatted = false)
			{
				this.id = id;
				this.value = value;
				this.comment = comment;
				this.formatted = formatted;
			}

			public TranslationID id;
			public string value;
			public string comment;
			public bool formatted;
		}

		[SerializeField] private List<Entry> entries = new List<Entry>();
		public List<Entry> Entries => entries;

		private Dictionary<TranslationID, Entry> lookupTable = new Dictionary<TranslationID, Entry>();

		public void OnBeforeSerialize()	{}
		public void OnAfterDeserialize()
		{
			lookupTable = entries.ToDictionary(it => it.id);
		}

		public Entry CreateEntry(TranslationID id, string value, string comment = "", bool formatted = false)
		{
			Undo.RecordObject(this, "Recreate Corpus string");
			var entry = new Entry(id, value, comment, formatted);
			entries.Add(entry);
			lookupTable.Add(entry.id, entry);
			EditorUtility.SetDirty(this);
			return entry;
		}
		public Entry CreateEntry(string value, string comment = "", bool formatted = false)
		{
			Undo.RecordObject(this, "Create Corpus string");
			var entry = new Entry(value, comment, formatted);
			entries.Add(entry);
			lookupTable.Add(entry.id, entry);
			EditorUtility.SetDirty(this);
			return entry;
		}
		public void DeleteEntry(TranslationID id)
		{
			var entry = Lookup(id); //TODO: better
			if (entry != null)
			{
				DeleteEntry(entry);
			}
		}
		public void DeleteEntry(int index)
		{
			Undo.RecordObject(this, "Delete Corpus string");
			var entry = entries[index];
			entries.RemoveAt(index);
			lookupTable.Remove(entry.id);
			EditorUtility.SetDirty(this);
		}
		public void DeleteEntry(Entry entry)
		{
			Undo.RecordObject(this, "Recreate Corpus string");
			entries.Remove(entry); //TODO: make less inefficient
			lookupTable.Remove(entry.id);
			EditorUtility.SetDirty(this);
		}

		public void UpdateEntryProperly(TranslationID id, object sender, Action<Entry> update)
		{
			var entry = Lookup(id);
			if (entry != null)
			{
				UpdateEntryProperly(entry, sender, update);
			}
		}
		public void UpdateEntryProperly(Entry entry, object sender, Action<Entry> update) //TODO: find a way to force everyone to use this. 
		{
			Undo.RecordObject(this, "Update Corpus string");
			update.Invoke(entry);
			EditorUtility.SetDirty(this);
			if (HotswapSettingsEditorSingleton.instance.defaultCorpus == this)
			{
				HotswapEditorStatic.Invalidate(sender);
			}
		}

		public Entry? Lookup(TranslationID id)
		{
			return lookupTable.GetValueOrDefault(id);
		}
		public bool Exists(TranslationID id)
		{
			return lookupTable.ContainsKey(id);
		}

		public HotswapCanon CreateCanon()
		{
			var canon = ScriptableObject.CreateInstance<HotswapCanon>();
			canon.__EDITOR_ONLY_SetEntries(entries.ToDictionary(it => it.id, it => new HotswapCanon.Entry(it.id, it.value)));
			return canon;
		}

		public IEnumerable<(Entry entry, bool forText, bool forComment, bool forID)> Search(string term, bool includeID = true)
		{
			return entries
				.Select(entry =>
				{
					long textScore = 0;
					bool forText = FuzzySearch.FuzzyMatch(term, entry.value, ref textScore);
					long commentScore = 0;
					bool forComment = FuzzySearch.FuzzyMatch(term, entry.comment, ref commentScore);
					long idScore = 0;
					bool forID = includeID ? FuzzySearch.FuzzyMatch(term, entry.id.ToString(), ref idScore) : false;

					return (entry, forText, textScore, forComment, commentScore, idScore, forID);
				})
				.Where(it => it.forText || it.forComment || it.forID)
				.OrderByDescending(it => it.textScore + it.commentScore + it.idScore * 0.6f)
				.Select(it => (it.entry, it.forText, it.forComment, it.forID));
		}
	}
}