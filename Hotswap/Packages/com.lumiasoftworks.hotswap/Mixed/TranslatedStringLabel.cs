using Hotswap;
using UnityEngine;
using UnityEngine.UIElements;

#if UNITY_EDITOR
using Hotswap.Editor;
#endif

namespace Hotswap.UI
{
	[UxmlElement(libraryPath = "Hotswap", visibility = LibraryVisibility.Visible)]
	public partial class TranslatedStringLabel : Label, IHotswapStringsChangedHandler
	{
		[UxmlAttribute("text")]
		public TranslatedString translatedString;

		public TranslatedStringLabel() : base()
		{
			RegisterCallback<AttachToPanelEvent>((e) =>
			{
				OnHotswapStringsChanged();
			});
			#if UNITY_EDITOR
				RegisterCallback<AttachToPanelEvent>((e) =>
				{
					HotswapEditorStatic.HotswapInvalidated += OnHotswapInvalidate;
				});
				RegisterCallback<DetachFromPanelEvent>((e) =>
				{
					HotswapEditorStatic.HotswapInvalidated -= OnHotswapInvalidate;
				});
			#endif
		}

		public void OnHotswapStringsChanged()
		{
			#if UNITY_EDITOR
				if (Application.isPlaying)
				{
					this.text = translatedString.CurrentValue;
					return;
				}

				if (HotswapSettingsEditorSingleton.instance.defaultCorpus == null)
				{
					this.text = "[No Corpus set...]";
					return;
				}
				var entry = HotswapSettingsEditorSingleton.instance.defaultCorpus.Lookup(translatedString.ID);
				if (entry == null)
				{
					this.text = translatedString.CurrentValue;
				}
				else
				{
					this.text = entry.value;
				}
			#else
				this.text = translatedString.CurrentValue;
			#endif
		}

		#if UNITY_EDITOR
		private void OnHotswapInvalidate(object sender)
		{
			OnHotswapStringsChanged();
		}
		#endif
	}
}