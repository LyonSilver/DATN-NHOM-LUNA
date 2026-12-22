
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

    private const string IceStage = "ICE1";
    private const string StoryScene = "CutsceneStory";
    private static bool pendingIceIntro;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetRoute() => pendingIceIntro = false;

    // Only a fresh Easy start from stage select requests the intro. Retries load ICE1 directly.
    public static string RouteStage(string scene, Difficulty difficulty)
    {
        pendingIceIntro = scene == IceStage && difficulty == Difficulty.Easy;
        return pendingIceIntro ? StoryScene : scene;
    }

    private void Awake()
    {
        if (!pendingIceIntro) return;
        pendingIceIntro = false;
        nextSceneName = IceStage;
        if (videoPlayer != null) videoPlayer.clip = iceIntro;
    }

    [Header("Scene Settings")]
    [SerializeField] private string nextSceneName = "SelectMap";

    [Header("Skip Button Settings")]
    [SerializeField] private float hideDelay = 3f;

    private bool isFinished;
    private float hideTimer;

    private void Start()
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

    private void Update()
    {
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
        FinishCutscene();
    }

    private void OnVideoError(VideoPlayer player, string message)
    {
        Debug.LogWarning("Cutscene playback failed: " + message);
        FinishCutscene();
    }

    private void OnVideoFinished(VideoPlayer player)
    {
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

        SceneManager.LoadScene(nextSceneName);
    }
}
