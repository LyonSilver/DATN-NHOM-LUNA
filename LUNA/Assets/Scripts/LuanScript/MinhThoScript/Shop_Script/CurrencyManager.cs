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
        if (amount <= 0)
            return;

        if (HasEnoughMoney(amount))
        {
            Wallet().coin -= amount;
            _SaveSystem.Save();
        }
    }

    public void SpendGem(int amount)
    {
        if (amount <= 0)
            return;

        if (HasEnoughGem(amount))
        {
            Wallet().gem -= amount;
            _SaveSystem.Save();
        }
    }

    // =====================================
    // ADD CURRENCY
    // =====================================

    public void AddMoney(int amount)
    {
        if (amount > 0)
        {
            _SaveData save = Wallet();
            save.coin = (int)System.Math.Min(int.MaxValue, (long)save.coin + amount);
            _SaveSystem.Save();
        }
    }

    public void AddGem(int amount)
    {
        if (amount > 0)
        {
            _SaveData save = Wallet();
            save.gem = (int)System.Math.Min(int.MaxValue, (long)save.gem + amount);
            _SaveSystem.Save();
        }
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
