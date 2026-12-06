using UnityEngine;

public class CurrencyManager : MonoBehaviour
{
    public static CurrencyManager Instance
    {
        get;
        private set;
    }

    [Header("Player Currency (Coins = money)")]
    [SerializeField] private int money = 1000;
    [SerializeField] private int gem = 100;

    [Header("Giá trị mặc định khi Reset")]
    [SerializeField] private int defaultMoney = 1000;
    [SerializeField] private int defaultGem = 100;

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
        if (!save.hasWallet)
        {
            save.coin = Mathf.Max(save.coin, money);
            save.gem = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.gem) + Mathf.Max(0, gem));
            save.hasWallet = true;
        }
        return save;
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
        save.coin = Mathf.Max(0, defaultMoney);
        save.gem = Mathf.Max(0, defaultGem);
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
