using UnityEngine;

public class ShopDontDestroy : MonoBehaviour
{
    public static ShopDontDestroy Instance
    {
        get;
        private set;
    }

    private void Awake()
    {
        // Ngăn tạo trùng Manager khi quay lại Shop.
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        // Giữ dữ liệu khi chuyển Scene.
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }
}