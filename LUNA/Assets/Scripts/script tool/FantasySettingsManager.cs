using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class FantasySettingsManager : MonoBehaviour
{
    [Header("UI")]
    public Slider masterSlider, musicSlider, sfxSlider;
    public TMP_Text masterValue, musicValue, sfxValue;
    public TMP_Dropdown resolutionDropdown, qualityDropdown;
    public Toggle fullscreenToggle;
    public Toggle muteToggle;
    public TMP_Dropdown fpsDropdown;
    public Button saveButton, resetButton, backButton;
    [Header("Optional Audio Mixer")]
    public AudioMixer mixer;
    public string masterParameter = "MasterVolume";
    public string musicParameter = "MusicVolume";
    public string sfxParameter = "SFXVolume";
    [Header("Navigation")]
    public string fallbackSceneName = "MENU_GAME";

    const string Prefix = "FantasySettings.";
    static readonly int[] FrameRates = { 30, 60, 120, -1 };

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void ApplySavedSettings()
    {
        AudioListener.pause = PlayerPrefs.GetInt(Prefix + "Mute", 0) != 0;
        FantasyAudioChannelSource.SetSettings(
            PlayerPrefs.GetFloat(Prefix + "Master", 1f),
            PlayerPrefs.GetFloat(Prefix + "Music", 0.8f),
            PlayerPrefs.GetFloat(Prefix + "SFX", 0.8f));
        FantasyAudioChannelSource.SetMusicEnabled(PlayerPrefs.GetInt(Prefix + "MusicEnabled", 1) != 0);
        ApplyFrameRate(PlayerPrefs.GetInt(Prefix + "Fps", 60));
        if (PlayerPrefs.HasKey(Prefix + "Quality") && QualitySettings.names.Length > 0)
            QualitySettings.SetQualityLevel(Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality"),
                0, QualitySettings.names.Length - 1), true);
        if (PlayerPrefs.HasKey(Prefix + "Width") || PlayerPrefs.HasKey(Prefix + "Fullscreen"))
            Screen.SetResolution(PlayerPrefs.GetInt(Prefix + "Width", Screen.width),
                PlayerPrefs.GetInt(Prefix + "Height", Screen.height),
                PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) != 0);
    }

    private static void ApplyFrameRate(int fps)
    {
        if (Array.IndexOf(FrameRates, fps) < 0) fps = 60;
        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = fps;
    }
    readonly List<Resolution> resolutions = new List<Resolution>();
    bool loading;
    int previousSceneIndex = -1;
    AudioSource settingsPreviewSource;
    AudioClip settingsPreviewClip;
    float nextPreviewTime;

    void Awake()
    {
        previousSceneIndex = PlayerPrefs.GetInt(Prefix + "PreviousScene", -1);
        EnsureExtendedControls();
        PopulateOptions();
        LoadSettings();
        if (masterSlider) masterSlider.onValueChanged.AddListener(v => { UpdateAudioLabels(); ApplyAudio(); });
        if (musicSlider) musicSlider.onValueChanged.AddListener(v => { UpdateAudioLabels(); ApplyAudio(); });
        if (sfxSlider) sfxSlider.onValueChanged.AddListener(v => { UpdateAudioLabels(); ApplyAudio(); });
        if (sfxSlider) sfxSlider.onValueChanged.AddListener(_ => PlaySettingsPreview());
        settingsPreviewClip = Resources.Load<AudioClip>("Audio/KenneyRpgAudio/bookFlip1");
        if (settingsPreviewClip != null)
        {
            settingsPreviewSource = gameObject.AddComponent<AudioSource>();
            settingsPreviewSource.playOnAwake = false;
            settingsPreviewSource.spatialBlend = 0f;
            FantasyAudioChannelSource.Attach(settingsPreviewSource, FantasyAudioChannelSource.Channel.SFX, 0.35f);
        }
        if (resolutionDropdown) resolutionDropdown.onValueChanged.AddListener(_ => ApplyGraphics());
        if (qualityDropdown) qualityDropdown.onValueChanged.AddListener(_ => ApplyGraphics());
        if (fullscreenToggle) fullscreenToggle.onValueChanged.AddListener(_ => ApplyGraphics());
        if (muteToggle) muteToggle.onValueChanged.AddListener(_ => ApplyAudio());
        if (fpsDropdown) fpsDropdown.onValueChanged.AddListener(_ => ApplyGraphics());
        if (saveButton) saveButton.onClick.AddListener(SaveSettings);
        if (resetButton) resetButton.onClick.AddListener(ResetSettings);
        if (backButton) backButton.onClick.AddListener(Back);
    }

    private void PlaySettingsPreview()
    {
        if (loading || settingsPreviewSource == null || settingsPreviewClip == null ||
            Time.unscaledTime < nextPreviewTime)
            return;

        nextPreviewTime = Time.unscaledTime + 0.22f;
        settingsPreviewSource.PlayOneShot(settingsPreviewClip);
    }

    private void EnsureExtendedControls()
    {
        if (fpsDropdown == null && qualityDropdown != null && fullscreenToggle != null)
        {
            fpsDropdown = Instantiate(qualityDropdown, fullscreenToggle.transform.parent);
            fpsDropdown.name = "FPS Limit";
            fpsDropdown.onValueChanged = new TMP_Dropdown.DropdownEvent();
            var fpsRect = (RectTransform)fpsDropdown.transform;
            var fullscreenRect = (RectTransform)fullscreenToggle.transform;
            fpsRect.anchoredPosition = fullscreenRect.anchoredPosition + new Vector2(312f, 0f);
            fpsRect.sizeDelta = new Vector2(360f, 108f);
        }

        if (muteToggle != null || fullscreenToggle == null || sfxSlider == null) return;
        muteToggle = Instantiate(fullscreenToggle, sfxSlider.transform.parent);
        muteToggle.name = "Mute All Audio";
        muteToggle.onValueChanged = new Toggle.ToggleEvent();
        var muteRect = (RectTransform)muteToggle.transform;
        var sliderRect = (RectTransform)sfxSlider.transform;
        muteRect.anchoredPosition = sliderRect.anchoredPosition + new Vector2(-112f, -100f);
        muteRect.sizeDelta = new Vector2(54f, 54f);
        TMP_Text label = sfxValue != null
            ? Instantiate(sfxValue, muteRect)
            : new GameObject("Mute Label", typeof(RectTransform), typeof(TextMeshProUGUI)).GetComponent<TMP_Text>();
        label.rectTransform.SetParent(muteRect, false);
        label.name = "Mute Label";
        label.text = "Mute all";
        label.raycastTarget = false;
        label.alignment = TextAlignmentOptions.MidlineLeft;
        label.rectTransform.anchorMin = label.rectTransform.anchorMax = new Vector2(0.5f, 0.5f);
        label.rectTransform.anchoredPosition = new Vector2(137f, 0f);
        label.rectTransform.sizeDelta = new Vector2(192f, 54f);
    }

    void PopulateOptions()
    {
        if (fpsDropdown)
        {
            fpsDropdown.ClearOptions();
            fpsDropdown.AddOptions(new List<string> { "30 FPS", "60 FPS", "120 FPS", "Unlimited" });
        }
        resolutions.Clear();
        if (resolutionDropdown)
        {
            resolutionDropdown.ClearOptions();
            var names = new List<string>();
            foreach (var r in Screen.resolutions)
            {
                bool exists = resolutions.Exists(x => x.width == r.width && x.height == r.height);
                if (exists) continue;
                resolutions.Add(r);
                names.Add(r.width + " x " + r.height);
            }
            if (names.Count == 0) names.Add(Screen.width + " x " + Screen.height);
            resolutionDropdown.AddOptions(names);
        }
        if (qualityDropdown)
        {
            qualityDropdown.ClearOptions();
            qualityDropdown.AddOptions(new List<string>(QualitySettings.names));
        }
    }

    public void LoadSettings()
    {
        loading = true;
        if (masterSlider) masterSlider.value = PlayerPrefs.GetFloat(Prefix + "Master", 1f);
        if (musicSlider) musicSlider.value = PlayerPrefs.GetFloat(Prefix + "Music", 0.8f);
        if (sfxSlider) sfxSlider.value = PlayerPrefs.GetFloat(Prefix + "SFX", 0.8f);
        if (fullscreenToggle) fullscreenToggle.isOn = PlayerPrefs.GetInt(Prefix + "Fullscreen", Screen.fullScreen ? 1 : 0) == 1;
        if (muteToggle) muteToggle.SetIsOnWithoutNotify(PlayerPrefs.GetInt(Prefix + "Mute", 0) != 0);
        if (fpsDropdown)
        {
            int index = Array.IndexOf(FrameRates, PlayerPrefs.GetInt(Prefix + "Fps", 60));
            fpsDropdown.SetValueWithoutNotify(index >= 0 ? index : 1);
        }
        if (qualityDropdown && qualityDropdown.options.Count > 0 && QualitySettings.names.Length > 0)
            qualityDropdown.value = Mathf.Clamp(PlayerPrefs.GetInt(Prefix + "Quality", QualitySettings.GetQualityLevel()), 0, qualityDropdown.options.Count - 1);
        if (resolutionDropdown && resolutions.Count > 0)
        {
            int width = PlayerPrefs.GetInt(Prefix + "Width", Screen.width);
            int height = PlayerPrefs.GetInt(Prefix + "Height", Screen.height);
            int idx = resolutions.FindIndex(r => r.width == width && r.height == height);
            if (idx < 0) idx = resolutions.FindIndex(r => r.width == Screen.width && r.height == Screen.height);
            resolutionDropdown.value = Mathf.Max(0, idx);
        }
        loading = false;
        UpdateAudioLabels();
        ApplyAudio();
        ApplyGraphics();
    }

    void UpdateAudioLabels()
    {
        if (masterValue && masterSlider) masterValue.text = Mathf.RoundToInt(masterSlider.value * 100) + "%";
        if (musicValue && musicSlider) musicValue.text = Mathf.RoundToInt(musicSlider.value * 100) + "%";
        if (sfxValue && sfxSlider) sfxValue.text = Mathf.RoundToInt(sfxSlider.value * 100) + "%";
    }

    void ApplyAudio()
    {
        if (loading) return;
        AudioListener.pause = muteToggle ? muteToggle.isOn : PlayerPrefs.GetInt(Prefix + "Mute", 0) != 0;
        float master = masterSlider ? masterSlider.value : 1f;
        float music = musicSlider ? musicSlider.value : 0.8f;
        float sfx = sfxSlider ? sfxSlider.value : 0.8f;
        FantasyAudioChannelSource.SetSettings(master, music, sfx);
        if (mixer)
        {
            mixer.SetFloat(masterParameter, ToDb(master));
            mixer.SetFloat(musicParameter, ToDb(music));
            mixer.SetFloat(sfxParameter, ToDb(sfx));
        }
        else AudioListener.volume = master;
    }

    static float ToDb(float linear) => Mathf.Log10(Mathf.Max(0.0001f, linear)) * 20f;

    void ApplyGraphics()
    {
        if (loading) return;
        if (qualityDropdown && qualityDropdown.options.Count > 0)
        {
            int quality = Mathf.Clamp(qualityDropdown.value, 0, QualitySettings.names.Length - 1);
            if (QualitySettings.GetQualityLevel() != quality)
                QualitySettings.SetQualityLevel(quality, true);
        }
        if (fpsDropdown)
        {
            int frameRate = FrameRates[Mathf.Clamp(fpsDropdown.value, 0, FrameRates.Length - 1)];
            if (Application.targetFrameRate != frameRate || QualitySettings.vSyncCount != 0)
                ApplyFrameRate(frameRate);
        }
        bool fullscreen = fullscreenToggle && fullscreenToggle.isOn;
        if (resolutionDropdown && resolutions.Count > 0)
        {
            Resolution r = resolutions[Mathf.Clamp(resolutionDropdown.value, 0, resolutions.Count - 1)];
            if (Screen.width != r.width || Screen.height != r.height || Screen.fullScreen != fullscreen)
                Screen.SetResolution(r.width, r.height, fullscreen);
        }
        else if (Screen.fullScreen != fullscreen) Screen.fullScreen = fullscreen;
    }

    public void SaveSettings()
    {
        if (masterSlider) PlayerPrefs.SetFloat(Prefix + "Master", masterSlider.value);
        if (musicSlider) PlayerPrefs.SetFloat(Prefix + "Music", musicSlider.value);
        if (sfxSlider) PlayerPrefs.SetFloat(Prefix + "SFX", sfxSlider.value);
        if (fullscreenToggle) PlayerPrefs.SetInt(Prefix + "Fullscreen", fullscreenToggle.isOn ? 1 : 0);
        if (muteToggle) PlayerPrefs.SetInt(Prefix + "Mute", muteToggle.isOn ? 1 : 0);
        if (fpsDropdown) PlayerPrefs.SetInt(Prefix + "Fps", FrameRates[Mathf.Clamp(fpsDropdown.value, 0, FrameRates.Length - 1)]);
        if (qualityDropdown) PlayerPrefs.SetInt(Prefix + "Quality", qualityDropdown.value);
        if (resolutionDropdown && resolutions.Count > 0)
        {
            var r = resolutions[Mathf.Clamp(resolutionDropdown.value, 0, resolutions.Count - 1)];
            PlayerPrefs.SetInt(Prefix + "Width", r.width);
            PlayerPrefs.SetInt(Prefix + "Height", r.height);
        }
        PlayerPrefs.Save();
    }

    public void ResetSettings()
    {
        loading = true;
        if (masterSlider) masterSlider.value = 1f;
        if (musicSlider) musicSlider.value = 0.8f;
        if (sfxSlider) sfxSlider.value = 0.8f;
        PlayerPrefs.SetInt(Prefix + "MusicEnabled", 1);
        FantasyAudioChannelSource.SetMusicEnabled(true);
        if (qualityDropdown && qualityDropdown.options.Count > 0) qualityDropdown.value = Mathf.Clamp(QualitySettings.names.Length - 1, 0, qualityDropdown.options.Count - 1);
        if (fullscreenToggle) fullscreenToggle.isOn = false;
        if (muteToggle) muteToggle.SetIsOnWithoutNotify(false);
        if (fpsDropdown) fpsDropdown.SetValueWithoutNotify(1);
        if (resolutionDropdown && resolutions.Count > 0) resolutionDropdown.value = resolutions.Count - 1;
        loading = false;
        UpdateAudioLabels(); ApplyAudio(); ApplyGraphics(); SaveSettings();
    }

    public void Back()
    {
        SaveSettings();
        if (previousSceneIndex >= 0 && previousSceneIndex < SceneManager.sceneCountInBuildSettings &&
            previousSceneIndex != SceneManager.GetActiveScene().buildIndex)
        {
            SceneManager.LoadScene(previousSceneIndex);
            return;
        }
        if (Application.CanStreamedLevelBeLoaded(fallbackSceneName)) SceneManager.LoadScene(fallbackSceneName);
        else Debug.LogWarning("Fantasy Settings: Add a MainMenu scene to Build Settings, or set fallbackSceneName.");
    }

    public static void OpenSettings(string settingsSceneName = "SettingsScene")
    {
        if (!Application.CanStreamedLevelBeLoaded(settingsSceneName))
        {
            Debug.LogError("Fantasy Settings: Add SettingsScene to Build Settings / Build Profiles.");
            return;
        }
        PlayerPrefs.SetInt(Prefix + "PreviousScene", SceneManager.GetActiveScene().buildIndex);
        PlayerPrefs.Save();
        SceneManager.LoadScene(settingsSceneName);
    }
}
