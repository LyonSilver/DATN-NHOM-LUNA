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
        { "EXIT GAME", "THOÁT GAME" }, { "EXIT GAME?", "THOÁT GAME?" }, { "CANCEL", "HỦY" },
        { "COULD NOT SAVE. TRY AGAIN.", "KHÔNG LƯU ĐƯỢC. HÃY THỬ LẠI." },
        { "LOCAL PROFILE", "HỒ SƠ CỤC BỘ" }, { "MAX", "TỐI ĐA" }, { "CLOSED", "ĐÃ ĐÓNG" }, { "Owned", "Sở hữu" },
        { "Poison", "Trúng độc" }, { "Burn", "Thiêu đốt" }, { "Stun", "Choáng" },
        { "Freeze", "Đóng băng" }, { "Immune", "Miễn nhiễm" }, { "Regen", "Hồi phục" },
        { "Immortal", "Bất tử" }, { "Guard", "Đỡ đòn" }, { "Revive", "Hồi sinh" },
        { "Root", "Trói chân" }, { "Stopped", "Mất lượt" }, { "Skill Lock", "Khóa kỹ năng" }, { "Break", "Phá khiên" },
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

    private static readonly Dictionary<string, (string Name, string Description)> CardCopy = new()
    {
        ["earth_binding"] = ("Trói Đất", "Deal 12 damage, pull and root a melee enemy for 1 turn."),
        ["earth_curse"] = ("Lời Nguyền Đất", "Remove 18 HP directly, break the shield, and increase card damage taken by 25% for 1 turn. Boss damage remains capped."),
        ["earth_rock_throw"] = ("Ném Đá", "Throw a rock that deals 26 damage on impact."),
        ["earth_stone_shield"] = ("Khiên Đá", "Gain a shield that absorbs 35 damage."),
        ["fire_burning_magic"] = ("Hỏa Thuật", "Deal 20 damage and burn for 4 damage per turn for 3 turns."),
        ["fire_duo_slash"] = ("Song Trảm", "Strike twice for 16 damage per hit."),
        ["fire_fireball"] = ("Cầu Lửa", "Launch a fireball that deals 18 damage on impact."),
        ["fire_flame_slash"] = ("Hỏa Trảm", "Dash forward and strike for 12 damage."),
        ["metal_summon_kuriana"] = ("Triệu Hồi Kuriana", "Disable enemy skills for 2 turns. The enemy can still attack normally."),
        ["metal_summon_lisa"] = ("Triệu Hồi Lisa", "Lisa revives the player with 35% max HP before defeat."),
        ["metal_summon_mephiles"] = ("Triệu Hồi Mephiles", "Mephiles blocks one physical attack."),
        ["metal_summon_nala"] = ("Triệu Hồi Nala", "Nala fires three arrows, then leaves the battle."),
        ["water_immunity"] = ("Miễn Nhiễm", "Become immune to harmful effects for 2 turns."),
        ["water_purification"] = ("Thanh Tẩy", "Remove Burn and Poison from the player."),
        ["water_stun_cleanse"] = ("Giải Choáng", "Remove Stun. This card can be played while stunned."),
        ["water_time_stop"] = ("Ngưng Đọng Thời Gian", "The enemy skips 1 action."),
        ["wood_greater_heal"] = ("Đại Hồi Phục", "Restore 20% max HP."),
        ["wood_immortality"] = ("Bất Tử", "Your HP cannot fall below 1 for 1 turn."),
        ["wood_minor_heal"] = ("Tiểu Hồi Phục", "Restore 10% max HP."),
        ["wood_regeneration"] = ("Tái Sinh", "Restore 8% max HP per turn for 3 turns.")
    };

    public static string CardName(CardData card) =>
        IsVietnamese && !string.IsNullOrEmpty(card.cardID) && CardCopy.TryGetValue(card.cardID, out var copy)
            ? copy.Name : card.cardName;

    public static string CardDescription(CardData card) =>
        !IsVietnamese && !string.IsNullOrEmpty(card.cardID) && CardCopy.TryGetValue(card.cardID, out var copy)
            ? copy.Description : card.description;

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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode) => StartCoroutine(TranslateAfterUiBuild(scene));

    private IEnumerator TranslateAfterUiBuild(Scene scene)
    {
        yield return null;
        yield return new WaitForEndOfFrame();
        TranslateScene(scene);
    }

    public static void SetVietnamese(bool vietnamese)
    {
        PlayerPrefs.SetInt(LanguageKey, vietnamese ? 1 : 0);
        PlayerPrefs.Save();
        if (instance != null)
            for (int i = 0; i < SceneManager.sceneCount; i++)
                TranslateScene(SceneManager.GetSceneAt(i));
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

    private static void TranslateScene(Scene scene)
    {
        if (!scene.IsValid() || !scene.isLoaded) return;
        foreach (GameObject root in scene.GetRootGameObjects())
            foreach (TMP_Text label in root.GetComponentsInChildren<TMP_Text>(true))
            {
                TMP_InputField input = label.GetComponentInParent<TMP_InputField>(true);
                if (input != null && input.textComponent == label) continue;
                string translated = Translate(label.text);
                if (translated != label.text) label.text = translated;
            }
    }
}
