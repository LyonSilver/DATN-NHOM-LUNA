using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;
using UnityEngine.Serialization;

public class ShopScreen : MonoBehaviour
{
    [Header("Event Gacha")]
    [SerializeField, Min(1)] private int singlePullGem = 10;
    [SerializeField, Min(1)] private int tenPullGem = 90;
    [SerializeField, Range(0f, 100f)] private float summonPercent = 5f;
    [SerializeField] private Vector4 standardLevelWeights = new Vector4(50f, 40f, 25f, 15f);
    private GameObject gachaPanel;
    private TMP_Text gachaResult;
    private TMP_Text gachaBalance;
    private CanvasGroup gachaReveal;
    private Button singlePullButton;
    private Button tenPullButton;
    private bool pulling;
    private string lastGachaRewards;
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
    private bool started;

    // =====================================================
    // INITIALIZATION
    // =====================================================

    private void Start()
    {
        ResolveReferences();
        CreateGachaUI();
        ConfigureLevelButtons();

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

    private void CreateGachaUI()
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        if (canvas == null) return;
        RectTransform entry = CreateGachaRect(transform, "Gacha Event", new Vector2(1f, 1f),
            new Vector2(-145f, -149f), new Vector2(230f, 48f));
        CreateGachaButton(entry, "EVENT GACHA", () =>
        {
            gachaPanel.transform.SetAsLastSibling();
            gachaPanel.SetActive(true);
            RefreshGachaBalance();
        });

        RectTransform overlay = CreateGachaRect(canvas.transform, "Gacha Overlay", Center,
            Vector2.zero, Vector2.zero);
        gachaPanel = overlay.gameObject;
        overlay.anchorMin = Vector2.zero;
        overlay.anchorMax = Vector2.one;
        overlay.offsetMin = overlay.offsetMax = Vector2.zero;
        overlay.gameObject.AddComponent<Image>().color = new Color32(8, 7, 20, 198);
        RectTransform gachaFrame = CreateGachaRect(overlay, "Event Frame", Center, Vector2.zero, new Vector2(940f, 655f));
        var frameImage = gachaFrame.gameObject.AddComponent<Image>();
        frameImage.color = new Color32(29, 19, 49, 255);
        var outline = gachaFrame.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color32(234, 175, 69, 255);
        outline.effectDistance = new Vector2(4f, -4f);

        TMP_Text title = CreateGachaText(gachaFrame, "METAL SUMMON EVENT", new Vector2(0f, 268f),
            new Vector2(820f, 57f), 40);
        title.fontStyle = FontStyles.Bold;
        gachaBalance = CreateGachaText(gachaFrame, "", new Vector2(0f, 214f), new Vector2(820f, 40f), 28);
        gachaBalance.color = new Color32(144, 218, 255, 255);
        RectTransform oddsPlate = CreateGachaRect(gachaFrame, "Drop Rates", Center,
            new Vector2(-263f, 11f), new Vector2(294f, 350f));
        oddsPlate.gameObject.AddComponent<Image>().color = new Color32(20, 15, 38, 255);
        CreateGachaText(oddsPlate, "DROP RATES", new Vector2(0f, 143f), new Vector2(260f, 38f), 24);
        CreateGachaText(oddsPlate, GetGachaOdds(), new Vector2(0f, -14f), new Vector2(256f, 254f), 21);

        RectTransform resultPlate = CreateGachaRect(gachaFrame, "Rewards", Center,
            new Vector2(154f, 11f), new Vector2(512f, 350f));
        resultPlate.gameObject.AddComponent<Image>().color = new Color32(15, 12, 32, 255);
        gachaReveal = resultPlate.gameObject.AddComponent<CanvasGroup>();
        gachaResult = CreateGachaText(resultPlate, "Choose a pull to reveal your cards.",
            Vector2.zero, new Vector2(472f, 320f), 27);
        gachaResult.enableAutoSizing = true;
        gachaResult.fontSizeMin = 18;
        gachaResult.fontSizeMax = 27;
        singlePullButton = CreateGachaButton(CreateGachaRect(gachaFrame, "Pull One", Center,
            new Vector2(-264f, -242f), new Vector2(245f, 68f)), $"x1 · {singlePullGem} Gem", () => StartGachaPull(1));
        tenPullButton = CreateGachaButton(CreateGachaRect(gachaFrame, "Pull Ten", Center,
            new Vector2(0f, -242f), new Vector2(245f, 68f)), $"x10 · {tenPullGem} Gem", () => StartGachaPull(10));
        CreateGachaButton(CreateGachaRect(gachaFrame, "Close Event", Center,
            new Vector2(264f, -242f), new Vector2(245f, 68f)), "CLOSE", () => gachaPanel.SetActive(false));
        gachaPanel.SetActive(false);
    }

