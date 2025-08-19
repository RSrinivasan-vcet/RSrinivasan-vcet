using System;
using UnityEngine;

namespace Match3.Services
{
	public static class SaveService
	{
		public static void SaveString(string key, string value)
		{
			PlayerPrefs.SetString(key, value);
			PlayerPrefs.Save();
		}

		public static string LoadString(string key, string defaultValue = "")
		{
			return PlayerPrefs.GetString(key, defaultValue);
		}

		public static void SaveInt(string key, int value)
		{
			PlayerPrefs.SetInt(key, value);
			PlayerPrefs.Save();
		}

		public static int LoadInt(string key, int defaultValue = 0)
		{
			return PlayerPrefs.GetInt(key, defaultValue);
		}

		public static void SaveFloat(string key, float value)
		{
			PlayerPrefs.SetFloat(key, value);
			PlayerPrefs.Save();
		}

		public static float LoadFloat(string key, float defaultValue = 0f)
		{
			return PlayerPrefs.GetFloat(key, defaultValue);
		}

		public static void SaveObject<T>(string key, T obj)
		{
			string json = JsonUtility.ToJson(obj);
			SaveString(key, json);
		}

		public static T LoadObject<T>(string key, T defaultValue = default)
		{
			string json = LoadString(key, string.Empty);
			if (string.IsNullOrEmpty(json)) return defaultValue;
			try { return JsonUtility.FromJson<T>(json); }
			catch (Exception) { return defaultValue; }
		}
	}
}

