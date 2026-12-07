using System.IO;
using System;
using System.Security.Cryptography;
using UnityEngine;

public static class _SaveSystem
{
    const string FileName = "chaoscard_save.json";
    private static readonly string[] StarterCards =
    {
        "fire_flame_slash", "fire_fireball", "earth_binding", "wood_minor_heal"
    };
    static _SaveData cache;

    public static event Action ProfileChanged;
    public static string FilePath => Path.Combine(LocalPlayerAccount.DataRoot,
        LocalPlayerAccount.ActiveId == null ? FileName : $"chaoscard_{LocalPlayerAccount.ActiveId}.json");

    internal static void ReloadProfile()
    {
        cache = null;
        ReloadFromDisk();
        ProfileChanged?.Invoke();
    }

    public static _SaveData Load()
    {
        if (cache != null) return cache;
        return ReloadFromDisk();
    }

    public static _SaveData ReloadFromDisk()
    {
        cache = ReadSave(FilePath) ?? ReadSave(FilePath + ".bak") ?? new _SaveData();
        if (cache.stages == null) cache.stages = new System.Collections.Generic.List<StageProgress>();
        cache.stages.RemoveAll(stage => stage == null || string.IsNullOrEmpty(stage.stageId));
        InitializeStarterCards(cache);
        return cache;
    }

    private static void InitializeStarterCards(_SaveData save)
    {
        save.cardInventory ??= new System.Collections.Generic.List<SavedCardStack>();
        save.equippedCardIds ??= new System.Collections.Generic.List<string>();
        if (!save.hasCardInventory && save.cardInventory.Count == 0)
        {
            foreach (string id in StarterCards)
                save.cardInventory.Add(new SavedCardStack { cardId = id, quantity = 1 });
        }
        save.hasCardInventory = true;

        if (!save.hasEquippedDeck && save.equippedCardIds.Count == 0)
        {
            foreach (string id in StarterCards)
            {
                if (save.cardInventory.Exists(stack => stack != null && stack.cardId == id && stack.quantity > 0))
                    save.equippedCardIds.Add(id);
            }
        }
        save.hasEquippedDeck = true;
    }

    private static _SaveData ReadSave(string path)
    {
        try
        {
            if (File.Exists(path))
                return JsonUtility.FromJson<_SaveData>(File.ReadAllText(path));
        }
        catch (System.Exception e)
        {
            Debug.LogWarning("SaveSystem: Không đọc được file save. " + e.Message);
        }

        return null;
    }

    public static void Save()
    {
        if (cache == null) Load();
        try
        {
            string json = JsonUtility.ToJson(cache, true);
            string pendingPath = FilePath + ".tmp";
            File.WriteAllText(pendingPath, json);
            if (File.Exists(FilePath))
                File.Replace(pendingPath, FilePath, ReadSave(FilePath) != null ? FilePath + ".bak" : null);
            else
                File.Move(pendingPath, FilePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("SaveSystem: Lưu thất bại. " + e.Message);
        }
    }

    // Gọi khi người chơi kết thúc một trận thắng
    public static void ReportStageResult(string stageId, int stars, int score)
    {
        _SaveData data = Load();
        StageProgress p = data.GetOrCreate(stageId);

        stars = Mathf.Clamp(stars, 0, 3);
        bool firstClear = !p.cleared && stars >= 1;
        bool improved = stars > p.bestStars;

        if (stars >= 1) p.cleared = true;
        if (stars > p.bestStars) p.bestStars = stars;   // Không bao giờ giảm sao đã đạt
        if (score > p.highScore) p.highScore = score;

        // Đánh dấu để map chiếu hiệu ứng khi mở lại
        if (firstClear || improved) data.pendingReveal = stageId;

        Save();
    }

    public static void Reset()
    {
        cache = new _SaveData();
        InitializeStarterCards(cache);
        Save();
        ProfileChanged?.Invoke();
    }
}

public static class LocalPlayerAccount
{
    private const int Iterations = 210000;
    public static string ActiveId { get; private set; }
    public static string ActiveName { get; private set; }
    internal static string DataRoot
    {
        get
        {
#if UNITY_EDITOR
            if (testDataRoot != null) return testDataRoot;
#endif
            return Application.persistentDataPath;
        }
    }

    [Serializable]
    private sealed class AccountRecord
    {
        public string id;
        public string name;
        public string salt;
        public string passwordHash;
    }

    public static bool Enter(string username, string password, bool register, out string message)
    {
        string name = (username ?? "").Trim();
        string key = name.ToLowerInvariant();
        if (name.Length < 3 || name.Length > 24 ||
            !System.Text.RegularExpressions.Regex.IsMatch(name, @"\A[A-Za-z0-9_-]+\z"))
        {
            message = "Use 3–24 letters, numbers, underscores or hyphens.";
            return false;
        }
        if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 128)
        {
            message = "Use a password with 8–128 characters.";
            return false;
        }
        try
        {
            string directory = Path.Combine(DataRoot, "local-accounts");
            string file = Path.Combine(directory, "account_" + key + ".json");
            AccountRecord record;
            if (register)
            {
                if (File.Exists(file))
                {
                    message = "That local username already exists.";
                    return false;
                }
                Directory.CreateDirectory(directory);
                byte[] salt = new byte[16];
                using (RandomNumberGenerator rng = RandomNumberGenerator.Create()) rng.GetBytes(salt);
                record = new AccountRecord
                {
                    id = Guid.NewGuid().ToString("N"),
                    name = name,
                    salt = Convert.ToBase64String(salt),
                    passwordHash = Convert.ToBase64String(Hash(password, salt))
                };
                using (var writer = new StreamWriter(new FileStream(file, FileMode.CreateNew, FileAccess.Write, FileShare.None)))
                    writer.Write(JsonUtility.ToJson(record));
            }
            else
            {
                record = File.Exists(file) ? JsonUtility.FromJson<AccountRecord>(File.ReadAllText(file)) : null;
                if (record == null || !Guid.TryParseExact(record.id, "N", out _) ||
                    !Verify(password, record))
                {
                    message = "Username or password does not match.";
                    return false;
                }
            }
            ActiveId = record.id;
            ActiveName = record.name;
            _SaveSystem.ReloadProfile();
            _SaveData save = _SaveSystem.Load();
            if (string.IsNullOrWhiteSpace(save.playerName)) save.playerName = record.name;
            _SaveSystem.Save();
            message = $"Signed in as {record.name}.";
            return true;
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is ArgumentException || ex is FormatException || ex is CryptographicException)
        {
            message = "Cannot read or write this local account.";
            return false;
        }
    }

