
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
[RequireComponent(typeof(AudioSource))]
public class ButtonClickSound : MonoBehaviour
{
    [Header("Button Audio")]
    [SerializeField] private AudioClip clickSound;

    [Range(0f, 1f)]
    [SerializeField] private float volume = 1f;

    private AudioSource audioSource;
    private Button button;

    private void Awake()
    {
        button = GetComponent<Button>();
        audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
        audioSource.loop = false;
        audioSource.spatialBlend = 0f;
        FantasyAudioChannelSource.Attach(audioSource, FantasyAudioChannelSource.Channel.SFX, volume);

        button.onClick.AddListener(PlayClickSound);
    }

    private void PlayClickSound()
    {
        // Some buttons close their panel or load another scene from the same
        // click event. Their AudioSource can be disabled before this listener
        // runs, so skip the one-shot instead of emitting a Unity warning.
        if (clickSound == null || audioSource == null || !audioSource.isActiveAndEnabled)
            return;

        audioSource.PlayOneShot(clickSound);
    }

    private void OnDestroy()
    {
        if (button != null)
            button.onClick.RemoveListener(PlayClickSound);
    }
}
