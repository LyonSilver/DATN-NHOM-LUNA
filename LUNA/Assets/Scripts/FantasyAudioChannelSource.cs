using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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
    private static AudioClip campaignTrack;
    private static bool backgroundPaused;
    private static readonly HashSet<string> MusicScenes = new()
    {
        "MENU_GAME", "ChaosCardLobbyScene", "SettingsScene", "SelectMap1(n)",
        "shop", "Quests", "Gacha", "Wallet", "Wardrobe", "ArcanaFlip",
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
            if (campaignTrack == null) campaignTrack = Resources.Load<AudioClip>("Audio/nen game");
            AudioClip sceneTrack = scene.name == "SelectMap1(n)"
                ? Resources.Load<AudioClip>("Audio/SceneMusic/WorldMapAmbient")
                : null;
            PlayBackgroundMusic(sceneTrack != null ? sceneTrack : campaignTrack);
        }
        else if (backgroundMusic != null && !backgroundPaused)
        {
            backgroundMusic.Pause();
            backgroundPaused = true;
        }
    }

    public static void PlayBackgroundMusic(AudioClip clip)
    {
        if (clip == null) return;
        if (backgroundMusic == null)
        {
            var player = new GameObject("Campaign Background Music");
            DontDestroyOnLoad(player);
            backgroundMusic = player.AddComponent<AudioSource>();
            backgroundMusic.playOnAwake = false;
            backgroundMusic.loop = true;
            backgroundMusic.spatialBlend = 0f;
            Attach(backgroundMusic, Channel.Music, 0.45f);
        }

        if (backgroundMusic.clip != clip)
        {
            backgroundMusic.clip = clip;
            backgroundMusic.Play();
        }
        else if (backgroundPaused)
        {
            backgroundMusic.UnPause();
        }
        backgroundPaused = false;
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
