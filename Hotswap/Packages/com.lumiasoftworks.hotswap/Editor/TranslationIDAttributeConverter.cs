using System;
using UnityEditor.UIElements;
using UnityEngine;

namespace Hotswap.Editor
{
	public class TranslationIDAttributeConverter : UxmlAttributeConverter<TranslationID>
	{
		public override string ToString(TranslationID value)
		{
			return value.Guid.ToString();
		}
		public override TranslationID FromString(string value)
		{
			if (value == null) return default;
			return Guid.Parse(value);
		}
	}
}