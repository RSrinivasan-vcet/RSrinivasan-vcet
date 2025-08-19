using UnityEngine;

namespace Match3.Services
{
	public static class HapticService
	{
		public static void Light()
		{
			Vibrate(10);
		}

		public static void Medium()
		{
			Vibrate(30);
		}

		public static void Heavy()
		{
			Vibrate(60);
		}

		static void Vibrate(long ms)
		{
#if UNITY_ANDROID && !UNITY_EDITOR
			try { Handheld.Vibrate(); } catch { }
#else
			// no-op in editor and non-Android
#endif
		}
	}
}

