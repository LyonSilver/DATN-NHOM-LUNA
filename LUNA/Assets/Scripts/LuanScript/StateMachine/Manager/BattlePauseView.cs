using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class BattlePauseView : MonoBehaviour
{
    private const string Menu = "BattlePause";
    private const string Settings = "BattlePauseSettings";
    private const string Exit = "BattlePauseExit";
    private const string Continue = "BattlePauseContinue";
    private const string Prefs = "FantasySettings.";
    private static readonly Color Gold = new Color32(239, 196, 111, 255);
    private static readonly Color Ink = new Color32(23, 16, 43, 255);
    private static readonly Color Cream = new Color32(250, 240, 218, 255);
    private static BattlePauseView host;
    private static bool guideOpen;
    private static int guideEscapeFrame = -1;
    private static readonly Dictionary<string, AudioClip> gameplayCueCache = new();
    private RoundManager battle;
    private Button trigger;
    private Selectable first;
    private CanvasGroup controls;
    private string page;
    private bool loading;
    private GameObject previousSelection;
    private float priorTimeScale;
    private GameObject pauseMenuPanel;
    private GameObject guidePanel;
    private TMP_Text guidePageText;
    private TMP_Text guideTitleText;
    private TMP_Text guideBodyText;
    private Button guidePreviousButton;
    private Button guideNextButton;
    private Button guideBackButton;
    private int guidePage;
    private readonly Dictionary<AudioSource, float> baseVolumes = new();
    private float nextAudioRefresh;
    private Camera battleCamera;
    private AudioSource interactionAudio;
    private AudioClip hitClip;
    private AudioClip clickClip;
    private AudioClip enemyAttackClip;
    private AudioClip criticalHitClip;
    private AudioClip shieldBlockClip;

    public static void Attach(RoundManager battle, AudioClip music, AudioClip click, AudioClip hit,
        AudioClip enemyAttack, AudioClip criticalHit, AudioClip shieldBlock)
    {
        foreach (GameObject root in battle.gameObject.scene.GetRootGameObjects())
        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            if (button.name != "PauseGame") continue;
            host = battle.gameObject.AddComponent<BattlePauseView>();
            host.battle = battle;
            host.trigger = button;
            host.battleCamera = Camera.main;
            host.clickClip = click;
            host.hitClip = hit;
            host.enemyAttackClip = enemyAttack;
            host.criticalHitClip = criticalHit;
            host.shieldBlockClip = shieldBlock;
            host.interactionAudio = host.CreateAudio(false, 0.65f);
            FantasyAudioChannelSource.PlayBackgroundMusic(music);
            button.onClick.AddListener(host.Open);
            host.ApplyAudio();
            return;
        }
    }

    private void Start()
    {
        if (battle == null && host != null && gameObject.scene.name != Continue)
            BuildPanel(gameObject.scene.name);
    }

    private void Update()
    {
        if (battle == null)
        {
            if (!loading && guidePanel != null && guidePanel.activeSelf &&
                Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            {
                guideEscapeFrame = Time.frameCount;
                CloseGuide();
            }
            return;
        }
        bool canOpen = page == null && !loading && battle.CanPauseBattle;
        trigger.interactable = canOpen;
        if (Time.unscaledTime >= nextAudioRefresh)
        {
            nextAudioRefresh = Time.unscaledTime + 0.75f;
            ApplyAudio();
        }
        if (loading || Keyboard.current?.escapeKey.wasPressedThisFrame != true) return;
        if (guideOpen || guideEscapeFrame == Time.frameCount) return;
        if (guidePanel != null && guidePanel.activeSelf) CloseGuide();
        else if (canOpen) Open();
        else if (page == Menu) Navigate(Continue);
        else if (page == Settings || page == Exit) Navigate(Menu);
    }

    private void Open()
    {
        if (page != null || loading || !battle.CanPauseBattle ||
            !Application.CanStreamedLevelBeLoaded(Menu)) return;
        priorTimeScale = Time.timeScale;
        previousSelection = EventSystem.current?.currentSelectedGameObject;
        PlayClick();
        Time.timeScale = 0f;
        StartCoroutine(ChangePage(Menu));
    }

    private void Navigate(string destination)
    {
        if (loading || destination == page || !Application.CanStreamedLevelBeLoaded(destination)) return;
        StartCoroutine(ChangePage(destination));
    }

    private IEnumerator ChangePage(string destination)
    {
        loading = true;
        string previous = page;
        yield return SceneManager.LoadSceneAsync(destination, LoadSceneMode.Additive);
        page = destination;
        if (previous != null)
            yield return SceneManager.UnloadSceneAsync(previous);
        if (destination == Continue)
        {
            yield return SceneManager.UnloadSceneAsync(destination);
            page = null;
            Time.timeScale = priorTimeScale;
            if (previousSelection != null && previousSelection.activeInHierarchy)
                EventSystem.current?.SetSelectedGameObject(previousSelection);
            previousSelection = null;
        }
        loading = false;
        if (page != null)
        {
            foreach (GameObject root in SceneManager.GetSceneByName(destination).GetRootGameObjects())
            {
                BattlePauseView view = root.GetComponent<BattlePauseView>();
                if (view != null) view.EnableControls();
            }
        }
    }

    private void EnableControls()
    {
        if (controls != null) controls.interactable = true;
        first?.Select();
    }

    private void ConfirmExit()
    {
        if (loading || page != Exit || !Application.CanStreamedLevelBeLoaded("SelectMap1(n)")) return;
        loading = true;
        battle.ReturnToSelectMap();
    }

    private void ApplyAudio()
    {
        FantasyAudioChannelSource.SetSettings(
            PlayerPrefs.GetFloat(Prefs + "Master", 1f),
            Volume("Music"),
            Volume("SFX"));
        foreach (AudioSource source in FindObjectsByType<AudioSource>(FindObjectsSortMode.None))
        {
            if (source.gameObject.scene != gameObject.scene) continue;
            if (!baseVolumes.TryGetValue(source, out float baseline))
                baseVolumes.Add(source, baseline = source.volume);
            FantasyAudioChannelSource.Attach(source,
                source.loop ? FantasyAudioChannelSource.Channel.Music : FantasyAudioChannelSource.Channel.SFX,
                baseline);
        }
    }
    private static float Volume(string key) => Mathf.Clamp01(PlayerPrefs.GetFloat(Prefs + key, 0.8f));
    private static bool Shake => PlayerPrefs.GetInt(Prefs + "Shake", 1) == 1;

    private AudioSource CreateAudio(bool loop, float volume)
    {
        AudioSource source = gameObject.AddComponent<AudioSource>();
        source.playOnAwake = false;
        source.loop = loop;
        source.volume = volume;
        return source;
    }

    private void PlayClick()
    {
        if (clickClip != null) interactionAudio.PlayOneShot(clickClip);
    }

    public static void Impact(float intensity, bool critical = false)
    {
        if (host != null && host.interactionAudio != null)
        {
            AudioClip clip = critical && host.criticalHitClip != null
                ? host.criticalHitClip
                : host.hitClip;
            if (clip != null)
                host.interactionAudio.PlayOneShot(clip, critical ? 0.9f : 0.75f);
        }
        PreviewShake(intensity);
    }

    public static void PlayEnemyAttackCue()
    {
        if (host != null && host.interactionAudio != null && host.enemyAttackClip != null)
            host.interactionAudio.PlayOneShot(host.enemyAttackClip, 0.48f);
    }

    public static void PlayShieldBlockCue()
    {
        if (host != null && host.interactionAudio != null && host.shieldBlockClip != null)
            host.interactionAudio.PlayOneShot(host.shieldBlockClip, 0.7f);
    }

    public static void PlayCardSound(AudioClip clip)
    {
        if (host == null || host.interactionAudio == null || clip == null) return;
        host.interactionAudio.PlayOneShot(clip, 0.55f);
    }

    public static void PlayGameplayCue(string resourcePath, float volume = 0.55f)
    {
        if (host == null || host.interactionAudio == null || string.IsNullOrEmpty(resourcePath)) return;
        if (!gameplayCueCache.TryGetValue(resourcePath, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>(resourcePath);
            gameplayCueCache[resourcePath] = clip;
        }
        if (clip != null) host.interactionAudio.PlayOneShot(clip, Mathf.Clamp01(volume));
    }

    private static void PreviewShake(float intensity)
    {
        if (host == null || host.battleCamera == null || !Shake) return;
        if (host.cameraShake != null) host.StopCoroutine(host.cameraShake);
        host.cameraShake = host.StartCoroutine(host.AnimateShake(intensity));
    }

    private Coroutine cameraShake;

    private IEnumerator AnimateShake(float strength)
    {
        for (float time = 0; time < 0.18f && Shake && battleCamera != null; time += Time.unscaledDeltaTime)
        {
            battleCamera.ResetWorldToCameraMatrix();
            float offset = Mathf.Sin(time * 130f) * (1f - time / 0.18f) * strength;
            battleCamera.worldToCameraMatrix =
                Matrix4x4.Translate(new Vector3(offset, offset * 0.4f, 0)) * battleCamera.worldToCameraMatrix;
            yield return null;
        }
        if (battleCamera != null) battleCamera.ResetWorldToCameraMatrix();
        cameraShake = null;
    }

    private void BuildPanel(string scene)
    {
        var canvas = gameObject.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 300;
        var scaler = gameObject.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1600, 900);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;
        gameObject.AddComponent<GraphicRaycaster>();
        controls = gameObject.AddComponent<CanvasGroup>();
        controls.interactable = false;
        Image shade = Plate(transform, "Backdrop", new Color32(9, 7, 22, 209), 0, 0, 0, 0);
        shade.rectTransform.anchorMin = Vector2.zero;
        shade.rectTransform.anchorMax = Vector2.one;
        RectTransform panel = Plate(transform, "Frame", Gold, 0, 0, 628, 524).rectTransform;
        if (scene == Menu) pauseMenuPanel = panel.gameObject;
        Plate(panel, "Inner", Ink, 0, 0, 622, 518);
        string title = scene == Settings ? "SETTINGS" : scene == Exit ? "LEAVE BATTLE?" : "PAUSED";
        Label(panel, title, 0, 178, 550, 65, 49, Gold);
        Plate(panel, "Divider", Gold, 0, 139, 490, 2).raycastTarget = false;

        if (scene == Settings)
        {
            AddVolume(panel, "Music", 77);
            AddVolume(panel, "SFX", 1);
            Button shake = Action(panel, "", -79, () => { }, 492);
            shake.name = "Camera Shake";
            TMP_Text shakeLabel = shake.GetComponentInChildren<TMP_Text>();
            shakeLabel.text = Shake ? "Camera shake   ·   ON" : "Camera shake   ·   OFF";
            shake.onClick.AddListener(() =>
            {
                PlayerPrefs.SetInt(Prefs + "Shake", Shake ? 0 : 1);
                PlayerPrefs.Save();
                shakeLabel.text = Shake ? "Camera shake   ·   ON" : "Camera shake   ·   OFF";
                PreviewShake(0.14f);
            });
            Button language = Action(panel, LunaLocalization.Translate("LANGUAGE: ENGLISH"), -149,
                () => LunaLocalization.SetVietnamese(!LunaLocalization.IsVietnamese), 492);
            TMP_Text languageLabel = language.GetComponentInChildren<TMP_Text>();
            languageLabel.enableAutoSizing = true;
            languageLabel.fontSizeMin = 18f;
            languageLabel.fontSizeMax = 29f;
            Action(panel, "Back to pause", -216, () => host.Navigate(Menu), 492);
        }
        else if (scene == Exit)
        {
            Label(panel, "Return to the map?\nProgress in this battle will be lost.", 0, 58, 540, 105, 28, Cream);
            Action(panel, "Stay in battle", -72, () => host.Navigate(Menu), 492);
            Action(panel, "Exit to map", -160, host.ConfirmExit, 492, true);
        }
        else
        {
            Action(panel, "Continue", 69, () => host.Navigate(Continue), 492);
            Action(panel, "Settings", -17, () => host.Navigate(Settings), 492);
            Action(panel, "Exit", -103, () => host.Navigate(Exit), 492, true);
            Action(panel, "Battle guide", -175, OpenGuide, 492);
            Label(panel, "Esc  ·  Continue", 0, -224, 480, 34, 21, Cream);
            BuildGuidePanel();
        }
        if (!host.loading) EnableControls();
    }

    private void BuildGuidePanel()
    {
        guidePanel = Plate(transform, "Battle Guide Frame", Gold, 0, 0, 628, 524).gameObject;
        guidePanel.SetActive(false);
        RectTransform panel = guidePanel.transform as RectTransform;
        Plate(panel, "Inner", Ink, 0, 0, 622, 518);
        Label(panel, LunaLocalization.Translate("Battle guide"), 0, 190, 550, 58, 41, Gold);
        Plate(panel, "Divider", Gold, 0, 151, 490, 2).raycastTarget = false;
        guidePageText = Label(panel, "1 / 4", 0, 119, 480, 34, 22, new Color32(169, 149, 231, 255));
        guideTitleText = Label(panel, string.Empty, 0, 74, 530, 48, 31, Gold);
        guideBodyText = Label(panel, string.Empty, 0, -14, 510, 132, 25, Cream);
        guidePageText.name = "Guide Page Indicator";
        guideTitleText.name = "Guide Page Title";
        guideBodyText.name = "Guide Page Body";
        guideBodyText.enableAutoSizing = true;
        guideBodyText.fontSizeMin = 20f;
        guideBodyText.fontSizeMax = 25f;
        guideBodyText.textWrappingMode = TextWrappingModes.Normal;
        guidePreviousButton = Action(panel, "Previous", -157, -142, PreviousGuidePage, 222);
        guideNextButton = Action(panel, "Next", 157, -142, NextGuidePage, 222);
        guideBackButton = Action(panel, "Back to pause", -214, CloseGuide, 492);
        RenderGuidePage();
    }

    private void OpenGuide()
    {
        if (guidePanel == null || pauseMenuPanel == null) return;
        guidePage = 0;
        RenderGuidePage();
        pauseMenuPanel.SetActive(false);
        guidePanel.SetActive(true);
        guideOpen = true;
        EventSystem.current?.SetSelectedGameObject(guideBackButton.gameObject);
    }

    private void CloseGuide()
    {
        if (guidePanel == null || pauseMenuPanel == null) return;
        guidePanel.SetActive(false);
        pauseMenuPanel.SetActive(true);
        guideOpen = false;
        Transform guideButton = pauseMenuPanel.transform.Find("Battle guide");
        EventSystem.current?.SetSelectedGameObject(guideButton != null ? guideButton.gameObject : null);
    }

    private void PreviousGuidePage()
    {
        guidePage = Mathf.Max(0, guidePage - 1);
        RenderGuidePage();
        guidePreviousButton?.Select();
    }

    private void NextGuidePage()
    {
        guidePage = Mathf.Min(3, guidePage + 1);
        RenderGuidePage();
        guideNextButton?.Select();
    }

    private void RenderGuidePage()
    {
        if (guidePageText == null) return;
        string[] titles = { "Your turn", "Mana and cards", "Read enemy intent", "Defend and recover" };
        string[] bodies =
        {
            "Play one card on your turn. Once its action resolves, the enemy takes its turn automatically. End Turn can pass without playing a card.",
            "The bar shows your Mana. Each card lists its cost; cards you cannot afford are disabled. Start a battle with 10 Mana and recover 4 at the start of each player turn, up to 10.",
            "Watch the enemy intent banner before ending your turn. It previews an attack or skill so you can choose a shield, heal, or control card first.",
            "Shield absorbs incoming damage. Burn and Poison deal damage over time; Stun and Freeze can make you lose a turn. Stun Cleanse removes Stun, Purification removes Burn and Poison, and Immunity blocks harmful effects."
        };
        guidePageText.text = $"{guidePage + 1} / {titles.Length}";
        guideTitleText.text = LunaLocalization.Translate(titles[guidePage]);
        guideBodyText.text = LunaLocalization.Translate(bodies[guidePage]);
        guidePreviousButton.interactable = guidePage > 0;
        guideNextButton.interactable = guidePage < titles.Length - 1;
    }

    private void AddVolume(Transform parent, string key, float y)
    {
        Label(parent, key, -179, y, 132, 52, 28, Cream);
        RectTransform track = Plate(parent, key + " volume", new Color32(65, 45, 91, 255), 19, y, 250, 18).rectTransform;
        RectTransform handle = Plate(track, "Handle", Gold, 0, 0, 24, 44).rectTransform;
        Slider slider = track.gameObject.AddComponent<Slider>();
        slider.handleRect = handle;
        slider.targetGraphic = handle.GetComponent<Image>();
        slider.value = Volume(key);
        TMP_Text amount = Label(parent, $"{Mathf.RoundToInt(slider.value * 100)}%", 205, y, 88, 52, 26, Gold);
        slider.onValueChanged.AddListener(value =>
        {
            PlayerPrefs.SetFloat(Prefs + key, value);
            PlayerPrefs.Save();
            amount.text = $"{Mathf.RoundToInt(value * 100)}%";
            host.ApplyAudio();
        });
        if (first == null) first = slider;
    }

    private Button Action(Transform parent, string title, float y, UnityEngine.Events.UnityAction action, float width, bool danger = false)
    {
        return ActionAt(parent, title, 0, y, action, width, danger);
    }

    private Button Action(Transform parent, string title, float x, float y,
        UnityEngine.Events.UnityAction action, float width)
    {
        return ActionAt(parent, title, x, y, action, width, false);
    }

    private Button ActionAt(Transform parent, string title, float x, float y,
        UnityEngine.Events.UnityAction action, float width, bool danger)
    {
        Image image = Plate(parent, title, danger ? new Color32(89, 41, 59, 255) : new Color32(68, 43, 103, 255), x, y, width, 64);
        var outline = image.gameObject.AddComponent<Outline>();
        outline.effectColor = Gold;
        outline.effectDistance = new Vector2(1, 1);
        Button button = image.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = colors.selectedColor = new Color(1.35f, 1.25f, 1.2f);
        colors.pressedColor = new Color(0.74f, 0.72f, 0.82f);
        colors.colorMultiplier = 1.25f;
        button.colors = colors;
        button.onClick.AddListener(() => { host.PlayClick(); action(); });
        TMP_Text caption = Label(image.transform, LunaLocalization.Translate(title), 0, 0, width - 22, 60, 30, Cream);
        caption.enableAutoSizing = true;
        caption.fontSizeMin = 18f;
        caption.fontSizeMax = 30f;
        if (first == null) first = button;
        return button;
    }

    private static Image Plate(Transform parent, string name, Color color, float x, float y, float w, float h)
    {
        Image image = Rect(parent, name, x, y, w, h).gameObject.AddComponent<Image>();
        image.color = color;
        return image;
    }

    private static TMP_Text Label(Transform parent, string text, float x, float y, float w, float h, float size, Color color)
    {
        var label = Rect(parent, text, x, y, w, h).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.fontSize = size;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.raycastTarget = false;
        return label;
    }

    private static RectTransform Rect(Transform parent, string name, float x, float y, float w, float h)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchoredPosition = new Vector2(x, y);
        rect.sizeDelta = new Vector2(w, h);
        return rect;
    }

    private void OnDestroy()
    {
        if (host != this) return;
        if (trigger != null) trigger.onClick.RemoveListener(Open);
        if (cameraShake != null && battleCamera != null) battleCamera.ResetWorldToCameraMatrix();
        if (page != null && Time.timeScale == 0f) Time.timeScale = priorTimeScale;
        host = null;
    }
}
