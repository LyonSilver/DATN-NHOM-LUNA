using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class QuestSceneController : MonoBehaviour
{
    [SerializeField] private StageData[] campaignStages;
    [SerializeField] private Sprite hall;
    [SerializeField] private Sprite banner;
    [SerializeField] private Sprite scroll;
    [SerializeField] private Sprite coins;
    [SerializeField] private Sprite gems;
    [SerializeField] private Sprite wineButton;
    [SerializeField] private Sprite goldButton;

    private const string Lobby = "ChaosCardLobbyScene";
    private static readonly Color Gold = new Color32(255, 218, 149, 255);
    private static readonly Color Cream = new Color32(247, 234, 220, 255);
    private static readonly Color Muted = new Color32(203, 186, 218, 255);
    private static readonly Color Jade = new Color32(149, 229, 189, 255);
    private static readonly Color Ink = new Color32(29, 19, 43, 255);
    private static readonly Color Plum = new Color32(57, 40, 76, 255);
    private static readonly Color Border = new Color32(119, 82, 119, 255);

    private IReadOnlyList<Quest> campaign;
    private readonly List<QuestRow> rows = new List<QuestRow>();
    [SerializeField] private RectTransform questRows;
    [SerializeField] private TMP_Text playerLabel;
    [SerializeField] private TMP_Text coinBalance;
    [SerializeField] private TMP_Text gemBalance;
    [SerializeField] private TMP_Text title;
    [SerializeField] private TMP_Text objective;
    [SerializeField] private TMP_Text status;
    [SerializeField] private TMP_Text progressLabel;
    [SerializeField] private TMP_Text rewardCoin;
    [SerializeField] private TMP_Text rewardGem;
    [SerializeField] private TMP_Text feedback;
    [SerializeField] private TMP_Text mainLabel;
    [SerializeField] private TMP_Text sideLabel;
    [SerializeField] private TMP_Text claimLabel;
    [SerializeField] private Image progressFill;
    [SerializeField] private Image mainTabImage;
    [SerializeField] private Image sideTabImage;
    [SerializeField] private Button backButton;
    [SerializeField] private Button mainTabButton;
    [SerializeField] private Button sideTabButton;
    [SerializeField] private Button claimButton;
    [SerializeField] private Button travelButton;
    [SerializeField] private TMP_Text travelLabel;
    private Quest selected;
    private bool side;

    private sealed class QuestRow
    {
        public Quest Quest;
        public Image Background;
        public TMP_Text Status;
        public TMP_Text Count;
    }

    private void Start()
    {
        campaign = QuestLog.Campaign(campaignStages);
        EnsureInputSystem();
        BindBoardActions();
        _SaveSystem.ProfileChanged += OnProfileChanged;
        SelectCategory(false);
    }

#if UNITY_EDITOR
    public void CreateEditableLayout()
    {
        EnsureInputSystem();
        if (transform.Find("Quest Canvas") == null)
            BuildBoard();
    }
#endif

    private void EnsureInputSystem()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var events = new GameObject("Quest Event System", typeof(EventSystem));
            events.transform.SetParent(transform, false);
            eventSystem = events.GetComponent<EventSystem>();
        }

        if (Application.isPlaying &&
            eventSystem.GetComponent<StandaloneInputModule>() == null &&
            eventSystem.GetComponent<InputSystemUIInputModule>() == null)
            eventSystem.gameObject.AddComponent<StandaloneInputModule>();
    }

    private void BindBoardActions()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(BackToLobby);
        }
        if (mainTabButton != null)
        {
            mainTabButton.onClick.AddListener(() => SelectCategory(false));
        }
        if (sideTabButton != null)
        {
            sideTabButton.onClick.AddListener(() => SelectCategory(true));
        }
        if (claimButton != null)
        {
            claimButton.onClick.AddListener(ClaimSelected);
        }
        if (travelButton != null)
        {
            travelButton.onClick.AddListener(Travel);
        }
    }

    private void OnDestroy()
    {
        _SaveSystem.ProfileChanged -= OnProfileChanged;
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true)
            BackToLobby();
    }

    private void OnProfileChanged()
    {
        SelectCategory(side);
    }

    private void BuildBoard()
    {
        var canvasObject = new GameObject("Quest Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        EnsureInputSystem();

        RectTransform backdrop = Rect(canvasObject.transform, "Quest Hall", Vector2.zero, Vector2.zero);
        Stretch(backdrop);
        Graphic(backdrop, null, Ink);
        RectTransform picture = Rect(backdrop, "Hall Art", Vector2.zero, Vector2.zero);
        Stretch(picture);
        Graphic(picture, hall, new Color32(148, 132, 157, 255));
        if (hall != null)
        {
            var aspect = picture.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = hall.rect.width / hall.rect.height;
        }

        RectTransform root = Rect(canvasObject.transform, "Quest Layout", Vector2.zero, new Vector2(1740, 970));
        backButton = ButtonWidget(root, "Back to Lobby", "Back to Lobby", new Vector2(-736, 415), new Vector2(250, 66),
            wineButton, Cream, BackToLobby);
        Icon(root, "Quest Banner", banner, new Vector2(-222, 399), new Vector2(69, 102));
        Text(root, "Quest Journal", new Vector2(11, 420), new Vector2(386, 80), 65, Gold).fontStyle = FontStyles.Bold;
        playerLabel = Text(root, "", new Vector2(20, 356), new Vector2(610, 40), 27, Cream);

        RectTransform wallet = Plate(root, "Wallet", new Vector2(696, 414), new Vector2(332, 72));
        coinBalance = Currency(wallet, coins, new Vector2(-77, 0), "", Gold);
        gemBalance = Currency(wallet, gems, new Vector2(87, 0), "", Cream);

        RectTransform list = Plate(root, "Quest List", new Vector2(-473, -64), new Vector2(780, 758));
        mainTabButton = ButtonWidget(list, "Main Quests", "", new Vector2(-179, 313), new Vector2(344, 76),
            null, Cream, () => SelectCategory(false));
        sideTabButton = ButtonWidget(list, "Side Quests", "", new Vector2(179, 313), new Vector2(344, 76),
            null, Cream, () => SelectCategory(true));
        mainTabImage = (Image)mainTabButton.targetGraphic;
        sideTabImage = (Image)sideTabButton.targetGraphic;
        mainLabel = Text(mainTabButton.transform, "", Vector2.zero, new Vector2(310, 56), 30, Cream);
        sideLabel = Text(sideTabButton.transform, "", Vector2.zero, new Vector2(310, 56), 30, Cream);
        questRows = Rect(list, "Quest Entries", new Vector2(0, -45), new Vector2(732, 620));
        CreateRowTemplate();

        RectTransform details = Plate(root, "Quest Details", new Vector2(398, -64), new Vector2(938, 758));
        Icon(details, "Objective Scroll", scroll, new Vector2(377, 274), new Vector2(104, 142));
        status = Text(details, "", new Vector2(-73, 314), new Vector2(696, 38), 23, Gold, TextAlignmentOptions.MidlineLeft);
        title = Text(details, "", new Vector2(-72, 248), new Vector2(700, 92), 53, Cream, TextAlignmentOptions.MidlineLeft);
        title.fontStyle = FontStyles.Bold;
        objective = Text(details, "", new Vector2(-3, 127), new Vector2(836, 107), 31, Cream, TextAlignmentOptions.TopLeft);
        objective.textWrappingMode = TextWrappingModes.Normal;

        RectTransform track = Plate(details, "Progress", new Vector2(0, 5), new Vector2(838, 93));
        Text(track, "Objective progress", new Vector2(-104, 19), new Vector2(572, 34), 24, Muted, TextAlignmentOptions.MidlineLeft);
        progressLabel = Text(track, "", new Vector2(308, 19), new Vector2(159, 34), 25, Cream, TextAlignmentOptions.MidlineRight);
        RectTransform trough = Rect(track, "Progress Track", new Vector2(0, -23), new Vector2(780, 13));
        Graphic(trough, null, Plum);
        progressFill = Graphic(Rect(trough, "Progress Fill", Vector2.zero, Vector2.zero), null, Gold);
        RectTransform handle = progressFill.rectTransform;
        Stretch(handle);

        Text(details, "Rewards", new Vector2(-265, -97), new Vector2(305, 40), 29, Gold, TextAlignmentOptions.MidlineLeft);
        RectTransform rewards = Plate(details, "Rewards", new Vector2(0, -170), new Vector2(838, 77));
        rewardCoin = Currency(rewards, coins, new Vector2(-200, 0), "", Gold, 178);
        rewardGem = Currency(rewards, gems, new Vector2(206, 0), "", Cream, 178);
        feedback = Text(details, "", new Vector2(0, -241), new Vector2(824, 45), 25, Muted, TextAlignmentOptions.MidlineLeft);
        feedback.textWrappingMode = TextWrappingModes.Normal;

        claimButton = ButtonWidget(details, "Claim Reward", "Claim Reward", new Vector2(211, -318), new Vector2(330, 79),
            goldButton, new Color32(43, 21, 20, 255), ClaimSelected);
        claimLabel = claimButton.GetComponentInChildren<TMP_Text>();
        travelButton = ButtonWidget(details, "Quest Destination", "", new Vector2(-213, -318), new Vector2(328, 79),
            wineButton, Cream, Travel);
        travelLabel = Text(travelButton.transform, "", Vector2.zero, new Vector2(264, 50), 27, Cream);
    }

    [SerializeField] private Button rowTemplate;
    [SerializeField] private float rowSpacing = 83;

    private void CreateRowTemplate()
    {
        rowTemplate = ButtonWidget(questRows, "Quest Row Template", "", new Vector2(0, 259),
            new Vector2(708, 73), null, Cream, () => {});
        var root = rowTemplate.transform;
        Icon(root, "Scroll", scroll, new Vector2(-318, 0), new Vector2(33, 43));
        Text(root, "Quest", new Vector2(-82, 11), new Vector2(394, 37), 26, Cream, TextAlignmentOptions.MidlineLeft).name = "Title";
        Text(root, "0 / 1", new Vector2(-155, -18), new Vector2(245, 27), 20, Muted, TextAlignmentOptions.MidlineLeft).name = "Count";
        Text(root, "Status", new Vector2(246, 0), new Vector2(171, 43), 21, Gold, TextAlignmentOptions.MidlineRight).name = "Status";
        rowTemplate.gameObject.SetActive(false);
    }

    private void SelectCategory(bool showSide)
    {
        side = showSide;
        IReadOnlyList<Quest> quests = side ? QuestLog.Side : campaign;
        _SaveData save = _SaveSystem.Load();
        selected = null;
        rowTemplate.gameObject.SetActive(false);
        foreach (QuestRow row in rows)
        {
            row.Background.gameObject.SetActive(false);
            Destroy(row.Background.gameObject);
        }
        rows.Clear();

        for (int index = 0; index < quests.Count; index++)
        {
            Quest quest = quests[index];
            Button button = Instantiate(rowTemplate, questRows);
            button.name = quest.Id;
            ((RectTransform)button.transform).anchoredPosition += Vector2.down * (index * rowSpacing);
            button.onClick.AddListener(() => SelectQuest(quest));
            var background = (Image)button.targetGraphic;
            button.transform.Find("Title").GetComponent<TMP_Text>().text =
                quest.Chapter == null ? quest.Title : $"{quest.Title}  ·  {quest.Chapter}";
            var count = button.transform.Find("Count").GetComponent<TMP_Text>();
            var rowStatus = button.transform.Find("Status").GetComponent<TMP_Text>();
            button.gameObject.SetActive(true);
            rows.Add(new QuestRow { Quest = quest, Background = background, Count = count, Status = rowStatus });

            QuestState questState = quest.State(save);
            if (selected == null || questState == QuestState.Ready && selected.State(save) != QuestState.Ready ||
                questState == QuestState.InProgress && selected.State(save) == QuestState.Claimed)
                selected = quest;
        }
        SelectQuest(selected);
    }

    private void SelectQuest(Quest quest)
    {
        selected = quest;
        feedback.text = "";
        Refresh();
    }

    private void Refresh()
    {
        _SaveData save = _SaveSystem.Load();
        CurrencyManager.InitializeWallet(save);
        LunaLocalization.SetPersonalText(playerLabel, LocalPlayerAccount.ActiveName ?? LunaLocalization.Translate("Guest"));
        coinBalance.text = save.coin.ToString("N0");
        gemBalance.text = save.gem.ToString("N0");
        mainLabel.text = TabTitle("Main Quests", campaign, save);
        sideLabel.text = TabTitle("Side Quests", QuestLog.Side, save);
        mainTabImage.color = side ? Plum : new Color32(111, 65, 105, 255);
        sideTabImage.color = side ? new Color32(111, 65, 105, 255) : Plum;
        foreach (QuestRow row in rows)
        {
            QuestState state = row.Quest.State(save);
            row.Status.text = StatusLabel(state);
            row.Status.color = StatusColor(state);
            row.Count.text = $"{row.Quest.Progress(save)} / {row.Quest.Target}";
            row.Background.color = row.Quest == selected ? new Color32(97, 65, 100, 255) : Plum;
        }

        if (selected == null)
        {
            title.text = "No quests available";
            claimButton.interactable = travelButton.interactable = false;
            return;
        }

        QuestState selectedState = selected.State(save);
        title.text = selected.Title;
        status.text = (side ? "SIDE QUEST" : "MAIN QUEST") + "  ·  " + StatusLabel(selectedState);
        status.color = StatusColor(selectedState);
        objective.text = selected.Objective;
        int progress = selected.Progress(save);
        progressLabel.text = $"{progress} / {selected.Target}";
        progressFill.rectTransform.anchorMax = new Vector2((float)progress / selected.Target, 1);
        progressFill.color = StatusColor(selectedState);
        rewardCoin.text = $"+{selected.Coins:N0} Coin";
        rewardGem.transform.parent.gameObject.SetActive(selected.Gems > 0);
        rewardGem.text = $"+{selected.Gems:N0} Gems";
        travelLabel.text = selected.TravelLabel;
        travelButton.interactable = selectedState == QuestState.InProgress;
        claimButton.interactable = selectedState == QuestState.Ready;
        claimLabel.text = selectedState switch
        {
            QuestState.Ready => "Claim Reward",
            QuestState.Locked => "Locked",
            QuestState.Claimed => "Reward Claimed",
            _ => "Objective Incomplete"
        };
        if (string.IsNullOrWhiteSpace(feedback.text))
        {
            feedback.color = Muted;
            feedback.text = selectedState == QuestState.Locked ? selected.LockReason(save)
                : selectedState == QuestState.Claimed ? "This reward is already in your wallet."
                : selectedState == QuestState.Ready ? "Objective complete. Your reward is ready." : "";
        }
    }

    private static string TabTitle(string category, IReadOnlyList<Quest> quests, _SaveData save)
    {
        int ready = 0;
        foreach (Quest quest in quests)
            if (quest.State(save) == QuestState.Ready) ready++;
        return ready == 0 ? category : $"{category}  ·  {ready} ready";
    }

    private void ClaimSelected()
    {
        if (selected == null) return;
        bool claimed = QuestLog.TryClaim(selected, out string message);
        feedback.color = claimed ? Jade : new Color32(255, 175, 160, 255);
        feedback.text = message;
        Refresh();
    }

    private void Travel()
    {
        if (selected != null && selected.State(_SaveSystem.Load()) == QuestState.InProgress)
            SceneManager.LoadScene(selected.Destination);
    }

    private static void BackToLobby() => SceneManager.LoadScene(Lobby);

    private static string StatusLabel(QuestState state) => state switch
    {
        QuestState.Ready => "Ready to claim",
        QuestState.Claimed => "Claimed",
        QuestState.Locked => "Locked",
        _ => "In progress"
    };

    private static Color StatusColor(QuestState state) => state switch
    {
        QuestState.Ready => Jade,
        QuestState.Locked => Muted,
        _ => Gold
    };

    private static RectTransform Rect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static RectTransform Plate(Transform parent, string name, Vector2 position, Vector2 size)
    {
        RectTransform frame = Rect(parent, name, position, size);
        Graphic(frame, null, Border);
        Graphic(Rect(frame, "Inset", Vector2.zero, size - new Vector2(4, 4)), null, Ink);
        return frame;
    }

    private static Image Graphic(RectTransform rect, Sprite sprite, Color tint)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = tint;
        image.raycastTarget = false;
        return image;
    }

    private static void Icon(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
    {
        if (sprite == null) return;
        Graphic(Rect(parent, name, position, size), sprite, Color.white).preserveAspect = true;
    }

    private static TMP_Text Currency(Transform parent, Sprite sprite, Vector2 position, string value, Color color, int width = 108)
    {
        RectTransform group = Rect(parent, "Currency", position, new Vector2(width + 46, 50));
        Icon(group, "Currency Icon", sprite, new Vector2(-width * 0.5f, 0), new Vector2(36, 36));
        return Text(group, value, new Vector2(20, 0), new Vector2(width, 42), 28, color, TextAlignmentOptions.MidlineLeft);
    }

    private static TMP_Text Text(Transform parent, string value, Vector2 position, Vector2 size, int fontSize, Color color,
        TextAlignmentOptions alignment = TextAlignmentOptions.Center)
    {
        var label = Rect(parent, "Label", position, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = value;
        label.color = color;
        label.alignment = alignment;
        label.fontSize = fontSize;
        label.fontSizeMax = fontSize;
        label.fontSizeMin = fontSize * 0.66f;
        label.enableAutoSizing = true;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private static Button ButtonWidget(Transform parent, string name, string caption, Vector2 position, Vector2 size,
        Sprite sprite, Color textColor, UnityEngine.Events.UnityAction action)
    {
        RectTransform rect = Rect(parent, name, position, size);
        Image image = Graphic(rect, sprite, sprite == null ? Plum : Color.white);
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(action);
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color32(255, 225, 193, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(203, 172, 161, 255);
        colors.disabledColor = new Color32(124, 109, 133, 255);
        button.colors = colors;
        if (!string.IsNullOrEmpty(caption))
            Text(rect, caption, Vector2.zero, size * 0.82f, 27, textColor).fontStyle = FontStyles.Bold;
        return button;
    }
}
