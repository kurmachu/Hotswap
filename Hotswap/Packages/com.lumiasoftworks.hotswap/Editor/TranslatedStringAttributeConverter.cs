using System;
using UnityEditor.UIElements;
using UnityEngine;


namespace Hotswap.Editor
{
	public class TranslatedStringAttributeConverter : UxmlAttributeConverter<TranslatedString>
	{
		public override string ToString(TranslatedString value)
		{
			return value.ID.Guid.ToString();
		}
		public override TranslatedString FromString(string value)
		{
			if (value == null) return new TranslatedString();
			return new TranslatedString(Guid.Parse(value));
		}
	}
}