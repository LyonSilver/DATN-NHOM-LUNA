using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using TMPro;

public class MainMenuTransition : MonoBehaviour
{
    [Header("UI Elements")]
    [SerializeField] private RectTransform logo;
    [SerializeField] private RectTransform[] menuButtons;

    [Header("Portal")]
    [SerializeField] private RectTransform backgroundRoot;
    [SerializeField] private RectTransform portalFocus;

    [Header("Animation Settings")]
    [SerializeField] private float slideDuration = 0.7f;
    [SerializeField] private float zoomDuration = 1.3f;
    [SerializeField] private float zoomDelay = 0.25f;
    [SerializeField] private float zoomMultiplier = 3f;

    [Header("Scene Settings")]
    [SerializeField] private bool loadNextScene = false;
    [SerializeField] private string nextSceneName = "GameScene";

    private bool isTransitioning = false;
    [SerializeField] private GameObject accountPanel;
    [SerializeField] private GameObject exitPanel;
    [SerializeField] private Button cancelExitButton;
    [SerializeField] private Button exitButton;
    [SerializeField] private TMP_Text exitMessage;
    [SerializeField] private RectTransform accountEntry;
    [SerializeField] private Button menuSignOutButton;
    [SerializeField] private TMP_InputField usernameInput, passwordInput;
    [SerializeField] private Button signIn, register, guest, closeAccount, confirmExit;
    [SerializeField] private TMP_Text accountMessage;
    [SerializeField] private Button signOutButton;
    [SerializeField] private TMP_Text continueLabel;
    private bool guestAccepted;

    private void Start()
    {
        if (gameObject.scene.name != "MENU_GAME") return;
        var inputModule = FindFirstObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        if (inputModule != null && (inputModule.point == null || inputModule.point.action == null ||
                                    inputModule.leftClick == null || inputModule.leftClick.action == null))
            inputModule.AssignDefaultActions();
        BindMenu();
    }

    private void BindMenu()
    {
        accountEntry.GetComponent<Button>().onClick.AddListener(ShowAccount);
        menuSignOutButton.onClick.AddListener(SignOutFromMenu);
        exitButton.onClick.AddListener(ShowExitConfirmation);
        signIn.onClick.AddListener(() => SubmitAccount(false));
        register.onClick.AddListener(() => SubmitAccount(true));
        guest.onClick.AddListener(() => {
            guestAccepted = true;
            accountPanel.SetActive(false);
            PlayGame();
        });
        signOutButton.onClick.AddListener(() => {
            LocalPlayerAccount.SignOut();
            guestAccepted = false;
            ShowAccount();
        });
        closeAccount.onClick.AddListener(() => {
            passwordInput.text = "";
            accountPanel.SetActive(false);
        });
        cancelExitButton.onClick.AddListener(() => {
            exitPanel.SetActive(false);
            exitButton.Select();
        });
        confirmExit.onClick.AddListener(ConfirmExit);
        exitPanel.SetActive(false);
        accountPanel.SetActive(false);
        RefreshAccountButtons();
        if (LocalPlayerAccount.ActiveId == null) ShowAccount();
    }

    private void ShowAccount()
    {
        if (accountPanel == null || isTransitioning) return;
        accountPanel.transform.SetAsLastSibling();
        accountPanel.SetActive(true);
        passwordInput.text = "";
        accountMessage.richText = false;
        accountMessage.color = new Color32(255, 225, 170, 255);
        accountMessage.text = LocalPlayerAccount.ActiveName == null
            ? "Choose a local profile or play as guest."
            : $"Signed in as {LocalPlayerAccount.ActiveName}.";
        RefreshAccountButtons();
    }

    private bool submittingAccount;

    private async void SubmitAccount(bool register)
    {
        if (submittingAccount || isTransitioning) return;
        SetAccountBusy(true);
        accountMessage.color = new Color32(255, 225, 170, 255);
        accountMessage.text = LunaLocalization.Translate(register ? "Creating account..." : "Signing in...");
        try
        {
            var result = await LocalPlayerAccount.EnterAsync(usernameInput.text, passwordInput.text,
                register, destroyCancellationToken);
            if (!this) return;
            passwordInput.SetTextWithoutNotify("");
            accountMessage.text = LunaLocalization.Translate(result.message);
            accountMessage.color = result.success ? new Color32(139, 239, 178, 255) : new Color32(255, 196, 141, 255);
        }
        finally
        {
            if (this) SetAccountBusy(false);
        }
    }

    private void SetAccountBusy(bool busy)
    {
        submittingAccount = busy;
        usernameInput.interactable = passwordInput.interactable = !busy;
        signIn.interactable = register.interactable = guest.interactable = closeAccount.interactable = !busy;
        if (busy) signOutButton.interactable = false;
        else RefreshAccountButtons();
    }

    private void RefreshAccountButtons()
    {
        bool signedIn = LocalPlayerAccount.ActiveId != null;
        signOutButton.interactable = signedIn;
        if (menuSignOutButton != null)
            menuSignOutButton.gameObject.SetActive(signedIn);
        continueLabel.text = signedIn ? "CONTINUE" : "PLAY AS GUEST";
    }

    private void SignOutFromMenu()
    {
        if (submittingAccount || isTransitioning || LocalPlayerAccount.ActiveId == null) return;
        LocalPlayerAccount.SignOut();
        guestAccepted = false;
        if (accountPanel != null) accountPanel.SetActive(false);
        RefreshAccountButtons();
    }

