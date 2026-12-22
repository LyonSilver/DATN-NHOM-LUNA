using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System;
using System.Security.Cryptography;
using UnityEngine;

public static class _SaveSystem
{
    const string FileName = "chaoscard_save.json";
    internal const int CurrentSchemaVersion = 4;
    private static readonly string[] StarterCards =
    {
        "fire_flame_slash", "fire_fireball", "earth_binding", "wood_minor_heal"
    };
    static _SaveData cache;
    private static bool futureSchemaLoaded;

    public static event Action ProfileChanged;
    public static string FilePath => Path.Combine(LocalPlayerAccount.DataRoot,
        LocalPlayerAccount.ActiveId == null ? FileName : $"chaoscard_{LocalPlayerAccount.ActiveId}.json");

    internal static void ReloadProfile()
    {
        cache = null;
        _SaveSystem.ReloadFromDisk();
        GameSession.CurrentDifficulty = GameSession.SavedDifficulty;
        ProfileChanged?.Invoke();
    }

    public static _SaveData Load()
    {
        if (cache != null) return cache;
        return ReloadFromDisk();
    }

    public static _SaveData ReloadFromDisk()
    {
        _SaveData primary = ReadSave(FilePath);
        _SaveData backup = primary == null ? ReadSave(FilePath + ".bak") : null;
        bool loadedExistingSave = primary != null || backup != null;
        cache = primary ?? backup ?? new _SaveData();
        bool migrated = MigrateAndNormalize(cache);
        if (backup != null)
            Debug.LogWarning("SaveSystem: Loaded the recovery backup because the main save could not be read.");
        if (loadedExistingSave && migrated && !TrySave())
            Debug.LogWarning("SaveSystem: Save migration succeeded in memory, but writing the migrated save failed.");
        return cache;
    }

    private static bool MigrateAndNormalize(_SaveData save)
    {
        bool changed = false;
        futureSchemaLoaded = save.schemaVersion > CurrentSchemaVersion;
        if (futureSchemaLoaded)
            Debug.LogWarning($"SaveSystem: Save schema {save.schemaVersion} is newer than supported schema {CurrentSchemaVersion}; writes are disabled to protect newer data.");
        if (save.schemaVersion < 0)
        {
            Debug.LogWarning("SaveSystem: Negative save schema version; treating it as a legacy save.");
            save.schemaVersion = 0;
            changed = true;
        }

        // Version 0 saves predate explicit schema tracking. Preserve all progress and
        // normalize only fields that may be absent or invalid in older JSON files.
        if (save.schemaVersion < 1)
        {
            save.cardInventory ??= new System.Collections.Generic.List<SavedCardStack>();
            save.equippedCardIds ??= new System.Collections.Generic.List<string>();
            save.claimedQuestIds ??= new System.Collections.Generic.List<string>();
            save.walletReceipts ??= new System.Collections.Generic.List<WalletReceipt>();
            save.stages ??= new System.Collections.Generic.List<StageProgress>();
            foreach (StageProgress stage in save.stages)
            {
                if (stage == null) continue;
                stage.bestStars = Mathf.Clamp(stage.bestStars, 0, 3);
                stage.easyStars = Mathf.Clamp(stage.easyStars, 0, 3);
                stage.normalStars = Mathf.Clamp(stage.normalStars, 0, 3);
                stage.hardStars = Mathf.Clamp(stage.hardStars, 0, 3);
            }
            save.schemaVersion = 1;
            changed = true;
        }

        if (save.stages == null) save.stages = new System.Collections.Generic.List<StageProgress>();
        save.stages.RemoveAll(stage => stage == null || string.IsNullOrEmpty(stage.stageId));
        // Older saves have progress but no viewing history. Infer only once, never
        // rederive flags from stars after a player starts using the new format.
        if (save.schemaVersion < 2)
        {
            StageProgress ice = save.Get("stage_04");
            StageProgress chaos = save.Get("stage_07");
            if (ice.cleared || ice.easyStars > 0)
                save.seenCutscenes |= CampaignCutscene.IceIntro;
            if (chaos.cleared || chaos.easyStars > 0)
                save.seenCutscenes |= CampaignCutscene.ChaosIntro;
            if (chaos.normalStars >= 3 || chaos.hardStars >= 3)
                save.seenCutscenes |= CampaignCutscene.ChaosEnding;
            save.schemaVersion = 2;
            changed = true;
        }

        if (save.schemaVersion < 3)
        {
            // New attendance fields intentionally start empty for existing profiles.
            // Their currency and campaign progress remain untouched.
            save.dailyRewardStreakDay = Mathf.Clamp(save.dailyRewardStreakDay, 0, 7);
            save.dailyRewardLastClaimUtcDate ??= "";
            save.dailyRewardRecoveryExpiresUtc ??= "";
            save.schemaVersion = 3;
            changed = true;
        }

        if (save.schemaVersion < 4)
        {
            save.dailyChallengeDayKey ??= "";
            save.dailyChallengeStageId ??= "";
            save.dailyChallengeCompletedDayKey ??= "";
            save.winterEventCycleId ??= "";
            save.winterEventSnowflakes = Mathf.Clamp(save.winterEventSnowflakes, 0, 7);
            save.winterEventChestClaimed = false;
            save.schemaVersion = 4;
            changed = true;
        }

        save.claimedQuestIds ??= new System.Collections.Generic.List<string>();
        save.walletReceipts ??= new System.Collections.Generic.List<WalletReceipt>();
        save.dailyRewardLastClaimUtcDate ??= "";
        save.dailyRewardRecoveryExpiresUtc ??= "";
        save.dailyRewardStreakDay = Mathf.Clamp(save.dailyRewardStreakDay, 0, 7);
        save.dailyChallengeDayKey ??= "";
        save.dailyChallengeStageId ??= "";
        save.dailyChallengeCompletedDayKey ??= "";
        save.winterEventCycleId ??= "";
        save.winterEventSnowflakes = Mathf.Clamp(save.winterEventSnowflakes, 0, 7);
        save.walletReceipts.RemoveAll(receipt => receipt == null);
        if (save.schemaVersion < CurrentSchemaVersion)
        {
            Debug.LogWarning($"SaveSystem: Save schema {save.schemaVersion} is older than supported schema {CurrentSchemaVersion}; preserving data and using legacy-compatible defaults.");
        }
        InitializeStarterCards(save);
        return changed;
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
        TrySave();
    }

