
using UnityEngine;

public class IslandStageAudio : MonoBehaviour
{
    [Header("References")]
    [SerializeField] IslandSelector selector;

    [Header("Background Music")]
    [SerializeField] AudioClip music;

    [SerializeField, Range(0f, 1f)]
    float musicVolume = 0.4f;

    [Header("Sound Effects")]
    [SerializeField] AudioClip moveClip;
    [SerializeField] AudioClip lockedClip;
    [SerializeField] AudioClip confirmClip;
    [SerializeField] AudioClip starClip;
    [SerializeField] AudioClip unlockClip;
    [SerializeField] AudioClip hopClip;

    [SerializeField, Range(0f, 1f)]
    float sfxVolume = 0.8f;

    private AudioSource sfxSource;
    private AudioSource musicSource;

    private AudioClip genMove;
    private AudioClip genLocked;
    private AudioClip genConfirm;
    private AudioClip genStar;
    private AudioClip genUnlock;
    private AudioClip genHop;

    // =====================================
    // INITIALIZE
    // =====================================

    private void Awake()
    {
        sfxSource = gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake = false;
        sfxSource.spatialBlend = 0f;
        FantasyAudioChannelSource.Attach(sfxSource, FantasyAudioChannelSource.Channel.SFX, sfxVolume);

        if (music != null)
        {
            var musicPlayer = new GameObject("Island Music");
            musicPlayer.transform.SetParent(transform, false);
            musicSource = musicPlayer.AddComponent<AudioSource>();
            musicSource.playOnAwake = false;
            musicSource.loop = true;
            musicSource.spatialBlend = 0f;
            FantasyAudioChannelSource.Attach(musicSource, FantasyAudioChannelSource.Channel.Music, musicVolume);
        }

        genMove = MakeTone(
            "island_move", 520f, 640f, 0.08f
        );

        genLocked = MakeTone(
            "island_locked", 190f, 120f, 0.18f
        );

        genConfirm = MakeTone(
            "island_confirm", 600f, 920f, 0.15f
        );

        genStar = MakeTone(
            "island_star", 880f, 1320f, 0.22f
        );

        genUnlock = MakeTone(
            "island_unlock", 400f, 1200f, 0.5f
        );

        genHop = MakeTone(
            "island_hop", 300f, 700f, 0.25f
        );
    }

    // =====================================
    // EVENTS
    // =====================================

    private void OnEnable()
    {
        if (selector != null)
        {
            selector.LockedClicked += PlayLocked;
            selector.StageChosen += OnChosen;
        }

        PlayMusic();
    }

    private void OnDisable()
    {
        if (selector != null)
        {
            selector.LockedClicked -= PlayLocked;
            selector.StageChosen -= OnChosen;
        }

        if (musicSource != null)
            musicSource.Stop();

        if (sfxSource != null)
            sfxSource.Stop();
    }

    // =====================================
    // BACKGROUND MUSIC
    // =====================================

    public void PlayMusic()
    {
        if (musicSource == null || music == null)
            return;

        musicSource.clip = music;
        FantasyAudioChannelSource.Attach(musicSource, FantasyAudioChannelSource.Channel.Music, musicVolume);

        if (!musicSource.isPlaying)
            musicSource.Play();
    }

    public void StopMusic()
    {
        if (musicSource != null)
            musicSource.Stop();
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (musicSource != null)
            FantasyAudioChannelSource.Attach(musicSource, FantasyAudioChannelSource.Channel.Music, musicVolume);
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        if (sfxSource != null)
            FantasyAudioChannelSource.Attach(sfxSource, FantasyAudioChannelSource.Channel.SFX, sfxVolume);
    }

    // =====================================
    // PLAY SOUND
    // =====================================

    private void Play(
        AudioClip clip,
        AudioClip generated,
        float pitch = 1f)
    {
        if (sfxSource == null ||
            !isActiveAndEnabled)
            return;

        AudioClip sound =
            clip != null ? clip : generated;

        if (sound == null)
            return;

        sfxSource.pitch = pitch;
        sfxSource.PlayOneShot(sound);
    }

    public void PlayMove()
    {
        Play(moveClip, genMove);
    }

    public void PlayLocked()
    {
        Play(lockedClip, genLocked);
    }

    public void PlayConfirm()
    {
        Play(confirmClip, genConfirm);
    }

    private void OnChosen(StageData data)
    {
        PlayConfirm();
    }

    public void PlayStar(int index)
    {
        Play(
            starClip,
            genStar,
            1f + 0.2f * Mathf.Clamp(index, 0, 2)
        );
    }

    public void PlayUnlock()
    {
        Play(unlockClip, genUnlock);
    }

    public void PlayHop()
    {
        Play(hopClip, genHop);
    }

    // =====================================
    // GENERATE DEFAULT SOUND
    // =====================================

    private static AudioClip MakeTone(
        string clipName,
        float f0,
        float f1,
        float duration,
        float volume = 0.45f)
    {
        const int rate = 44100;

        int n = Mathf.CeilToInt(
            rate * duration
        );

        float[] data = new float[n];

        float phase = 0f;

        for (int i = 0; i < n; i++)
        {
            float t = i / (float)n;

            float frequency =
                Mathf.Lerp(f0, f1, t);

            phase +=
                2f * Mathf.PI * frequency / rate;

            float attack = Mathf.Min(
                1f,
                i / (rate * 0.005f)
            );

            data[i] =
                Mathf.Sin(phase) *
                attack *
                (1f - t) *
                volume;
        }

        AudioClip clip = AudioClip.Create(
            clipName,
            n,
            1,
            rate,
            false
        );

        clip.SetData(data, 0);

        return clip;
    }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDestroy()
    {
        Destroy(genMove);
        Destroy(genLocked);
        Destroy(genConfirm);
        Destroy(genStar);
        Destroy(genUnlock);
        Destroy(genHop);
    }
}
