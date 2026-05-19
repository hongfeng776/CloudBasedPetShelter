using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using CloudBasedPetShelter.Utils;

namespace CloudBasedPetShelter.UI
{
    public class SettingsPanel : MonoBehaviour
    {
        [Header("UI引用")]
        public CanvasGroup canvasGroup;
        public Button closeButton;

        [Header("音量设置")]
        public Slider masterVolumeSlider;
        public Text masterVolumeText;
        public Slider musicVolumeSlider;
        public Text musicVolumeText;
        public Slider sfxVolumeSlider;
        public Text sfxVolumeText;

        [Header("显示设置")]
        public Toggle fullscreenToggle;
        public Dropdown resolutionDropdown;
        public Dropdown qualityDropdown;

        [Header("其他设置")]
        public Toggle vsyncToggle;
        public Slider fpsLimitSlider;
        public Text fpsLimitText;

        [Header("动画设置")]
        public float animationDuration = 0.3f;

        private bool _isOpen;

        private void Awake()
        {
            InitializeUI();
            RegisterEvents();
            LoadSettings();
        }

        private void Start()
        {
            canvasGroup.alpha = 0f;
            canvasGroup.blocksRaycasts = false;
        }

        private void InitializeUI()
        {
            if (resolutionDropdown != null)
            {
                resolutionDropdown.options.Clear();
                Resolution[] resolutions = Screen.resolutions;
                foreach (Resolution res in resolutions)
                {
                    resolutionDropdown.options.Add(new Dropdown.OptionData($"{res.width} x {res.height}"));
                }
            }

            if (qualityDropdown != null)
            {
                qualityDropdown.options.Clear();
                string[] names = QualitySettings.names;
                foreach (string name in names)
                {
                    qualityDropdown.options.Add(new Dropdown.OptionData(name));
                }
            }
        }

        private void RegisterEvents()
        {
            if (closeButton != null)
                closeButton.onClick.AddListener(Close);

            if (masterVolumeSlider != null)
                masterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeChanged);

            if (musicVolumeSlider != null)
                musicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeChanged);

            if (sfxVolumeSlider != null)
                sfxVolumeSlider.onValueChanged.AddListener(OnSfxVolumeChanged);

            if (fullscreenToggle != null)
                fullscreenToggle.onValueChanged.AddListener(OnFullscreenChanged);

            if (resolutionDropdown != null)
                resolutionDropdown.onValueChanged.AddListener(OnResolutionChanged);

            if (qualityDropdown != null)
                qualityDropdown.onValueChanged.AddListener(OnQualityChanged);

            if (vsyncToggle != null)
                vsyncToggle.onValueChanged.AddListener(OnVsyncChanged);

            if (fpsLimitSlider != null)
                fpsLimitSlider.onValueChanged.AddListener(OnFpsLimitChanged);
        }

        private void LoadSettings()
        {
            float masterVolume = PlayerPrefs.GetFloat("MasterVolume", 0.8f);
            float musicVolume = PlayerPrefs.GetFloat("MusicVolume", 0.8f);
            float sfxVolume = PlayerPrefs.GetFloat("SfxVolume", 0.8f);
            bool fullscreen = PlayerPrefs.GetInt("Fullscreen", 1) == 1;
            int resolutionIndex = PlayerPrefs.GetInt("ResolutionIndex", Screen.resolutions.Length - 1);
            int qualityLevel = PlayerPrefs.GetInt("QualityLevel", QualitySettings.GetQualityLevel());
            bool vsync = PlayerPrefs.GetInt("Vsync", 1) == 1;
            int fpsLimit = PlayerPrefs.GetInt("FpsLimit", 60);

            if (masterVolumeSlider != null) masterVolumeSlider.value = masterVolume;
            if (musicVolumeSlider != null) musicVolumeSlider.value = musicVolume;
            if (sfxVolumeSlider != null) sfxVolumeSlider.value = sfxVolume;
            if (fullscreenToggle != null) fullscreenToggle.isOn = fullscreen;
            if (resolutionDropdown != null) resolutionDropdown.value = resolutionIndex;
            if (qualityDropdown != null) qualityDropdown.value = qualityLevel;
            if (vsyncToggle != null) vsyncToggle.isOn = vsync;
            if (fpsLimitSlider != null) fpsLimitSlider.value = fpsLimit;

            UpdateVolumeTexts();
            UpdateFpsLimitText();
        }

        public void Open()
        {
            if (_isOpen) return;
            _isOpen = true;
            gameObject.SetActive(true);
            StartCoroutine(UIAnimations.FadeIn(canvasGroup, animationDuration));
        }

        public void Close()
        {
            if (!_isOpen) return;
            _isOpen = false;
            StartCoroutine(UIAnimations.FadeOut(canvasGroup, animationDuration, () =>
            {
                gameObject.SetActive(false);
            }));
        }

        private void OnMasterVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("MasterVolume", value);
            AudioListener.volume = value;
            UpdateVolumeTexts();
        }

        private void OnMusicVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("MusicVolume", value);
            UpdateVolumeTexts();
        }

        private void OnSfxVolumeChanged(float value)
        {
            PlayerPrefs.SetFloat("SfxVolume", value);
            UpdateVolumeTexts();
        }

        private void OnFullscreenChanged(bool value)
        {
            PlayerPrefs.SetInt("Fullscreen", value ? 1 : 0);
            Screen.fullScreen = value;
        }

        private void OnResolutionChanged(int index)
        {
            PlayerPrefs.SetInt("ResolutionIndex", index);
            Resolution resolution = Screen.resolutions[index];
            Screen.SetResolution(resolution.width, resolution.height, Screen.fullScreen);
        }

        private void OnQualityChanged(int index)
        {
            PlayerPrefs.SetInt("QualityLevel", index);
            QualitySettings.SetQualityLevel(index, true);
        }

        private void OnVsyncChanged(bool value)
        {
            PlayerPrefs.SetInt("Vsync", value ? 1 : 0);
            QualitySettings.vSyncCount = value ? 1 : 0;
        }

        private void OnFpsLimitChanged(float value)
        {
            int fps = Mathf.RoundToInt(value);
            PlayerPrefs.SetInt("FpsLimit", fps);
            Application.targetFrameRate = fps;
            UpdateFpsLimitText();
        }

        private void UpdateVolumeTexts()
        {
            if (masterVolumeText != null)
                masterVolumeText.text = $"{Mathf.RoundToInt(masterVolumeSlider.value * 100)}%";

            if (musicVolumeText != null)
                musicVolumeText.text = $"{Mathf.RoundToInt(musicVolumeSlider.value * 100)}%";

            if (sfxVolumeText != null)
                sfxVolumeText.text = $"{Mathf.RoundToInt(sfxVolumeSlider.value * 100)}%";
        }

        private void UpdateFpsLimitText()
        {
            if (fpsLimitText != null)
            {
                int fps = Mathf.RoundToInt(fpsLimitSlider.value);
                fpsLimitText.text = fps >= 240 ? "无限制" : fps.ToString();
            }
        }

        public void ResetToDefaults()
        {
            PlayerPrefs.DeleteAll();
            LoadSettings();
        }

        public bool IsOpen => _isOpen;
    }
}
