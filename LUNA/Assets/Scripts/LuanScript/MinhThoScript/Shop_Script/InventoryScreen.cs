using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryScreen : MonoBehaviour
{
    private enum InventorySortMode
    {
        Rarity,
        ManaCost,
        Name,
        Copies
    }

    [Header("Inventory")]
    [SerializeField] private CardInventory cardInventory;
    [SerializeField] private int maxCapacity = 250;

    [Header("Card List")]
    [SerializeField] private InventoryCardItem cardPrefab;
    [SerializeField] private Transform content;
    [SerializeField] private TMP_Text capacityText;

    [Header("Card Detail")]
    [SerializeField] private GameObject detailPanel;
    [SerializeField] private Image artworkImage;
    [SerializeField] private TMP_Text cardNameText;
    [SerializeField] private TMP_Text elementText;
    [SerializeField] private TMP_Text tierText;
    [SerializeField] private TMP_Text descriptionText;
    [SerializeField] private TMP_Text statsText;

    [Header("Element Buttons")]
    [SerializeField] private Button metalButton;
    [SerializeField] private Button woodButton;
    [SerializeField] private Button waterButton;
    [SerializeField] private Button fireButton;
    [SerializeField] private Button earthButton;

    [Header("Sort Cards")]
    [SerializeField] private Button sortButton;
    [SerializeField] private TMP_Text sortButtonText;

    [Header("Equip Card")]
    [SerializeField] private Button equipButton;
    [SerializeField] private TMP_Text equipButtonText;
    [SerializeField] private TMP_Text equippedCountText;

    private CardElement currentElement = CardElement.None;
    private CardData selectedCard;
    private InventorySortMode sortMode = InventorySortMode.Rarity;

    private bool started;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Awake()
    {
        if (metalButton != null)
            metalButton.onClick.AddListener(
                () => FilterElement(CardElement.Metal));

        if (woodButton != null)
            woodButton.onClick.AddListener(
                () => FilterElement(CardElement.Wood));

        if (waterButton != null)
            waterButton.onClick.AddListener(
                () => FilterElement(CardElement.Water));

        if (fireButton != null)
            fireButton.onClick.AddListener(
                () => FilterElement(CardElement.Fire));

        if (earthButton != null)
            earthButton.onClick.AddListener(
                () => FilterElement(CardElement.Earth));

        if (equipButton != null)
            equipButton.onClick.AddListener(ToggleEquipCard);

        if (sortButton != null)
            sortButton.onClick.AddListener(CycleSortMode);

        RefreshSortLabel();
    }

    private void Start()
    {
        started = true;

        ResolveReferences();

        RefreshInventory();
    }

    private void OnEnable()
    {
        LunaLocalization.LanguageChanged += RefreshLocalizedUi;
        RefreshLocalizedUi();

        // Chờ các Manager khởi tạo hoàn tất.
        if (!started)
            return;

        ResolveReferences();

        RefreshInventory();
    }

    private void OnDisable()
    {
        LunaLocalization.LanguageChanged -= RefreshLocalizedUi;
    }

    private void OnDestroy()
    {
        if (equipButton != null)
        {
            equipButton.onClick.RemoveListener(
                ToggleEquipCard
            );
        }

        if (sortButton != null)
            sortButton.onClick.RemoveListener(CycleSortMode);
    }

    // =====================================
    // RESOLVE REFERENCES
    // =====================================

    private void ResolveReferences()
    {
        // Ưu tiên Inventory được giữ trong DontDestroyOnLoad.
        if (CardInventory.Instance != null)
        {
            cardInventory = CardInventory.Instance;
            return;
        }

        // Tìm lại Inventory nếu mất Reference.
        if (cardInventory == null)
        {
            cardInventory =
                FindFirstObjectByType<CardInventory>();
        }
    }

    // =====================================
    // REFRESH INVENTORY
    // =====================================

    public void RefreshInventory()
    {
        if (!started)
            return;

        ResolveReferences();

        if (cardInventory == null)
        {
            Debug.LogWarning(
                "InventoryScreen: Không tìm thấy CardInventory!",
                this
            );

            return;
        }

        if (cardPrefab == null || content == null)
        {
            Debug.LogWarning(
                "InventoryScreen: Thiếu CardPrefab hoặc Content!",
                this
            );

            return;
        }

        ValidateEquippedCards();

        ClearContent();

        int totalCards = 0;

        List<CardInventoryEntry> visibleCards = new List<CardInventoryEntry>();

        bool selectedVisible = false;

        foreach (CardInventoryEntry entry
                 in cardInventory.GetAllCards())
        {
            if (entry == null ||
                entry.card == null ||
                entry.quantity <= 0)
            {
                continue;
            }

            totalCards += entry.quantity;

            // Lọc Card theo hệ.
            if (currentElement != CardElement.None &&
                entry.card.element != currentElement)
            {
                continue;
            }

            visibleCards.Add(entry);

            if (entry.card == selectedCard)
            {
                selectedVisible = true;
            }
        }

        visibleCards.Sort(CompareEntries);

        for (int i = 0; i < visibleCards.Count; i++)
        {
            CardInventoryEntry entry = visibleCards[i];
            InventoryCardItem item = Instantiate(cardPrefab, content);
            item.Setup(entry.card, entry.quantity, this);
        }

        // Cập nhật sức chứa Inventory.
        if (capacityText != null)
        {
            capacityText.text =
                $"CAPACITY {totalCards}/{maxCapacity}";
        }

        // Giữ Card đang chọn nếu còn tồn tại.
        if (selectedVisible)
        {
            SelectCard(selectedCard);
        }
        else
        {
            SelectCard(visibleCards.Count > 0 ? visibleCards[0].card : null);
        }
    }

    // =====================================
    // SELECT CARD
    // =====================================

    public void SelectCard(CardData card)
    {
        ResolveReferences();

        selectedCard = card;

        if (detailPanel != null)
        {
            detailPanel.SetActive(card != null);
        }

        RefreshEquipUI();

        if (card == null)
            return;

        if (artworkImage != null)
        {
            artworkImage.sprite = card.artwork;
        }

        if (cardNameText != null)
        {
            cardNameText.text = LunaLocalization.CardName(card);
        }

        if (elementText != null)
        {
            elementText.text = card.element == CardElement.None
                ? (LunaLocalization.IsVietnamese ? "Vô hệ" : "Neutral")
                : LunaLocalization.Translate(card.element.ToString());
        }

        if (tierText != null)
        {
            tierText.text = LunaLocalization.Translate("LEVEL " + card.level);
        }

        if (descriptionText != null)
        {
            descriptionText.text = LunaLocalization.CardDescription(card);
        }

        if (statsText != null)
        {
            int owned = cardInventory != null
                ? cardInventory.GetCardQuantity(card)
                : 0;

            string stats =
                $"Damage: {card.baseDamage}\n" +
                $"Shield: {card.shieldValue}\n" +
                $"Heal: {card.healValue}\n" +
                $"Status: {card.statusEffect}\n" +
                $"Duration: {card.statusDuration}\n" +
                $"Owned: {owned}";
            statsText.text = LunaLocalization.Translate(stats);
        }
    }

    // =====================================
    // EQUIP / UNEQUIP CARD
    // =====================================

    public void ToggleEquipCard()
    {
        ResolveReferences();

        if (selectedCard == null)
        {
            Debug.LogWarning("Chưa chọn Card!");
            return;
        }

        EquippedDeckManager deck =
            EquippedDeckManager.Instance;

        if (deck == null)
        {
            Debug.LogError(
                "Chưa có EquippedDeckManager trong Scene!"
            );

            return;
        }

        // Nếu đã trang bị thì gỡ Card.
        if (deck.IsEquipped(selectedCard))
        {
            deck.UnequipCard(selectedCard);
        }
        else
        {
            // Kiểm tra Inventory.
            if (cardInventory == null)
            {
                Debug.LogWarning(
                    "Không tìm thấy CardInventory!"
                );

                return;
            }

            // Kiểm tra quyền sở hữu Card.
            if (cardInventory.GetCardQuantity(
                selectedCard) <= 0)
            {
                Debug.LogWarning(
                    "Bạn không sở hữu Card này!"
                );

                return;
            }

            // Kiểm tra giới hạn trang bị.
            if (deck.EquippedCount >=
                EquippedDeckManager.MaxEquippedCards)
            {
                Debug.LogWarning(
                    "Đã trang bị tối đa 10 Card!"
                );

                return;
            }

            // Trang bị Card.
            deck.EquipCard(selectedCard);
        }

        RefreshEquipUI();
    }

    // =====================================
    // REFRESH EQUIP UI
    // =====================================

    private void RefreshEquipUI()
    {
        ResolveReferences();

        EquippedDeckManager deck =
            EquippedDeckManager.Instance;

        int equippedCount = deck != null
            ? deck.EquippedCount
            : 0;

        bool isEquipped =
            deck != null &&
            selectedCard != null &&
            deck.IsEquipped(selectedCard);

        bool ownsCard =
            cardInventory != null &&
            selectedCard != null &&
            cardInventory.GetCardQuantity(
                selectedCard) > 0;

        // Hiển thị số lượng Card đã trang bị.
        if (equippedCountText != null)
        {
            equippedCountText.text =
                LunaLocalization.Translate("EQUIPPED") + " " +
                $"{equippedCount}/{EquippedDeckManager.MaxEquippedCards}";
        }

        // Thay đổi chữ trên Button.
        if (equipButtonText != null)
        {
            equipButtonText.text = LunaLocalization.Translate(
                isEquipped ? "UNEQUIP" : "EQUIP");
        }

        // Kiểm tra có được phép Equip không.
        if (equipButton != null)
        {
            equipButton.interactable =
                deck != null &&
                selectedCard != null &&
                (
                    isEquipped ||
                    (
                        ownsCard &&
                        equippedCount <
                        EquippedDeckManager.MaxEquippedCards
                    )
                );
        }
    }

    // =====================================
    // VALIDATE EQUIPPED CARDS
    // =====================================

    private void ValidateEquippedCards()
    {
        EquippedDeckManager deck =
            EquippedDeckManager.Instance;

        if (deck == null || cardInventory == null)
            return;

        // Kiểm tra những Card đã trang bị
        // có còn trong Inventory hay không.
        foreach (CardData card in deck.GetEquippedCards())
        {
            if (card != null &&
                cardInventory.GetCardQuantity(card) <= 0)
            {
                deck.UnequipCard(card);
            }
        }
    }

    // =====================================
    // FILTER ELEMENT
    // =====================================

    public void FilterElement(CardElement element)
    {
        // Nhấn lại cùng hệ để hiện tất cả Card.
        currentElement = currentElement == element
            ? CardElement.None
            : element;

        RefreshInventory();
    }

    public void ShowAllCards()
    {
        currentElement = CardElement.None;

        RefreshInventory();
    }

    public void CycleSortMode()
    {
        sortMode = (InventorySortMode)(((int)sortMode + 1) % 4);
        RefreshSortLabel();
        RefreshInventory();
    }

    private int CompareEntries(CardInventoryEntry left, CardInventoryEntry right)
    {
        if (left == null || left.card == null)
            return right == null || right.card == null ? 0 : 1;
        if (right == null || right.card == null)
            return -1;

        int result;
        switch (sortMode)
        {
            case InventorySortMode.ManaCost:
                result = left.card.cost.CompareTo(right.card.cost);
                if (result == 0)
                    result = right.card.rarity.CompareTo(left.card.rarity);
                break;

            case InventorySortMode.Name:
                result = string.Compare(
                    LunaLocalization.CardName(left.card),
                    LunaLocalization.CardName(right.card),
                    System.StringComparison.CurrentCultureIgnoreCase);
                break;

            case InventorySortMode.Copies:
                result = right.quantity.CompareTo(left.quantity);
                if (result == 0)
                    result = right.card.rarity.CompareTo(left.card.rarity);
                break;

            default:
                result = right.card.rarity.CompareTo(left.card.rarity);
                if (result == 0)
                    result = right.card.level.CompareTo(left.card.level);
                break;
        }

        return result != 0
            ? result
            : string.Compare(
                LunaLocalization.CardName(left.card),
                LunaLocalization.CardName(right.card),
                System.StringComparison.CurrentCultureIgnoreCase);
    }

    private void RefreshSortLabel()
    {
        if (sortButtonText == null)
            return;

        bool vietnamese = LunaLocalization.IsVietnamese;
        string mode;
        switch (sortMode)
        {
            case InventorySortMode.ManaCost:
                mode = vietnamese ? "MANA" : "MANA";
                break;
            case InventorySortMode.Name:
                mode = vietnamese ? "TÊN" : "NAME";
                break;
            case InventorySortMode.Copies:
                mode = vietnamese ? "SỐ LƯỢNG" : "COPIES";
                break;
            default:
                mode = vietnamese ? "ĐỘ HIẾM" : "RARITY";
                break;
        }

        sortButtonText.text = vietnamese
            ? "SẮP XẾP: " + mode
            : "SORT: " + mode;
    }

    private void RefreshLocalizedUi()
    {
        RefreshSortLabel();

        if (started && selectedCard != null)
            SelectCard(selectedCard);
    }

    // =====================================
    // CLEAR CONTENT
    // =====================================

    private void ClearContent()
    {
        if (content == null)
            return;

        for (int i = content.childCount - 1; i >= 0; i--)
        {
            GameObject child =
                content.GetChild(i).gameObject;

            child.SetActive(false);

            Destroy(child);
        }
    }
}
