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
    private GameObject accountPanel;
    private GameObject exitPanel;
    private Button cancelExitButton;
    private Button exitButton;
    private TMP_Text exitMessage;
    private RectTransform accountEntry;
    private Button menuSignOutButton;
    private TMP_InputField usernameInput, passwordInput;
    private TMP_Text accountMessage;
    private Button signOutButton;
    private TMP_Text continueLabel;
    private bool guestAccepted;

    private void Start()
    {
        if (gameObject.scene.name != "MENU_GAME") return;
        var inputModule = FindFirstObjectByType<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        if (inputModule != null && (inputModule.point == null || inputModule.point.action == null ||
                                    inputModule.leftClick == null || inputModule.leftClick.action == null))
            inputModule.AssignDefaultActions();
        Canvas canvas = backgroundRoot != null ? backgroundRoot.GetComponentInParent<Canvas>() : GetComponentInParent<Canvas>();
        if (canvas == null) return;
        RectTransform layer = CreateRect(canvas.rootCanvas.transform, "Account UI Layer", Vector2.zero,
            Vector2.zero, Vector2.zero);
        layer.anchorMax = Vector2.one;
        layer.offsetMin = layer.offsetMax = Vector2.zero;
        Canvas accountCanvas = layer.gameObject.AddComponent<Canvas>();
        accountCanvas.overrideSorting = true;
        accountCanvas.sortingOrder = 100;
        layer.gameObject.AddComponent<GraphicRaycaster>();
        accountEntry = CreateRect(layer, "Account Button", new Vector2(1f, 1f),
            new Vector2(-128f, -55f), new Vector2(200f, 55f));
        CreateButton(accountEntry, "ACCOUNT", ShowAccount);
        RectTransform signOutEntry = CreateRect(layer, "Menu Sign Out Button", new Vector2(1f, 1f),
            new Vector2(-128f, -116f), new Vector2(200f, 50f));
        menuSignOutButton = CreateButton(signOutEntry, "SIGN OUT", SignOutFromMenu);
        RectTransform exitEntry = CreateRect(layer, "Exit Game Button", new Vector2(1f, 1f),
            new Vector2(-128f, -177f), new Vector2(200f, 50f));
        exitButton = CreateButton(exitEntry, "EXIT GAME", ShowExitConfirmation);
        BuildExitConfirmation(layer);
        RectTransform overlay = CreateRect(layer, "Local Account Overlay", new Vector2(0.5f, 0.5f),
            Vector2.zero, Vector2.zero);
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        overlay.gameObject.AddComponent<Image>().color = new Color32(10, 7, 24, 215);
        accountPanel = overlay.gameObject;
        RectTransform frame = CreateRect(overlay, "Account Frame", new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(790f, 550f));
        var backdrop = frame.gameObject.AddComponent<Image>();
        backdrop.color = new Color32(31, 19, 55, 255);
        var border = frame.gameObject.AddComponent<Outline>();
        border.effectColor = new Color32(240, 177, 74, 255);
        border.effectDistance = new Vector2(3f, -3f);
        TextAt(frame, "LOCAL PROFILE", 0f, 218f, 680f, 68f, 38);
        usernameInput = CreateInput(frame, "Username", 126f, false);
        passwordInput = CreateInput(frame, "Password", 42f, true);
        accountMessage = TextAt(frame, "Choose a local profile or play as guest.",
            0f, -44f, 660f, 66f, 24);
        AccountButton(frame, "SIGN IN", -210f, -133f, () => SubmitAccount(false));
        AccountButton(frame, "REGISTER", 0f, -133f, () => SubmitAccount(true));
        Button continueButton = AccountButton(frame, "PLAY AS GUEST", 210f, -133f, () =>
        {
            guestAccepted = true;
            accountPanel.SetActive(false);
            PlayGame();
        });
        continueLabel = continueButton.GetComponentInChildren<TMP_Text>();
        signOutButton = AccountButton(frame, "SIGN OUT", -105f, -208f, () =>
        {
            LocalPlayerAccount.SignOut();
            guestAccepted = false;
            ShowAccount();
        });
        AccountButton(frame, "CLOSE", 105f, -208f, () =>
        {
            passwordInput.text = "";
            accountPanel.SetActive(false);
        });
        accountPanel.SetActive(false);
        RefreshAccountButtons();
        if (LocalPlayerAccount.ActiveId == null)
            ShowAccount();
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

    private void SubmitAccount(bool register)
    {
        bool success = LocalPlayerAccount.Enter(usernameInput.text, passwordInput.text, register, out string message);
        passwordInput.text = "";
        accountMessage.text = message;
        accountMessage.color = success ? new Color32(139, 239, 178, 255) : new Color32(255, 196, 141, 255);
        RefreshAccountButtons();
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
        if (isTransitioning || LocalPlayerAccount.ActiveId == null) return;
        LocalPlayerAccount.SignOut();
        guestAccepted = false;
        if (accountPanel != null) accountPanel.SetActive(false);
        RefreshAccountButtons();
    }

    private void BuildExitConfirmation(RectTransform layer)
    {
        RectTransform overlay = CreateRect(layer, "Exit Confirmation", Vector2.zero, Vector2.zero, Vector2.zero);
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        overlay.gameObject.AddComponent<Image>().color = new Color32(10, 7, 24, 215);
        exitPanel = overlay.gameObject;
        RectTransform frame = CreateRect(overlay, "Exit Frame", new Vector2(0.5f, 0.5f),
            Vector2.zero, new Vector2(640f, 290f));
        frame.gameObject.AddComponent<Image>().color = new Color32(31, 19, 55, 255);
        exitMessage = TextAt(frame, "EXIT GAME?", 0f, 55f, 570f, 80f, 34);
        cancelExitButton = AccountButton(frame, "CANCEL", -120f, -65f, () =>
        {
            exitPanel.SetActive(false);
            exitButton.Select();
        });
        AccountButton(frame, "EXIT GAME", 120f, -65f, ConfirmExit);
        exitPanel.SetActive(false);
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
    private static RectTransform CreateRect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text TextAt(Transform parent, string value, float x, float y, float width, float height, int size)
    {
        var text = CreateRect(parent, "Text", new Vector2(0.5f, 0.5f),
            new Vector2(x, y), new Vector2(width, height)).gameObject.AddComponent<TextMeshProUGUI>();
        text.text = LunaLocalization.Translate(value);
        text.fontSize = size;
        text.color = new Color32(255, 225, 170, 255);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return text;
    }

    private static TMP_InputField CreateInput(Transform parent, string label, float y, bool password)
    {
        RectTransform rect = CreateRect(parent, label, new Vector2(0.5f, 0.5f), new Vector2(0f, y), new Vector2(630f, 60f));
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color32(15, 11, 32, 255);
        var input = rect.gameObject.AddComponent<TMP_InputField>();
        input.targetGraphic = image;
        input.textViewport = CreateRect(rect, "Input Viewport", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(586f, 52f));
        input.textViewport.gameObject.AddComponent<RectMask2D>();
        var text = TextAt(input.textViewport, "", 0f, 0f, 586f, 52f, 28);
        text.alignment = TextAlignmentOptions.MidlineLeft;
        text.richText = false;
        input.textComponent = text;
        var placeholder = TextAt(input.textViewport, label, 0f, 0f, 586f, 52f, 24);
        placeholder.alignment = TextAlignmentOptions.MidlineLeft;
        placeholder.alpha = 0.6f;
        input.placeholder = placeholder;
        input.contentType = password ? TMP_InputField.ContentType.Password : TMP_InputField.ContentType.Standard;
        input.characterLimit = password ? 128 : 24;
        return input;
    }

    private static Button AccountButton(Transform parent, string label, float x, float y, UnityEngine.Events.UnityAction action) =>
        CreateButton(CreateRect(parent, label, new Vector2(0.5f, 0.5f), new Vector2(x, y), new Vector2(190f, 58f)), label, action);

    private static Button CreateButton(RectTransform rect, string label, UnityEngine.Events.UnityAction action)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = new Color32(112, 58, 130, 255);
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        TextAt(rect, label, 0f, 0f, rect.sizeDelta.x, rect.sizeDelta.y, 23);
        return button;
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
