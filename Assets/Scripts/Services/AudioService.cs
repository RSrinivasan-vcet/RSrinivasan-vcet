using UnityEngine;

namespace Match3.Services
{
	[DisallowMultipleComponent]
	public class AudioService : MonoBehaviour
	{
		public static AudioService Instance { get; private set; }

		[SerializeField] private AudioSource bgmSource;
		[SerializeField] private AudioSource sfxSource;

		const string MusicVolumeKey = "music_volume";
		const string SfxVolumeKey = "sfx_volume";

		void Awake()
		{
			if (Instance != null && Instance != this) { Destroy(gameObject); return; }
			Instance = this;
			DontDestroyOnLoad(gameObject);
			float musicVol = Mathf.Clamp01(SaveService.LoadFloat(MusicVolumeKey, 0.8f));
			float sfxVol = Mathf.Clamp01(SaveService.LoadFloat(SfxVolumeKey, 0.8f));
			SetMusicVolume(musicVol);
			SetSfxVolume(sfxVol);
		}

		public void PlayBgm(AudioClip clip, bool loop = true)
		{
			if (bgmSource == null || clip == null) return;
			if (bgmSource.clip == clip && bgmSource.isPlaying) return;
			bgmSource.clip = clip;
			bgmSource.loop = loop;
			bgmSource.Play();
		}

		public void StopBgm()
		{
			if (bgmSource != null) bgmSource.Stop();
		}

		public void PlaySfx(AudioClip clip)
		{
			if (sfxSource == null || clip == null) return;
			sfxSource.PlayOneShot(clip);
		}

		public void SetMusicVolume(float volume)
		{
			if (bgmSource != null) bgmSource.volume = Mathf.Clamp01(volume);
			SaveService.SaveFloat(MusicVolumeKey, Mathf.Clamp01(volume));
		}

		public void SetSfxVolume(float volume)
		{
			if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(volume);
			SaveService.SaveFloat(SfxVolumeKey, Mathf.Clamp01(volume));
		}
	}
}

