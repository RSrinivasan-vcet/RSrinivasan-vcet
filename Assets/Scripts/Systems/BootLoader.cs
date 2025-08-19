using UnityEngine;
using UnityEngine.SceneManagement;
using Match3.Services;

namespace Match3.Systems
{
	public class BootLoader : MonoBehaviour
	{
		async void Start()
		{
			var firebase = FindObjectOfType<FirebaseService>();
			if (firebase != null) await firebase.InitializeAsync();
			SceneManager.LoadScene("Menu");
		}
	}
}

