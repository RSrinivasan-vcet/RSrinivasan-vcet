using UnityEngine;

namespace Match3.Systems
{
	public enum SessionState { Idle, Playing, Paused, Won, Failed }

	public class GameSession : MonoBehaviour
	{
		[Header("Session")]
		public int movesRemaining = 30;
		public int targetScore = 1000;
		public int currentScore = 0;
		public SessionState state = SessionState.Idle;

		[Header("Scoring")]
		public int baseTileScore = 10;
		public int cascadeBonusPerStep = 5;

		void Start()
		{
			state = SessionState.Playing;
		}

		public void UseMove()
		{
			if (state != SessionState.Playing) return;
			movesRemaining = Mathf.Max(0, movesRemaining - 1);
			if (movesRemaining == 0 && currentScore < targetScore)
			{
				state = SessionState.Failed;
				Debug.Log("Level Failed");
			}
		}

		public void AddScore(int tilesCleared, int cascade)
		{
			int gained = tilesCleared * baseTileScore + cascade * cascadeBonusPerStep * tilesCleared;
			currentScore += gained;
			if (currentScore >= targetScore)
			{
				state = SessionState.Won;
				Debug.Log("Level Won");
			}
		}
	}
}

