#if UNITY_EDITOR
using System;
using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public static class OfficialCardGenerator
{
    private const string GeneratedPath = "Assets/ScriptableObjects/Generated";
    private const string LegacyPath = "Assets/ScriptableObjects/LegacyGenerated";
    private const string ResourcesPath = "Assets/Resources";
    private const string DatabasePath = ResourcesPath + "/OfficialCardDatabase.asset";
    private const string WeightsPath = ResourcesPath + "/CardLevelWeights.asset";

    private sealed class Definition
    {
        public string id;
        public string name;
        public CardElement element;
        public int level;
        public CardType type;
        public CardEffectType effect;
        public CardTargetType target;
        public int damage;
        public int hits = 1;
        public int shield;
        public float healPercent;
        public int healthReduction;
        public StatusEffectType status;
        public int duration;
        public int statusPower;
        public float chance = 100f;
        public string description;
    }

    [MenuItem("Chaos Card/Game Completion/Generate Official 20 Cards")]
    public static void RunBatch()
    {
        EnsureFolder("Assets/ScriptableObjects");
        EnsureFolder(GeneratedPath);
        EnsureFolder(LegacyPath);
        EnsureFolder(ResourcesPath);

        List<CardData> legacySources = LoadAllCards();
        ArchiveLegacyGeneratedCards();

        foreach (Definition definition in GetDefinitions())
            CreateOrUpdateCard(definition, legacySources);

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        CardDatabase officialDatabase = AssetDatabase.LoadAssetAtPath<CardDatabase>(DatabasePath);
        if (officialDatabase == null)
        {
            officialDatabase = ScriptableObject.CreateInstance<CardDatabase>();
            AssetDatabase.CreateAsset(officialDatabase, DatabasePath);
        }
        officialDatabase.FillOfficialCardsFromProject();

        foreach (string guid in AssetDatabase.FindAssets("t:CardDatabase"))
        {
            CardDatabase database = AssetDatabase.LoadAssetAtPath<CardDatabase>(AssetDatabase.GUIDToAssetPath(guid));
            if (database != null)
                database.FillOfficialCardsFromProject();
        }

        if (AssetDatabase.LoadAssetAtPath<CardLevelWeights>(WeightsPath) == null)
        {
            CardLevelWeights weights = ScriptableObject.CreateInstance<CardLevelWeights>();
            AssetDatabase.CreateAsset(weights, WeightsPath);
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        ValidateGeneratedCards();
        Debug.Log("[GAME COMPLETION] Generated and validated the official 20-card catalog.");
    }

    private static List<CardData> LoadAllCards()
    {
        List<CardData> cards = new List<CardData>();
        foreach (string guid in AssetDatabase.FindAssets("t:CardData"))
        {
            CardData card = AssetDatabase.LoadAssetAtPath<CardData>(AssetDatabase.GUIDToAssetPath(guid));
            if (card != null)
                cards.Add(card);
        }
        return cards;
    }

    private static void ArchiveLegacyGeneratedCards()
    {
        foreach (string guid in AssetDatabase.FindAssets("t:CardData", new[] { GeneratedPath }))
        {
            string sourcePath = AssetDatabase.GUIDToAssetPath(guid);
            CardData card = AssetDatabase.LoadAssetAtPath<CardData>(sourcePath);
            if (card != null && card.IsOfficialCard)
                continue;

            string destination = AssetDatabase.GenerateUniqueAssetPath(
                LegacyPath + "/" + Path.GetFileName(sourcePath));
            string error = AssetDatabase.MoveAsset(sourcePath, destination);
            if (!string.IsNullOrEmpty(error))
                throw new InvalidOperationException($"Cannot archive {sourcePath}: {error}");
        }
    }

    private static void CreateOrUpdateCard(Definition definition, List<CardData> legacySources)
    {
        string path = GeneratedPath + "/CardData_" + definition.id + ".asset";
        CardData card = AssetDatabase.LoadAssetAtPath<CardData>(path);
        bool created = card == null;
        if (created)
        {
            card = ScriptableObject.CreateInstance<CardData>();
            AssetDatabase.CreateAsset(card, path);
        }

        CardData visualSource = FindVisualSource(definition, legacySources);
        if (created && visualSource != null)
        {
            card.artwork = visualSource.artwork;
            card.cardSprite = visualSource.cardSprite;
            card.typeIcon = visualSource.typeIcon;
            card.vfxPrefab = visualSource.vfxPrefab;
            card.vfxOffset = visualSource.vfxOffset;
            card.vfxScale = visualSource.vfxScale;
            card.vfxLifetime = visualSource.vfxLifetime;
        }

        card.cardID = definition.id;
        card.cardName = definition.name;
        card.element = definition.element;
        card.level = definition.level;
        card.cardType = definition.type;
        card.rarity = LevelToRarity(definition.level);
        card.cost = definition.level;
        card.effectType = definition.effect;
        card.targetType = definition.target;
        card.baseDamage = definition.damage;
        card.hitCount = definition.hits;
        card.extraValue = definition.hits;
        card.shieldValue = definition.shield;
        card.healValue = 0;
        card.healPercentage = definition.healPercent;
        card.healthReduction = definition.healthReduction;
        card.statusEffect = definition.status;
        card.statusDuration = definition.duration;
        card.statusDamagePerTurn = definition.statusPower;
        card.effectChance = definition.chance;
        card.description = definition.description;
        ApplyCardAudio(card, definition.id);
        card.oneTimeUse = definition.element == CardElement.Metal;
        if (definition.effect == CardEffectType.Shield)
        {
            card.vfxTarget = CardData.VFXTarget.Player;
            card.vfxDurationType = CardData.VFXDurationType.UntilShieldBroken;
        }
        ApplySupportCardVFX(card);
        ApplyEconomy(card);
        EditorUtility.SetDirty(card);
    }

    private static void ApplySupportCardVFX(CardData card)
    {
        if (card == null) return;

        if (card.cardID == "earth_stone_shield")
        {
            card.vfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/VFXPlayerAndEnemy/453VFX/status/VFX_Status_ShieldedOrbit_Emerald.prefab");
            card.vfxTarget = CardData.VFXTarget.Player;
            card.vfxDurationType = CardData.VFXDurationType.UntilShieldBroken;
            card.vfxOffset = Vector3.zero;
            card.vfxScale = Vector3.one * 1.25f;
            card.vfxLifetime = 1.5f;
        }
        else if (card.cardID == "earth_rock_throw")
        {
            // Keep the flying card art as the projectile, then land a stone crater impact.
            card.vfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/VFXPlayerAndEnemy/453VFX/impacts/VFX_Impacts_CraterImpact.prefab");
            card.vfxTarget = CardData.VFXTarget.Enemy;
            card.vfxDurationType = CardData.VFXDurationType.Timed;
            card.vfxOffset = new Vector3(0f, 1.1f, 0f);
            card.vfxScale = Vector3.one * 1.35f;
            card.vfxLifetime = 1.3f;
        }
        else if (card.cardID == "fire_fireball")
        {
            // Fireball already travels with its dedicated projectile; finish with a fire impact.
            card.vfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/VFXPlayerAndEnemy/453VFX/fire/VFX_Fire_FireballImpact.prefab");
            card.vfxTarget = CardData.VFXTarget.Enemy;
            card.vfxDurationType = CardData.VFXDurationType.Timed;
            card.vfxOffset = new Vector3(0f, 1f, 0f);
            card.vfxScale = Vector3.one * 1.25f;
            card.vfxLifetime = 1.1f;
        }
        else if (card.cardID == "wood_minor_heal")
        {
            card.vfxPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/Prefabs/VFXPlayerAndEnemy/453VFX/nature/VFX_Nature_LotusBloom.prefab");
            card.vfxTarget = CardData.VFXTarget.Player;
            card.vfxDurationType = CardData.VFXDurationType.Timed;
            card.vfxOffset = new Vector3(0f, 0.9f, 0f);
            card.vfxScale = Vector3.one * 1.05f;
            card.vfxLifetime = 1.35f;
        }
    }

    private static void ApplyCardAudio(CardData card, string cardId)
    {
        string audioPath = cardId == "fire_flame_slash" || cardId == "fire_duo_slash"
            ? "Assets/VFX/sword-slash-pixel-fx-v1/sword-slash-pixel-fx-v1/sounds/fx-slash-swing.wav"
            : card.element switch
            {
                CardElement.Fire => "Assets/Audio/CardCues/FireSpell.wav",
                CardElement.Water => "Assets/Audio/CardCues/WaterSpell.wav",
                CardElement.Wood => "Assets/Audio/CardCues/WoodHeal.wav",
                CardElement.Earth => "Assets/Audio/CardCues/EarthImpact.wav",
                CardElement.Metal => "Assets/Audio/CardCues/MetalSummon.wav",
                _ => null
            };
        card.audioClip = string.IsNullOrEmpty(audioPath)
            ? null
            : AssetDatabase.LoadAssetAtPath<AudioClip>(audioPath);
    }

    private static CardData FindVisualSource(Definition definition, List<CardData> cards)
    {
        CardData best = null;
        int bestScore = int.MinValue;
        foreach (CardData candidate in cards)
        {
            if (candidate == null || candidate.IsOfficialCard)
                continue;

            int score = 0;
            if (candidate.element == definition.element) score += 10;
            if (candidate.level == Mathf.Min(definition.level, 3)) score += 5;
            if (candidate.cardType == definition.type) score += 3;
            if (candidate.artwork != null) score += 1;
            if (score > bestScore)
            {
                best = candidate;
                bestScore = score;
            }
        }
        return best;
    }

    private static void ApplyEconomy(CardData card)
    {
        int[] coins = { 0, 200, 500, 900, 1500 };
        card.moneyCost = coins[card.level];
        card.gemCost = GameEconomy.CardGemPrice(card);
        card.purchaseType = card.gemCost > 0 ? PurchaseType.MoneyAndGem : PurchaseType.Money;
        card.quantityLimit = card.level == 1 ? Quantity.Max5 :
            card.level == 2 ? Quantity.Max4 :
            card.level == 3 ? Quantity.Max3 : Quantity.Max1;
    }

    private static CardRarity LevelToRarity(int level)
    {
        switch (level)
        {
            case 1: return CardRarity.Common;
            case 2: return CardRarity.Rare;
            case 3: return CardRarity.Epic;
            default: return CardRarity.Legendary;
        }
    }

    private static Definition[] GetDefinitions()
    {
        return new[]
        {
            D("fire_flame_slash", "Flame Slash", CardElement.Fire, 1, CardType.Attack, CardEffectType.Damage, CardTargetType.SingleEnemy, 12, "Lao tới và chém lửa, gây 12 sát thương."),
            D("fire_fireball", "Fireball", CardElement.Fire, 2, CardType.Attack, CardEffectType.ProjectileDamage, CardTargetType.SingleEnemy, 18, "Phóng cầu lửa, gây 18 sát thương khi trúng."),
            D("fire_burning_magic", "Burning Magic", CardElement.Fire, 3, CardType.Effect, CardEffectType.ApplyStatus, CardTargetType.SingleEnemy, 20, "Gây 20 sát thương và Burn 4 sát thương trong 3 lượt.", status: StatusEffectType.Burn, duration: 3, statusPower: 4),
            D("fire_duo_slash", "Duo Slash", CardElement.Fire, 4, CardType.Attack, CardEffectType.DoubleHit, CardTargetType.SingleEnemy, 16, "Hai nhát chém liên tiếp, mỗi hit gây 16 sát thương.", hits: 2),

            D("water_stun_cleanse", "Stun Cleanse", CardElement.Water, 1, CardType.Support, CardEffectType.Cleanse, CardTargetType.Self, 0, "Giải Stun và cho phép sử dụng trong lúc đang bị choáng.", status: StatusEffectType.Stun),
            D("water_time_stop", "Time Stop", CardElement.Water, 2, CardType.Effect, CardEffectType.TimeStop, CardTargetType.SingleEnemy, 0, "Enemy mất 1 lượt hành động.", status: StatusEffectType.TimeStop, duration: 1),
            D("water_purification", "Purification", CardElement.Water, 3, CardType.Support, CardEffectType.Cleanse, CardTargetType.Self, 0, "Loại bỏ Burn và Poison khỏi Player."),
            D("water_immunity", "Immunity", CardElement.Water, 4, CardType.Defense, CardEffectType.Immunity, CardTargetType.Self, 0, "Miễn nhiễm hiệu ứng bất lợi trong 2 lượt.", status: StatusEffectType.Immunity, duration: 2),

            D("wood_minor_heal", "Minor Heal", CardElement.Wood, 1, CardType.Heal, CardEffectType.Heal, CardTargetType.Self, 0, "Hồi 10% Max HP.", healPercent: 0.10f),
            D("wood_greater_heal", "Greater Heal", CardElement.Wood, 2, CardType.Heal, CardEffectType.Heal, CardTargetType.Self, 0, "Hồi 20% Max HP.", healPercent: 0.20f),
            D("wood_regeneration", "Regeneration", CardElement.Wood, 3, CardType.Heal, CardEffectType.Regeneration, CardTargetType.Self, 0, "Hồi 8% Max HP mỗi lượt trong 3 lượt.", healPercent: 0.08f, status: StatusEffectType.Regeneration, duration: 3),
            D("wood_immortality", "Immortality", CardElement.Wood, 4, CardType.Defense, CardEffectType.Immortality, CardTargetType.Self, 0, "Không thể giảm dưới 1 HP trong 1 lượt.", status: StatusEffectType.Immortality, duration: 1),

            D("earth_binding", "Earth Binding", CardElement.Earth, 1, CardType.Effect, CardEffectType.EarthBinding, CardTargetType.SingleEnemy, 12, "Gây 12 sát thương, kéo và Root kẻ địch cận chiến trong 1 lượt.", status: StatusEffectType.Root, duration: 1),
            D("earth_curse", "Earth Curse", CardElement.Earth, 2, CardType.Effect, CardEffectType.HealthReduction, CardTargetType.SingleEnemy, 0, "Giảm trực tiếp 18 HP, phá khiên và khiến Enemy nhận thêm 25% sát thương thẻ trong 1 lượt. Sát thương lên Boss vẫn bị giới hạn.", healthReduction: 18, status: StatusEffectType.Break, duration: 1),
            D("earth_rock_throw", "Rock Throw", CardElement.Earth, 3, CardType.Attack, CardEffectType.ProjectileDamage, CardTargetType.SingleEnemy, 26, "Ném đá, gây 26 sát thương khi trúng."),
            D("earth_stone_shield", "Stone Shield", CardElement.Earth, 4, CardType.Defense, CardEffectType.Shield, CardTargetType.Self, 0, "Tạo 35 Shield hấp thụ sát thương.", shield: 35),

            D("metal_summon_nala", "Summon Nala", CardElement.Metal, 4, CardType.Chaos, CardEffectType.SummonNala, CardTargetType.SingleEnemy, 12, "Nala bắn mưa tên 3 hit rồi rời trận.", hits: 3),
            D("metal_summon_mephiles", "Summon Mephiles", CardElement.Metal, 4, CardType.Defense, CardEffectType.SummonMephiles, CardTargetType.Self, 0, "Mephiles chặn một đòn tấn công vật lý."),
            D("metal_summon_lisa", "Summon Lisa", CardElement.Metal, 4, CardType.Support, CardEffectType.SummonLisa, CardTargetType.Self, 0, "Lisa hồi sinh Player với 35% Max HP trước Defeat.", healPercent: 0.35f, status: StatusEffectType.Revive),
            D("metal_summon_kuriana", "Summon Kuriana", CardElement.Metal, 4, CardType.Effect, CardEffectType.SummonKuriana, CardTargetType.SingleEnemy, 0, "Khóa Skill của Enemy trong 2 lượt; Enemy vẫn đánh thường.", status: StatusEffectType.SkillLock, duration: 2)
        };
    }

    private static Definition D(
        string id, string name, CardElement element, int level, CardType type,
        CardEffectType effect, CardTargetType target, int damage, string description,
        int hits = 1, int shield = 0, float healPercent = 0f, int healthReduction = 0,
        StatusEffectType status = StatusEffectType.None, int duration = 0,
        int statusPower = 0, float chance = 100f)
    {
        return new Definition
        {
            id = id, name = name, element = element, level = level, type = type,
            effect = effect, target = target, damage = damage, description = description,
            hits = hits, shield = shield, healPercent = healPercent,
            healthReduction = healthReduction, status = status, duration = duration,
            statusPower = statusPower, chance = chance
        };
    }

    private static void ValidateGeneratedCards()
    {
        string[] guids = AssetDatabase.FindAssets("t:CardData", new[] { GeneratedPath });
        if (guids.Length != OfficialCardCatalog.CardCount)
            throw new InvalidOperationException($"Generated folder has {guids.Length} cards; expected 20.");

        HashSet<string> ids = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string guid in guids)
        {
            CardData card = AssetDatabase.LoadAssetAtPath<CardData>(AssetDatabase.GUIDToAssetPath(guid));
            if (card == null || !card.IsOfficialCard || !ids.Add(card.cardID))
                throw new InvalidOperationException("Official card catalog validation failed.");
        }
    }

    private static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path))
            return;

        string parent = Path.GetDirectoryName(path)?.Replace('\\', '/');
        string name = Path.GetFileName(path);
        if (!string.IsNullOrEmpty(parent) && !AssetDatabase.IsValidFolder(parent))
            EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, name);
    }
}
public sealed class LunaBuildValidation : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    [MenuItem("Chaos Card/Game Completion/Build Windows QA")]
    public static void BuildWindowsQA()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new BuildFailedException("Exit Play Mode before building LUNA.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            throw new BuildFailedException("The installed Unity Editor does not have Windows standalone build support.");

        List<string> errors = CollectErrors();
        if (errors.Count > 0)
            throw new BuildFailedException("LUNA configuration:\n" + string.Join("\n", errors));

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string folder = Path.Combine(projectRoot, "Builds", "Windows-QA",
            DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff", System.Globalization.CultureInfo.InvariantCulture));
        Directory.CreateDirectory(folder);
        string executable = Path.Combine(folder, "LUNA.exe");
        var paths = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled) paths.Add(scene.path);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = paths.ToArray(),
            locationPathName = executable,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.Development
        });
        if (report.summary.result != BuildResult.Succeeded || !File.Exists(executable))
            throw new BuildFailedException($"Windows QA build {report.summary.result}. Output: {folder}");
        Debug.Log($"[LUNA] Windows QA build succeeded: {executable} ({report.summary.totalSize:N0} bytes).");
    }

    [MenuItem("Chaos Card/Game Completion/Build Windows Release")]
    public static void BuildWindowsRelease()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new BuildFailedException("Exit Play Mode before building LUNA.");
        if (!BuildPipeline.IsBuildTargetSupported(BuildTargetGroup.Standalone, BuildTarget.StandaloneWindows64))
            throw new BuildFailedException("The installed Unity Editor does not have Windows standalone build support.");

        List<string> errors = CollectErrors();
        if (errors.Count > 0)
            throw new BuildFailedException("LUNA configuration:\n" + string.Join("\n", errors));

        string projectRoot = Directory.GetParent(Application.dataPath).FullName;
        string folder = Path.Combine(projectRoot, "Builds", "Windows-Release",
            DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff", System.Globalization.CultureInfo.InvariantCulture));
        Directory.CreateDirectory(folder);
        string executable = Path.Combine(folder, "LUNA.exe");
        var paths = new List<string>();
        foreach (EditorBuildSettingsScene scene in EditorBuildSettings.scenes)
            if (scene.enabled) paths.Add(scene.path);

        BuildReport report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = paths.ToArray(),
            locationPathName = executable,
            target = BuildTarget.StandaloneWindows64,
            targetGroup = BuildTargetGroup.Standalone,
            options = BuildOptions.None
        });
        if (report.summary.result != BuildResult.Succeeded || !File.Exists(executable))
            throw new BuildFailedException($"Windows Release build {report.summary.result}. Output: {folder}");
        Debug.Log($"[LUNA] Windows Release build succeeded: {executable} ({report.summary.totalSize:N0} bytes).");
    }

    [MenuItem("Chaos Card/Game Completion/Test Local Account Saves %#F8")]
    public static void TestLocalAccountSaves()
    {
        LocalPlayerAccount.RunIsolatedEditorSmokeTest();
        Debug.Log("[LUNA] Local account smoke test passed: isolated wallet exchanges, test Gem purchases, quest claims and account authentication.");
    }

    public void OnPreprocessBuild(BuildReport report)
    {
        List<string> errors = CollectErrors();
        if (errors.Count > 0)
            throw new BuildFailedException("LUNA configuration:\n" + string.Join("\n", errors));
    }

    [MenuItem("Chaos Card/Game Completion/Validate Playable Build")]
    public static void ValidateFromMenu()
    {
        List<string> errors = CollectErrors();
        if (errors.Count == 0)
            Debug.Log("[LUNA] Build scene paths, stages and official card catalog passed validation.");
        else
            Debug.LogError("[LUNA] Configuration issues:\n" + string.Join("\n", errors));
    }

    [MenuItem("Chaos Card/Game Completion/Remove Missing Build Scene Entries")]
    public static void RemoveMissingBuildSceneEntries()
    {
        EditorBuildSettingsScene[] current = EditorBuildSettings.scenes;
        var valid = new List<EditorBuildSettingsScene>(current.Length);
        var removed = new List<string>();
        foreach (EditorBuildSettingsScene entry in current)
        {
            if (entry != null && AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path) != null)
                valid.Add(entry);
            else
                removed.Add(entry == null ? "<null entry>" : entry.path);
        }

        if (removed.Count == 0)
        {
            Debug.Log("[LUNA] Build Settings already contains only existing scenes.");
            return;
        }

        EditorBuildSettings.scenes = valid.ToArray();
        Debug.LogWarning("[LUNA] Removed missing Build Settings scene entries (valid scenes and enabled states preserved):\n" +
            string.Join("\n", removed));
    }

    private static List<string> CollectErrors()
    {
        var errors = new List<string>();
        var scenes = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (EditorBuildSettingsScene entry in EditorBuildSettings.scenes)
        {
            bool exists = entry != null && AssetDatabase.LoadAssetAtPath<SceneAsset>(entry.path) != null;
            if (!exists)
            {
                string state = entry != null && entry.enabled ? "enabled" : "disabled";
                errors.Add($"Missing {state} Build Settings scene: {(entry == null ? "<null entry>" : entry.path)}");
                continue;
            }
            string assetGuid = AssetDatabase.AssetPathToGUID(entry.path);
            if (!string.Equals(entry.guid.ToString(), assetGuid, StringComparison.OrdinalIgnoreCase))
                errors.Add($"Build Settings scene GUID does not match its path: {entry.path}.");
            if (!entry.enabled) continue;
            string name = Path.GetFileNameWithoutExtension(entry.path);
            if (scenes.ContainsKey(name))
                errors.Add($"Duplicate enabled scene name: {name}");
            else
                scenes.Add(name, entry.path);
        }
        if (!scenes.ContainsKey("MENU_GAME")) errors.Add("MENU_GAME is not enabled.");
        foreach (string page in new[] { "BattlePause", "BattlePauseContinue", "BattlePauseSettings", "BattlePauseExit" })
        {
            if (!scenes.ContainsKey(page)) errors.Add($"{page} is not enabled.");
        }

        ValidateMissingScriptsInBuildScenes(scenes, errors);
        ValidateReachablePrefabScripts(scenes, errors);
        ValidateBattleAudioBindings(scenes, errors);
        ValidateGachaAudioBindings(errors);
        if (Resources.Load<AudioClip>("Audio/SceneMusic/WorldMapAmbient") == null)
            errors.Add("World map music resource Audio/SceneMusic/WorldMapAmbient is missing or failed to import.");
        foreach (string cue in new[]
        {
            "Audio/Gameplay/HealCue",
            "Audio/Gameplay/StatusAppliedCue",
            "Audio/Gameplay/VictoryCue",
            "Audio/Gameplay/DefeatCue"
        })
            if (Resources.Load<AudioClip>(cue) == null)
                errors.Add($"Gameplay audio cue {cue} is missing or failed to import.");

        var stageIds = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        string[] campaignScenes = { "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3" };
        string[] mapScenes = { "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3", "ChaosRift" };
        var campaignOrders = new HashSet<int>();
        var pools = new Dictionary<string, GameObject[]>(StringComparer.OrdinalIgnoreCase);
        foreach (string campaignScene in campaignScenes)
        {
            if (scenes.TryGetValue(campaignScene, out string battleScenePath))
                ValidateCardSkillVFXBindings(battleScenePath, errors);
        }

        foreach (string guid in AssetDatabase.FindAssets("t:StageData", new[] { "Assets/ScriptableObjects/Stages" }))
        {
            string path = AssetDatabase.GUIDToAssetPath(guid);
            StageData stage = AssetDatabase.LoadAssetAtPath<StageData>(path);
            if (stage == null) continue;
            if (string.IsNullOrWhiteSpace(stage.stageId) || !stageIds.Add(stage.stageId))
                errors.Add($"{path}: blank or duplicate stage ID.");
            if (stage.order < 1 || stage.order > mapScenes.Length || !campaignOrders.Add(stage.order))
                errors.Add($"{path}: invalid or duplicate campaign order {stage.order}.");
            else if (!string.Equals(stage.sceneToLoad, mapScenes[stage.order - 1], StringComparison.Ordinal))
                errors.Add($"{path}: expected scene '{mapScenes[stage.order - 1]}' for island {stage.order}.");
            if (string.IsNullOrWhiteSpace(stage.sceneToLoad) || !scenes.TryGetValue(stage.sceneToLoad, out string scenePath))
            {
                errors.Add($"{path}: scene '{stage.sceneToLoad}' is missing or disabled.");
                continue;
            }
            if (!pools.TryGetValue(scenePath, out GameObject[] pool))
            {
                pool = ReadEnemyPool(scenePath, errors);
                pools.Add(scenePath, pool);
            }
            int firstEnemy = stage.GetEnemyIndex(1);
            bool elsaFinale = stage.sceneToLoad == "ICE3" && stage.isBossStage && stage.RoundCount == 1 &&
                firstEnemy >= 0 && firstEnemy < pool.Length && pool[firstEnemy] != null &&
                pool[firstEnemy].GetComponent<ElsaBossHealth>() != null;
            if (stage.RoundCount != 2 && !elsaFinale)
                errors.Add($"{path}: expected two rounds, found {stage.RoundCount}.");
            for (int round = 1; round <= stage.RoundCount; round++)
            {
                int index = stage.GetEnemyIndex(round);
                if (index < 0 || index >= pool.Length || pool[index] == null)
                    errors.Add($"{path}: round {round} has invalid enemy index {index}.");
                else if (pool[index].GetComponentInChildren<EnemyHealth>(true) == null ||
                         pool[index].GetComponentInChildren<EnemyAttack>(true) == null)
                    errors.Add($"{path}: round {round} enemy '{pool[index].name}' lacks battle components.");
            }
        }
        for (int order = 1; order <= mapScenes.Length; order++)
        {
            if (!campaignOrders.Contains(order))
                errors.Add($"Missing campaign island {order} ({mapScenes[order - 1]}).");
        }
        if (scenes.TryGetValue("SelectMap1(n)", out string campaignMapPath))
            ValidateCampaignMap(campaignMapPath, mapScenes, errors);
        else
            errors.Add("Campaign map SelectMap1(n) is not enabled.");

        CardDatabase database = AssetDatabase.LoadAssetAtPath<CardDatabase>("Assets/Resources/OfficialCardDatabase.asset");
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var elementCounts = new Dictionary<CardElement, int>();
        if (database != null)
        {
            foreach (CardData card in database.GetStoreCards())
            {
                if (card == null || !card.IsOfficialCard || !seen.Add(card.cardID))
                {
                    errors.Add("Official database contains a missing, unofficial or duplicate card.");
                    continue;
                }

                ValidateOfficialCard(card, errors);
                elementCounts.TryGetValue(card.element, out int count);
                elementCounts[card.element] = count + 1;
            }
        }
        if (seen.Count != OfficialCardCatalog.CardCount)
            errors.Add($"Official card database has {seen.Count}/{OfficialCardCatalog.CardCount} unique IDs.");

        foreach (CardElement element in new[] { CardElement.Fire, CardElement.Water, CardElement.Wood, CardElement.Earth, CardElement.Metal })
        {
            elementCounts.TryGetValue(element, out int count);
            if (count != 4)
                errors.Add($"Official card database has {count}/4 {element} cards.");
        }

        string[] generatedGuids = AssetDatabase.FindAssets("t:CardData", new[] { "Assets/ScriptableObjects/Generated" });
        if (generatedGuids.Length != OfficialCardCatalog.CardCount)
            errors.Add($"Generated catalog has {generatedGuids.Length}/{OfficialCardCatalog.CardCount} CardData assets.");

        ValidateSettingsScene(errors);

        return errors;
    }

    private static void ValidateMissingScriptsInBuildScenes(
        Dictionary<string, string> scenes,
        List<string> errors)
    {
        foreach (KeyValuePair<string, string> entry in scenes)
        {
            Scene preview = default;
            try
            {
                preview = EditorSceneManager.OpenPreviewScene(entry.Value);
                if (!preview.IsValid())
                {
                    errors.Add($"Could not open build scene '{entry.Key}' for missing-script validation.");
                    continue;
                }

                GameObject[] objects = Resources.FindObjectsOfTypeAll<GameObject>();
                RectTransform campaignHand = null;
                int campaignHandCount = 0;
                foreach (GameObject gameObject in objects)
                {
                    if (gameObject == null || gameObject.scene != preview)
                        continue;

                    if (gameObject.name == "HandContainer" &&
                        (entry.Key is "LV1" or "LV2" or "LV3" or "ICE1" or "ICE2" or "ICE3"))
                    {
                        campaignHand = gameObject.GetComponent<RectTransform>();
                        campaignHandCount++;
                    }

                    int missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(gameObject);
                    if (missingCount > 0)
                    {
                        string hierarchyPath = GetHierarchyPath(gameObject.transform);
                        errors.Add($"Build scene '{entry.Key}' has {missingCount} missing script(s) on '{hierarchyPath}'.");
                    }
                }

                if (entry.Key is "LV1" or "LV2" or "LV3" or "ICE1" or "ICE2" or "ICE3")
                {
                    if (campaignHandCount != 1 || campaignHand == null)
                        errors.Add($"Battle scene '{entry.Key}' must have exactly one RectTransform named HandContainer.");
                    else if (campaignHand.anchorMin.y == 0f && campaignHand.anchorMax.y == 0f &&
                        campaignHand.pivot.y == 0f &&
                        (campaignHand.anchoredPosition.y < -440f || campaignHand.anchoredPosition.y > -400f))
                        errors.Add($"Battle scene '{entry.Key}' HandContainer offset can clip cards or raise the hand over combat: " +
                            campaignHand.anchoredPosition.y + ".");
                }
            }
            catch (Exception exception)
            {
                errors.Add($"Missing-script scan failed for build scene '{entry.Key}': {exception.Message}");
            }
            finally
            {
                if (preview.IsValid())
                    EditorSceneManager.ClosePreviewScene(preview);
            }
        }
    }

    private static void ValidateReachablePrefabScripts(Dictionary<string, string> scenes, List<string> errors)
    {
        var prefabPaths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (string scenePath in scenes.Values)
        {
            foreach (string dependency in AssetDatabase.GetDependencies(scenePath, true))
            {
                if (dependency.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
                    prefabPaths.Add(dependency);
            }
        }

        foreach (string prefabPath in prefabPaths)
        {
            GameObject root = null;
            try
            {
                root = PrefabUtility.LoadPrefabContents(prefabPath);
                if (root == null)
                {
                    errors.Add($"Could not load reachable prefab '{prefabPath}' for missing-script validation.");
                    continue;
                }

                foreach (Transform child in root.GetComponentsInChildren<Transform>(true))
                {
                    int missingCount = GameObjectUtility.GetMonoBehavioursWithMissingScriptCount(child.gameObject);
                    if (missingCount > 0)
                        errors.Add($"Reachable prefab '{prefabPath}' has {missingCount} missing script(s) on '" +
                            GetHierarchyPath(child) + "'.");
                }
            }
            catch (Exception exception)
            {
                errors.Add($"Missing-script scan failed for reachable prefab '{prefabPath}': {exception.Message}");
            }
            finally
            {
                if (root != null)
                    PrefabUtility.UnloadPrefabContents(root);
            }
        }
    }

    private static void ValidateBattleAudioBindings(Dictionary<string, string> scenes, List<string> errors)
    {
        foreach (string sceneName in new[] { "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3", "ChaosRift" })
        {
            if (!scenes.TryGetValue(sceneName, out string scenePath))
                continue;

            Scene preview = default;
            try
            {
                preview = EditorSceneManager.OpenPreviewScene(scenePath);
                RoundManager[] managers = Array.FindAll(
                    Resources.FindObjectsOfTypeAll<RoundManager>(),
                    manager => manager != null && manager.gameObject.scene == preview);
                if (managers.Length != 1)
                {
                    errors.Add($"Battle scene '{sceneName}' must have one RoundManager for audio validation (found {managers.Length}).");
                    continue;
                }

                var serialized = new SerializedObject(managers[0]);
                string expectedMusicPath = sceneName switch
                {
                    "LV1" or "LV2" => "Assets/Resources/Audio/SceneMusic/BattleTheme.wav",
                    "LV3" or "ICE3" or "ChaosRift" => "Assets/Resources/Audio/SceneMusic/BossBattle.wav",
                    "ICE1" or "ICE2" => "Assets/Resources/Audio/SceneMusic/FrostboundLoop.ogg",
                    _ => null
                };
                foreach (string propertyName in new[]
                         { "battleMusic", "pauseClick", "battleHit", "enemyAttackCue", "criticalHitCue", "shieldBlockCue" })
                {
                    SerializedProperty property = serialized.FindProperty(propertyName);
                    if (property == null || property.objectReferenceValue == null)
                        errors.Add($"Battle scene '{sceneName}' is missing audio binding '{propertyName}'.");
                    else if (propertyName == "battleMusic" && expectedMusicPath != null &&
                             !string.Equals(AssetDatabase.GetAssetPath(property.objectReferenceValue),
                                 expectedMusicPath, StringComparison.OrdinalIgnoreCase))
                        errors.Add($"Battle scene '{sceneName}' must use region music '{expectedMusicPath}'.");
                }
            }
            catch (Exception exception)
            {
                errors.Add($"Battle audio validation failed for '{sceneName}': {exception.Message}");
            }
            finally
            {
                if (preview.IsValid())
                    EditorSceneManager.ClosePreviewScene(preview);
            }
        }
    }

    private static void ValidateGachaAudioBindings(List<string> errors)
    {
        const string scenePath = "Assets/Scenes/Gacha.unity";
        Scene preview = default;
        try
        {
            preview = EditorSceneManager.OpenPreviewScene(scenePath);
            GachaSceneController[] controllers = Resources.FindObjectsOfTypeAll<GachaSceneController>();
            GachaSceneController controller = null;
            int count = 0;
            foreach (GachaSceneController candidate in controllers)
                if (candidate != null && candidate.gameObject.scene == preview)
                {
                    controller = candidate;
                    count++;
                }

            if (count != 1)
            {
                errors.Add($"Gacha scene must have one GachaSceneController for audio validation (found {count}).");
                return;
            }

            var serialized = new SerializedObject(controller);
            foreach (string propertyName in new[] { "summonSfx", "revealSfx" })
            {
                SerializedProperty property = serialized.FindProperty(propertyName);
                if (property == null || property.objectReferenceValue is not AudioClip)
                    errors.Add($"Gacha scene is missing audio binding '{propertyName}'.");
            }
        }
        catch (Exception exception)
        {
            errors.Add($"Gacha audio validation failed: {exception.Message}");
        }
        finally
        {
            if (preview.IsValid())
                EditorSceneManager.ClosePreviewScene(preview);
        }
    }

    private static string GetHierarchyPath(Transform target)
    {
        if (target == null)
            return "<destroyed>";

        string path = target.name;
        while (target.parent != null)
        {
            target = target.parent;
            path = target.name + "/" + path;
        }
        return path;
    }

    private static void ValidateSettingsScene(List<string> errors)
    {
        const string path = "Assets/Scenes/SettingsScene.unity";
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
        {
            errors.Add("SettingsScene is missing.");
            return;
        }

        var scene = EditorSceneManager.OpenPreviewScene(path);
        try
        {
            FantasySettingsManager[] managers = Array.FindAll(
                Resources.FindObjectsOfTypeAll<FantasySettingsManager>(), x => x != null && x.gameObject.scene == scene);
            FantasySettingsPROController[] controllers = Array.FindAll(
                Resources.FindObjectsOfTypeAll<FantasySettingsPROController>(), x => x != null && x.gameObject.scene == scene);
            if (managers.Length != 1 || controllers.Length != 1)
            {
                errors.Add($"SettingsScene must have one settings manager and controller (found {managers.Length}/{controllers.Length}).");
                return;
            }

            FantasySettingsManager settings = managers[0];
            FantasySettingsPROController controller = controllers[0];
            if (controller.settings != settings || controller.save == null || controller.signOut == null ||
                controller.reset == null || controller.audioPage == null || controller.graphicsPage == null ||
                controller.audioTabButton == null || controller.graphics == null || controller.music == null ||
                controller.back == null || settings.fullscreenToggle == null)
            {
                var missing = new List<string>();
                if (controller.settings != settings) missing.Add("manager");
                if (controller.save == null) missing.Add("Save All");
                if (controller.signOut == null) missing.Add("Sign Out");
                if (controller.reset == null) missing.Add("Reset");
                if (controller.audioPage == null) missing.Add("Audio page");
                if (controller.graphicsPage == null) missing.Add("Display page");
                if (controller.audioTabButton == null) missing.Add("Audio tab");
                if (controller.graphics == null) missing.Add("Display tab");
                if (controller.music == null) missing.Add("Music toggle");
                if (controller.back == null) missing.Add("Back");
                if (settings.fullscreenToggle == null) missing.Add("Fullscreen toggle");
                errors.Add("SettingsScene references are incomplete: " + string.Join(", ", missing) + ".");
            }
            if (controller.audioPage != null && !controller.audioPage.activeSelf)
                errors.Add("SettingsScene must open on the Audio page.");
            if (controller.graphicsPage != null && controller.graphicsPage.activeSelf)
                errors.Add("SettingsScene must not show Audio and Display pages at the same time.");
            if (controller.music != null && controller.music.gameObject.activeSelf)
                errors.Add("SettingsScene still shows a standalone Music toggle beside the Music volume slider.");
            TMP_Text fullscreenLabel = null;
            foreach (TMP_Text candidate in Resources.FindObjectsOfTypeAll<TMP_Text>())
            {
                if (candidate != null && candidate.gameObject.scene == scene && candidate.gameObject.name == "Fullscreen")
                {
                    fullscreenLabel = candidate;
                    break;
                }
            }
            if (fullscreenLabel == null || !fullscreenLabel.gameObject.activeSelf)
                errors.Add("SettingsScene must show a Fullscreen label beside its toggle.");
            if (controller.save != null && controller.signOut != null && controller.reset != null)
            {
                float saveX = ((RectTransform)controller.save.transform).anchoredPosition.x;
                float signOutX = ((RectTransform)controller.signOut.transform).anchoredPosition.x;
                float resetX = ((RectTransform)controller.reset.transform).anchoredPosition.x;
                if (Mathf.Abs(saveX) > 1f || signOutX >= 0f || resetX <= 0f)
                    errors.Add("SettingsScene actions must place Save All in the center, Sign Out on the left and Reset on the right.");
            }
            if (settings.muteToggle != null)
                errors.Add("SettingsScene still has a redundant Mute All toggle; Master controls all audio.");
            foreach (Button button in Resources.FindObjectsOfTypeAll<Button>())
            {
                if (button == null || button.gameObject.scene != scene || button.gameObject.name != "Fullscreen") continue;
                if (button.gameObject.activeSelf)
                    errors.Add("SettingsScene has a duplicate Fullscreen shortcut outside the Display page.");
            }
            foreach (GameObject duplicateClose in Resources.FindObjectsOfTypeAll<GameObject>())
            {
                if (duplicateClose != null && duplicateClose.scene == scene &&
                    duplicateClose.name == "Close" && duplicateClose.activeSelf)
                {
                    errors.Add("SettingsScene shows both Back and Close controls for the same navigation action.");
                    break;
                }
            }
            var labels = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            foreach (Button button in Resources.FindObjectsOfTypeAll<Button>())
            {
                if (button == null || button.gameObject.scene != scene) continue;
                TMP_Text label = button.GetComponentInChildren<TMP_Text>(true);
                if (label == null) continue;
                string key = label.text.Trim();
                labels.TryGetValue(key, out int count);
                labels[key] = count + 1;
            }

            foreach (string action in new[] { "SAVE ALL", "SIGN OUT", "RESET" })
            {
                labels.TryGetValue(action, out int count);
                if (count != 1)
                    errors.Add($"SettingsScene must have exactly one '{action}' button; found {count}.");
            }
            foreach (string obsolete in new[] { "APPLY", "MUTE ALL" })
            {
                if (labels.ContainsKey(obsolete))
                    errors.Add($"SettingsScene still contains the redundant '{obsolete}' action.");
            }
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static void ValidateOfficialCard(CardData card, List<string> errors)
    {
        string label = string.IsNullOrWhiteSpace(card.cardID) ? card.name : card.cardID;
        if (!Enum.IsDefined(typeof(CardEffectType), card.effectType) ||
            !CardEffectManager.SupportsEffect(card.effectType))
            errors.Add($"{label}: effect '{card.effectType}' is not implemented for official battle cards.");
        if (card.level < 1 || card.level > 4 || (card.element == CardElement.Metal && card.level != 4))
            errors.Add($"{label}: invalid level {card.level} for {card.element}.");
        if (card.element == CardElement.None)
            errors.Add($"{label}: official card has no element.");
        if (string.IsNullOrWhiteSpace(card.cardName) || string.IsNullOrWhiteSpace(card.description))
            errors.Add($"{label}: card name or gameplay description is blank.");
        if (card.cost < 1 || card.cost > 99)
            errors.Add($"{label}: invalid mana cost {card.cost}.");
        if (card.artwork == null && card.cardSprite == null)
            errors.Add($"{label}: card has no artwork or card sprite.");
        if (card.vfxPrefab == null)
            errors.Add($"{label}: card has no assigned gameplay VFX prefab.");
        if (card.audioClip == null)
            errors.Add($"{label}: official card has no assigned gameplay SFX clip.");
        if (card.cardID == "earth_stone_shield" &&
            (card.vfxPrefab == null || card.vfxPrefab.name != "VFX_Status_ShieldedOrbit_Emerald" ||
             card.vfxDurationType != CardData.VFXDurationType.UntilShieldBroken ||
             !HasAnimatedSpriteVFX(card.vfxPrefab, requireLoop: true, maxClipLength: float.PositiveInfinity)))
            errors.Add($"{label}: Stone Shield must use the looping emerald shield VFX until its shield breaks.");
        if (card.cardID == "wood_minor_heal" &&
            (card.vfxPrefab == null || card.vfxPrefab.name != "VFX_Nature_LotusBloom" ||
             card.vfxTarget != CardData.VFXTarget.Player || card.vfxLifetime < 1.12f ||
             !HasAnimatedSpriteVFX(card.vfxPrefab, requireLoop: false, maxClipLength: card.vfxLifetime)))
            errors.Add($"{label}: Minor Heal must use the complete Lotus Bloom animation on Player.");
        if (card.cardID == "earth_rock_throw" &&
            (card.vfxPrefab == null || card.vfxPrefab.name != "VFX_Impacts_CraterImpact" ||
             card.vfxTarget != CardData.VFXTarget.Enemy || card.vfxLifetime < 1.2f ||
             !HasAnimatedSpriteVFX(card.vfxPrefab, requireLoop: false, maxClipLength: card.vfxLifetime)))
            errors.Add($"{label}: Rock Throw must use the complete enemy targeted crater impact VFX.");
        if (card.cardID == "fire_fireball" &&
            (card.projectilePrefab == null || card.projectilePrefab.name != "FireballProjectile" ||
             card.vfxPrefab == null || card.vfxPrefab.name != "VFX_Fire_FireballImpact" ||
             card.vfxTarget != CardData.VFXTarget.Enemy || card.vfxLifetime < 1.05f ||
             !HasAnimatedSpriteVFX(card.vfxPrefab, requireLoop: false, maxClipLength: card.vfxLifetime)))
            errors.Add($"{label}: Fireball must use its projectile and complete enemy targeted fire impact VFX.");
        if (card.hitCount < 1)
            errors.Add($"{label}: hit count must be at least one.");
        if (card.effectType == CardEffectType.DoubleHit && card.EffectiveHitCount < 2)
            errors.Add($"{label}: DoubleHit must define at least two hits.");
        if (card.effectType == CardEffectType.Shield &&
            (card.shieldValue <= 0 || card.vfxTarget != CardData.VFXTarget.Player ||
             card.vfxDurationType != CardData.VFXDurationType.UntilShieldBroken))
            errors.Add($"{label}: shield value or shield VFX lifetime/target is invalid.");
        if (card.effectType == CardEffectType.Heal && card.healValue <= 0 && card.healPercentage <= 0f)
            errors.Add($"{label}: Heal effect has no healing amount.");
        if (card.effectType == CardEffectType.ProjectileDamage && card.baseDamage <= 0)
            errors.Add($"{label}: projectile damage must be positive.");
        if (card.effectType == CardEffectType.ApplyStatus && card.statusEffect == StatusEffectType.None)
            errors.Add($"{label}: ApplyStatus has no status effect.");
        if ((card.effectType == CardEffectType.ApplyStatus || card.effectType == CardEffectType.TimeStop ||
             card.effectType == CardEffectType.Regeneration || card.effectType == CardEffectType.Immortality ||
             card.effectType == CardEffectType.EarthBinding || card.effectType == CardEffectType.Immunity ||
             card.effectType == CardEffectType.SummonKuriana) && card.statusDuration < 1)
            errors.Add($"{label}: effect '{card.effectType}' requires a positive duration.");
        if (card.effectType == CardEffectType.Regeneration && card.healPercentage <= 0f && card.healValue <= 0)
            errors.Add($"{label}: Regeneration has no healing amount.");
        if (card.effectType == CardEffectType.HealthReduction && card.healthReduction <= 0)
            errors.Add($"{label}: HealthReduction must define a positive value.");
        if (card.effectType == CardEffectType.DoubleHit && card.baseDamage <= 0)
            errors.Add($"{label}: DoubleHit must define positive damage per hit.");
        if (card.element == CardElement.Metal && !card.oneTimeUse)
            errors.Add($"{label}: Metal summon must be one-time use in battle.");
    }

    private static bool HasAnimatedSpriteVFX(GameObject prefab, bool requireLoop, float maxClipLength)
    {
        if (prefab == null || prefab.GetComponentInChildren<SpriteRenderer>(true) == null)
            return false;
        Animator animator = prefab.GetComponentInChildren<Animator>(true);
        if (animator == null || animator.runtimeAnimatorController == null)
            return false;
        foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips)
        {
            if (clip == null) continue;
            if (requireLoop && clip.isLooping) return true;
            if (!requireLoop && !clip.isLooping && clip.length <= maxClipLength + 0.001f) return true;
        }
        return false;
    }

    private static void ValidateCampaignMap(string path, string[] campaignScenes, List<string> errors)
    {
        var scene = EditorSceneManager.OpenPreviewScene(path);
        try
        {
            var managers = new List<IslandStageManager>();
            IslandPlaceManager places = null;
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                managers.AddRange(root.GetComponentsInChildren<IslandStageManager>(true));
                if (places == null)
                    places = root.GetComponentInChildren<IslandPlaceManager>(true);
            }

            if (managers.Count != 1 || managers[0].Islands?.Length != campaignScenes.Length)
            {
                errors.Add($"{path}: expected one island manager with {campaignScenes.Length} islands.");
                return;
            }

            for (int index = 0; index < campaignScenes.Length; index++)
            {
                IslandStage island = managers[0].Islands[index];
                StageData data = island != null ? island.Data : null;
                if (data == null || data.order != index + 1 || data.sceneToLoad != campaignScenes[index])
                    errors.Add($"{path}: map slot {index + 1} must reference {campaignScenes[index]}.");
            }

            const int firstRegionIslandCount = 3;
            SerializedProperty firstRegion = places == null
                ? null : new SerializedObject(places).FindProperty("place1Stages");
            if (firstRegion == null || firstRegion.arraySize != firstRegionIslandCount)
            {
                errors.Add($"{path}: the ice region must unlock after the first three islands.");
                return;
            }

            for (int index = 0; index < firstRegionIslandCount; index++)
            {
                IslandStage island = managers[0].Islands[index];
                if (island == null || island.Data == null ||
                    firstRegion.GetArrayElementAtIndex(index).objectReferenceValue != island.Data)
                    errors.Add($"{path}: invalid ice unlock prerequisite in map slot {index + 1}.");
            }

            SerializedProperty thirdRegion = places == null
                ? null : new SerializedObject(places).FindProperty("place3Stages");
            if (thirdRegion == null || thirdRegion.arraySize != 1)
            {
                errors.Add($"{path}: the optional Chaos Rift region must contain its single bonus stage.");
                return;
            }

            IslandStage bonusIsland = managers[0].Islands[campaignScenes.Length - 1];
            if (bonusIsland == null || bonusIsland.Data == null || bonusIsland.Data.sceneToLoad != "ChaosRift" ||
                thirdRegion.GetArrayElementAtIndex(0).objectReferenceValue != bonusIsland.Data)
                errors.Add($"{path}: the final map slot and Chaos Rift bonus-stage region must reference ChaosRift.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static void ValidateCardSkillVFXBindings(string path, List<string> errors)
    {
        var scene = EditorSceneManager.OpenPreviewScene(path);
        try
        {
            var bindings = new List<CardSkillVFX>();
            foreach (GameObject root in scene.GetRootGameObjects())
                bindings.AddRange(root.GetComponentsInChildren<CardSkillVFX>(true));

            if (bindings.Count != 1)
            {
                errors.Add($"{path}: expected one CardSkillVFX component, found {bindings.Count}.");
                return;
            }

            SerializedObject serialized = new SerializedObject(bindings[0]);
            Transform player = serialized.FindProperty("player")?.objectReferenceValue as Transform;
            EnemySpawner spawner = serialized.FindProperty("enemySpawner")?.objectReferenceValue as EnemySpawner;
            CardEffectManager effects = serialized.FindProperty("cardEffectManager")?.objectReferenceValue as CardEffectManager;
            if (player == null || player.GetComponentInChildren<PlayerAnimationController>(true) == null)
                errors.Add($"{path}: CardSkillVFX has no valid Player target; defense/heal VFX cannot resolve their target.");
            if (spawner == null)
                errors.Add($"{path}: CardSkillVFX EnemySpawner reference is missing.");
            if (effects == null)
                errors.Add($"{path}: CardSkillVFX CardEffectManager reference is missing.");
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }

    private static GameObject[] ReadEnemyPool(string path, List<string> errors)
    {
        var scene = EditorSceneManager.OpenPreviewScene(path);
        try
        {
            foreach (GameObject root in scene.GetRootGameObjects())
            {
                EnemySpawner spawner = root.GetComponentInChildren<EnemySpawner>(true);
                if (spawner == null) continue;
                SerializedProperty property = new SerializedObject(spawner).FindProperty("enemyPrefabs");
                if (property == null || !property.isArray) break;
                var pool = new GameObject[property.arraySize];
                for (int i = 0; i < pool.Length; i++)
                    pool[i] = property.GetArrayElementAtIndex(i).objectReferenceValue as GameObject;
                return pool;
            }
            errors.Add($"{path}: EnemySpawner or enemy prefab list is missing.");
            return Array.Empty<GameObject>();
        }
        finally
        {
            EditorSceneManager.ClosePreviewScene(scene);
        }
    }
}
#endif
