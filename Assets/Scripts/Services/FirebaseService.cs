using System.Threading.Tasks;
using UnityEngine;

namespace Match3.Services
{
	[DisallowMultipleComponent]
	public class FirebaseService : MonoBehaviour
	{
		public static FirebaseService Instance { get; private set; }
		public bool IsInitialized { get; private set; }
		public string PlayerId { get; private set; }

		void Awake()
		{
			if (Instance != null && Instance != this) { Destroy(gameObject); return; }
			Instance = this;
			DontDestroyOnLoad(gameObject);
		}

		async void Start()
		{
			await InitializeAsync();
		}

		public async Task InitializeAsync()
		{
			if (IsInitialized) return;
			#if FIREBASE_SDK
			var deps = await Firebase.FirebaseApp.CheckAndFixDependenciesAsync();
			if (deps == Firebase.DependencyStatus.Available)
			{
				IsInitialized = true;
				await SignInAnonymously();
			}
			else
			{
				Debug.LogWarning($"Firebase dependencies: {deps}");
			}
			#else
			// Stub path: generate a local GUID
			PlayerId = System.Guid.NewGuid().ToString("N");
			IsInitialized = true;
			await Task.CompletedTask;
			#endif
		}

		#if FIREBASE_SDK
		async Task SignInAnonymously()
		{
			try
			{
				var auth = Firebase.Auth.FirebaseAuth.DefaultInstance;
				var user = auth.CurrentUser;
				if (user == null)
				{
					await auth.SignInAnonymouslyAsync();
					user = auth.CurrentUser;
				}
				PlayerId = user != null ? user.UserId : System.Guid.NewGuid().ToString("N");
			}
			catch (System.Exception e)
			{
				Debug.LogWarning($"Firebase Auth failed: {e.Message}");
				PlayerId = System.Guid.NewGuid().ToString("N");
			}
		}
		#endif
	}
}

