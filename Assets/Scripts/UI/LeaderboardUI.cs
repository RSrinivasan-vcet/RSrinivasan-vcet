using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.UI;
using Match3.Services;

namespace Match3.UI
{
	public class LeaderboardUI : MonoBehaviour
	{
		[SerializeField] private RectTransform content;
		[SerializeField] private GameObject rowPrefab;
		[SerializeField] private Toggle weeklyToggle;
		[SerializeField] private InputField nameInput;
		[SerializeField] private Button submitButton;

		LeaderboardService service;

		async void Start()
		{
			service = FindObjectOfType<LeaderboardService>();
			await RefreshAsync();
		}

		public async void OnToggleChanged(bool _) { await RefreshAsync(); }

		public async void OnSubmit()
		{
			long score = PlayerPrefs.GetInt("best_score", 0);
			string name = string.IsNullOrWhiteSpace(nameInput.text) ? "Player" : nameInput.text.Trim();
			if (service != null)
			{
				await service.SubmitScoreAsync(score, name);
				await RefreshAsync();
			}
		}

		async Task RefreshAsync()
		{
			if (service == null) return;
			bool weekly = weeklyToggle != null && weeklyToggle.isOn;
			var list = await service.GetTopAsync(weekly);
			foreach (Transform child in content) Destroy(child.gameObject);
			for (int i = 0; i < list.Count; i++)
			{
				var row = Instantiate(rowPrefab, content);
				var texts = row.GetComponentsInChildren<Text>();
				if (texts.Length >= 3)
				{
					texts[0].text = (i + 1).ToString();
					texts[1].text = list[i].name;
					texts[2].text = list[i].score.ToString();
				}
			}
		}
	}
}

