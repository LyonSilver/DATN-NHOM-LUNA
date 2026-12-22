
using System.Collections;
using UnityEngine;
using UnityEngine.Video;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;

public class SkipCutscene : MonoBehaviour
{
    [Header("Cutscene Settings")]
    [SerializeField] private VideoPlayer videoPlayer;
    [SerializeField] private GameObject skipButton;
    [SerializeField] private VideoClip iceIntro;
    [SerializeField] private VideoClip chaosIntro;

    private const string ChaosStage = "ChaosRift";
    private const string IceStage = "ICE1";
    private const string StoryScene = "CutsceneStory";
    private static string pendingStage;
    private static string pendingProfile;
    private CampaignCutscene currentClip;
    private string playbackProfile;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRoute()
    {
        pendingStage = null;
        pendingProfile = null;
    }

    private static CampaignCutscene IntroFor(string scene) => scene switch
    {
        IceStage => CampaignCutscene.IceIntro,
        ChaosStage => CampaignCutscene.ChaosIntro,
        _ => CampaignCutscene.None
    };

    // Only Easy starts from stage select request an intro. Retries load the battle directly.
    public static string RouteStage(string scene, Difficulty difficulty)
    {
        ResetRoute();
        var intro = IntroFor(scene);
        if (difficulty != Difficulty.Easy || intro == CampaignCutscene.None || _SaveSystem.Load().HasSeen(intro))
            return scene;

        pendingStage = scene;
        pendingProfile = _SaveSystem.FilePath;
        return StoryScene;
    }

    private void Awake()
    {
        if (string.IsNullOrEmpty(nextSceneName) || pendingStage == null) return;
        nextSceneName = pendingStage;
        currentClip = IntroFor(pendingStage);
        playbackProfile = pendingProfile;
        ResetRoute();
        if (videoPlayer != null)
            videoPlayer.clip = nextSceneName == ChaosStage ? chaosIntro : iceIntro;
    }

    [Header("Scene Settings")]
    [Tooltip("Leave empty for an overlay that returns to the current battle.")]
    [SerializeField] private string nextSceneName = "SelectMap";

    [Header("Skip Button Settings")]
    [SerializeField] private float hideDelay = 3f;

    private bool isOverlay;
    private bool isFinished;
    private float hideTimer;

    private void Start()
    {
        if (string.IsNullOrEmpty(nextSceneName)) return;
        if (currentClip != CampaignCutscene.None && playbackProfile != _SaveSystem.FilePath)
        {
            SceneManager.LoadScene("SelectMap1(n)");
            return;
        }
        BeginPlayback();
    }

    // The battle owns this coroutine and continues with its existing reward flow.
    public IEnumerator PlayOverlay()
    {
        if (isOverlay || _SaveSystem.Load().HasSeen(CampaignCutscene.ChaosEnding)) yield break;
        currentClip = CampaignCutscene.ChaosEnding;
        playbackProfile = _SaveSystem.FilePath;
        isOverlay = true;
        isFinished = false;
        gameObject.SetActive(true);
        BeginPlayback();

        // A decoder that stalls without an error must not block the reward screen.
        double deadline = Time.realtimeSinceStartupAsDouble + 15;
        long lastFrame = -1;
        while (!isFinished && videoPlayer != null && isActiveAndEnabled)
        {
            if (videoPlayer.frame != lastFrame)
            {
                lastFrame = videoPlayer.frame;
                deadline = Time.realtimeSinceStartupAsDouble + 15;
            }
            if (Time.realtimeSinceStartupAsDouble > deadline)
            {
                Debug.LogWarning("Ending video stalled. Continuing to rewards.");
                break;
            }
            yield return null;
        }
        FinishCutscene();
        gameObject.SetActive(false);
        isOverlay = false;
    }

    private void BeginPlayback()
    {
        // Ẩn nút Skip khi bắt đầu cutscene
        if (skipButton != null)
            skipButton.SetActive(false);

        if (videoPlayer == null || videoPlayer.clip == null)
        {
            Debug.LogWarning("Missing cutscene video, continuing to " + nextSceneName);
            FinishCutscene();
            return;
        }

        // Clear the previous cinematic's last frame before the decoder prepares the new clip.
        if (videoPlayer.targetTexture != null)
        {
            var previous = RenderTexture.active;
            RenderTexture.active = videoPlayer.targetTexture;
            GL.Clear(false, true, Color.black);
            RenderTexture.active = previous;
        }
        videoPlayer.Play();
    }

    private void OnEnable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached += OnVideoFinished;
            videoPlayer.errorReceived += OnVideoError;
        }
    }

    private void OnDisable()
    {
        if (videoPlayer != null)
        {
            videoPlayer.loopPointReached -= OnVideoFinished;
            videoPlayer.errorReceived -= OnVideoError;
        }
    }

    private void RecordViewing()
    {
        if (currentClip == CampaignCutscene.None || isFinished) return;
        var clip = currentClip;
        currentClip = CampaignCutscene.None;
        // A late video callback must never mark the next account's save.
        if (playbackProfile != _SaveSystem.FilePath) return;
        var save = _SaveSystem.Load();
        if (save.HasSeen(clip)) return;
        save.seenCutscenes |= clip;
        if (!_SaveSystem.TrySave())
            Debug.LogWarning($"Could not persist cutscene {clip}. It may replay after reloading.");
    }

    private void Update()
    {
        // Count the first displayed frame, not a request that might fail to decode.
        if (currentClip != CampaignCutscene.None && videoPlayer != null && videoPlayer.frame >= 0)
            RecordViewing();

        if (isFinished || skipButton == null)
            return;

        // Nhấp chuột vào bất kỳ vị trí nào
        if (Mouse.current != null &&
            Mouse.current.leftButton.wasPressedThisFrame)
        {
            ShowSkipButton();
        }

        // Đếm thời gian tự động ẩn nút
        if (skipButton.activeSelf)
        {
            hideTimer -= Time.unscaledDeltaTime;

            if (hideTimer <= 0f)
            {
                skipButton.SetActive(false);
            }
        }
    }

    private void ShowSkipButton()
    {
        skipButton.SetActive(true);

        // Reset thời gian mỗi khi nhấp chuột
        hideTimer = hideDelay;
    }

    public void Skip()
    {
        RecordViewing();
        FinishCutscene();
    }

    private void OnVideoError(VideoPlayer player, string message)
    {
        Debug.LogWarning("Cutscene playback failed: " + message);
        FinishCutscene();
    }

    private void OnVideoFinished(VideoPlayer player)
    {
        RecordViewing();
        FinishCutscene();
    }

    private void FinishCutscene()
    {
        if (isFinished) return;

        isFinished = true;

        if (videoPlayer != null)
            videoPlayer.Stop();

        if (skipButton != null)
            skipButton.SetActive(false);

        if (!isOverlay && !string.IsNullOrEmpty(nextSceneName)) SceneManager.LoadScene(nextSceneName);
    }
}
