using System.Collections.Generic;
using UnityEngine;

internal static class BattleCardDrop
{
    public static int ChancePercent(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Hard => 5,
        Difficulty.Easy => 1,
        _ => 2
    };

    // Rolls once per victory. Only cards the player can still receive enter the pool.
    public static CardData TryGrant(_SaveData save, Difficulty difficulty, float roll)
    {
        if (roll >= ChancePercent(difficulty) / 100f) return null;
        CardDatabase catalog = Resources.Load<CardDatabase>("OfficialCardDatabase");
        if (catalog == null) return null;

        int maxLevel = difficulty == Difficulty.Hard ? 3 : difficulty == Difficulty.Normal ? 2 : 1;
        var eligible = new List<CardData>();
        foreach (CardData card in catalog.GetStoreCards())
        {
            if (card == null || !card.IsOfficialCard || card.level > maxLevel ||
                card.rarity == CardRarity.Legendary) continue;
            SavedCardStack stack = save.cardInventory.Find(item => item != null && item.cardId == card.cardID);
            if ((stack?.quantity ?? 0) < card.maxQuantity) eligible.Add(card);
        }
        if (eligible.Count == 0) return null;

        CardData reward = eligible[Random.Range(0, eligible.Count)];
        SavedCardStack owned = save.cardInventory.Find(item => item != null && item.cardId == reward.cardID);
        if (owned == null)
        {
            owned = new SavedCardStack { cardId = reward.cardID };
            save.cardInventory.Add(owned);
        }
        owned.quantity++;
        return reward;
    }
}
