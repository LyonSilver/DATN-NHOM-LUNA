using UnityEngine;

public static class GameEconomy
{
    public const int StartingCoins = 250;
    public const int StartingGems = 0;
    public const float ReplayCoinMultiplier = 0.35f;
    public const float ReplayExpMultiplier = 0.35f;
    public const int DuplicateCardCoins = 15;
    public const int CoinsPerGem = 8;

    public static int CardGemPrice(CardData card)
    {
        if (card.element == CardElement.Metal) return 55;
        return card.level switch { 3 => 8, 4 => 18, _ => 0 };
    }

    public static int MainQuestCoins(int order) => 60 + 25 * order;
    public static int MainQuestGems(int order) => order == 6 ? 3 : order == 3 ? 2 : 1;
}
