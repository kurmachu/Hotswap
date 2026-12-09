using UnityEditor;
using UnityEditor.UIElements;
using UnityEngine;
using UnityEngine.UIElements;

namespace Hotswap.Editor
{
	[CustomPropertyDrawer(typeof(TranslatedFormatString))]
	public class TranslatedFormatStringPropertyDrawer : PropertyDrawer
	{
		public VisualTreeAsset UXML;

		public override VisualElement CreatePropertyGUI(SerializedProperty property)
		{
			VisualElement content = UXML.CloneTree();

			// TextField

			var field = content.Q<TranslationIDBaseField>("field");
			field.label = property.displayName;
			field.BindProperty(property.FindPropertyRelative("id"));

			SerializedProperty id = property.FindPropertyRelative("id");

			SerializedProperty guidLow = id.FindPropertyRelative("guidLow");
			SerializedProperty guidHigh = id.FindPropertyRelative("guidHigh");

			content.TrackPropertyValue(guidLow, prop =>
			{
				id.serializedObject.Update();
				field.SetValueWithoutNotify(TranslationID.FromBytes(guidLow.ulongValue, guidHigh.ulongValue));
			});
			content.TrackPropertyValue(guidHigh, obj =>
			{
				id.serializedObject.Update();
				field.SetValueWithoutNotify(TranslationID.FromBytes(guidLow.ulongValue, guidHigh.ulongValue));
			});

			field.RegisterCallback<ChangeEvent<TranslationID>>(e =>
			{
				guidLow.ulongValue = e.newValue.__Struct_guidLow;
				guidHigh.ulongValue = e.newValue.__Struct_guidHigh;
				id.serializedObject.ApplyModifiedProperties();
			});

			field.SetValueWithoutNotify(TranslationID.FromBytes(guidLow.ulongValue, guidHigh.ulongValue));

			// content.Bind(property.serializedObject);

			return content;
		}
	}
}