using UnityEngine;
using UnityEngine.UI;
using Match3.Services;

namespace Match3.UI
{
	public class SettingsUI : MonoBehaviour
	{
		[SerializeField] private Slider musicSlider;
		[SerializeField] private Slider sfxSlider;

		void Start()
		{
			if (musicSlider != null) musicSlider.onValueChanged.AddListener(OnMusic);
			if (sfxSlider != null) sfxSlider.onValueChanged.AddListener(OnSfx);
		}

		void OnDestroy()
		{
			if (musicSlider != null) musicSlider.onValueChanged.RemoveListener(OnMusic);
			if (sfxSlider != null) sfxSlider.onValueChanged.RemoveListener(OnSfx);
		}

		void OnMusic(float v) => AudioService.Instance?.SetMusicVolume(v);
		void OnSfx(float v) => AudioService.Instance?.SetSfxVolume(v);
	}
}