    private void RefreshGachaBalance()
    {
        if (gachaBalance != null)
            gachaBalance.text = currencyManager == null ? "Gem —" : $"{currencyManager.GetGem():N0} Gem";
    }

    private static Vector2 Center => new Vector2(0.5f, 0.5f);

    private static RectTransform CreateGachaRect(Transform parent, string label, Vector2 anchor,
        Vector2 position, Vector2 size)
    {
        var item = new GameObject(label, typeof(RectTransform));
        var rect = (RectTransform)item.transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static TMP_Text CreateGachaText(Transform parent, string label, Vector2 position, Vector2 size, int fontSize)
    {
        RectTransform rect = CreateGachaRect(parent, "Label", Center, position, size);
        var labelText = rect.gameObject.AddComponent<TextMeshProUGUI>();
        labelText.text = label;
        labelText.fontSize = fontSize;
        labelText.alignment = TextAlignmentOptions.Center;
        labelText.color = new Color32(255, 227, 163, 255);
        labelText.raycastTarget = false;
        return labelText;
    }

    private static Button CreateGachaButton(RectTransform rect, string label, UnityAction callback)
    {
        var image = rect.gameObject.AddComponent<Image>();
        image.color = Color.white;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        ColorBlock colors = button.colors;
        colors.normalColor = new Color32(99, 49, 119, 255);
        colors.highlightedColor = new Color32(146, 83, 156, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(74, 33, 91, 255);
        colors.disabledColor = new Color32(61, 50, 67, 255);
        button.colors = colors;
        button.onClick.AddListener(callback);
        var outline = rect.gameObject.AddComponent<Outline>();
        outline.effectColor = new Color32(211, 144, 58, 255);
        outline.effectDistance = new Vector2(2f, -2f);
        CreateGachaText(rect, label, Vector2.zero, rect.sizeDelta, rect.sizeDelta.y >= 60f ? 27 : 21);
        return button;
    }

    private string GetGachaOdds()
    {
        float total = 0f;
        for (int level = 0; level < 4; level++) total += Mathf.Max(0f, standardLevelWeights[level]);
        string odds = $"Metal summons: {summonPercent:0.##}%\n";
        for (int level = 0; level < 4; level++)
        {
            float percent = total > 0f ? (100f - summonPercent) * Mathf.Max(0f, standardLevelWeights[level]) / total
                : (100f - summonPercent) / 4f;
            odds += $"Standard Lv. {level + 1}: {percent:0.##}%\n";
        }
        return odds + "\nCards at ownership limit convert to 50 Coin.";
    }

    private void StartGachaPull(int count)
    {
        if (pulling) return;
        ResolveReferences();
        int cost = Mathf.Max(1, count == 1 ? singlePullGem : tenPullGem);
        if (cardInventory == null || currencyManager == null || cardDatabase == null)
        {
            gachaResult.text = "Event unavailable.";
            return;
        }

        if (!currencyManager.HasEnoughGem(cost))
        {
            gachaResult.text = $"Not enough Gem.\n{cost} Gem required, {currencyManager.GetGem()} available.";
            return;
        }

        var pool = new List<CardData>[5];
        for (int i = 0; i < pool.Length; i++) pool[i] = new List<CardData>();
        foreach (CardData card in cardDatabase.GetStoreCards())
            if (card != null && card.IsOfficialCard)
                pool[card.element == CardElement.Metal ? 4 : Mathf.Clamp(card.level - 1, 0, 3)].Add(card);
        foreach (List<CardData> group in pool)
            if (group.Count == 0)
            {
                gachaResult.text = "Event catalog is incomplete.";
                return;
            }

        pulling = true;
        singlePullButton.interactable = tenPullButton.interactable = false;
        var lines = new System.Text.StringBuilder();
        int duplicateCoins = 0;
        for (int i = 0; i < count; i++)
        {
            bool summon = summonPercent >= 100f || Random.value * 100f < summonPercent;
            int group = summon ? 4 : RollStandardLevel();
            CardData prize = pool[group][Random.Range(0, pool[group].Count)];
            if (cardInventory.CanAddCard(prize) && cardInventory.AddCard(prize, persist: false))
                lines.AppendLine(prize.cardName);
            else
            {
                duplicateCoins += 50;
                lines.AppendLine(prize.cardName + "  →  50 Coin");
            }
        }

        _SaveData save = _SaveSystem.Load();
        save.gem -= cost;
        save.coin = (int)System.Math.Min(int.MaxValue, (long)save.coin + duplicateCoins);
        save.gachaPulls = (int)System.Math.Min(int.MaxValue, (long)save.gachaPulls + count);
        _SaveSystem.Save();
        UpdateCurrency();
        RefreshGachaBalance();
        RefreshItems();
        lastGachaRewards = lines.ToString();
        StartCoroutine(RevealGacha());
    }

    private int RollStandardLevel()
    {
        float total = 0f;
        for (int i = 0; i < 4; i++) total += Mathf.Max(0f, standardLevelWeights[i]);
        if (total <= 0f) return Random.Range(0, 4);
        float roll = Random.value * total;
        int fallback = 0;
        for (int i = 0; i < 4; i++)
        {
            float weight = Mathf.Max(0f, standardLevelWeights[i]);
            if (weight <= 0f) continue;
            fallback = i;
            roll -= weight;
            if (roll < 0f) return i;
        }
        return fallback;
    }

    private System.Collections.IEnumerator RevealGacha()
    {
        gachaResult.text = "Opening cards…";
        yield return new WaitForSecondsRealtime(0.4f);
        gachaResult.text = lastGachaRewards;
        for (float elapsed = 0f; elapsed < 0.25f; elapsed += Time.unscaledDeltaTime)
        {
            gachaReveal.alpha = Mathf.SmoothStep(0f, 1f, elapsed / 0.25f);
            yield return null;
        }
        gachaReveal.alpha = 1f;
        singlePullButton.interactable = tenPullButton.interactable = true;
        pulling = false;
    }

    private void OnDisable()
    {
        if (gachaPanel != null) gachaPanel.SetActive(false);
        if (pulling)
        {
            StopAllCoroutines();
            gachaResult.text = lastGachaRewards;
            gachaReveal.alpha = 1f;
            pulling = false;
            singlePullButton.interactable = tenPullButton.interactable = true;
        }
    }

    private void OnDestroy()
    {
        if (gachaPanel != null) Destroy(gachaPanel);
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
        button.onClick.AddListener(action);
    }

    // =====================================================
    // FILTER
    // =====================================================

    public void SelectElement(CardElement element)
    {
        if (element == currentElement)
            return;

        currentElement = element;
        currentLevel = 0;

        RefreshButtonColors();
        Rebuild();
    }

    public void SelectLevel(int level)
    {
        level = Mathf.Clamp(level, 0, 4);

        if (level == currentLevel)
            return;

        currentLevel = level;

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

            if (card.element != currentElement)
                continue;

            if (currentLevel > 0 &&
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

        if (result == PurchaseResult.Success)
        {
            Debug.Log(
                "MUA THÀNH CÔNG: " + card.cardName
            );
        }
        else
        {
            Debug.LogWarning(
                "MUA THẤT BẠI: " + card.cardName +
                " | Kết quả: " + result
            );
        }

        UpdateCurrency();
        RefreshItems();
    }
}
