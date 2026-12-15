using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryScreen : MonoBehaviour
{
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

    [Header("Equip Card")]
    [SerializeField] private Button equipButton;
    [SerializeField] private TMP_Text equipButtonText;
    [SerializeField] private TMP_Text equippedCountText;

    private CardElement currentElement = CardElement.None;
    private CardData selectedCard;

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
    }

    private void Start()
    {
        started = true;

        ResolveReferences();

        RefreshInventory();
    }

    private void OnEnable()
    {
        // Chờ các Manager khởi tạo hoàn tất.
        if (!started)
            return;

        ResolveReferences();

        RefreshInventory();
    }

    private void OnDestroy()
    {
        if (equipButton != null)
        {
            equipButton.onClick.RemoveListener(
                ToggleEquipCard
            );
        }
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

        CardData firstCard = null;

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

            InventoryCardItem item =
                Instantiate(cardPrefab, content);

            item.Setup(
                entry.card,
                entry.quantity,
                this
            );

            if (firstCard == null)
            {
                firstCard = entry.card;
            }

            if (entry.card == selectedCard)
            {
                selectedVisible = true;
            }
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
            SelectCard(firstCard);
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
            elementText.text = card.element.ToString();
        }

        if (tierText != null)
        {
            tierText.text = "LEVEL " + card.level;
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

            statsText.text =
                $"Damage: {card.baseDamage}\n" +
                $"Shield: {card.shieldValue}\n" +
                $"Heal: {card.healValue}\n" +
                $"Status: {card.statusEffect}\n" +
                $"Duration: {card.statusDuration}\n" +
                $"Owned: {owned}";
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
                $"EQUIPPED {equippedCount}/" +
                $"{EquippedDeckManager.MaxEquippedCards}";
        }

        // Thay đổi chữ trên Button.
        if (equipButtonText != null)
        {
            equipButtonText.text =
                isEquipped ? "UNEQUIP" : "EQUIP";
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
