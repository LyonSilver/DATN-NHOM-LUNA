using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CardInventoryEntry
{
    public CardData card;
    public int quantity;

    public CardInventoryEntry(CardData card, int quantity)
    {
        this.card = card;
        this.quantity = quantity;
    }
}

public class CardInventory : MonoBehaviour
{
    private List<CardInventoryEntry> starterCards;
    public static CardInventory Instance
    {
        get;
        private set;
    }

    [Header("Owned Cards")]
    [SerializeField]
    private List<CardInventoryEntry> cards =
        new List<CardInventoryEntry>();

    // =====================================
    // SINGLETON
    // =====================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this);
            return;
        }

        Instance = this;
        starterCards = cards.FindAll(entry => entry != null)
            .ConvertAll(entry => new CardInventoryEntry(entry.card, entry.quantity));
        _SaveSystem.ProfileChanged += RestoreInventory;
        RestoreInventory();
    }

    private void RestoreInventory()
    {
        _SaveData save = _SaveSystem.Load();
        cards = starterCards.ConvertAll(entry => new CardInventoryEntry(entry.card, entry.quantity));
        if (!save.hasCardInventory || save.cardInventory == null)
            return;

        CardDatabase database = Resources.Load<CardDatabase>("OfficialCardDatabase");
        if (database == null)
            return;

        cards.Clear();
        foreach (SavedCardStack stack in save.cardInventory)
        {
            if (stack == null || stack.quantity <= 0) continue;
            CardData card = database.GetById(stack.cardId);
            if (card == null || GetCardQuantity(card) > 0) continue;
            int quantity = Mathf.Min(stack.quantity, card.maxQuantity);
            if (quantity > 0) cards.Add(new CardInventoryEntry(card, quantity));
        }
    }

    private void SaveInventory(bool persist)
    {
        _SaveData save = _SaveSystem.Load();
        save.hasCardInventory = true;
        if (save.cardInventory == null) save.cardInventory = new List<SavedCardStack>();
        foreach (CardInventoryEntry entry in cards)
        {
            if (entry?.card == null || !entry.card.IsOfficialCard) continue;
            SavedCardStack stack = save.cardInventory.Find(item => item != null && item.cardId == entry.card.cardID);
            if (stack == null)
            {
                stack = new SavedCardStack { cardId = entry.card.cardID };
                save.cardInventory.Add(stack);
            }
            stack.quantity = entry.quantity;
        }
        if (persist) _SaveSystem.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            _SaveSystem.ProfileChanged -= RestoreInventory;
            Instance = null;
        }
    }

    // =====================================
    // GET ALL CARDS
    // =====================================

    public List<CardInventoryEntry> GetAllCards()
    {
        return cards;
    }

    // =====================================
    // GET CARD QUANTITY
    // =====================================

    public int GetCardQuantity(CardData card)
    {
        if (card == null)
            return 0;

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].card == card)
            {
                return cards[i].quantity;
            }
        }

        return 0;
    }

    // =====================================
    // CHECK CARD LIMIT
    // =====================================

    public bool CanAddCard(CardData card)
    {
        if (card == null)
            return false;

        return GetCardQuantity(card) < card.maxQuantity;
    }

    // =====================================
    // ADD CARD
    // =====================================

    public bool AddCard(CardData card, bool persist = true)
    {
        if (card == null)
        {
            Debug.LogWarning(
                "CardInventory: Không thể thêm Card null."
            );

            return false;
        }

        if (!CanAddCard(card))
        {
            Debug.LogWarning(
                "CardInventory: Không thể thêm Card: " +
                card.cardName
            );

            return false;
        }

        for (int i = 0; i < cards.Count; i++)
        {
            if (cards[i].card == card)
            {
                cards[i].quantity++;
                SaveInventory(persist);

                Debug.Log(
                    "CardInventory: Đã thêm " +
                    card.cardName +
                    " | Quantity: " +
                    cards[i].quantity
                );

                return true;
            }
        }

        cards.Add(new CardInventoryEntry(card, 1));
        SaveInventory(persist);

        Debug.Log(
            "CardInventory: Đã thêm Card mới: " +
            card.cardName +
            " | Quantity: 1"
        );

        return true;
    }
}
