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
        if (music != null) music.gameObject.SetActive(false); // Music slider is the single music control.
        if (save) save.onClick.AddListener(SaveAllSettings);
        if (signOut)
        {
            signOut.onClick.AddListener(SignOut);
            signOut.interactable = !string.IsNullOrEmpty(LocalPlayerAccount.ActiveId);
        }
        if (reset) reset.onClick.AddListener(ResetSettings);
        if (graphics) graphics.onClick.AddListener(ShowGraphics);
        if (audioTabButton) audioTabButton.onClick.AddListener(ShowAudio);
        if (back) back.onClick.AddListener(() => settings.Back());
        EnsureLanguageButton();
        EnsureTitleLabel();
        UpdateMusic(); ShowAudio();
    }

    private void EnsureLanguageButton()
    {
        if (languageButton == null) return;
        UpdateLanguageLabel();
        languageButton.onClick.AddListener(() => LunaLocalization.SetVietnamese(!LunaLocalization.IsVietnamese));
    }

    private static void ConfigureActionButton(Button button, string labelText)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label == null) return;
        label.text = LunaLocalization.Translate(labelText);
    }

    private void EnsureNavigationLabel(Button button, string key)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null) label.text = LunaLocalization.Translate(key);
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
                label.text = LunaLocalization.Translate("LANGUAGE: EN");
        }
        ConfigureActionButton(save, "SAVE ALL");
        ConfigureActionButton(signOut, "SIGN OUT");
        ConfigureActionButton(reset, "RESET");
        EnsureTitleLabel();
        EnsureNavigationLabel(audioTabButton, "AUDIO");
        EnsureNavigationLabel(graphics, "DISPLAY");
        EnsureNavigationLabel(back, "BACK");
        bool showingAudio = audioPage == null || audioPage.activeSelf;
        SetTabSelected(audioTabButton, showingAudio);
        SetTabSelected(graphics, !showingAudio);
        UpdateMusic();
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
        Canvas.ForceUpdateCanvases();
        SetTabSelected(audioTabButton, true);
        SetTabSelected(graphics, false);
    }

    public void ShowGraphics()
    {
        if (audioPage) audioPage.SetActive(false);
        if (graphicsPage) graphicsPage.SetActive(true);
        Canvas.ForceUpdateCanvases();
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
    void ResetSettings()
    {
        if (settings) settings.ResetSettings();
        UpdateMusic();
    }
    void UpdateMusic()
    {
        if (musicState)
        {
            musicState.text = LunaLocalization.Translate("LIVE PREVIEW • SAVE TO KEEP");
            musicState.enableAutoSizing = true;
            musicState.fontSize = 18f;
            musicState.fontSizeMin = 14f;
            musicState.fontSizeMax = 18f;
            musicState.alignment = TextAlignmentOptions.Center;
            musicState.rectTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, 700f);
        }
        FantasyAudioChannelSource.SetMusicEnabled(true);
    }
}
