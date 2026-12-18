using System.Collections.Generic;
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class ShopScreen : MonoBehaviour
{
    [SerializeField] private Button gachaButton;
    [SerializeField] private Button addCoinsButton;
    [SerializeField] private Button addGemsButton;

    public void OpenGacha()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Gacha");
    }

    [Header("Dữ liệu")]
    public CardDatabase cardDatabase;

    [Header("Logic có sẵn trong scene")]
    public StoreManager storeManager;
    public CurrencyManager currencyManager;
    public CardInventory cardInventory;

    [Header("Danh sách thẻ (cuộn ngang)")]
    public ShopCardItem itemPrefab;
    public RectTransform content;
    public ScrollRect scrollRect;

    [Header("Nút lọc hệ (bên trái)")]
    public Button metalButton;
    public Button woodButton;
    public Button waterButton;
    public Button fireButton;
    public Button earthButton;

    [Header("Nút lọc cấp độ")]
    [FormerlySerializedAs("allTierButton")] public Button allLevelButton;
    [FormerlySerializedAs("normalButton")] public Button level1Button;
    [FormerlySerializedAs("highButton")] public Button level2Button;
    [FormerlySerializedAs("extremeButton")] public Button level3Button;
    public Button level4Button;

    [Header("Tiền tệ - Header UI")]
    [SerializeField] private TMP_Text coinValueText;
    [SerializeField] private TMP_Text gemValueText;

    [Header("Màu nút")]
    public Color normalColor = Color.white;
    public Color selectedColor = new Color32(255, 215, 120, 255);

    [Header("Mặc định khi mở Shop")]
    public CardElement startElement = CardElement.Metal;

    private static readonly CardType[] TypeOrder =
    {
        CardType.Attack,
        CardType.Defense,
        CardType.Poison,
        CardType.Heal,
        CardType.Focus,
        CardType.Chaos
    };

    private CardElement currentElement;
    private int currentLevel;
    private TMP_Text saleLabel;
    private TMP_Text saleSchedule;
    private bool legendaryOnly;
    private bool? saleWasOpen;
    private float nextSaleRefresh;
    private bool started;
    private AudioSource interactionAudio;
    private AudioClip interactionClip;
    [SerializeField] private AudioClip openClip;
    [SerializeField] private AudioClip closeClip;
    [SerializeField] private AudioClip hoverClip;
    [SerializeField] private AudioClip purchaseClip;
    [SerializeField] private AudioClip rejectionClip;
    private bool closing;
    private Coroutine balancePulse;
    private Color coinBeforePulse;
    private Color gemBeforePulse;
    private TMP_Text purchaseFeedback;
    private CanvasGroup purchaseFeedbackGroup;
    private Coroutine purchaseFeedbackRoutine;

    // =====================================================
    // INITIALIZATION
    // =====================================================

    private void Start()
    {
        ResolveReferences();
        interactionClip = Resources.Load<AudioClip>("Audio/KenneyRpgAudio/bookFlip2");
        if (interactionClip != null || openClip != null)
        {
            interactionAudio = gameObject.AddComponent<AudioSource>();
            interactionAudio.playOnAwake = false;
            interactionAudio.spatialBlend = 0f;
            FantasyAudioChannelSource.Attach(interactionAudio, FantasyAudioChannelSource.Channel.SFX, 0.4f);
        }
        PlayFeedbackClip(openClip);
        Bind(gachaButton, OpenGacha);
        Bind(addCoinsButton, () => WalletSceneController.Open(false));
        Bind(addGemsButton, () => WalletSceneController.Open(true));
        if (gachaButton != null)
        {
            var labelObject = new GameObject("Summon Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            var rect = (RectTransform)labelObject.transform;
            rect.SetParent(gachaButton.transform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.offsetMin = new Vector2(18, 0);
            rect.offsetMax = new Vector2(-18, 0);
            var label = labelObject.GetComponent<TextMeshProUGUI>();
            label.text = "SUMMON CARDS";
            label.fontStyle = FontStyles.Bold;
            label.alignment = TextAlignmentOptions.Center;
            label.fontSize = 23;
            label.color = new Color32(255, 233, 197, 255);
            label.textWrappingMode = TextWrappingModes.NoWrap;
            label.raycastTarget = false;
        }
        ConfigureLevelButtons();
        ConfigureLegendaryEvent();
        BuildPurchaseFeedback();

        Bind(metalButton,
            () => SelectElement(CardElement.Metal));

        Bind(woodButton,
            () => SelectElement(CardElement.Wood));

        Bind(waterButton,
            () => SelectElement(CardElement.Water));

        Bind(fireButton,
            () => SelectElement(CardElement.Fire));

        Bind(earthButton,
            () => SelectElement(CardElement.Earth));

        Bind(allLevelButton,
            () => SelectLevel(0));

        Bind(level1Button,
            () => SelectLevel(1));

        Bind(level2Button,
            () => SelectLevel(2));

        Bind(level3Button,
            () => SelectLevel(3));

        Bind(level4Button,
            () => SelectLevel(4));

        currentElement = startElement == CardElement.None
            ? CardElement.Metal
            : startElement;

        started = true;

        ValidateReferences();
        RefreshButtonColors();
        UpdateCurrency();
        Rebuild();
    }

    private void ConfigureLegendaryEvent()
    {
        if (gachaButton == null) return;
        var reference = (RectTransform)gachaButton.transform;
        Button entry = Instantiate(gachaButton, reference.parent);
        entry.name = "Legendary Sale";
        entry.onClick = new Button.ButtonClickedEvent();
        entry.onClick.AddListener(() =>
        {
            legendaryOnly = !legendaryOnly;
            UpdateLegendaryEvent();
            RefreshButtonColors();
            Rebuild();
        });
        var rect = (RectTransform)entry.transform;
        rect.anchoredPosition = reference.anchoredPosition + new Vector2(-299, 0);
        rect.sizeDelta = new Vector2(328, 64);
        saleLabel = entry.GetComponentInChildren<TMP_Text>();
        saleLabel.gameObject.name = "Legendary Sale Label";
        saleSchedule = Instantiate(saleLabel, rect);
        saleSchedule.gameObject.name = "Legendary Sale Schedule";
        FormatSaleLine(saleLabel, 10f, 20f);
        FormatSaleLine(saleSchedule, -10f, 13f);
        UpdateLegendaryEvent();
    }

    private static void FormatSaleLine(TMP_Text label, float y, float fontSize)
    {
        RectTransform rect = label.rectTransform;
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
        rect.pivot = new Vector2(0.5f, 0.5f);
        rect.anchoredPosition = new Vector2(0f, y);
        rect.sizeDelta = new Vector2(242f, 20f);
        label.alignment = TextAlignmentOptions.Center;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.fontSize = label.fontSizeMax = fontSize;
        label.fontSizeMin = 11f;
        label.enableAutoSizing = true;
    }

    private void Update()
    {
        if (saleLabel == null || Time.unscaledTime < nextSaleRefresh) return;
        nextSaleRefresh = Time.unscaledTime + 1f;
        UpdateLegendaryEvent();
    }

    private void UpdateLegendaryEvent()
    {
        var utc = System.DateTime.UtcNow;
        bool open = LegendarySale.IsOpen(utc);
        var remaining = System.TimeSpan.FromSeconds(System.Math.Ceiling(LegendarySale.UntilChange(utc).TotalSeconds));
        string status = open ? "Closes in" : "Opens in";
        string title = legendaryOnly ? "SHOW ALL CARDS" : "LEGENDARY SALE";
        if (saleLabel.text != title)
            saleLabel.text = title;

        string schedule = $"18:00–22:00 ICT  ·  {status} {remaining:hh\\:mm\\:ss}";
        if (saleSchedule.text != schedule)
            saleSchedule.text = schedule;
        saleSchedule.color = open ? new Color32(170, 246, 203, 255) : new Color32(255, 233, 197, 255);
        if (saleWasOpen == open) return;
        saleWasOpen = open;
        RefreshItems();
    }

    private void ConfigureLevelButtons()
    {
        if (level4Button == null && level3Button != null && allLevelButton != null &&
            level1Button != null && level2Button != null)
        {
            var first = allLevelButton.transform as RectTransform;
            var last = level3Button.transform as RectTransform;
            Transform parent = last.parent;
            if (first.parent == parent && level1Button.transform.parent == parent &&
                level2Button.transform.parent == parent)
            {
                level4Button = Instantiate(level3Button, parent);
                level4Button.name = "Filter Level 4";
                level4Button.onClick = new Button.ButtonClickedEvent();
                level4Button.transform.SetSiblingIndex(level3Button.transform.GetSiblingIndex() + 1);
                var layout = parent.GetComponent<LayoutGroup>();
                if (layout == null)
                {
                    float start = first.anchoredPosition.x;
                    float end = last.anchoredPosition.x;
                    float step = Mathf.Abs(end - start) / 4f;
                    Button[] buttons = { allLevelButton, level1Button, level2Button, level3Button, level4Button };
                    for (int i = 0; i < buttons.Length; i++)
                    {
                        var rect = (RectTransform)buttons[i].transform;
                        rect.anchoredPosition = new Vector2(Mathf.Lerp(start, end, i / 4f), rect.anchoredPosition.y);
                        if (step > 1f)
                            rect.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal,
                                Mathf.Min(rect.rect.width, step * 0.88f));
                    }
                }
            }
        }

        SetFilterLabel(allLevelButton, "ALL");
        SetFilterLabel(level1Button, "LV 1");
        SetFilterLabel(level2Button, "LV 2");
        SetFilterLabel(level3Button, "LV 3");
        SetFilterLabel(level4Button, "LV 4");
    }

    private static void SetFilterLabel(Button button, string value)
    {
        if (button == null) return;
        TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
        if (label != null)
        {
            label.text = value;
            return;
        }
        Text legacy = button.GetComponentInChildren<Text>(true);
        if (legacy != null) legacy.text = value;
    }

    private void ResolveReferences()
    {
        currencyManager = CurrencyManager.Instance;
        cardInventory = CardInventory.Instance;

        if (storeManager == null)
        {
            storeManager =
                FindFirstObjectByType<StoreManager>();
        }
    }

    private void OnEnable()
    {
        if (!started)
            return;

        ResolveReferences();

        UpdateCurrency();
        RefreshItems();
    }

    private void ValidateReferences()
    {
        if (currencyManager == null)
            Debug.LogError("ShopScreen: Chưa gán CurrencyManager.", this);

        if (storeManager == null)
            Debug.LogError("ShopScreen: Chưa gán StoreManager.", this);

        if (cardInventory == null)
            Debug.LogError("ShopScreen: Chưa gán CardInventory.", this);

        if (coinValueText == null)
            Debug.LogError("ShopScreen: Chưa gán Coin Value Text.", this);

        if (gemValueText == null)
            Debug.LogError("ShopScreen: Chưa gán Gem Value Text.", this);
    }

    private void Bind(Button button, UnityAction action)
    {
        if (button == null)
            return;

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(() =>
        {
            PlayInteractionFeedback(button.transform);
            action();
        });
    }

    public void PlayInteractionSound()
    {
        if (interactionAudio != null && interactionClip != null)
            interactionAudio.PlayOneShot(interactionClip);
    }

    private void PlayFeedbackClip(AudioClip clip)
    {
        if (interactionAudio != null && clip != null) interactionAudio.PlayOneShot(clip);
    }

    public void PlayCardHover() => PlayFeedbackClip(hoverClip);

    public void CloseShop()
    {
        if (closing) return;
        closing = true;
        if (isActiveAndEnabled) StartCoroutine(CloseToLobby());
        else UnityEngine.SceneManagement.SceneManager.LoadScene("ChaosCardLobbyScene");
    }

    private IEnumerator CloseToLobby()
    {
        PlayFeedbackClip(closeClip);
        if (closeClip != null) yield return new WaitForSecondsRealtime(Mathf.Min(closeClip.length, 0.25f));
        UnityEngine.SceneManagement.SceneManager.LoadScene("ChaosCardLobbyScene");
    }

    private IEnumerator PulseBalance()
    {
        TMP_Text coin = coinValueText;
        TMP_Text gem = gemValueText;
        Color highlight = new Color32(255, 225, 128, 255);
        coinBeforePulse = coin != null ? coin.color : Color.white;
        gemBeforePulse = gem != null ? gem.color : Color.white;
        for (float t = 0f; t < 0.35f; t += Time.unscaledDeltaTime)
        {
            float blend = Mathf.Sin(t / 0.35f * Mathf.PI);
            if (coin != null) coin.color = Color.Lerp(coinBeforePulse, highlight, blend);
            if (gem != null) gem.color = Color.Lerp(gemBeforePulse, highlight, blend);
            yield return null;
        }
        RestoreBalanceColor();
    }

    private void RestoreBalanceColor()
    {
        if (coinValueText != null) coinValueText.color = coinBeforePulse;
        if (gemValueText != null) gemValueText.color = gemBeforePulse;
        balancePulse = null;
    }

    private void BuildPurchaseFeedback()
    {
        Canvas canvas = content != null ? content.GetComponentInParent<Canvas>() : null;
        if (canvas == null && coinValueText != null) canvas = coinValueText.GetComponentInParent<Canvas>();
        if (canvas == null) return;

        var toast = new GameObject("Shop Purchase Feedback", typeof(RectTransform), typeof(Image), typeof(CanvasGroup));
        RectTransform rect = toast.GetComponent<RectTransform>();
        rect.SetParent(canvas.transform, false);
        rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
        rect.pivot = new Vector2(0.5f, 1f);
        rect.anchoredPosition = new Vector2(0f, -150f);
        rect.sizeDelta = new Vector2(680f, 58f);

        Image panel = toast.GetComponent<Image>();
        panel.color = new Color32(37, 19, 61, 244);
        panel.raycastTarget = false;
        Outline outline = toast.AddComponent<Outline>();
        outline.effectColor = new Color32(255, 197, 89, 230);
        outline.effectDistance = new Vector2(2f, -2f);
        outline.useGraphicAlpha = true;

        purchaseFeedbackGroup = toast.GetComponent<CanvasGroup>();
        purchaseFeedbackGroup.alpha = 0f;
        purchaseFeedbackGroup.interactable = false;
        purchaseFeedbackGroup.blocksRaycasts = false;

        var labelObject = new GameObject("Feedback Text", typeof(RectTransform), typeof(TextMeshProUGUI));
        RectTransform labelRect = labelObject.GetComponent<RectTransform>();
        labelRect.SetParent(rect, false);
        labelRect.anchorMin = Vector2.zero;
        labelRect.anchorMax = Vector2.one;
        labelRect.offsetMin = new Vector2(18f, 4f);
        labelRect.offsetMax = new Vector2(-18f, -4f);
        purchaseFeedback = labelObject.GetComponent<TextMeshProUGUI>();
        purchaseFeedback.font = coinValueText != null ? coinValueText.font : TMP_Settings.defaultFontAsset;
        purchaseFeedback.fontSize = 22f;
        purchaseFeedback.fontSizeMin = 17f;
        purchaseFeedback.fontSizeMax = 22f;
        purchaseFeedback.enableAutoSizing = true;
        purchaseFeedback.alignment = TextAlignmentOptions.Center;
        purchaseFeedback.textWrappingMode = TextWrappingModes.NoWrap;
        purchaseFeedback.raycastTarget = false;
        purchaseFeedback.color = new Color32(255, 236, 194, 255);
    }

    private void ShowPurchaseFeedback(PurchaseResult result)
    {
        if (purchaseFeedback == null || purchaseFeedbackGroup == null) return;
        string message = result switch
        {
            PurchaseResult.Success => "Added to Collection",
            PurchaseResult.NotEnoughMoney => "Not enough Coins.",
            PurchaseResult.NotEnoughGem => "Not enough Gems.",
            PurchaseResult.NotEnoughMoneyAndGem => "Not enough Coins.",
            PurchaseResult.InventoryFull => "Card inventory is full.",
            PurchaseResult.EventClosed => "This sale has ended.",
            PurchaseResult.SaveFailed => "Could not save the purchase. No currency was spent; try again.",
            _ => "Purchase unavailable."
        };
        purchaseFeedback.text = LunaLocalization.Translate(message);
        purchaseFeedback.color = result == PurchaseResult.Success
            ? new Color32(255, 236, 194, 255)
            : new Color32(255, 174, 164, 255);
        purchaseFeedbackGroup.alpha = 1f;
        if (purchaseFeedbackRoutine != null) StopCoroutine(purchaseFeedbackRoutine);
        purchaseFeedbackRoutine = StartCoroutine(HidePurchaseFeedback());
    }

    private IEnumerator HidePurchaseFeedback()
    {
        yield return new WaitForSecondsRealtime(1.8f);
        for (float t = 0f; t < 0.22f; t += Time.unscaledDeltaTime)
        {
            if (purchaseFeedbackGroup == null) yield break;
            purchaseFeedbackGroup.alpha = 1f - Mathf.Clamp01(t / 0.22f);
            yield return null;
        }
        if (purchaseFeedbackGroup != null) purchaseFeedbackGroup.alpha = 0f;
        purchaseFeedbackRoutine = null;
    }

    private void OnDisable()
    {
        if (balancePulse != null)
        {
            StopCoroutine(balancePulse);
            RestoreBalanceColor();
        }
        if (purchaseFeedbackRoutine != null)
        {
            StopCoroutine(purchaseFeedbackRoutine);
            purchaseFeedbackRoutine = null;
        }
    }

    public void PlayInteractionFeedback(Transform target)
    {
        PlayInteractionSound();
        if (target != null && isActiveAndEnabled)
            StartCoroutine(PulseShopControl(target));
    }

    private static IEnumerator PulseShopControl(Transform target)
    {
        if (target == null) yield break;
        Vector3 original = target.localScale;
        const float duration = 0.12f;
        for (float t = 0f; t < duration; t += Time.unscaledDeltaTime)
        {
            if (target == null) yield break;
            float phase = Mathf.Clamp01(t / duration);
            float punch = 1f + 0.075f * Mathf.Sin(phase * Mathf.PI);
            target.localScale = original * punch;
            yield return null;
        }
        if (target != null) target.localScale = original;
    }

    // =====================================================
    // FILTER
    // =====================================================

    public void SelectElement(CardElement element)
    {
        if (element == currentElement && !legendaryOnly)
            return;

        currentElement = element;
        legendaryOnly = false;
        currentLevel = 0;

        RefreshButtonColors();
        Rebuild();
    }

    public void SelectLevel(int level)
    {
        level = Mathf.Clamp(level, 0, 4);

        if (level == currentLevel && !legendaryOnly)
            return;

        currentLevel = level;
        legendaryOnly = false;

        RefreshButtonColors();
        Rebuild();
    }

    private void RefreshButtonColors()
    {
        SetButtonColor(metalButton, currentElement == CardElement.Metal);
        SetButtonColor(woodButton, currentElement == CardElement.Wood);
        SetButtonColor(waterButton, currentElement == CardElement.Water);
        SetButtonColor(fireButton, currentElement == CardElement.Fire);
        SetButtonColor(earthButton, currentElement == CardElement.Earth);

        SetButtonColor(allLevelButton, currentLevel == 0);
        SetButtonColor(level1Button, currentLevel == 1);
        SetButtonColor(level2Button, currentLevel == 2);
        SetButtonColor(level3Button, currentLevel == 3);
        SetButtonColor(level4Button, currentLevel == 4);
    }

    private void SetButtonColor(Button button, bool selected)
    {
        if (button == null || button.targetGraphic == null)
            return;

        button.targetGraphic.color =
            selected ? selectedColor : normalColor;
    }

    // =====================================================
    // CARD LIST
    // =====================================================

    private void Rebuild()
    {
        if (cardDatabase == null ||
            itemPrefab == null ||
            content == null)
        {
            Debug.LogError(
                "ShopScreen: Thiếu CardDatabase, ItemPrefab hoặc Content.",
                this
            );

            return;
        }

        ClearContent();

        List<CardData> list = new List<CardData>();

        foreach (CardData card in cardDatabase.GetStoreCards())
        {
            if (card == null || !card.IsOfficialCard)
                continue;

            if (legendaryOnly ? card.rarity != CardRarity.Legendary : card.element != currentElement)
                continue;

            if (!legendaryOnly && currentLevel > 0 &&
                card.level != currentLevel)
                continue;
            list.Add(card);
        }

        list.Sort(CompareCards);

        foreach (CardData card in list)
        {
            ShopCardItem item = Instantiate(itemPrefab, content);
            item.Setup(card, this, GetOwned(card));
        }

        LayoutRebuilder.ForceRebuildLayoutImmediate(content);

        if (scrollRect != null)
            scrollRect.horizontalNormalizedPosition = 0f;

        Debug.Log(
            "ShopScreen: Hệ " +
            ElementRules.GetNameVN(currentElement) +
            " | Level " +
            (currentLevel == 0 ? "All" : currentLevel.ToString()) +
            " | " + list.Count + " Cards."
        );
    }

    private void ClearContent()
    {
        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child = content.GetChild(i).gameObject;

            child.SetActive(false);
            Destroy(child);
        }
    }

    private int CompareCards(CardData a, CardData b)
    {
        int byTier = a.level.CompareTo(b.level);

        if (byTier != 0)
            return byTier;

        return TypeIndex(a.cardType).CompareTo(TypeIndex(b.cardType));
    }

    private int TypeIndex(CardType type)
    {
        int index = System.Array.IndexOf(TypeOrder, type);

        return index < 0 ? 99 : index;
    }

    private int GetOwned(CardData card)
    {
        return cardInventory != null
            ? cardInventory.GetCardQuantity(card)
            : 0;
    }

    private void RefreshItems()
    {
        if (content == null)
            return;

        foreach (Transform child in content)
        {
            ShopCardItem item = child.GetComponent<ShopCardItem>();

            if (item != null && item.gameObject.activeSelf)
                item.Refresh(GetOwned(item.Card));
        }
    }

    // =====================================================
    // CURRENCY UI
    // =====================================================

    public void UpdateCurrency()
    {
        ResolveReferences();

        if (currencyManager == null)
            return;

        int currentCoin = currencyManager.GetMoney();
        int currentGem = currencyManager.GetGem();

        if (coinValueText != null)
        {
            coinValueText.text =
                currentCoin.ToString("N0");
        }

        if (gemValueText != null)
        {
            gemValueText.text =
                currentGem.ToString("N0");
        }
    }

    // =====================================================
    // BUY CARD
    // =====================================================

    public void OnBuyRequested(CardData card)
    {
        ResolveReferences();

        if (card == null)
        {
            Debug.LogWarning(
                "ShopScreen: Card không hợp lệ."
            );

            return;
        }

        if (storeManager == null)
        {
            Debug.LogError(
                "ShopScreen: Không tìm thấy StoreManager."
            );

            return;
        }

        PurchaseResult result =
            storeManager.BuyCard(card);
        ShowPurchaseFeedback(result);

        if (result == PurchaseResult.Success)
        {
            PlayFeedbackClip(purchaseClip);
            if (balancePulse == null) balancePulse = StartCoroutine(PulseBalance());
            Debug.Log(
                "MUA THÀNH CÔNG: " + card.cardName
            );
        }
        else
        {
            PlayFeedbackClip(rejectionClip);
            Debug.LogWarning(
                "MUA THẤT BẠI: " + card.cardName +
                " | Kết quả: " + result
            );
        }

        UpdateCurrency();
        RefreshItems();
    }
}