    internal static bool TrySave()
    {
        if (cache == null) Load();
        if (futureSchemaLoaded)
        {
            Debug.LogWarning("SaveSystem: Refusing to overwrite a save created by a newer game version.");
            return false;
        }
        try
        {
            cache.schemaVersion = CurrentSchemaVersion;
            string json = JsonUtility.ToJson(cache, true);
            string pendingPath = FilePath + ".tmp";
            File.WriteAllText(pendingPath, json);
            if (File.Exists(FilePath))
                File.Replace(pendingPath, FilePath, ReadSave(FilePath) != null ? FilePath + ".bak" : null);
            else
                File.Move(pendingPath, FilePath);
            return true;
        }
        catch (System.Exception e)
        {
            Debug.LogError("SaveSystem: Lưu thất bại. " + e.Message);
            return false;
        }
    }

    /// <summary>
    /// Applies a profile update as one save transaction. If validation or disk
    /// persistence fails, restores the original in-memory profile and refreshes
    /// listeners so inventory and wallet views cannot retain half a purchase.
    /// </summary>
    internal static bool TryCommitTransaction(Func<_SaveData, bool> update)
    {
        if (update == null) return false;
        _SaveData current = Load();
        string snapshot = JsonUtility.ToJson(current);
        bool committed = false;
        try
        {
            if (update(current))
                committed = TrySave();
        }
        catch (Exception exception)
        {
            Debug.LogError("SaveSystem: Profile transaction failed. " + exception.Message);
        }

        if (!committed)
        {
            cache = JsonUtility.FromJson<_SaveData>(snapshot) ?? new _SaveData();
            futureSchemaLoaded = cache.schemaVersion > CurrentSchemaVersion;
        }
        ProfileChanged?.Invoke();
        return committed;
    }

