
using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class IndividualAudioPlayer : MonoBehaviour
{
    [Header("Audio Settings")]
    [SerializeField] private AudioClip audioClip;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    [Range(0.1f, 3f)]
    [SerializeField] private float pitch = 1f;

    [Header("Playback")]
    [SerializeField] private bool playOnAwake = false;
    [SerializeField] private bool loop = false;
    [SerializeField] private bool playOnEnable = false;

    private AudioSource audioSource;

    private void Awake()
    {
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = loop;
        FantasyAudioChannelSource.Attach(audioSource, FantasyAudioChannelSource.Channel.SFX, volume);
        audioSource.pitch = pitch;

        if (playOnAwake)
            Play();
    }

    private void OnEnable()
    {
        if (playOnEnable && audioSource != null)
            Play();
    }

    public void Play()
    {
        if (audioClip == null || audioSource == null)
            return;

        audioSource.clip = audioClip;
        audioSource.pitch = pitch;
        audioSource.loop = loop;
        audioSource.Play();
    }

    public void PlayOneShot()
    {
        if (audioClip == null || audioSource == null)
            return;

        audioSource.PlayOneShot(audioClip);
    }

    public void Stop()
    {
        if (audioSource != null)
            audioSource.Stop();
    }

    public void Pause()
    {
        if (audioSource != null)
            audioSource.Pause();
    }

    public void Resume()
    {
        if (audioSource != null)
            audioSource.UnPause();
    }
}
