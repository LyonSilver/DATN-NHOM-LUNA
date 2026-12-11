using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class FantasySettingsPROController : MonoBehaviour
{
    public FantasySettingsManager settings;
    public GameObject audioPage, graphicsPage, settingsPanel;
    public Button save, apply, reset, graphics;
    public Button audioTabButton;
    public Button music, fullscreen, back, close;
    public TMP_Text musicState;
    bool musicEnabled = true;

    void Start()
    {
        if (audioTabButton == null)
            audioTabButton = FindButton("Audio");
        graphics = FindButton("Graphics") ?? graphics;
        if (save) save.onClick.AddListener(() => settings.SaveSettings());
        if (apply) apply.onClick.AddListener(() => { settings.SaveSettings(); ShowAudio(); });
        if (reset) reset.onClick.AddListener(ResetSettings);
        if (graphics) graphics.onClick.AddListener(ShowGraphics);
        if (audioTabButton) audioTabButton.onClick.AddListener(ShowAudio);
        if (music) music.onClick.AddListener(ToggleMusic);
        if (fullscreen) fullscreen.onClick.AddListener(() => { if (settings.fullscreenToggle) settings.fullscreenToggle.isOn = !settings.fullscreenToggle.isOn; });
        if (back) back.onClick.AddListener(() => settings.Back());
        if (close) close.onClick.AddListener(() => settings.Back());
        musicEnabled = PlayerPrefs.GetInt("FantasySettings.MusicEnabled", 1) == 1;
        UpdateMusic(); ShowAudio();
    }
    Button FindButton(string objectName)
    {
        foreach (Button candidate in FindObjectsByType<Button>(FindObjectsSortMode.None))
            if (candidate.gameObject.name == objectName) return candidate;
        return null;
    }
    public void ShowAudio() { if (audioPage) audioPage.SetActive(true); if (graphicsPage) graphicsPage.SetActive(false); }
    public void ShowGraphics() { if (audioPage) audioPage.SetActive(false); if (graphicsPage) graphicsPage.SetActive(true); }
    public void ToggleMusic()
    {
        musicEnabled = !musicEnabled;
        PlayerPrefs.SetInt("FantasySettings.MusicEnabled", musicEnabled ? 1 : 0);
        PlayerPrefs.Save();
        FantasyAudioChannelSource.SetMusicEnabled(musicEnabled);
        UpdateMusic();
    }
    void ResetSettings()
    {
        if (settings) settings.ResetSettings();
        musicEnabled = PlayerPrefs.GetInt("FantasySettings.MusicEnabled", 1) != 0;
        UpdateMusic();
    }
    void UpdateMusic()
    {
        if (musicState) musicState.text = musicEnabled ? "Music ON" : "Music OFF";
        FantasyAudioChannelSource.SetMusicEnabled(musicEnabled);
        if (settings && settings.mixer) settings.mixer.SetFloat(settings.musicParameter,
            musicEnabled && settings.musicSlider ? Mathf.Log10(Mathf.Max(0.0001f, settings.musicSlider.value)) * 20f : -80f);
    }
}
