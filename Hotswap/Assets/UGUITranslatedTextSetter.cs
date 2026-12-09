using Hotswap;
using TMPro;
using UnityEngine;

public class UGUITranslatedTextSetter : MonoBehaviour, IHotswapStringsChangedHandler
{
	public TextMeshProUGUI set;
	public TranslatedString to;

	void Start()
	{
		OnHotswapStringsChanged();
	}

	public void OnHotswapStringsChanged()
	{
		set.text = to.CurrentValue;
	}
}