    private void ShowExitConfirmation()
    {
        if (isTransitioning || exitPanel == null) return;
        exitMessage.text = LunaLocalization.Translate("EXIT GAME?");
        exitPanel.transform.SetAsLastSibling();
        exitPanel.SetActive(true);
        cancelExitButton.Select();
    }

    private void ConfirmExit()
    {
        if (isTransitioning || !exitPanel.activeSelf) return;
        if (!_SaveSystem.TrySave())
        {
            exitMessage.text = LunaLocalization.Translate("COULD NOT SAVE. TRY AGAIN.");
            return;
        }
        PlayerPrefs.Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }
    public void PlayGame()
    {
        if (isTransitioning || (exitPanel != null && exitPanel.activeSelf))
            return;

        if (loadNextScene && !Application.CanStreamedLevelBeLoaded(nextSceneName))
        {
            Debug.LogWarning($"Main menu transition target '{nextSceneName}' is unavailable.", this);
            return;
        }

        if (submittingAccount) return;
        if (!guestAccepted && LocalPlayerAccount.ActiveId == null && accountPanel != null)
        {
            ShowAccount();
            return;
        }

        StartCoroutine(PlayTransition());
    }

    private IEnumerator PlayTransition()
    {
        isTransitioning = true;

        if (backgroundRoot == null || portalFocus == null)
        {
            Debug.LogError("Missing BackgroundRoot or PortalFocus!");
            isTransitioning = false;
            yield break;
        }

        RectTransform backgroundParent =
            backgroundRoot.parent as RectTransform;

        Canvas canvas = backgroundRoot.GetComponentInParent<Canvas>();

        if (backgroundParent == null || canvas == null)
        {
            Debug.LogError("Invalid background hierarchy!");
            isTransitioning = false;
            yield break;
        }
        if (accountEntry != null && loadNextScene) accountEntry.gameObject.SetActive(false);

        RectTransform canvasRect =
            canvas.GetComponent<RectTransform>();

        // Save initial positions
        Vector2 logoStart = logo != null
            ? logo.anchoredPosition
            : Vector2.zero;

        Vector2[] buttonStarts =
            new Vector2[menuButtons.Length];

        for (int i = 0; i < menuButtons.Length; i++)
        {
            if (menuButtons[i] == null)
                continue;

            buttonStarts[i] = menuButtons[i].anchoredPosition;

            // Prevent clicking during the animation
            Button button =
                menuButtons[i].GetComponent<Button>();

            if (button != null)
                button.interactable = false;
        }

        // Save original background transformation
        Vector2 bgStartPos = backgroundRoot.anchoredPosition;
        Vector3 bgStartScale = backgroundRoot.localScale;

        Vector3 bgTargetScale =
            bgStartScale * zoomMultiplier;

        // Temporarily zoom to calculate the correct
        // position that centers the portal.
        backgroundRoot.localScale = bgTargetScale;

        Vector3 portalPosition =
            backgroundParent.InverseTransformPoint(
                portalFocus.position
            );

        Vector3 screenCenter =
            backgroundParent.InverseTransformPoint(
                canvasRect.TransformPoint(
                    canvasRect.rect.center
                )
            );

        Vector2 bgTargetPos =
            bgStartPos +
            (Vector2)(screenCenter - portalPosition);

        // Restore background before animation begins
        backgroundRoot.localScale = bgStartScale;

        float time = 0f;

        float totalDuration = Mathf.Max(
            zoomDelay + zoomDuration,
            slideDuration + menuButtons.Length * 0.08f
        );

        while (time < totalDuration)
        {
            time += Time.unscaledDeltaTime;

            // Logo moves upward
            float logoT = Mathf.Clamp01(
                time / slideDuration
            );

            logoT = Mathf.SmoothStep(0f, 1f, logoT);

            if (logo != null)
            {
                logo.anchoredPosition = Vector2.Lerp(
                    logoStart,
                    logoStart + Vector2.up *
                    canvasRect.rect.height * 1.2f,
                    logoT
                );
            }

            // Buttons slide left one by one
            for (int i = 0; i < menuButtons.Length; i++)
            {
                if (menuButtons[i] == null)
                    continue;

                float delay = i * 0.08f;

                float buttonT = Mathf.Clamp01(
                    (time - delay) / slideDuration
                );

                buttonT = Mathf.SmoothStep(
                    0f, 1f, buttonT
                );

                Vector2 targetPosition =
                    buttonStarts[i] +
                    Vector2.left *
                    canvasRect.rect.width * 1.2f;

                menuButtons[i].anchoredPosition =
                    Vector2.Lerp(
                        buttonStarts[i],
                        targetPosition,
                        buttonT
                    );
            }

            // Zoom toward portal
            float zoomT = Mathf.Clamp01(
                (time - zoomDelay) / zoomDuration
            );

            zoomT = Mathf.SmoothStep(
                0f, 1f, zoomT
            );

            backgroundRoot.localScale =
                Vector3.Lerp(
                    bgStartScale,
                    bgTargetScale,
                    zoomT
                );

            backgroundRoot.anchoredPosition =
                Vector2.Lerp(
                    bgStartPos,
                    bgTargetPos,
                    zoomT
                );

            yield return null;
        }

        // Load next scene when enabled
        if (loadNextScene &&
            !string.IsNullOrEmpty(nextSceneName))
        {
            SceneManager.LoadScene(nextSceneName);
        }
    }
}
