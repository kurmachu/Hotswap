
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap
{
	public static class HotswapRuntime
	{
		private static List<HotswapCanon> canons = new List<HotswapCanon>() {null, null};

		public static event Action StringsChanged;

		private static void DispatchStringsChangedUpdates()
		{
			StringsChanged?.Invoke();

			var objects = UnityEngine.Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
			var changeHandlers = objects.OfType<IHotswapStringsChangedHandler>();
			foreach (IHotswapStringsChangedHandler handler in changeHandlers)
			{
				try
				{
					handler.OnHotswapStringsChanged();
				}
				catch (Exception e)
				{
					Debug.LogException(e);
				}
			}

			var documents = objects.OfType<UIDocument>();
			foreach (UIDocument document in documents)
			{
				foreach (IHotswapStringsChangedHandler handler in document.rootVisualElement.Query<VisualElement>().Where(e => e is IHotswapStringsChangedHandler).Build())
				{
					try
					{
						handler.OnHotswapStringsChanged();
					}
					catch (Exception e)
					{
						Debug.LogException(e);
					}
				}
			}

			// var panels = objects.OfType<IPanel>();
			// foreach (IPanel panel in panels)
			// {
			// 	foreach (IHotswapStringsChangedHandler handler in panel.visualTree.Query<VisualElement>().Where(e => e is IHotswapStringsChangedHandler).Build())
			// 	{
			// 		try
			// 		{
			// 			handler.OnHotswapStringsChanged();
			// 		}
			// 		catch (Exception e)
			// 		{
			// 			Debug.LogException(e);
			// 		}
			// 	}
			// }
		}

		public static void Initialize(HotswapCanon baseCanon, HotswapCanon languageCanonOrNull = null)
		{
			if (baseCanon == null) { throw new ArgumentNullException("baseCanon"); }
			canons[0] = baseCanon;
			canons[1] = languageCanonOrNull;

			DispatchStringsChangedUpdates();
		}

		public static HotswapCanon SetLanguage(HotswapCanon languageOrNullForDefault)
		{
			var removed = canons[1];
			canons[1] = languageOrNullForDefault;
			DispatchStringsChangedUpdates();
			return removed;
		}

		public static void PushOverrideCanons(params HotswapCanon[] overrides)
		{
			canons.AddRange(overrides);
			DispatchStringsChangedUpdates();
		}
		public static List<HotswapCanon> ClearOverrideCanons()
		{
			var removed = canons.GetRange(2, canons.Count - 2);
			canons.RemoveRange(2, canons.Count - 2);
			return removed;
		}



		public static string GetString(TranslationID id)
		{
			var maybeNull = GetStringOrNull(id);
			return (maybeNull != null) ? maybeNull : $"[UNTRANSLATED STRING {id.Guid}]";
		}
		public static string GetStringOrNull(TranslationID id)
		{
			for (int i = canons.Count - 1; i >= 0; i--)
			{
				if (canons[i] == null) { continue; }
				if (canons[i].Entries.TryGetValue(id, out HotswapCanon.Entry entry))
				{
					return entry.value;
				}
			}
			return null;
		}
	}
}