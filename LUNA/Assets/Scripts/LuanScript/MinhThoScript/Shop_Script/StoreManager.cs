using UnityEngine;

public enum PurchaseResult
{
    Success,
    InvalidCard,
    InventoryFull,
    NotEnoughMoney,
    NotEnoughGem,
    NotEnoughMoneyAndGem
}

public class StoreManager : MonoBehaviour
{
    [Header("Managers")]
    [SerializeField] private CurrencyManager currencyManager;
    [SerializeField] private CardInventory cardInventory;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Start()
    {
        ResolveReferences();
    }

    // =====================================
    // RESOLVE REFERENCES
    // =====================================

    private void ResolveReferences()
    {
        currencyManager = CurrencyManager.Instance;
        cardInventory = CardInventory.Instance;
    }

    // =====================================
    // BUY CARD
    // =====================================

    public PurchaseResult BuyCard(CardData card)
    {
        ResolveReferences();

        if (card == null || !card.IsOfficialCard)
            return PurchaseResult.InvalidCard;

        if (currencyManager == null ||
            cardInventory == null)
        {
            Debug.LogError(
                "StoreManager: Không tìm thấy Manager!"
            );

            return PurchaseResult.InvalidCard;
        }

        if (!cardInventory.CanAddCard(card))
        {
            return PurchaseResult.InventoryFull;
        }

        switch (card.purchaseType)
        {
            case PurchaseType.Money:

                if (!currencyManager.HasEnoughMoney(
                    card.moneyCost))
                {
                    return PurchaseResult.NotEnoughMoney;
                }

                break;

            case PurchaseType.Gem:

                if (!currencyManager.HasEnoughGem(
                    card.gemCost))
                {
                    return PurchaseResult.NotEnoughGem;
                }

                break;

            case PurchaseType.MoneyAndGem:

                bool enoughMoney =
                    currencyManager.HasEnoughMoney(
                        card.moneyCost);

                bool enoughGem =
                    currencyManager.HasEnoughGem(
                        card.gemCost);

                if (!enoughMoney && !enoughGem)
                {
                    return PurchaseResult.NotEnoughMoneyAndGem;
                }

                if (!enoughMoney)
                {
                    return PurchaseResult.NotEnoughMoney;
                }

                if (!enoughGem)
                {
                    return PurchaseResult.NotEnoughGem;
                }

                break;
            default:
                return PurchaseResult.InvalidCard;
        }

        if (!cardInventory.AddCard(card, persist: false))
        {
            return PurchaseResult.InventoryFull;
        }

        _SaveData save = _SaveSystem.Load();
        if (card.purchaseType != PurchaseType.Gem)
            save.coin -= card.moneyCost;
        if (card.purchaseType != PurchaseType.Money)
            save.gem -= card.gemCost;
        _SaveSystem.Save();
        return PurchaseResult.Success;
    }
}
