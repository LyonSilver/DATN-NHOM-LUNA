using System;
using System.Collections.Generic;

[Serializable]
public sealed class WalletReceipt
{
    public bool simulated;
    public int coinDelta;
    public int gemDelta;
    public string dateUtc;
}

internal readonly struct WalletOffer
{
    public readonly string Name;
    public readonly int Gems;
    public readonly string PricePreview;
    public int Coins => Gems * GameEconomy.CoinsPerGem;

    public WalletOffer(string name, int gems, string pricePreview = null)
    {
        Name = name;
        Gems = gems;
        PricePreview = pricePreview;
    }
}

internal static class WalletStore
{
    public static readonly IReadOnlyList<WalletOffer> Exchanges = new[]
    {
        new WalletOffer("Small Exchange", 5),
        new WalletOffer("Medium Exchange", 20),
        new WalletOffer("Large Exchange", 100)
    };
    public static readonly IReadOnlyList<WalletOffer> GemPacks = new[]
    {
        new WalletOffer("Gem Pouch", 60, "19,000 VND"),
        new WalletOffer("Gem Cache", 300, "79,000 VND"),
        new WalletOffer("Gem Chest", 680, "159,000 VND")
    };

#if UNITY_EDITOR || DEVELOPMENT_BUILD
    public static bool IsSimulationAvailable => true;
#else
    public static bool IsSimulationAvailable => false;
#endif

    public static string Availability(bool buyGems, int index, _SaveData wallet)
    {
        var offers = buyGems ? GemPacks : Exchanges;
        if (index < 0 || index >= offers.Count) return "Select a valid offer.";
        WalletOffer offer = offers[index];
        if (buyGems)
        {
            if (!IsSimulationAvailable) return "Gem purchases are currently unavailable.";
            if (string.IsNullOrEmpty(LocalPlayerAccount.ActiveId)) return "Sign in at the main menu to test a purchase.";
            return wallet.gem > int.MaxValue - offer.Gems ? "Your Gem balance is full." : null;
        }
        if (wallet.gem < offer.Gems) return $"You need {offer.Gems - wallet.gem:N0} more Gems.";
        return wallet.coin > int.MaxValue - offer.Coins ? "Your Coin balance is full." : null;
    }

    public static bool TryComplete(bool buyGems, int index, string accountPath, out string message)
    {
        if (accountPath != _SaveSystem.FilePath)
        {
            message = "Your profile changed. Review the offer again.";
            return false;
        }

        _SaveData save = _SaveSystem.Load();
        int previousCoin = save.coin;
        int previousGem = save.gem;
        bool hadWallet = save.hasWallet;
        CurrencyManager.InitializeWallet(save);
        message = Availability(buyGems, index, save);
        if (message != null)
        {
            if (!hadWallet)
            {
                save.coin = previousCoin;
                save.gem = previousGem;
                save.hasWallet = false;
            }
            return false;
        }

        WalletOffer offer = (buyGems ? GemPacks : Exchanges)[index];
        var receipt = new WalletReceipt
        {
            simulated = buyGems,
            coinDelta = buyGems ? 0 : offer.Coins,
            gemDelta = buyGems ? offer.Gems : -offer.Gems,
            dateUtc = DateTime.UtcNow.ToString("O")
        };
        var previousReceipts = save.walletReceipts;
        var nextReceipts = new List<WalletReceipt>(previousReceipts);
        nextReceipts.Insert(0, receipt);
        if (nextReceipts.Count > 20) nextReceipts.RemoveRange(20, nextReceipts.Count - 20);
        save.walletReceipts = nextReceipts;
        save.coin += receipt.coinDelta;
        save.gem += receipt.gemDelta;

        if (!_SaveSystem.TrySave())
        {
            save.coin = previousCoin;
            save.gem = previousGem;
            save.hasWallet = hadWallet;
            save.walletReceipts = previousReceipts;
            message = "Could not save the wallet. Try again.";
            return false;
        }

        message = buyGems ? $"+{offer.Gems:N0} test Gems added. No payment was made."
            : $"Exchange complete. +{offer.Coins:N0} Coin.";
        return true;
    }
}
