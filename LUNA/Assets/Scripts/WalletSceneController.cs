using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class WalletSceneController : MonoBehaviour
{
    [SerializeField] private Sprite hall;
    [SerializeField] private Sprite coinIcon;
    [SerializeField] private Sprite gemIcon;
    [SerializeField] private Sprite wineButton;
    [SerializeField] private Sprite goldButton;

    private static readonly Color Gold = new Color32(255, 218, 145, 255);
    private static readonly Color Cream = new Color32(249, 236, 226, 255);
    private static readonly Color Violet = new Color32(73, 48, 94, 255);
    private static readonly Color Ink = new Color32(30, 20, 43, 255);
    private static readonly Color Muted = new Color32(207, 187, 221, 255);
    private static readonly Color Jade = new Color32(151, 231, 192, 255);

    private static bool openedFromLobby;
    private bool returnToLobby;
    private static bool openOnGemTab;
    private bool buyGems;
    private int selected = -1;
    private string selectedAccountPath;
    private string actionFeedback;

    [SerializeField] private RectTransform offersPanel;
    [SerializeField] private TMP_Text coinBalance;
    [SerializeField] private TMP_Text gemBalance;
    [SerializeField] private TMP_Text profile;
    [SerializeField] private TMP_Text subtitle;
    [SerializeField] private TMP_Text summaryTitle;
    [SerializeField] private TMP_Text summaryCost;
    [SerializeField] private TMP_Text summaryReward;
    [SerializeField] private TMP_Text summaryAfter;
    [SerializeField] private TMP_Text feedback;
    [SerializeField] private TMP_Text history;
    [SerializeField] private TMP_Text actionLabel;
    [SerializeField] private Button backButton;
    [SerializeField] private Button exchangeButton;
    [SerializeField] private Button buyButton;
    [SerializeField] private Button clearButton;
    [SerializeField] private Button actionButton;
    [SerializeField] private Image exchangeTab;
    [SerializeField] private Image buyTab;
    private readonly List<Image> offerCards = new List<Image>();

    public static void Open(bool gemTab)
    {
        openedFromLobby = SceneManager.GetActiveScene().name == "ChaosCardLobbyScene";
        openOnGemTab = gemTab;
        SceneManager.LoadScene("Wallet");
    }

    private void Start()
    {
        EnsureInputSystem();
        BindBoardActions();
        returnToLobby = openedFromLobby;
        openedFromLobby = false;
        if (returnToLobby && backButton != null)
        {
            var label = backButton.GetComponentInChildren<TMP_Text>(true);
            if (label != null) label.text = LunaLocalization.Translate("Back to Lobby");
        }
        _SaveSystem.ProfileChanged += ProfileChanged;
        SelectMode(openOnGemTab);
        openOnGemTab = false;
    }

#if UNITY_EDITOR
    public void CreateEditableLayout()
    {
        EnsureInputSystem();
        if (transform.Find("Wallet Canvas") == null)
            Build();
    }
#endif

    private void EnsureInputSystem()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var events = new GameObject("Wallet Event System", typeof(EventSystem));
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
            backButton.onClick.AddListener(Back);
        }
        if (exchangeButton != null)
        {
            exchangeButton.onClick.AddListener(() => SelectMode(false));
        }
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(() => SelectMode(true));
        }
        if (clearButton != null)
        {
            clearButton.onClick.AddListener(() => SelectOffer(-1));
        }
        if (actionButton != null)
        {
            actionButton.onClick.AddListener(Confirm);
        }
    }

    private void OnDestroy()
    {
        _SaveSystem.ProfileChanged -= ProfileChanged;
    }

    private void Update()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) Back();
    }

    private void Back() => SceneManager.LoadScene(returnToLobby ? "ChaosCardLobbyScene" : "shop");

    private void ProfileChanged() => SelectMode(buyGems);

    private void Build()
    {
        var canvasObject = new GameObject("Wallet Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler canvas = canvasObject.GetComponent<CanvasScaler>();
        canvas.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        canvas.referenceResolution = new Vector2(1920, 1080);
        canvas.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        EnsureInputSystem();

        RectTransform backdrop = Rect(canvasObject.transform, "Treasury Backdrop", Vector2.zero, Vector2.zero);
        Stretch(backdrop);
        ImageOf(backdrop, null, Ink);
        RectTransform art = Rect(backdrop, "Treasury Art", Vector2.zero, Vector2.zero);
        Stretch(art);
        ImageOf(art, hall, new Color32(119, 98, 132, 255));
        if (hall != null)
        {
            var fitter = art.gameObject.AddComponent<AspectRatioFitter>();
            fitter.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            fitter.aspectRatio = hall.rect.width / hall.rect.height;
        }

        RectTransform root = Rect(canvasObject.transform, "Treasury", Vector2.zero, new Vector2(1740, 970));
        backButton = MakeButton(root, "Back to Shop", "Back to Shop", new Vector2(-730, 430), new Vector2(242, 68), wineButton, Back);
        Label(root, "Treasury", new Vector2(0, 430), new Vector2(580, 83), 67, Gold).fontStyle = FontStyles.Bold;
        profile = Label(root, "", new Vector2(0, 370), new Vector2(830, 35), 27, Cream);
        RectTransform wallet = Plate(root, "Wallet Balance", new Vector2(680, 429), new Vector2(332, 73));
        coinBalance = Balance(wallet, coinIcon, new Vector2(-77, 0));
        gemBalance = Balance(wallet, gemIcon, new Vector2(87, 0));

        RectTransform left = Plate(root, "Offers", new Vector2(-418, -36), new Vector2(892, 706));
        exchangeButton = MakeButton(left, "Exchange Coins", "Exchange Coins", new Vector2(-211, 293),
            new Vector2(394, 70), null, () => SelectMode(false));
        buyButton = MakeButton(left, "Buy Gems", "Buy Gems", new Vector2(211, 293), new Vector2(394, 70),
            null, () => SelectMode(true));
        exchangeTab = (Image)exchangeButton.targetGraphic;
        buyTab = (Image)buyButton.targetGraphic;
        subtitle = Label(left, "", new Vector2(0, 221), new Vector2(810, 61), 27, Muted, true);
        offersPanel = Rect(left, "Offer Cards", new Vector2(0, -71), new Vector2(815, 460));
        CreateOfferTemplate();

        RectTransform review = Plate(root, "Order Review", new Vector2(453, -36), new Vector2(822, 706));
        Label(review, "Order summary", new Vector2(-31, 288), new Vector2(669, 52), 38, Gold, true).fontStyle = FontStyles.Bold;
        Icon(review, "Summary Gem", gemIcon, new Vector2(310, 289), new Vector2(55, 58));
        summaryTitle = Label(review, "", new Vector2(-1, 190), new Vector2(726, 66), 48, Cream, true);
        summaryTitle.fontStyle = FontStyles.Bold;
        RectTransform amount = Plate(review, "Order Amounts", new Vector2(0, 44), new Vector2(731, 179));
        summaryCost = Label(amount, "", new Vector2(0, 48), new Vector2(648, 43), 31, Cream, true);
        summaryReward = Label(amount, "", Vector2.zero, new Vector2(648, 43), 32, Gold, true);
        summaryAfter = Label(amount, "", new Vector2(0, -53), new Vector2(648, 42), 24, Muted, true);
        feedback = Label(review, "", new Vector2(0, -123), new Vector2(709, 81), 28, Muted, true);
        feedback.textWrappingMode = TextWrappingModes.Normal;

        clearButton = MakeButton(review, "Cancel Wallet Offer", "Clear selection", new Vector2(-187, -265), new Vector2(304, 82),
            wineButton, () => SelectOffer(-1));
        actionButton = MakeButton(review, "Confirm Wallet Order", "", new Vector2(183, -265), new Vector2(333, 82),
            goldButton, Confirm);
        actionLabel = Label(actionButton.transform, "", Vector2.zero, new Vector2(286, 60), 29,
            new Color32(45, 23, 21, 255));
        actionLabel.fontStyle = FontStyles.Bold;

        RectTransform activity = Plate(root, "Wallet Activity", new Vector2(0, -441), new Vector2(1737, 82));
        Label(activity, "Recent activity", new Vector2(-654, 0), new Vector2(319, 47), 30, Gold, true).fontStyle = FontStyles.Bold;
        history = Label(activity, "", new Vector2(185, 0), new Vector2(1279, 46), 25, Cream, true);
    }

    [SerializeField] private Button offerTemplate;
    [SerializeField] private float offerSpacing = 150;

    private void CreateOfferTemplate()
    {
        offerTemplate = MakeButton(offersPanel, "Wallet Offer Template", "",
            new Vector2(0, 146), new Vector2(810, 129), null, () => {});
        var root = offerTemplate.transform;
        Icon(root, "Offer Currency", coinIcon, new Vector2(-324, 0), new Vector2(79, 79));
        var title = Label(root, "Offer", new Vector2(-41, 23), new Vector2(432, 47), 35, Cream, true);
        title.fontStyle = FontStyles.Bold;
        title.name = "Title";
        Label(root, "100 Coin", new Vector2(-41, -23), new Vector2(432, 40), 28, Gold, true).name = "Amount";
        Label(root, "Price", new Vector2(262, 0), new Vector2(230, 50), 25, Cream).name = "Price";
        offerTemplate.gameObject.SetActive(false);
    }

    private void SelectMode(bool gems)
    {
        offerTemplate.gameObject.SetActive(false);
        buyGems = gems;
        selected = -1;
        actionFeedback = null;
        foreach (Image offer in offerCards)
        {
            offer.gameObject.SetActive(false);
            Destroy(offer.gameObject);
        }
        offerCards.Clear();
        exchangeTab.color = gems ? Violet : new Color32(124, 73, 124, 255);
        buyTab.color = gems ? new Color32(124, 73, 124, 255) : Violet;
        subtitle.text = gems
            ? WalletStore.IsSimulationAvailable ? "TEST MODE   ·   No real money will be charged." : "Gem purchases are currently unavailable."
            : $"Exchange rate   ·   1 Gem = {GameEconomy.CoinsPerGem} Coin";
        IReadOnlyList<WalletOffer> offers = gems ? WalletStore.GemPacks : WalletStore.Exchanges;
        for (int index = 0; index < offers.Count; index++)
        {
            WalletOffer offer = offers[index];
            int item = index;
            Button option = Instantiate(offerTemplate, offersPanel);
            option.name = "Wallet Offer " + (index + 1);
            ((RectTransform)option.transform).anchoredPosition += Vector2.down * (index * offerSpacing);
            option.onClick.AddListener(() => SelectOffer(item));
            offerCards.Add((Image)option.targetGraphic);
            option.transform.Find("Offer Currency").GetComponent<Image>().sprite = gems ? gemIcon : coinIcon;
            option.transform.Find("Title").GetComponent<TMP_Text>().text = offer.Name;
            option.transform.Find("Amount").GetComponent<TMP_Text>().text =
                gems ? $"{offer.Gems:N0} Gems" : $"{offer.Coins:N0} Coin";
            string price = gems ? WalletStore.IsSimulationAvailable ? offer.PricePreview + "  ·  TEST" : "Unavailable"
                : $"{offer.Gems:N0} Gems";
            option.transform.Find("Price").GetComponent<TMP_Text>().text = price;
            option.gameObject.SetActive(true);
        }
        Refresh();
    }

    private void SelectOffer(int index)
    {
        selected = index;
        selectedAccountPath = _SaveSystem.FilePath;
        actionFeedback = null;
        Refresh();
    }

    private void Refresh()
    {
        _SaveData save = _SaveSystem.Load();
        CurrencyManager.InitializeWallet(save);
        LunaLocalization.SetPersonalText(profile, LocalPlayerAccount.ActiveName ?? LunaLocalization.Translate("Guest"));
        coinBalance.text = save.coin.ToString("N0");
        gemBalance.text = save.gem.ToString("N0");
        for (int index = 0; index < offerCards.Count; index++)
            offerCards[index].color = index == selected ? new Color32(123, 79, 121, 255) : Violet;

        WalletReceipt latest = save.walletReceipts.Count > 0 ? save.walletReceipts[0] : null;
        history.text = latest == null ? "No wallet transactions yet."
            : latest.simulated ? $"Test purchase  ·  +{latest.gemDelta:N0} Gems  ·  No payment"
            : $"Gem exchange  ·  {latest.gemDelta:N0} Gems  ·  +{latest.coinDelta:N0} Coin";
        actionLabel.text = buyGems
            ? WalletStore.IsSimulationAvailable ? "Simulate Purchase" : "Unavailable"
            : "Confirm Exchange";
        actionButton.interactable = false;
        feedback.color = actionFeedback == null ? Muted : Jade;
        if (selected < 0)
        {
            summaryTitle.text = "Select an offer";
            summaryCost.text = "Cost  —";
            summaryReward.text = "Receive  —";
            summaryAfter.text = "";
            feedback.text = actionFeedback ?? (buyGems && !WalletStore.IsSimulationAvailable
                ? "Payments are unavailable in this build." : "Review the cost and amount before confirming.");
            return;
        }

        WalletOffer offer = (buyGems ? WalletStore.GemPacks : WalletStore.Exchanges)[selected];
        string blocked = WalletStore.Availability(buyGems, selected, save);
        summaryTitle.text = offer.Name;
        summaryCost.text = buyGems ? WalletStore.IsSimulationAvailable ? $"Test price  {offer.PricePreview}" : "Price unavailable"
            : $"Spend  {offer.Gems:N0} Gems";
        summaryReward.text = buyGems
            ? $"Receive  {offer.Gems:N0} {(WalletStore.IsSimulationAvailable ? "test Gems" : "Gems")}"
            : $"Receive  {offer.Coins:N0} Coin";
        summaryAfter.text = blocked != null ? "" : buyGems ? $"Gem balance after  {save.gem + offer.Gems:N0}"
            : $"After exchange  {save.gem - offer.Gems:N0} Gems  /  {save.coin + offer.Coins:N0} Coin";
        feedback.text = actionFeedback ?? blocked ?? (buyGems ? "Simulation only. No card or payment details are collected." : "");
        actionButton.interactable = blocked == null;
    }

    private void Confirm()
    {
        if (selected < 0) return;
        bool success = WalletStore.TryComplete(buyGems, selected, selectedAccountPath, out actionFeedback);
        if (success) selected = -1;
        Refresh();
        if (!success) feedback.color = new Color32(255, 177, 177, 255);
    }

    private static TMP_Text Balance(Transform parent, Sprite icon, Vector2 position)
    {
        RectTransform group = Rect(parent, "Balance", position, new Vector2(152, 53));
        Icon(group, "Currency", icon, new Vector2(-55, 0), new Vector2(33, 33));
        return Label(group, "", new Vector2(19, 0), new Vector2(105, 42), 27, Cream, true);
    }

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

    private static Image ImageOf(RectTransform rect, Sprite sprite, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        return image;
    }

    private static void Icon(Transform parent, string name, Sprite sprite, Vector2 position, Vector2 size)
    {
        ImageOf(Rect(parent, name, position, size), sprite, Color.white).preserveAspect = true;
    }

    private static RectTransform Plate(Transform parent, string name, Vector2 position, Vector2 size)
    {
        RectTransform rect = Rect(parent, name, position, size);
        ImageOf(rect, null, new Color32(123, 86, 132, 255));
        ImageOf(Rect(rect, "Inset", Vector2.zero, size - new Vector2(4, 4)), null, Ink);
        return rect;
    }

    private static TMP_Text Label(Transform parent, string text, Vector2 position, Vector2 size, int fontSize,
        Color color, bool left = false)
    {
        var label = Rect(parent, "Label", position, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.color = color;
        label.alignment = left ? TextAlignmentOptions.MidlineLeft : TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSize = label.fontSizeMax = fontSize;
        label.fontSizeMin = fontSize * 0.68f;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.raycastTarget = false;
        return label;
    }

    private static Button MakeButton(Transform parent, string name, string caption, Vector2 position, Vector2 size,
        Sprite sprite, UnityEngine.Events.UnityAction click)
    {
        RectTransform rect = Rect(parent, name, position, size);
        Image image = ImageOf(rect, sprite, sprite == null ? Violet : Color.white);
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        button.onClick.AddListener(click);
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color32(255, 226, 196, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(202, 167, 145, 255);
        colors.disabledColor = new Color32(135, 115, 144, 255);
        button.colors = colors;
        if (!string.IsNullOrEmpty(caption))
            Label(rect, caption, Vector2.zero, size * 0.86f, 28, Cream).fontStyle = FontStyles.Bold;
        return button;
    }
}
