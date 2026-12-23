using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class FantasyAudioChannelSource : MonoBehaviour
{
    public enum Channel { Music, SFX }

    private static readonly HashSet<FantasyAudioChannelSource> Active = new();
    private static bool initialized;
    private static float masterVolume = 1f;
    private static float musicVolume = 0.8f;
    private static float sfxVolume = 0.8f;
    private static bool musicEnabled = true;
    private static AudioSource backgroundMusic;
    private static AudioSource uiAudio;
    private static AudioClip campaignTrack;
    private static AudioClip uiClickClip;
    private static bool backgroundPaused;
    private const string LobbyMusicPreference = "FantasyAudio.LobbyMusic";
    private const string DefaultLobbyMusic = "market";
    private static readonly HashSet<string> MusicScenes = new()
    {
        "MENU_GAME", "ChaosCardLobbyScene", "SettingsScene", "SelectMap1(n)",
        "shop", "Quests", "Gacha", "Wallet", "Wardrobe", "ArcanaFlip", "Events",
        "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3", "ChaosRift",
        "BattlePause", "BattlePauseSettings", "BattlePauseExit", "BattlePauseContinue"
    };
    private static readonly HashSet<string> BattleMusicScenes = new()
    {
        "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3", "ChaosRift"
    };

    [SerializeField] private Channel channel = Channel.SFX;
    [SerializeField, Range(0f, 1f)] private float baseVolume = 1f;
    private AudioSource source;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void InitializeBackgroundMusic()
    {
        SceneManager.sceneLoaded -= OnMusicSceneLoaded;
        SceneManager.sceneLoaded += OnMusicSceneLoaded;
    }

    private static void OnMusicSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (mode != LoadSceneMode.Single) return;
        // Battle scenes own their region track on RoundManager. Do not briefly
        // replace it with the general menu theme during the scene-loaded event.
        if (BattleMusicScenes.Contains(scene.name)) return;
        if (MusicScenes.Contains(scene.name))
        {
            AdoptAuthoredSceneMusicSource(scene);
            AttachSceneUiClicks(scene);
            PlayBackgroundMusic(LoadSceneTrack(scene.name));
        }
        else if (backgroundMusic != null && !backgroundPaused)
        {
            backgroundMusic.Pause();
            backgroundPaused = true;
        }
    }

    private static void AdoptAuthoredSceneMusicSource(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (FantasyAudioChannelSource binding in root.GetComponentsInChildren<FantasyAudioChannelSource>(true))
        {
            if (binding.channel != Channel.Music || binding.source == null) continue;

            AudioSource authoredSource = binding.source;
            if (backgroundMusic != null && backgroundMusic != authoredSource)
            {
                AudioSource previousSource = backgroundMusic;
                previousSource.Stop();
                if (previousSource.gameObject.scene.name == "DontDestroyOnLoad")
                    Destroy(previousSource.gameObject);
            }

            backgroundMusic = authoredSource;
            uiAudio = null;
            backgroundPaused = false;
            return;
        }
    }

    private static AudioClip LoadSceneTrack(string sceneName)
    {
        if (sceneName == "ChaosCardLobbyScene")
            return LoadSelectedLobbyTrack();

        string path = sceneName switch
        {
            // Keep these four screens distinct so their music matches the mood
            // instead of silently falling through to the generic campaign track.
            "MENU_GAME" => "Audio/SceneMusic/BossBattle",
            "SettingsScene" => "Audio/SceneMusic/WorldMapAmbient",
            "Events" => "Audio/SceneMusic/ICE3_Whiteout",
            "shop" => "Audio/SceneMusic/FantasyLobby_WoodlandMarket",
            "SelectMap1(n)" => "Audio/SceneMusic/WorldMapAmbient",
            _ => null
        };

        if (!string.IsNullOrEmpty(path))
        {
            AudioClip sceneTrack = Resources.Load<AudioClip>(path);
            if (sceneTrack != null) return sceneTrack;
            Debug.LogWarning($"[FantasyAudio] Scene music not found at Resources/{path}; using the campaign fallback.");
        }

        if (campaignTrack == null)
            campaignTrack = Resources.Load<AudioClip>("Audio/nen game");
        return campaignTrack;
    }

    public static string SelectedLobbyMusicId =>
        IsKnownLobbyMusic(PlayerPrefs.GetString(LobbyMusicPreference, DefaultLobbyMusic))
            ? PlayerPrefs.GetString(LobbyMusicPreference, DefaultLobbyMusic)
            : DefaultLobbyMusic;

    public static bool TrySelectLobbyMusic(string musicId)
    {
        if (!TryGetLobbyMusicPath(musicId, out string path)) return false;

        AudioClip clip = Resources.Load<AudioClip>(path);
        if (clip == null)
        {
            Debug.LogWarning($"[FantasyAudio] Lobby music not found at Resources/{path}.");
            return false;
        }

        PlayerPrefs.SetString(LobbyMusicPreference, musicId);
        PlayerPrefs.Save();
        if (SceneManager.GetActiveScene().name == "ChaosCardLobbyScene")
            PlayBackgroundMusic(clip);
        return true;
    }

    private static AudioClip LoadSelectedLobbyTrack()
    {
        string musicId = SelectedLobbyMusicId;
        if (TryGetLobbyMusicPath(musicId, out string path))
        {
            AudioClip clip = Resources.Load<AudioClip>(path);
            if (clip != null) return clip;
            Debug.LogWarning($"[FantasyAudio] Saved lobby music not found at Resources/{path}; using the default track.");
        }

        return Resources.Load<AudioClip>("Audio/SceneMusic/FantasyLobby_WoodlandMarket");
    }

    private static bool IsKnownLobbyMusic(string musicId) => TryGetLobbyMusicPath(musicId, out _);

    private static bool TryGetLobbyMusicPath(string musicId, out string path)
    {
        path = musicId switch
        {
            "market" => "Audio/SceneMusic/FantasyLobby_WoodlandMarket",
            "enchanted" => "Audio/SceneMusic/FantasyMenu_EnchantedForest",
            "frostbound" => "Audio/SceneMusic/FrostboundLoop",
            "christmas" => "Audio/SceneMusic/Christmas_WhereIsMyPresent",
            _ => null
        };
        return !string.IsNullOrEmpty(path);
    }

    private static void AttachSceneUiClicks(Scene scene)
    {
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (Button button in root.GetComponentsInChildren<Button>(true))
        {
            // Preserve the authored per-button cue where the scene already has one.
            if (button.GetComponent<ButtonClickSound>() != null) continue;
            button.onClick.RemoveListener(PlayUiClick);
            button.onClick.AddListener(PlayUiClick);
        }
    }

    public static void PlayBackgroundMusic(AudioClip clip)
    {
        if (clip == null) return;
        EnsureAudioRoot();

        if (backgroundMusic.clip != clip)
        {
            backgroundMusic.clip = clip;
            backgroundMusic.Play();
        }
        else if (backgroundPaused)
        {
            backgroundMusic.UnPause();
        }
        else if (!backgroundMusic.isPlaying)
        {
            backgroundMusic.Play();
        }
        backgroundPaused = false;
    }

    public static void PlayUiClick()
    {
        EnsureAudioRoot();
        if (uiClickClip == null)
            uiClickClip = Resources.Load<AudioClip>("Audio/Interface/FantasyButtonClick") ??
                          Resources.Load<AudioClip>("Audio/KenneyRpgAudio/bookFlip1");
        if (uiClickClip == null) return;

        if (uiAudio == null)
        {
            uiAudio = backgroundMusic.gameObject.AddComponent<AudioSource>();
            uiAudio.playOnAwake = false;
            uiAudio.loop = false;
            uiAudio.spatialBlend = 0f;
            Attach(uiAudio, Channel.SFX, 0.65f);
        }

        uiAudio.PlayOneShot(uiClickClip);
    }

    private static void EnsureAudioRoot()
    {
        if (backgroundMusic != null) return;
        var player = new GameObject("Campaign Background Music");
        DontDestroyOnLoad(player);
        backgroundMusic = player.AddComponent<AudioSource>();
        backgroundMusic.playOnAwake = false;
        backgroundMusic.loop = true;
        backgroundMusic.spatialBlend = 0f;
        Attach(backgroundMusic, Channel.Music, 0.68f);
    }

    public static void Attach(AudioSource audioSource, Channel audioChannel, float authoredVolume = 1f)
    {
        if (audioSource == null) return;
        var binding = audioSource.GetComponent<FantasyAudioChannelSource>();
        if (binding == null) binding = audioSource.gameObject.AddComponent<FantasyAudioChannelSource>();
        binding.Configure(audioSource, audioChannel, authoredVolume);
    }

    private void Awake()
    {
        source = GetComponent<AudioSource>();
        EnsureSettings();
    }

    private void OnEnable()
    {
        EnsureSettings();
        Active.Add(this);
        Apply();
    }

    private void OnDisable() => Active.Remove(this);

    private void Configure(AudioSource audioSource, Channel audioChannel, float authoredVolume)
    {
        source = audioSource;
        channel = audioChannel;
        baseVolume = Mathf.Clamp01(authoredVolume);
        EnsureSettings();
        Active.Add(this);
        Apply();
    }

    public static void SetSettings(float master, float music, float sfx)
    {
        EnsureSettings();
        masterVolume = Mathf.Clamp01(master);
        musicVolume = Mathf.Clamp01(music);
        sfxVolume = Mathf.Clamp01(sfx);
        ApplyAll();
    }

    public static void SetMusicEnabled(bool enabled)
    {
        EnsureSettings();
        musicEnabled = enabled;
        ApplyAll();
    }

    private static void EnsureSettings()
    {
        if (initialized) return;
        initialized = true;
        masterVolume = PlayerPrefs.GetFloat("FantasySettings.Master", 1f);
        musicVolume = PlayerPrefs.GetFloat("FantasySettings.Music", 0.8f);
        sfxVolume = PlayerPrefs.GetFloat("FantasySettings.SFX", 0.8f);
        musicEnabled = PlayerPrefs.GetInt("FantasySettings.MusicEnabled", 1) != 0;
    }

    private static void ApplyAll()
    {
        AudioListener.volume = masterVolume;
        foreach (var binding in Active)
            if (binding != null) binding.Apply();
    }

    private void Apply()
    {
        if (source == null) source = GetComponent<AudioSource>();
        if (source == null) return;
        float channelVolume = channel == Channel.Music
            ? (musicEnabled ? musicVolume : 0f)
            : sfxVolume;
        source.volume = baseVolume * channelVolume;
    }
}
