
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

[RequireComponent(typeof(VideoPlayer))]
public class LobbyVideoLoop : MonoBehaviour
{
    [SerializeField] private RawImage videoOutput;
    [SerializeField] private Texture fallbackTexture;

    private VideoPlayer videoPlayer;

    private void Awake()
    {
        videoPlayer = GetComponent<VideoPlayer>();
        if (videoPlayer == null)
        {
            Debug.LogWarning("[LobbyVideoLoop] VideoPlayer component not found. Adding one.");
            videoPlayer = gameObject.AddComponent<VideoPlayer>();
        }

        if (videoOutput == null && transform.parent != null)
            videoOutput = transform.parent.GetComponentInChildren<RawImage>(true);

        // Keep the lobby art visible while the movie decoder prepares. Some H.264
        // clips take several frames to produce their first usable render texture.
        if (videoOutput != null && fallbackTexture != null)
        {
            videoOutput.texture = fallbackTexture;
            videoOutput.uvRect = GetCoverUv(fallbackTexture, videoOutput.rectTransform.rect);
            videoOutput.color = Color.white;
            videoOutput.raycastTarget = false;
            videoOutput.enabled = true;
        }

        videoPlayer.playOnAwake = false;
        videoPlayer.isLooping = true;
        videoPlayer.waitForFirstFrame = true;
        videoPlayer.sendFrameReadyEvents = true;
        videoPlayer.prepareCompleted += OnPrepared;
        videoPlayer.frameReady += OnFirstFrameReady;
        videoPlayer.errorReceived += OnVideoError;
        AudioSource musicSource = GetComponent<AudioSource>();
        if (musicSource != null)
            FantasyAudioChannelSource.Attach(musicSource, FantasyAudioChannelSource.Channel.Music,
                musicSource.volume);
    }

    private void Start()
    {
        if (videoPlayer != null && videoPlayer.clip != null)
            videoPlayer.Prepare();
    }

    private void OnPrepared(VideoPlayer source)
    {
        if (source != null && source.isPrepared)
            source.Play();
    }

    private void OnFirstFrameReady(VideoPlayer source, long frameIndex)
    {
        if (source == null || videoOutput == null || source.targetTexture == null)
            return;

        videoOutput.texture = source.targetTexture;
        videoOutput.uvRect = new Rect(0f, 0f, 1f, 1f);
        source.sendFrameReadyEvents = false;
        source.frameReady -= OnFirstFrameReady;
    }

    private void OnVideoError(VideoPlayer source, string message)
    {
        if (videoOutput != null && fallbackTexture != null)
        {
            videoOutput.texture = fallbackTexture;
            videoOutput.uvRect = GetCoverUv(fallbackTexture, videoOutput.rectTransform.rect);
            videoOutput.enabled = true;
        }

        Debug.LogWarning($"[LobbyVideoLoop] Lobby video could not be decoded; showing the static portal fallback. {message}");
    }

    private static Rect GetCoverUv(Texture texture, Rect outputRect)
    {
        if (texture == null || outputRect.width <= 0f || outputRect.height <= 0f)
            return new Rect(0f, 0f, 1f, 1f);

        float sourceAspect = (float)texture.width / texture.height;
        float outputAspect = outputRect.width / outputRect.height;
        if (sourceAspect > outputAspect)
        {
            float width = outputAspect / sourceAspect;
            return new Rect((1f - width) * 0.5f, 0f, width, 1f);
        }

        float height = sourceAspect / outputAspect;
        return new Rect(0f, (1f - height) * 0.5f, 1f, height);
    }

    private void OnDestroy()
    {
        if (videoPlayer != null)
        {
            videoPlayer.prepareCompleted -= OnPrepared;
            videoPlayer.frameReady -= OnFirstFrameReady;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }
}
