using System.Collections.Generic;
using UnityEngine;

namespace Match3.Services
{
	public class RemoteConfigService : MonoBehaviour
	{
		public static RemoteConfigService Instance { get; private set; }
		Dictionary<string, string> defaults = new Dictionary<string, string>();

		void Awake()
		{
			if (Instance != null && Instance != this) { Destroy(gameObject); return; }
			Instance = this;
			DontDestroyOnLoad(gameObject);
			LoadDefaults();
		}

		void LoadDefaults()
		{
			TextAsset asset = Resources.Load<TextAsset>("Configs/remote_config_defaults");
			if (asset == null) return;
			try
			{
				var json = JsonUtility.FromJson<RemoteDefaultsWrapper>(asset.text);
				if (json != null && json.entries != null)
				{
					defaults.Clear();
					for (int i = 0; i < json.entries.Length; i++)
					{
						defaults[json.entries[i].key] = json.entries[i].value;
					}
				}
			}
			catch { }
		}

		public string GetString(string key, string fallback = "")
		{
			if (defaults.TryGetValue(key, out var v)) return v;
			return fallback;
		}

		[System.Serializable]
		class RemoteDefaultsWrapper
		{
			public Entry[] entries;
		}

		[System.Serializable]
		class Entry
		{
			public string key;
			public string value;
		}
	}
}

