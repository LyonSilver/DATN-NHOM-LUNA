using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

[DisallowMultipleComponent]
public sealed class WardrobeSceneController : MonoBehaviour
{
    [SerializeField] private Sprite background;
    [SerializeField] private Sprite character;
    [SerializeField] private Button backButton;
    [SerializeField] private Button closeButton;

    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

    private void Awake()
    {
        EnsureInputModule();
        if (transform.Find("Main Character Profile UI") == null)
            BuildMainCharacterProfile();
        BindButtons();
    }

#if UNITY_EDITOR
    public void CreateEditableLayout()
    {
        if (transform.Find("Main Character Profile UI") != null) return;
        EnsureInputModule();
        BuildMainCharacterProfile();
    }
#endif

    private void BindButtons()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(() => SceneManager.LoadScene("ChaosCardLobbyScene"));
        }
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(() => SceneManager.LoadScene("ChaosCardLobbyScene"));
        }
    }

    private void EnsureInputModule()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var root = new GameObject("Main Character Profile EventSystem");
            eventSystem = root.AddComponent<EventSystem>();
        }

        if (Application.isPlaying &&
            eventSystem.GetComponent<StandaloneInputModule>() == null &&
            eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
    }

    private void BuildMainCharacterProfile()
    {
        var canvasObject = new GameObject("Main Character Profile UI", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);

        Canvas canvas = canvasObject.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 20;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920f, 1080f);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
        scaler.matchWidthOrHeight = 0.5f;

        RectTransform backgroundRect = Rect(canvas.transform, "Profile Background", Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero);
        Image backgroundImage = backgroundRect.gameObject.AddComponent<Image>();
        backgroundImage.sprite = background;
        backgroundImage.color = background != null ? Color.white : new Color32(17, 12, 32, 255);
        backgroundImage.preserveAspect = true;
        backgroundImage.raycastTarget = false;

        RectTransform overlay = Rect(canvas.transform, "Profile Overlay", Vector2.zero, Vector2.one,
            Vector2.zero, Vector2.zero);
        Image shade = overlay.gameObject.AddComponent<Image>();
        shade.color = new Color32(8, 7, 24, 184);
        shade.raycastTarget = true;

        RectTransform frame = Rect(overlay, "Main Character Frame", Center, Center, Vector2.zero,
            new Vector2(1080f, 720f));
        Image frameImage = frame.gameObject.AddComponent<Image>();
        frameImage.color = new Color32(29, 21, 54, 250);
        frameImage.type = Image.Type.Simple;
        frameImage.raycastTarget = true;
        var border = frame.gameObject.AddComponent<Outline>();
        border.effectColor = new Color32(246, 190, 79, 255);
        border.effectDistance = new Vector2(4f, -4f);
        var shadow = frame.gameObject.AddComponent<Shadow>();
        shadow.effectColor = new Color(0f, 0f, 0f, 0.55f);
        shadow.effectDistance = new Vector2(0f, -14f);

        Text(frame, "YOUR MAIN CHARACTER", new Vector2(0.5f, 1f), new Vector2(0f, -62f),
            new Vector2(900f, 64f), 42f, new Color32(255, 226, 165, 255), FontStyles.Bold);
        Text(frame, "The same hero travels with you across every island.", new Vector2(0.5f, 1f),
            new Vector2(0f, -118f), new Vector2(900f, 40f), 23f, new Color32(221, 214, 235, 255), FontStyles.Normal);

        RectTransform portraitFrame = Rect(frame, "Main Character Portrait Frame", new Vector2(0f, 0.5f),
            new Vector2(260f, -8f), new Vector2(320f, 460f));
        Image portraitBacking = portraitFrame.gameObject.AddComponent<Image>();
        portraitBacking.color = new Color32(14, 14, 34, 235);
        var portraitBorder = portraitFrame.gameObject.AddComponent<Outline>();
        portraitBorder.effectColor = new Color32(127, 106, 213, 255);
        portraitBorder.effectDistance = new Vector2(2f, -2f);

        RectTransform portraitRect = Rect(portraitFrame, "Main Character Preview", Center, Center,
            Vector2.zero, new Vector2(292f, 430f));
        Image portrait = portraitRect.gameObject.AddComponent<Image>();
        portrait.sprite = character;
        portrait.preserveAspect = true;
        portrait.raycastTarget = false;
        portrait.enabled = character != null;

        RectTransform info = Rect(frame, "Main Character Information", new Vector2(1f, 0.5f),
            new Vector2(-255f, -8f), new Vector2(490f, 460f));
        Text(info, "LUNA'S CHAMPION", new Vector2(0.5f, 1f), new Vector2(0f, -36f),
            new Vector2(470f, 54f), 31f, new Color32(255, 216, 126, 255), FontStyles.Bold);
        Text(info, "ONE HERO  ·  SIX ISLANDS", new Vector2(0.5f, 1f), new Vector2(0f, -88f),
            new Vector2(470f, 40f), 21f, new Color32(160, 204, 255, 255), FontStyles.Bold);
        Text(info, "Your MainCharacter is the fixed player in every battle.\n\nNo purchases or appearance changes are required.\nBuild your strategy with cards, skills and upgrades.",
            new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(460f, 205f), 24f,
            new Color32(239, 235, 246, 255), FontStyles.Normal);

        backButton = CreateButton(frame, "Back to Lobby", "BACK TO LOBBY", new Vector2(0.5f, 0f),
            new Vector2(0f, 58f), new Vector2(360f, 74f));

        closeButton = CreateButton(frame, "Close Profile", "×", new Vector2(1f, 1f),
            new Vector2(-42f, -42f), new Vector2(60f, 60f));
    }

    private static RectTransform Rect(Transform parent, string name, Vector2 anchorMin, Vector2 anchorMax,
        Vector2 anchoredPosition, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = anchorMin;
        rect.anchorMax = anchorMax;
        rect.anchoredPosition = anchoredPosition;
        rect.sizeDelta = size;
        return rect;
    }

    private static RectTransform Rect(Transform parent, string name, Vector2 anchor,
        Vector2 anchoredPosition, Vector2 size)
    {
        return Rect(parent, name, anchor, anchor, anchoredPosition, size);
    }

    private static TMP_Text Text(Transform parent, string content, Vector2 anchor, Vector2 position,
        Vector2 size, float fontSize, Color color, FontStyles style)
    {
        RectTransform rect = Rect(parent, "Label", anchor, anchor, position, size);
        TMP_Text text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.text = content;
        text.fontSize = fontSize;
        text.enableAutoSizing = true;
        text.fontSizeMin = 15f;
        text.fontSizeMax = fontSize;
        text.fontStyle = style;
        text.color = color;
        text.alignment = TextAlignmentOptions.Center;
        text.textWrappingMode = TextWrappingModes.Normal;
        text.raycastTarget = false;
        return text;
    }

    private static Button CreateButton(Transform parent, string name, string caption, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        RectTransform rect = Rect(parent, name, anchor, anchor, position, size);
        Image image = rect.gameObject.AddComponent<Image>();
        image.color = new Color32(73, 40, 112, 255);
        image.raycastTarget = true;
        var outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color32(246, 190, 79, 255);
        outline.effectDistance = new Vector2(2f, -2f);
        Button button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.transition = Selectable.Transition.ColorTint;
        ColorBlock colors = button.colors;
        colors.normalColor = Color.white;
        colors.highlightedColor = new Color(1f, 0.87f, 0.57f, 1f);
        colors.pressedColor = new Color(0.76f, 0.64f, 0.91f, 1f);
        colors.selectedColor = colors.highlightedColor;
        button.colors = colors;
        Text(rect, caption, Center, Vector2.zero, size - new Vector2(24f, 16f), 25f,
            new Color32(255, 241, 209, 255), FontStyles.Bold);
        return button;
    }
}
