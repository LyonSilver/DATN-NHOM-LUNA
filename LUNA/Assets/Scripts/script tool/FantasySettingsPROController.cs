using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class FantasySettingsPROController : MonoBehaviour
{
    public FantasySettingsManager settings;
    public GameObject audioPage, graphicsPage, settingsPanel;
    public Button save, signOut, reset, graphics;
    public Button audioTabButton;
    public Button languageButton;
    public Button music, back;
    public TMP_Text musicState;
    bool musicEnabled = true;

    private void OnEnable() => LunaLocalization.LanguageChanged += UpdateLanguageLabel;
    private void OnDisable() => LunaLocalization.LanguageChanged -= UpdateLanguageLabel;

    void Start()
    {
        if (audioTabButton == null)
            audioTabButton = FindButton("Audio");
        graphics = FindButton("Graphics") ?? graphics;
        ConfigureActionButton(save, "SAVE ALL");
        ConfigureActionButton(signOut, "SIGN OUT");
        ConfigureActionButton(reset, "RESET");
        EnsureNavigationLabel(audioTabButton, "AUDIO");
        EnsureNavigationLabel(graphics, "DISPLAY");
        EnsureNavigationLabel(back, "BACK");
        EnsureNavigationLabel(music, musicEnabled ? "MUSIC: ON" : "MUSIC: OFF");
        if (save) save.onClick.AddListener(SaveAllSettings);
        if (signOut)
        {
            signOut.onClick.AddListener(SignOut);
            signOut.interactable = !string.IsNullOrEmpty(LocalPlayerAccount.ActiveId);
        }
        if (reset) reset.onClick.AddListener(ResetSettings);
        if (graphics) graphics.onClick.AddListener(ShowGraphics);
        if (audioTabButton) audioTabButton.onClick.AddListener(ShowAudio);
        if (music) music.onClick.AddListener(ToggleMusic);
        if (back) back.onClick.AddListener(() => settings.Back());
        EnsureLanguageButton();
        EnsureTitleLabel();
        musicEnabled = PlayerPrefs.GetInt("FantasySettings.MusicEnabled", 1) == 1;
        UpdateMusic(); ShowAudio();
    }

    private void EnsureLanguageButton()
    {
        if (languageButton == null)
        {
            Canvas canvas = FindFirstObjectByType<Canvas>();
            Transform parent = settingsPanel != null ? settingsPanel.transform :
                canvas != null ? canvas.transform : transform;
            var buttonObject = new GameObject("Language Toggle", typeof(RectTransform), typeof(Image), typeof(Button));
            buttonObject.transform.SetParent(parent, false);
            var rect = (RectTransform)buttonObject.transform;
            rect.anchorMin = rect.anchorMax = new Vector2(1f, 1f);
            rect.pivot = new Vector2(1f, 1f);
            rect.anchoredPosition = new Vector2(-250f, -175f);
            rect.sizeDelta = new Vector2(205f, 48f);
            var image = buttonObject.GetComponent<Image>();
            image.color = new Color32(72, 43, 104, 245);
            languageButton = buttonObject.GetComponent<Button>();
            languageButton.targetGraphic = image;
            var labelObject = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(buttonObject.transform, false);
            var labelRect = (RectTransform)labelObject.transform;
            labelRect.anchorMin = Vector2.zero;
            labelRect.anchorMax = Vector2.one;
            labelRect.offsetMin = new Vector2(5f, 1f);
            labelRect.offsetMax = new Vector2(-5f, -1f);
            var label = labelObject.GetComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 20f;
            if (settings != null && settings.masterValue != null)
                label.font = settings.masterValue.font;
            else
                label.font = TMP_Settings.defaultFontAsset;
            label.enableAutoSizing = true;
            label.fontSizeMin = 13f;
            label.fontSizeMax = 20f;
            label.color = new Color32(255, 230, 173, 255);
            label.raycastTarget = false;
        }

        UpdateLanguageLabel();
        languageButton.onClick.AddListener(() => LunaLocalization.SetVietnamese(!LunaLocalization.IsVietnamese));
    }

    private static void ConfigureActionButton(Button button, string labelText)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null) return;
        label.text = LunaLocalization.Translate(labelText);
        label.enableAutoSizing = true;
        label.fontSize = 30f;
        label.fontSizeMin = 18f;
        label.fontSizeMax = 30f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
    }

    private void EnsureNavigationLabel(Button button, string key)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null)
        {
            var labelObject = new GameObject(key + " Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            labelObject.transform.SetParent(button.transform, false);
            label = labelObject.GetComponent<TMP_Text>();
            RectTransform rect = label.rectTransform;
            rect.anchorMin = new Vector2(0f, 0f);
            rect.anchorMax = new Vector2(1f, 0f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.anchoredPosition = new Vector2(0f, 2f);
            rect.sizeDelta = new Vector2(-12f, 28f);
        }
        label.text = LunaLocalization.Translate(key);
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSize = 18f;
        label.fontSizeMin = 12f;
        label.fontSizeMax = 18f;
        label.fontStyle = FontStyles.Bold;
        label.color = new Color32(255, 226, 160, 255);
        label.raycastTarget = false;
        label.outlineWidth = 0.16f;
        label.outlineColor = new Color32(57, 22, 78, 255);
        if (settings != null && settings.masterValue != null)
            label.font = settings.masterValue.font;
    }

    private void EnsureTitleLabel()
    {
        GameObject title = GameObject.Find("Tittle");
        if (title == null) return;

        Transform existing = title.transform.Find("Settings Title");
        if (existing != null)
        {
            TMP_Text existingLabel = existing.GetComponent<TMP_Text>();
            if (existingLabel != null)
                existingLabel.text = LunaLocalization.Translate("SETTINGS");
            return;
        }

        var labelObject = new GameObject("Settings Title", typeof(RectTransform), typeof(TextMeshProUGUI));
        labelObject.transform.SetParent(title.transform, false);
        var rect = (RectTransform)labelObject.transform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(24f, 10f);
        rect.offsetMax = new Vector2(-24f, -10f);
        var label = labelObject.GetComponent<TextMeshProUGUI>();
        label.text = LunaLocalization.Translate("SETTINGS");
        if (settings != null && settings.masterValue != null)
            label.font = settings.masterValue.font;
        else
            label.font = TMP_Settings.defaultFontAsset;
        label.fontSize = 42f;
        label.fontSizeMin = 24f;
        label.fontSizeMax = 42f;
        label.enableAutoSizing = true;
        label.fontStyle = FontStyles.Bold;
        label.color = new Color32(255, 226, 160, 255);
        label.alignment = TextAlignmentOptions.Center;
        label.raycastTarget = false;
        label.outlineWidth = 0.18f;
        label.outlineColor = new Color32(57, 22, 78, 255);
    }

    private void UpdateLanguageLabel()
    {
        if (languageButton != null)
        {
            TMP_Text label = languageButton.GetComponentInChildren<TMP_Text>();
            if (label != null)
                label.text = LunaLocalization.Translate("LANGUAGE: ENGLISH");
        }
        ConfigureActionButton(save, "SAVE ALL");
        ConfigureActionButton(signOut, "SIGN OUT");
        ConfigureActionButton(reset, "RESET");
        EnsureTitleLabel();
        EnsureNavigationLabel(audioTabButton, "AUDIO");
        EnsureNavigationLabel(graphics, "DISPLAY");
        EnsureNavigationLabel(back, "BACK");
        EnsureNavigationLabel(music, musicEnabled ? "MUSIC: ON" : "MUSIC: OFF");
        bool showingAudio = audioPage == null || audioPage.activeSelf;
        SetTabSelected(audioTabButton, showingAudio);
        SetTabSelected(graphics, !showingAudio);
        if (musicState)
            musicState.text = LunaLocalization.Translate("APPLIES NOW • SAVE ALL");
    }
    Button FindButton(string objectName)
    {
        foreach (Button candidate in FindObjectsByType<Button>(FindObjectsSortMode.None))
            if (candidate.gameObject.name == objectName) return candidate;
        return null;
    }
    public void ShowAudio()
    {
        if (audioPage) audioPage.SetActive(true);
        if (graphicsPage) graphicsPage.SetActive(false);
        SetTabSelected(audioTabButton, true);
        SetTabSelected(graphics, false);
    }

    public void ShowGraphics()
    {
        if (audioPage) audioPage.SetActive(false);
        if (graphicsPage) graphicsPage.SetActive(true);
        SetTabSelected(audioTabButton, false);
        SetTabSelected(graphics, true);
    }

    private static void SetTabSelected(Button button, bool selected)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
            label.color = selected ? new Color32(255, 226, 160, 255) : new Color32(205, 190, 225, 255);
    }

    private void SaveAllSettings()
    {
        if (settings) settings.SaveSettings();
        TMP_Text label = save != null ? save.GetComponentInChildren<TMP_Text>(true) : null;
        if (label == null) return;
        label.text = LunaLocalization.Translate("SAVED");
        CancelInvoke(nameof(RestoreSaveLabel));
        Invoke(nameof(RestoreSaveLabel), 1.5f);
    }

    private void RestoreSaveLabel() => ConfigureActionButton(save, "SAVE ALL");

    private void SignOut()
    {
        if (settings) settings.SaveSettings();
        LocalPlayerAccount.SignOut();
        Time.timeScale = 1f;
        if (Application.CanStreamedLevelBeLoaded("MENU_GAME"))
            SceneManager.LoadScene("MENU_GAME");
        else
            settings?.Back();
    }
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
        EnsureNavigationLabel(music, musicEnabled ? "MUSIC: ON" : "MUSIC: OFF");
        if (musicState)
        {
            musicState.text = LunaLocalization.Translate("APPLIES NOW • SAVE ALL");
            musicState.enableAutoSizing = true;
            musicState.fontSize = 22f;
            musicState.fontSizeMin = 14f;
            musicState.fontSizeMax = 22f;
        }
        FantasyAudioChannelSource.SetMusicEnabled(musicEnabled);
        if (settings && settings.mixer) settings.mixer.SetFloat(settings.musicParameter,
            musicEnabled && settings.musicSlider ? Mathf.Log10(Mathf.Max(0.0001f, settings.musicSlider.value)) * 20f : -80f);
    }
}
