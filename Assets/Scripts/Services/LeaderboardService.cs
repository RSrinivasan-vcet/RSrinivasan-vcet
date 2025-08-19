using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

namespace Match3.Services
{
	public class LeaderboardService : MonoBehaviour
	{
		[Serializable]
		public class Entry
		{
			public string playerId;
			public string name;
			public long score;
			public long updatedAt;
		}

		public async Task<bool> SubmitScoreAsync(long score, string displayName)
		{
			#if FIREBASE_SDK
			try
			{
				var functions = Firebase.Functions.FirebaseFunctions.DefaultInstance;
				var data = new Dictionary<string, object> { { "score", score }, { "name", displayName } };
				await functions.GetHttpsCallable("submitScore").CallAsync(data);
				return true;
			}
			catch (Exception e)
			{
				Debug.LogWarning($"SubmitScore failed: {e.Message}");
				return false;
			}
			#else
			Debug.Log($"SubmitScore stub: {score} name={displayName}");
			await Task.CompletedTask;
			return true;
			#endif
		}

		public async Task<List<Entry>> GetTopAsync(bool weekly)
		{
			#if FIREBASE_SDK
			try
			{
				var functions = Firebase.Functions.FirebaseFunctions.DefaultInstance;
				var data = new Dictionary<string, object> { { "weekly", weekly } };
				var result = await functions.GetHttpsCallable("getTop").CallAsync(data);
				string json = result.Data.ToString();
				return JsonUtility.FromJson<EntryListWrapper>(json)?.entries ?? new List<Entry>();
			}
			catch (Exception e)
			{
				Debug.LogWarning($"GetTop failed: {e.Message}");
				return new List<Entry>();
			}
			#else
			await Task.CompletedTask;
			return new List<Entry>();
			#endif
		}

		[Serializable]
		class EntryListWrapper
		{
			public List<Entry> entries;
		}
	}
}