    // Gọi khi người chơi kết thúc một trận thắng
    public static bool ReportStageResult(string stageId, int stars, int score, Difficulty difficulty = Difficulty.Normal)
    {
        _SaveData data = Load();
        StageProgress p = data.GetOrCreate(stageId);

        stars = Mathf.Clamp(stars, 0, 3);
        p.RecordStars(difficulty, stars);
        bool firstClear = !p.cleared && stars >= 1;
        bool improved = stars > p.bestStars;

        if (stars >= 1) p.cleared = true;
        if (stars > p.bestStars) p.bestStars = stars;   // Không bao giờ giảm sao đã đạt
        if (score > p.highScore) p.highScore = score;

        // Đánh dấu để map chiếu hiệu ứng khi mở lại
        if (firstClear || improved) data.pendingReveal = stageId;

        return TrySave();
    }

    public static void Reset()
    {
        futureSchemaLoaded = false;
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

    // The account files are plain data. Only activate a profile on Unity's main thread.
    public static async Task<(bool success, string message)> EnterAsync(
        string username, string password, bool register, CancellationToken lifetime)
    {
        string root = DataRoot;
        var result = await Task.Run(() => Authenticate(root, username, password, register));
        if (lifetime.IsCancellationRequested) return (false, "");
        return Activate(result.record, result.message);
    }

#if UNITY_EDITOR
    // Synchronous entry for the isolated Editor smoke test.
    public static bool Enter(string username, string password, bool register, out string message)
    {
        var result = Authenticate(DataRoot, username, password, register);
        var activated = Activate(result.record, result.message);
        message = activated.message;
        return activated.success;
    }
#endif

    private static (bool success, string message) Activate(AccountRecord record, string message)
    {
        if (record == null) return (false, message);
        ActiveId = record.id;
        ActiveName = record.name;
        _SaveSystem.ReloadProfile();
        _SaveData save = _SaveSystem.Load();
        if (string.IsNullOrWhiteSpace(save.playerName)) save.playerName = record.name;
        _SaveSystem.Save();
        return (true, $"Signed in as {record.name}.");
    }

    private static (AccountRecord record, string message) Authenticate(
        string root, string username, string password, bool register)
    {
        AccountRecord record;
        string message;
        string name = (username ?? "").Trim();
        string key = name.ToLowerInvariant();
        if (name.Length < 3 || name.Length > 24 ||
            !System.Text.RegularExpressions.Regex.IsMatch(name, @"\A[A-Za-z0-9_-]+\z"))
        {
            message = "Use 3–24 letters, numbers, underscores or hyphens.";
            return (null, message);
        }
        if (string.IsNullOrEmpty(password) || password.Length < 8 || password.Length > 128)
        {
            message = "Use a password with 8–128 characters.";
            return (null, message);
        }
        try
        {
            string directory = Path.Combine(root, "local-accounts");
            string file = Path.Combine(directory, "account_" + key + ".json");

            if (register)
            {
                if (File.Exists(file))
                {
                    message = "That local username already exists.";
                    return (null, message);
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
                    return (null, message);
                }
            }
            return (record, null);
        }
        catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException ||
                                   ex is ArgumentException || ex is FormatException || ex is CryptographicException)
        {
            message = "Cannot read or write this local account.";
            return (null, message);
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
            var starter = new _SaveData { coin = 45, gem = 5 };
            CurrencyManager.InitializeWallet(starter);
            CurrencyManager.InitializeWallet(starter);
            Require(starter.coin == 295 && starter.gem == 5, "The 250 Coin starter grant preserves earned rewards and is applied once");
            var existingWallet = new _SaveData { hasWallet = true, coin = 1200, gem = 87 };
            CurrencyManager.InitializeWallet(existingWallet);
            Require(existingWallet.coin == 1200 && existingWallet.gem == 87, "Economy changes preserve existing balances");
            testDataRoot = root;
            ActiveId = ActiveName = null;
            RunSaveSchemaSmokeTests();
            _SaveSystem.ReloadProfile();
            _SaveSystem.Load().coin = 47;
            _SaveSystem.Save();

            Require(Enter(first, password, true, out _), "First account registration");
            GameSession.RememberDifficulty(Difficulty.Hard);
            string alphaPath = _SaveSystem.FilePath;
            _SaveData alpha = _SaveSystem.Load();
            alpha.coin = 246;
            alpha.gem = 7;
            alpha.hasEquippedDeck = true;
            alpha.equippedCardIds.Clear();
            alpha.equippedCardIds.Add("fire_flame_slash");
            _SaveSystem.ReportStageResult("stage_01", 2, 310);
            _SaveSystem.ReportStageResult("stage_01", 3, 450, Difficulty.Easy);
            Require(!_SaveSystem.Load().Get("stage_01").CanPlay(Difficulty.Hard), "Easy stars do not unlock Hard");
            Require(!Enter(first.ToUpperInvariant(), password, true, out _), "Duplicate username rejection");
            Require(!Enter(first, "invalid-password", false, out _) && _SaveSystem.FilePath == alphaPath,
                "Wrong password preserves active account");
            SignOut();
            Require(_SaveSystem.Load().coin == 47 && ActiveId == null, "Guest data survives sign-out");

            Require(Enter(second, password, true, out _), "Second account registration");
            Require(GameSession.CurrentDifficulty == Difficulty.Normal, "New account starts on Normal");
            GameSession.RememberDifficulty(Difficulty.Easy);
            _SaveData beta = _SaveSystem.Load();
            Require(_SaveSystem.FilePath != alphaPath && beta.coin == 0 && beta.gem == 0 &&
                beta.equippedCardIds.Count == 4 && beta.cardInventory.Count == 4 &&
                !beta.Get("stage_01").cleared, "Independent second save with starter cards");
            beta.coin = 12;
            SignOut();

            Require(Enter(first, password, false, out _), "Return sign-in");
            Require(GameSession.CurrentDifficulty == Difficulty.Hard, "Difficulty is restored per profile");
            alpha = _SaveSystem.Load();
            Require(alpha.coin == 246 && alpha.gem == 7 && alpha.Get("stage_01").bestStars == 3 &&
                alpha.Get("stage_01").normalStars == 2 && alpha.Get("stage_01").easyStars == 3 &&
                alpha.equippedCardIds.Contains("fire_flame_slash"), "Restore currency, deck and stage progress");
            Quest firstSummon = QuestLog.Side[0];
            Require(!QuestLog.TryClaim(firstSummon, out _), "Quest cannot be claimed before completion");
            alpha.hasWallet = true;
            alpha.gachaPulls = 1;
            Require(QuestLog.TryClaim(firstSummon, out _) && !QuestLog.TryClaim(firstSummon, out _),
                "Quest rewards can only be claimed once");
            alpha = _SaveSystem.ReloadFromDisk();
            Require(firstSummon.State(alpha) == QuestState.Claimed && alpha.coin == 286 && alpha.gem == 7,
                "Quest claim and exact rewards persist together");
            Require(Enter(second, password, false, out _) &&
                firstSummon.State(_SaveSystem.Load()) == QuestState.InProgress && _SaveSystem.Load().coin == 12,
                "Quest claims and wallet remain isolated between accounts");
            SignOut();
            Require(firstSummon.State(_SaveSystem.Load()) == QuestState.InProgress && _SaveSystem.Load().coin == 47,
                "Guest quest progress and wallet remain separate");
            Require(Enter(first, password, false, out _) && firstSummon.State(_SaveSystem.Load()) == QuestState.Claimed,
                "Quest claim returns with its original account");
            Require(!WalletStore.TryComplete(false, 2, alphaPath, out _), "Unfunded exchanges are rejected");
            Require(WalletStore.TryComplete(false, 0, alphaPath, out _) &&
                WalletStore.TryComplete(true, 0, alphaPath, out _), "Exchange and test purchase succeed for the signed-in profile");
            alpha = _SaveSystem.ReloadFromDisk();
            Require(alpha.coin == 326 && alpha.gem == 62 && alpha.walletReceipts.Count == 2 &&
                alpha.walletReceipts[0].simulated && !alpha.walletReceipts[1].simulated,
                $"Wallet reload mismatch: coin={alpha.coin}, gem={alpha.gem}, receipts={alpha.walletReceipts.Count}, " +
                $"latestSimulated={(alpha.walletReceipts.Count > 0 ? alpha.walletReceipts[0].simulated : false)}, " +
                $"previousSimulated={(alpha.walletReceipts.Count > 1 ? alpha.walletReceipts[1].simulated : false)}");
            Require(Enter(second, password, false, out _) && _SaveSystem.Load().walletReceipts.Count == 0 &&
                !WalletStore.TryComplete(false, 0, alphaPath, out _), "Wallet history and pending offers cannot cross profiles");
            SignOut();
            Require(!WalletStore.TryComplete(true, 0, _SaveSystem.FilePath, out _) &&
                _SaveSystem.Load().walletReceipts.Count == 0, "Guest cannot simulate a Gem purchase");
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

    private static void RunSaveSchemaSmokeTests()
    {
        string mainPath = _SaveSystem.FilePath;
        string backupPath = mainPath + ".bak";
        Directory.CreateDirectory(Path.GetDirectoryName(mainPath));

        // A pre-versioned save keeps its currency and campaign progress after migration.
        File.WriteAllText(mainPath,
            "{\"coin\":123,\"gem\":4,\"stages\":[{\"stageId\":\"stage_legacy\",\"cleared\":true,\"bestStars\":2,\"normalStars\":2,\"highScore\":90}]} ");
        _SaveData migrated = _SaveSystem.ReloadFromDisk();
        Require(migrated.schemaVersion == _SaveSystem.CurrentSchemaVersion && migrated.coin == 123 && migrated.gem == 4 &&
            migrated.Get("stage_legacy").cleared && migrated.Get("stage_legacy").bestStars == 2 &&
            File.Exists(backupPath), "Legacy save migration preserves wallet and stage progress and creates a backup");

        File.WriteAllText(mainPath,
            "{\"schemaVersion\":1,\"stages\":[{\"stageId\":\"stage_04\",\"cleared\":true},{\"stageId\":\"stage_07\",\"cleared\":true,\"normalStars\":2}]}");
        var oldProfile = _SaveSystem.ReloadFromDisk();
        Require(oldProfile.HasSeen(CampaignCutscene.IceIntro | CampaignCutscene.ChaosIntro) &&
            !oldProfile.HasSeen(CampaignCutscene.ChaosEnding), "Old cleared stages skip intros, not an unearned ending");
        oldProfile.Get("stage_07").normalStars = 3;
        _SaveSystem.Save();
        Require(!_SaveSystem.ReloadFromDisk().HasSeen(CampaignCutscene.ChaosEnding),
            "New profiles use actual viewing history, not stars");

        // Corrupt the main file and confirm a valid backup can still be read.
        File.WriteAllText(mainPath, "{ this is not valid save data }");
        File.WriteAllText(backupPath,
            "{\"schemaVersion\":1,\"coin\":77,\"gem\":9,\"stages\":[{\"stageId\":\"stage_backup\",\"cleared\":true,\"normalStars\":3}]} ");
        _SaveData recovered = _SaveSystem.ReloadFromDisk();
        Require(recovered.coin == 77 && recovered.gem == 9 && recovered.Get("stage_backup").normalStars == 3,
            "Corrupt main save recovers from the backup");

        // Newer saves are readable for inspection but writes must leave their bytes untouched.
        string futureJson = "{\"schemaVersion\":99,\"coin\":999,\"gem\":8}";
        File.WriteAllText(mainPath, futureJson);
        _SaveSystem.ReloadFromDisk();
        bool futureTransaction = _SaveSystem.TryCommitTransaction(save =>
        {
            save.coin = 1;
            return true;
        });
        Require(!futureTransaction && _SaveSystem.Load().coin == 999 && File.ReadAllText(mainPath) == futureJson,
            "Future-version save blocks transactions and restores the in-memory wallet");

        File.Delete(mainPath);
        if (File.Exists(backupPath)) File.Delete(backupPath);
        // Clear the future-schema guard and cached fixture after the isolated
        // protection test so later wallet purchases can save normally.
        _SaveSystem.ReloadFromDisk();
    }

    private static void Require(bool condition, string scenario)
    {
        if (!condition) throw new InvalidOperationException("Account smoke test failed: " + scenario);
    }
#endif
}
