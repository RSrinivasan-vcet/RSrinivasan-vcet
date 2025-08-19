using UnityEngine;

namespace Match3.Services
{
	public static class AnalyticsService
	{
		public static void LogEvent(string name)
		{
			#if FIREBASE_SDK
			try { Firebase.Analytics.FirebaseAnalytics.LogEvent(name); } catch { }
			#else
			Debug.Log($"Analytics Event: {name}");
			#endif
		}

		public static void LogEvent(string name, string paramKey, string paramValue)
		{
			#if FIREBASE_SDK
			try { Firebase.Analytics.FirebaseAnalytics.LogEvent(name, paramKey, paramValue); } catch { }
			#else
			Debug.Log($"Analytics Event: {name} {paramKey}={paramValue}");
			#endif
		}

		public static void LogEvent(string name, string paramKey, int paramValue)
		{
			#if FIREBASE_SDK
			try { Firebase.Analytics.FirebaseAnalytics.LogEvent(name, paramKey, paramValue); } catch { }
			#else
			Debug.Log($"Analytics Event: {name} {paramKey}={paramValue}");
			#endif
		}
	}
}

