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
        return money;
    }

    public int GetGem()
    {
        return gem;
    }

    // =====================================
    // CHECK CURRENCY
    // =====================================

    public bool HasEnoughMoney(int amount)
    {
        return money >= amount;
    }

    public bool HasEnoughGem(int amount)
    {
        return gem >= amount;
    }

    // =====================================
    // SPEND CURRENCY
    // =====================================

    public void SpendMoney(int amount)
    {
        if (amount <= 0)
            return;

        if (money >= amount)
        {
            money -= amount;
        }
    }

    public void SpendGem(int amount)
    {
        if (amount <= 0)
            return;

        if (gem >= amount)
        {
            gem -= amount;
        }
    }

    // =====================================
    // ADD CURRENCY
    // =====================================

    public void AddMoney(int amount)
    {
        if (amount > 0)
        {
            money += amount;
        }
    }

    public void AddGem(int amount)
    {
        if (amount > 0)
        {
            gem += amount;
        }
    }

    // =====================================
    // RESET CURRENCY
    // =====================================

    public void ResetToDefault()
    {
        money = defaultMoney;
        gem = defaultGem;
    }

    [ContextMenu("TEST - Reset về giá trị mặc định")]
    private void TestReset()
    {
        ResetToDefault();

        Debug.Log(
            "CurrencyManager: Coins " + money +
            " | Gems " + gem
        );
    }
}