    public static void SignOut()
    {
        if (ActiveId == null) return;
        _SaveSystem.Save();
        ActiveId = null;
        ActiveName = null;
        _SaveSystem.ReloadProfile();
    }

    private static byte[] Hash(string password, byte[] salt)
    {
        using (var derivation = new Rfc2898DeriveBytes(password, salt, Iterations, HashAlgorithmName.SHA256))
            return derivation.GetBytes(32);
    }

    private static bool Verify(string password, AccountRecord record)
    {
        byte[] expected = Convert.FromBase64String(record.passwordHash);
        byte[] actual = Hash(password, Convert.FromBase64String(record.salt));
        if (expected.Length != actual.Length) return false;
        int difference = 0;
        for (int i = 0; i < expected.Length; i++) difference |= expected[i] ^ actual[i];
        return difference == 0;
    }

#if UNITY_EDITOR
    private static string testDataRoot;

    public static void RunIsolatedEditorSmokeTest()
    {
        if (Application.isPlaying || testDataRoot != null)
            throw new InvalidOperationException("Run the account smoke test in Edit Mode.");

        string originalId = ActiveId;
        string originalName = ActiveName;
        string root = Path.Combine(Application.temporaryCachePath, $"luna-account-qa-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        const string first = "qa_alpha";
        const string second = "qa_beta";
        const string password = "luna-qa-only-928";
        try
        {
            testDataRoot = root;
            ActiveId = ActiveName = null;
            _SaveSystem.ReloadProfile();
            _SaveSystem.Load().coin = 47;
            _SaveSystem.Save();

            Require(Enter(first, password, true, out _), "First account registration");
            string alphaPath = _SaveSystem.FilePath;
            _SaveData alpha = _SaveSystem.Load();
            alpha.coin = 246;
            alpha.gem = 7;
            alpha.hasEquippedDeck = true;
            alpha.equippedCardIds.Clear();
            alpha.equippedCardIds.Add("fire_flame_slash");
            _SaveSystem.ReportStageResult("stage_01", 2, 310);
            Require(!Enter(first.ToUpperInvariant(), password, true, out _), "Duplicate username rejection");
            Require(!Enter(first, "invalid-password", false, out _) && _SaveSystem.FilePath == alphaPath,
                "Wrong password preserves active account");
            SignOut();
            Require(_SaveSystem.Load().coin == 47 && ActiveId == null, "Guest data survives sign-out");

            Require(Enter(second, password, true, out _), "Second account registration");
            _SaveData beta = _SaveSystem.Load();
            Require(_SaveSystem.FilePath != alphaPath && beta.coin == 0 && beta.gem == 0 &&
                beta.equippedCardIds.Count == 4 && beta.cardInventory.Count == 4 &&
                !beta.Get("stage_01").cleared, "Independent second save with starter cards");
            beta.coin = 12;
            SignOut();

            Require(Enter(first, password, false, out _), "Return sign-in");
            alpha = _SaveSystem.Load();
            Require(alpha.coin == 246 && alpha.gem == 7 && alpha.Get("stage_01").bestStars == 2 &&
                alpha.equippedCardIds.Contains("fire_flame_slash"), "Restore currency, deck and stage progress");
            PlayerSkinOption glacier = PlayerSkinCatalog.Get("glacier");
            Require(!PlayerSkinCatalog.TryPurchaseOrEquip(glacier, out _), "Skin level lock");
            alpha.playerLevel = 2;
            Require(PlayerSkinCatalog.TryPurchaseOrEquip(glacier, out _) && alpha.coin == 96, "Skin purchase debits once");
            Require(PlayerSkinCatalog.TryPurchaseOrEquip(glacier, out _) && alpha.coin == 96, "Owned skin equips for free");
            alpha = _SaveSystem.ReloadFromDisk();
            Require(alpha.equippedSkinId == glacier.Id && PlayerSkinCatalog.Owns(alpha, glacier), "Skin ownership and selection survive reload");
            string accountJson = File.ReadAllText(Path.Combine(root, "local-accounts", "account_" + first + ".json"));
            Require(!accountJson.Contains(password) && accountJson.Contains("passwordHash") &&
                accountJson.Contains("salt"), "Stored credential uses salt and hash only");
        }
        finally
        {
            testDataRoot = null;
            ActiveId = originalId;
            ActiveName = originalName;
            _SaveSystem.ReloadProfile();
            Directory.Delete(root, recursive: true);
        }
    }

    private static void Require(bool condition, string scenario)
    {
        if (!condition) throw new InvalidOperationException("Account smoke test failed: " + scenario);
    }
#endif
}
