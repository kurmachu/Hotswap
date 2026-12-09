
using UnityEngine;

namespace Hotswap.Internal
{
	public class HotswapRuntimeInitializationScriptableObject : ScriptableObject
	{
		public HotswapCanon defaultCanon;

		void OnEnable()
		{
			if (!Application.isPlaying) { return; }
			HotswapRuntime.Initialize(defaultCanon);
		}
	}
}