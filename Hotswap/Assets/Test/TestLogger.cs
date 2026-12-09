using System.Linq;
using Hotswap;
using UnityEngine;

public class TestLogger : MonoBehaviour
{
	public string thisIsAString = "hello";

	public TranslatedString translatedString;
	public TranslatedString translatedStringTwo;
	public TranslatedFormatString translatedFormatString;

	// Start is called once before the first execution of Update after the MonoBehaviour is created
	void Start()
	{
		Debug.LogError(translatedString.CurrentValue);
	}

	// Update is called once per frame
	void Update()
	{
		
	}
}
