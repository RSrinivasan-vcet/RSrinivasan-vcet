using UnityEngine;
using UnityEngine.UI;
using Match3.Systems;

namespace Match3.UI
{
	public class GameHUD : MonoBehaviour
	{
		[SerializeField] Text movesText;
		[SerializeField] Text scoreText;
		[SerializeField] Text targetText;
		GameSession session;

		void Start()
		{
			session = FindObjectOfType<GameSession>();
			UpdateLabels();
		}

		void Update()
		{
			UpdateLabels();
		}

		void UpdateLabels()
		{
			if (session == null) return;
			if (movesText != null) movesText.text = session.movesRemaining.ToString();
			if (scoreText != null) scoreText.text = session.currentScore.ToString();
			if (targetText != null) targetText.text = session.targetScore.ToString();
		}
	}
}

