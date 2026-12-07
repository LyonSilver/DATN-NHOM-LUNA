using System.Collections.Generic;
using UnityEngine;

public class EquippedDeckManager : MonoBehaviour
{
    public static EquippedDeckManager Instance
    {
        get;
        private set;
    }

    public const int MaxEquippedCards = 10;
    private List<CardData> starterDeck;

    [Header("Equipped Cards")]
    [SerializeField]
    private List<CardData> equippedCards =
        new List<CardData>();

    public int EquippedCount => equippedCards.Count;

    // =====================================
    // SINGLETON
    // =====================================

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        starterDeck = new List<CardData>(equippedCards);
        _SaveSystem.ProfileChanged += RestoreDeck;
        RestoreDeck();

        DontDestroyOnLoad(gameObject);
    }

    // =====================================
    // EQUIP CARD
    // =====================================

    public bool EquipCard(CardData card)
    {
        if (card == null || !card.IsOfficialCard || CardInventory.Instance == null ||
            CardInventory.Instance.GetCardQuantity(card) <= 0)
            return false;

        if (IsEquipped(card))
            return false;

        if (equippedCards.Count >= MaxEquippedCards)
        {
            Debug.LogWarning(
                "Da trang bi toi da 10 Card!"
            );

            return false;
        }

        equippedCards.Add(card);
        SaveDeck();

        Debug.Log(
            $"EQUIP: {card.cardName} | " +
            $"{EquippedCount}/{MaxEquippedCards}"
        );

        return true;
    }

    // =====================================
    // UNEQUIP CARD
    // =====================================

    public bool UnequipCard(CardData card)
    {
        if (card == null)
            return false;

        if (!equippedCards.Remove(card))
            return false;

        SaveDeck();

        Debug.Log(
            $"UNEQUIP: {card.cardName} | " +
            $"{EquippedCount}/{MaxEquippedCards}"
        );

        return true;
    }

    // =====================================
    // CHECK EQUIPPED
    // =====================================

    public bool IsEquipped(CardData card)
    {
        return card != null &&
               equippedCards.Contains(card);
    }

    // =====================================
    // GET EQUIPPED DECK
    // =====================================

    public List<CardData> GetEquippedCards()
    {
        return new List<CardData>(equippedCards);
    }

    private void RestoreDeck()
    {
        _SaveData save = _SaveSystem.Load();
        equippedCards = new List<CardData>(starterDeck);
        if (!save.hasEquippedDeck || save.equippedCardIds == null)
            return;

        equippedCards = ReadSavedDeck(save);
    }

    public static List<CardData> ReadSavedDeck(_SaveData save)
    {
        var deck = new List<CardData>(MaxEquippedCards);
        if (!save.hasEquippedDeck || save.equippedCardIds == null)
            return deck;

        CardDatabase database = Resources.Load<CardDatabase>("OfficialCardDatabase");
        if (database == null)
            return deck;

        foreach (string id in save.equippedCardIds)
        {
            CardData card = database.GetById(id);
            if (card != null && card.IsOfficialCard && !deck.Contains(card))
                deck.Add(card);
            if (deck.Count >= MaxEquippedCards) break;
        }
        return deck;
    }

    private void SaveDeck()
    {
        _SaveData save = _SaveSystem.Load();
        save.hasEquippedDeck = true;
        save.equippedCardIds = equippedCards
            .FindAll(card => card != null && card.IsOfficialCard)
            .ConvertAll(card => card.cardID);
        _SaveSystem.Save();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            _SaveSystem.ProfileChanged -= RestoreDeck;
            Instance = null;
        }
    }
}
