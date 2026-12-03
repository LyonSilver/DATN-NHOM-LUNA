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

        DontDestroyOnLoad(gameObject);
    }

    // =====================================
    // EQUIP CARD
    // =====================================

    public bool EquipCard(CardData card)
    {
        if (card == null)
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

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}