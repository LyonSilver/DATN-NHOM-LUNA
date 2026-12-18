using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance
    {
        get;
        private set;
    }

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
        Wallet();
    }

    private _SaveData Wallet()
    {
        _SaveData save = _SaveSystem.Load();
        InitializeWallet(save);
        return save;
    }

    internal static void InitializeWallet(_SaveData save)
    {
        if (!save.hasWallet)
        {
            save.coin = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.coin) + GameEconomy.StartingCoins);
            save.gem = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.gem) + GameEconomy.StartingGems);
            save.hasWallet = true;
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    // =====================================
    // GET CURRENCY
    // =====================================

    public int GetMoney()
    {
        return Wallet().coin;
    }

    public int GetGem()
    {
        return Wallet().gem;
    }

    // =====================================
    // CHECK CURRENCY
    // =====================================

    public bool HasEnoughMoney(int amount)
    {
        return amount >= 0 && GetMoney() >= amount;
    }

    public bool HasEnoughGem(int amount)
    {
        return amount >= 0 && GetGem() >= amount;
    }

    // =====================================
    // SPEND CURRENCY
    // =====================================

    public void SpendMoney(int amount)
    {
        TrySpendMoney(amount);
    }

    public void SpendGem(int amount)
    {
        TrySpendGem(amount);
    }

    public bool TrySpendMoney(int amount) => TrySpend(amount, 0);

    public bool TrySpendGem(int amount) => TrySpend(0, amount);

    public bool TrySpend(int coinAmount, int gemAmount)
    {
        return _SaveSystem.TryCommitTransaction(save => TrySpend(save, coinAmount, gemAmount));
    }

    internal bool TrySpend(_SaveData save, int coinAmount, int gemAmount)
    {
        if (save == null || coinAmount < 0 || gemAmount < 0)
            return false;

        InitializeWallet(save);
        if (save.coin < coinAmount || save.gem < gemAmount) return false;

        save.coin -= coinAmount;
        save.gem -= gemAmount;
        return true;
    }

    // =====================================
    // ADD CURRENCY
    // =====================================

    public void AddMoney(int amount)
    {
        if (amount <= 0) return;
        _SaveSystem.TryCommitTransaction(save =>
        {
            InitializeWallet(save);
            save.coin = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.coin) + amount);
            return true;
        });
    }

    public void AddGem(int amount)
    {
        if (amount <= 0) return;
        _SaveSystem.TryCommitTransaction(save =>
        {
            InitializeWallet(save);
            save.gem = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.gem) + amount);
            return true;
        });
    }

    // =====================================
    // RESET CURRENCY
    // =====================================

    public void ResetToDefault()
    {
        _SaveData save = Wallet();
        save.coin = GameEconomy.StartingCoins;
        save.gem = GameEconomy.StartingGems;
        _SaveSystem.Save();
    }

    [ContextMenu("TEST - Reset về giá trị mặc định")]
    private void TestReset()
    {
        ResetToDefault();

        Debug.Log(
            "CurrencyManager: Coins " + GetMoney() +
            " | Gems " + GetGem()
        );
    }
}
