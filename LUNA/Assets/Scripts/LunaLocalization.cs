using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Small persisted English/Vietnamese UI layer for shared action labels.</summary>
public sealed class LunaLocalization : MonoBehaviour
{
    private const string LanguageKey = "FantasySettings.Language";
    private static LunaLocalization instance;
    private static readonly Dictionary<string, string> EnglishToVietnamese = new Dictionary<string, string>
    {
        { "PLAY", "CHƠI" }, { "PLAY GAME", "VÀO GAME" }, { "ACCOUNT", "TÀI KHOẢN" },
        { "CONTINUE", "TIẾP TỤC" }, { "PLAY AS GUEST", "CHƠI KHÁCH" },
        { "SIGN IN", "ĐĂNG NHẬP" }, { "REGISTER", "ĐĂNG KÝ" }, { "SIGN OUT", "ĐĂNG XUẤT" },
        { "CLOSE", "ĐÓNG" }, { "BACK", "QUAY LẠI" }, { "HOME", "SẢNH" },
        { "START BATTLE", "BẮT ĐẦU" }, { "END TURN", "KẾT THÚC LƯỢT" }, { "NEXT", "TIẾP" },
        { "RETRY", "CHƠI LẠI" }, { "SETTINGS", "CÀI ĐẶT" }, { "AUDIO", "ÂM THANH" },
        { "GRAPHICS", "HÌNH ẢNH" }, { "SHOP", "CỬA HÀNG" }, { "BUY", "MUA" },
        { "SUMMON CARDS", "QUAY THẺ" }, { "QUESTS", "NHIỆM VỤ" }, { "INVENTORY", "TÚI ĐỒ" },
        { "NORMAL", "THƯỜNG" }, { "EASY", "DỄ" }, { "HARD", "KHÓ" },
        { "PLAYER PROFILE", "HỒ SƠ NGƯỜI CHƠI" }, { "SAVE", "LƯU" },
        { "SAVE ALL", "LƯU TOÀN BỘ" }, { "RESET SETTINGS", "ĐẶT LẠI" },
        { "MASTER", "ÂM LƯỢNG CHUNG" },
        { "MUSIC", "NHẠC" }, { "SFX", "HIỆU ỨNG" }, { "MUTE ALL", "TẮT TOÀN BỘ ÂM THANH" },
        { "FULLSCREEN", "TOÀN MÀN HÌNH" }, { "RESOLUTION", "ĐỘ PHÂN GIẢI" },
        { "QUALITY", "CHẤT LƯỢNG" }, { "FPS LIMIT", "GIỚI HẠN FPS" },
        { "MUSIC ON", "BẬT NHẠC" }, { "MUSIC OFF", "TẮT NHẠC" }
    };

    public static bool IsVietnamese => PlayerPrefs.GetInt(LanguageKey, 0) == 1;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    private static void Bootstrap()
    {
        if (instance != null) return;
        var root = new GameObject("Luna Localization");
        instance = root.AddComponent<LunaLocalization>();
        DontDestroyOnLoad(root);
    }

    private void Awake()
    {
        if (instance != null && instance != this) { Destroy(gameObject); return; }
        instance = this;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDestroy()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
        if (instance == this) instance = null;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => StartCoroutine(TranslateAfterUiBuild());

    private IEnumerator TranslateAfterUiBuild()
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        TranslateCurrentScene();
    }

    public static void SetVietnamese(bool vietnamese)
    {
        PlayerPrefs.SetInt(LanguageKey, vietnamese ? 1 : 0);
        PlayerPrefs.Save();
        if (instance != null) instance.TranslateCurrentScene();
    }

    public static string Translate(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return value;
        if (IsVietnamese)
        {
            if (EnglishToVietnamese.TryGetValue(value, out string vietnamese)) return vietnamese;
            foreach (var pair in EnglishToVietnamese)
                if (pair.Value == value) return value;
            return value;
        }
        foreach (var pair in EnglishToVietnamese)
            if (pair.Value == value) return pair.Key;
        return value;
    }

    private void TranslateCurrentScene()
    {
        var scene = SceneManager.GetActiveScene();
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (TMP_Text label in root.GetComponentsInChildren<TMP_Text>(true))
                label.text = Translate(label.text);
    }
}
