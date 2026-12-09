
using System;
using UnityEngine;

namespace Hotswap
{
	[Serializable]
	public struct TranslatedString
	{
		public TranslatedString(TranslationID id)
		{
			this.id = id;
		}

		[SerializeField] private TranslationID id;
		public TranslationID ID => id;
		
		public string CurrentValue => HotswapRuntime.GetString(id);

		public static implicit operator string(TranslatedString translatedString) => translatedString.CurrentValue; 
	}

	[Serializable]
	public struct TranslatedFormatString
	{
		[SerializeField] private TranslationID id;
		public TranslationID ID => id;
		
		public string CurrentValue(params object[] args) => String.Format(HotswapRuntime.GetString(id), args);

		// public static implicit operator string(TranslatedString translatedString) => translatedString.Value; 
	}
}