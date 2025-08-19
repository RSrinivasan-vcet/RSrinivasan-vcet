using UnityEngine;
using UnityEngine.SceneManagement;

namespace Match3.UI
{
	public class MenuUI : MonoBehaviour
	{
		public void OnPlay()
		{
			SceneManager.LoadScene("Game");
		}

		public void OnLeaderboard()
		{
			SceneManager.LoadScene("Leaderboard");
		}

		public void OnQuit()
		{
			Application.Quit();
		}
	}
}

