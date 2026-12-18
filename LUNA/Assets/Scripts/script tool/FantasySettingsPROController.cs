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
            rect.anchoredPosition = new Vector2(-255f, -175f);
            rect.sizeDelta = new Vector2(235f, 48f);
            var image = buttonObject.GetComponent<Image>();
            image.color = new Color32(72, 43, 104, 245);
            Image actionImage = save != null ? save.targetGraphic as Image : null;
            if (actionImage != null)
            {
                image.sprite = actionImage.sprite;
                image.type = actionImage.type;
                image.pixelsPerUnitMultiplier = actionImage.pixelsPerUnitMultiplier;
            }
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
            label.fontSize = 17f;
            if (settings != null && settings.masterValue != null)
                label.font = settings.masterValue.font;
            else
                label.font = TMP_Settings.defaultFontAsset;
            label.enableAutoSizing = true;
            label.fontSizeMin = 13f;
            label.fontSizeMax = 17f;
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
        }
        // Place the caption below the icon's decorative frame, while keeping it
        // inside the button hit area so both icon and label remain easy to tap.
        RectTransform rect = label.rectTransform;
        rect.anchorMin = new Vector2(0f, 0f);
        rect.anchorMax = new Vector2(1f, 0f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -8f);
        rect.sizeDelta = new Vector2(-12f, 26f);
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
