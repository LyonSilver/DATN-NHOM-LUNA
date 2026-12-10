using System.Collections.Generic;
using UnityEngine;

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

    [SerializeField] private Channel channel = Channel.SFX;
    [SerializeField, Range(0f, 1f)] private float baseVolume = 1f;
    private AudioSource source;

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
