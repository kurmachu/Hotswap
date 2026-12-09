using Hotswap;
using UnityEngine;
using UnityEngine.UIElements;

public class SampleSceneUIBehaviour : MonoBehaviour, IHotswapStringsChangedHandler
{
	[SerializeField] private UIDocument document;

	[SerializeField] private HotswapCanon languageA;
	[SerializeField] private HotswapCanon languageB;

	[SerializeField] private TranslatedString languageLabel;

	private DropdownField languageSelector;

	void Start()
	{
		languageSelector = document.rootVisualElement.Q<DropdownField>("Language");
		languageSelector.RegisterValueChangedCallback(e =>
		{
			switch (languageSelector.index)
			{
				case 0:
					HotswapRuntime.SetLanguage(null);
					break;
				case 1:
					HotswapRuntime.SetLanguage(languageA);
					break;
				case 2:
					HotswapRuntime.SetLanguage(languageB);
					break;
			}
		});
		OnHotswapStringsChanged();
	}

	public void OnHotswapStringsChanged()
	{
		languageSelector.label = languageLabel.CurrentValue;
	}
}
