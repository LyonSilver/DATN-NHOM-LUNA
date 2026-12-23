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
    private static BattlePauseView host;
    private static bool guideOpen;
    private static int guideEscapeFrame = -1;
    private static readonly Dictionary<string, AudioClip> gameplayCueCache = new();
    private RoundManager battle;
    private Button trigger;
    [SerializeField] private Selectable first;
    [SerializeField] private CanvasGroup controls;
    private string page;
    private bool loading;
    private GameObject previousSelection;
    private float priorTimeScale;
    [SerializeField] private GameObject pauseMenuPanel;
    [SerializeField] private GameObject guidePanel;
    [SerializeField] private TMP_Text guidePageText;
    [SerializeField] private TMP_Text guideTitleText;
    [SerializeField] private TMP_Text guideBodyText;
    [SerializeField] private Button guidePreviousButton;
    [SerializeField] private Button guideNextButton;
    [SerializeField] private Button guideBackButton;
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
            host.interactionAudio = host.CreateAudio(false, 0.75f);
            FantasyAudioChannelSource.PlayBackgroundMusic(music);
            button.onClick.AddListener(host.Open);
            host.ApplyAudio();
            return;
        }
    }

    private void Start()
    {
        if (battle == null && host != null && gameObject.scene.name != Continue)
            BindPanel(gameObject.scene.name);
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

    public static void PlayEnemyAttackCue(AudioClip cue = null, float volume = 0.48f)
    {
        if (host == null || host.interactionAudio == null) return;
        AudioClip clip = cue != null ? cue : host.enemyAttackClip;
        if (clip != null)
            host.interactionAudio.PlayOneShot(clip, Mathf.Clamp01(volume * 1.15f));
    }

    public static void PlayShieldBlockCue()
    {
        if (host != null && host.interactionAudio != null && host.shieldBlockClip != null)
            host.interactionAudio.PlayOneShot(host.shieldBlockClip, 0.82f);
    }

    public static void PlayCardSound(AudioClip clip)
    {
        if (host == null || host.interactionAudio == null || clip == null) return;
        host.interactionAudio.PlayOneShot(clip, 0.85f);
    }

    public static void PlayGameplayCue(string resourcePath, float volume = 0.55f)
    {
        if (host == null || host.interactionAudio == null || string.IsNullOrEmpty(resourcePath)) return;
        if (!gameplayCueCache.TryGetValue(resourcePath, out AudioClip clip))
        {
            clip = Resources.Load<AudioClip>(resourcePath);
            gameplayCueCache[resourcePath] = clip;
        }
        if (clip != null) host.interactionAudio.PlayOneShot(clip, Mathf.Clamp01(volume * 1.15f));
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

    [SerializeField] private Button resume, settings, leave, guide, stay, exit, shakeButton, languageButton, back;
    [SerializeField] private Slider musicSlider, sfxSlider;
    [SerializeField] private TMP_Text musicAmount, sfxAmount;

    private void BindPanel(string scene)
    {
        void Bind(Button button, UnityEngine.Events.UnityAction action)
        {
            button.onClick.AddListener(() => { host.PlayClick(); action(); });
        }

        controls.interactable = false;
        if (scene == Settings)
        {
            BindVolume("Music", musicSlider, musicAmount);
            BindVolume("SFX", sfxSlider, sfxAmount);
            var label = shakeButton.GetComponentInChildren<TMP_Text>(true);
            void RefreshShake() => label.text = LunaLocalization.Translate(Shake ? "Camera shake   ·   ON" : "Camera shake   ·   OFF");
            RefreshShake();
            Bind(shakeButton, () => {
                PlayerPrefs.SetInt(Prefs + "Shake", Shake ? 0 : 1);
                PlayerPrefs.Save();
                RefreshShake();
                PreviewShake(0.14f);
            });
            Bind(languageButton, () => LunaLocalization.SetVietnamese(!LunaLocalization.IsVietnamese));
            Bind(back, () => host.Navigate(Menu));
        }
        else if (scene == Exit)
        {
            Bind(stay, () => host.Navigate(Menu));
            Bind(exit, host.ConfirmExit);
        }
        else
        {
            pauseMenuPanel.SetActive(true);
            guidePanel.SetActive(false);
            Bind(resume, () => host.Navigate(Continue));
            Bind(settings, () => host.Navigate(Settings));
            Bind(leave, () => host.Navigate(Exit));
            Bind(guide, OpenGuide);
            Bind(guidePreviousButton, PreviousGuidePage);
            Bind(guideNextButton, NextGuidePage);
            Bind(guideBackButton, CloseGuide);
            RenderGuidePage();
        }
        if (!host.loading) EnableControls();
    }

    private void BindVolume(string key, Slider slider, TMP_Text amount)
    {
        slider.SetValueWithoutNotify(Volume(key));
        amount.text = $"{Mathf.RoundToInt(slider.value * 100)}%";
        slider.onValueChanged.AddListener(value => {
            PlayerPrefs.SetFloat(Prefs + key, value);
            PlayerPrefs.Save();
            amount.text = $"{Mathf.RoundToInt(value * 100)}%";
            host.ApplyAudio();
        });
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
        EventSystem.current?.SetSelectedGameObject(guide.gameObject);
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

    private void OnDestroy()
    {
        if (host != this) return;
        if (trigger != null) trigger.onClick.RemoveListener(Open);
        if (cameraShake != null && battleCamera != null) battleCamera.ResetWorldToCameraMatrix();
        if (page != null && Time.timeScale == 0f) Time.timeScale = priorTimeScale;
        host = null;
    }
}
