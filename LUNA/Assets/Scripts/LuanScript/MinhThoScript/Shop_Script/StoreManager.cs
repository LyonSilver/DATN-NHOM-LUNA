using UnityEngine;

public enum PurchaseResult
{
    Success,
    InvalidCard,
    InventoryFull,
    NotEnoughMoney,
    NotEnoughGem,
    NotEnoughMoneyAndGem,
    EventClosed,
    SaveFailed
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

    public PurchaseResult BuyCard(CardData card) => BuyCard(card, System.DateTime.UtcNow);

    internal PurchaseResult BuyCard(CardData card, System.DateTime utc)
    {
        ResolveReferences();

        if (card == null || !card.IsOfficialCard)
            return PurchaseResult.InvalidCard;

        if (!LegendarySale.CanBuy(card, utc))
            return PurchaseResult.EventClosed;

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

        int coinCost = card.purchaseType == PurchaseType.Gem ? 0 : card.moneyCost;
        int gemCost = card.purchaseType == PurchaseType.Money ? 0 : card.gemCost;
        PurchaseResult transactionFailure = PurchaseResult.SaveFailed;
        bool committed = _SaveSystem.TryCommitTransaction(save =>
        {
            if (!currencyManager.TrySpend(save, coinCost, gemCost))
            {
                transactionFailure = save.coin < coinCost && save.gem < gemCost
                    ? PurchaseResult.NotEnoughMoneyAndGem
                    : save.coin < coinCost
                        ? PurchaseResult.NotEnoughMoney
                        : PurchaseResult.NotEnoughGem;
                return false;
            }

            if (cardInventory.AddCard(card, persist: false)) return true;
            transactionFailure = PurchaseResult.InventoryFull;
            return false;
        });
        return committed ? PurchaseResult.Success : transactionFailure;
    }
}
