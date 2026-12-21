#if UNITY_EDITOR
using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;

[InitializeOnLoad]
internal static class CampaignPlayModeQA
{
    private const string Running = "LUNA.CampaignQA.Running";
    private static readonly FieldInfo SaveRoot = typeof(LocalPlayerAccount)
        .GetField("testDataRoot", BindingFlags.Static | BindingFlags.NonPublic);
    private static int step;
    private static double deadline;
    private static double resultVisibleUntil;
    private static double gachaVisibleUntil;
    private static Sprite selectedGachaArt;
    private static int coinsBeforeQuests;
    private static int gemsBeforeQuests;
    private static double mainQuestsVisibleUntil;
    private static bool waitingForSideQuestRow;
    private static int walletStartingCoins;
    private static double walletVisibleUntil;
    private static int coinsBeforeReplay;
    private static int gemsBeforeReplay;
    private static long experienceBeforeReplay;
    private static RoundManager battle;
    private static CardManager cards;
    private static CardData attackCard;
    private static CardData shieldCard;
    private static CardData healCard;
    private static CardData greaterHealCard;
    private static CardData regenerationCard;
    private static bool sawShieldBreak;
    private static int woundedHp;
    private static bool sawHeal;
    private static int greaterHealStartHp;
    private static int clickExpectedGreaterHeal;
    private static int expectedRegenerationHeal;
    private static bool sawGreaterHealPopup;
    private static bool sawGreaterHealVfx;
    private static bool sawRegenerationPopup;
    private static bool sawRegenerationVfx;
    private static int startingMana;
    private static int manaAfterPayment;
    private static bool sawCardVfx;
    private static bool sawStarterProjectile;
    private static bool sawStarterManaSpend;
    private static bool sawMainCharacterDeathStart;
    private const int WardrobeBudget = 1200;
    private static int coinsAfterWardrobe;
    private static int nalaShieldBefore;
    private static int nalaHpBefore;
    private static CardData nalaCard;
    private static CardData timeStopClickCard;
    private static int playerHpBeforeTimeStopClick;
    private static CardData earthBindingClickCard;
    private static int earthBindingClickHpBefore;
    private static int earthBindingClickExpectedHp;
    private static int earthBindingClickShieldBefore;
    private static int earthBindingClickExpectedDurabilityAfter;
    private static bool earthBindingClickExpectedRoot;
    private static bool sawEarthBindingClickDamage;
    private static bool sawEarthBindingClickRoot;
    private static bool sawEarthBindingClickPull;
    private static bool sawEarthBindingClickVfx;
    private static float earthBindingClickDistanceBefore;
    private static CardData purificationClickCard;
    private static bool sawPurificationClickVfx;
    private static CardData earthCurseClickCard;
    private static int earthCurseClickExpectedHp;
    private static bool sawEarthCurseClickVfx;
    private static CardData immunityClickCard;
    private static CardData immortalityClickCard;
    private static CardData lisaClickCard;
    private static CardData mephilesClickCard;
    private static CardData rockThrowClickCard;
    private static CardData burningMagicClickCard;
    private static int rockThrowClickDurabilityBefore;
    private static int burningMagicClickDurabilityBefore;
    private static bool sawRockThrowClickVfx;
    private static bool sawBurningMagicClickVfx;
    private static CardData kurianaClickCard;
    private static CardData nalaClickCard;
    private static bool sawKurianaClickVfx;
    private static bool sawNalaClickVfx;
    private static int nalaClickShieldBefore;
    private static int nalaClickHpBefore;
    private static bool sawImmunityClickVfx;
    private static bool checkedImmunityClickCycle;

    static CampaignPlayModeQA()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Chaos Card/Game Completion/Run Isolated Campaign QA %#F9")]
    private static void Run() => OpenQa(false);

    [MenuItem("Chaos Card/Game Completion/Run Quest Journal QA %#F7")]
    private static void RunQuests() => OpenQa(true);

    private static void OpenQa(bool questsOnly)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/ChaosCardLobbyScene.unity");
        SessionState.SetBool(Running + ".QuestsOnly", questsOnly);
        SessionState.SetBool(Running, true);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayModeChanged(PlayModeStateChange change)
    {
        if (!SessionState.GetBool(Running, false))
            return;

        if (change == PlayModeStateChange.EnteredPlayMode)
        {
            try
            {
                string scratch = Path.Combine(Application.temporaryCachePath, "luna-campaign-" + Guid.NewGuid().ToString("N"));
                Directory.CreateDirectory(scratch);
                SessionState.SetString(Running + ".Scratch", scratch);
                SaveRoot.SetValue(null, scratch);
                _SaveData save = _SaveSystem.ReloadFromDisk();
                save.playerLevel = 6;
                save.coin = WardrobeBudget;
                save.hasWallet = true;
                save.equippedSkinId = "dragon";
                save.ownedSkinIds.Clear();
                save.ownedSkinIds.Add("dragon");
                save.hasEquippedDeck = true;
                save.equippedCardIds.Clear();
                save.equippedCardIds.Add("fire_duo_slash");
                _SaveSystem.ReportStageResult("stage_01", 2, 350);
                _SaveSystem.ReportStageResult("stage_02", 2, 350);
                step = 20;
                if (SessionState.GetBool(Running + ".QuestsOnly", false))
                    PrepareQuestChecks();
                resultVisibleUntil = 0;
                deadline = EditorApplication.timeSinceStartup + 60;
                EditorApplication.update += Tick;
            }
            catch (Exception error)
            {
                Abort(error);
            }
        }
        else if (change == PlayModeStateChange.ExitingPlayMode)
        {
            EditorApplication.update -= Tick;
        }
        else if (change == PlayModeStateChange.EnteredEditMode)
        {
            SaveRoot.SetValue(null, null);
            _SaveSystem.ReloadFromDisk();
            string root = SessionState.GetString(Running + ".Scratch", "");
            SessionState.EraseString(Running + ".Scratch");
            SessionState.EraseBool(Running);
            SessionState.EraseBool(Running + ".QuestsOnly");
            string temporaryRoot = Path.GetFullPath(Application.temporaryCachePath)
                .TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
            string scratchRoot = string.IsNullOrEmpty(root) ? "" : Path.GetFullPath(root);
            if (Directory.Exists(scratchRoot) && scratchRoot.StartsWith(temporaryRoot, StringComparison.OrdinalIgnoreCase) &&
                Path.GetFileName(scratchRoot).StartsWith("luna-campaign-", StringComparison.Ordinal))
                Directory.Delete(scratchRoot, recursive: true);
        }
    }

    private static void Tick()
    {
        try
        {
            if (greaterHealCard != null)
            {
                sawGreaterHealPopup |= HasCombatPopup($"+{clickExpectedGreaterHeal - greaterHealStartHp}");
                sawGreaterHealVfx |= greaterHealCard.vfxPrefab != null &&
                    GameObject.Find(greaterHealCard.vfxPrefab.name + "_Runtime") != null;
            }
            if (regenerationCard != null)
            {
                sawRegenerationPopup |= HasCombatPopup($"+{expectedRegenerationHeal}") || HasCombatPopup("REGEN");
                sawRegenerationVfx |= regenerationCard.vfxPrefab != null &&
                    GameObject.Find(regenerationCard.vfxPrefab.name + "_Runtime") != null;
            }
            if (earthBindingClickCard != null && cards != null && cards.cardEffectManager != null)
            {
                EnemyHealth bindingEnemy = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                if (bindingEnemy != null)
                {
                    sawEarthBindingClickDamage |= bindingEnemy.CurrentHP + cards.cardEffectManager.GetEnemyShield() <=
                        earthBindingClickExpectedDurabilityAfter;
                    sawEarthBindingClickRoot |= cards.cardEffectManager.IsEnemyRooted;
                    PlayerAnimationController actor = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>();
                    if (actor != null)
                    {
                        float currentDistance = Mathf.Abs(bindingEnemy.transform.root.position.x - actor.transform.root.position.x);
                        sawEarthBindingClickPull |= currentDistance + 0.05f < earthBindingClickDistanceBefore;
                    }
                }
                sawEarthBindingClickVfx |= earthBindingClickCard.vfxPrefab != null &&
                    GameObject.Find(earthBindingClickCard.vfxPrefab.name + "_Runtime") != null;
            }
            if (purificationClickCard != null)
                sawPurificationClickVfx |= purificationClickCard.vfxPrefab != null &&
                    GameObject.Find(purificationClickCard.vfxPrefab.name + "_Runtime") != null;
            if (earthCurseClickCard != null)
                sawEarthCurseClickVfx |= earthCurseClickCard.vfxPrefab != null &&
                    GameObject.Find(earthCurseClickCard.vfxPrefab.name + "_Runtime") != null;
            if (immunityClickCard != null)
                sawImmunityClickVfx |= immunityClickCard.vfxPrefab != null &&
                    GameObject.Find(immunityClickCard.vfxPrefab.name + "_Runtime") != null;
            if (rockThrowClickCard != null)
                sawRockThrowClickVfx |= rockThrowClickCard.vfxPrefab != null &&
                    GameObject.Find(rockThrowClickCard.vfxPrefab.name + "_Runtime") != null;
            if (burningMagicClickCard != null)
                sawBurningMagicClickVfx |= burningMagicClickCard.vfxPrefab != null &&
                    GameObject.Find(burningMagicClickCard.vfxPrefab.name + "_Runtime") != null;
            if (kurianaClickCard != null)
                sawKurianaClickVfx |= kurianaClickCard.vfxPrefab != null &&
                    GameObject.Find(kurianaClickCard.vfxPrefab.name + "_Runtime") != null;
            if (nalaClickCard != null)
                sawNalaClickVfx |= nalaClickCard.vfxPrefab != null &&
                    GameObject.Find(nalaClickCard.vfxPrefab.name + "_Runtime") != null;
            if (EditorApplication.timeSinceStartup >= deadline)
                throw new InvalidOperationException("Timed out at step " + step);

            int stepAtTickStart = step;
            double deadlineAtTickStart = deadline;
            switch (step)
            {
                case 0:
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (battle == null || battle.CurrentRound != 1) return;
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    Require(LunaLocalization.Translate("BLOCK 12", true) == "CHẶN 12" &&
                        LunaLocalization.Translate("CHẶN 12", false) == "BLOCK 12" &&
                        LunaLocalization.Translate("+20 SHIELD", true) == "+20 KHIÊN" &&
                        LunaLocalization.Translate("REVIVE +35 HP", true) == "HỒI SINH +35 HP" &&
                        LunaLocalization.Translate("IMMORTAL", true) == "BẤT TỬ" &&
                        LunaLocalization.Translate("CRIT -12", true) == "CHÍ MẠNG -12" &&
                        LunaLocalization.Translate("CHÍ MẠNG -12", false) == "CRIT -12" &&
                        LunaLocalization.Translate("FROZEN - CANNOT PLAY", true) == "ĐANG ĐÓNG BĂNG - KHÔNG THỂ DÙNG THẺ" &&
                        LunaLocalization.Translate("Ready to claim", true) == "Sẵn sàng nhận" &&
                        LunaLocalization.Translate("Objective complete. Your reward is ready.", true) == "Đã hoàn thành mục tiêu. Phần thưởng đang chờ bạn." &&
                        LunaLocalization.Translate("Main Quests  ·  2 ready", true) == "Các nhiệm vụ chính  ·  2 sẵn sàng" &&
                        LunaLocalization.Translate("Test purchase  ·  +40 Gems  ·  No payment", true) == "Nạp thử  ·  +40 ngọc  ·  Không thu tiền" &&
                        LunaLocalization.Translate("Đã nhận", false) == "Claimed" &&
                        LunaLocalization.Translate("CARD RECEIVED", true) == "ĐÃ NHẬN THẺ" &&
                        LunaLocalization.Translate("Đã thêm vào Bộ sưu tập", false) == "Added to Collection" &&
                        LunaLocalization.Translate("ENERGY: 8 / 10", true) == "NĂNG LƯỢNG: 8 / 10" &&
                        LunaLocalization.Translate("NĂNG LƯỢNG: 8 / 10", false) == "ENERGY: 8 / 10" &&
                        LunaLocalization.Translate("Lv. 7     EXP 75/350     Coin 2930     Stars 4/18", true) == "CẤP 7     EXP 75/350     XU 2930     SAO 4/18" &&
                        LunaLocalization.Translate("CẤP 7     EXP 75/350     XU 2930     SAO 4/18", false) == "Lv. 7     EXP 75/350     Coin 2930     Stars 4/18",
                        "Combat, quest, wallet, battle rewards and campaign HUD copy translate between both locales");
                    attackCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_fire_duo_slash.asset");
                    Require(cards != null && attackCard != null, "Battle card and manager are available");
                    Require(EquippedDeckManager.Instance == null &&
                        cards.deckManager.hand.Count == 1 && cards.deckManager.hand[0] == attackCard,
                        "Battle loads the saved deck without first visiting the shop");
                    var deck = new SerializedObject(cards.deckManager);
                    deck.FindProperty("useEquippedDeck").boolValue = false;
                    deck.ApplyModifiedPropertiesWithoutUndo();
                    cards.deckManager.masterDeck.Clear();
                    cards.deckManager.masterDeck.Add(attackCard);
                    cards.deckManager.InitializeDeck();
                    step = 7;
                    break;
                case 1:
                    if (battle.CurrentRound != 2) return;
                    DefeatEnemy("GreenGoblem");
                    step++;
                    break;
                case 2:
                    if (!_SaveSystem.Load().Get("stage_03").cleared) return;
                    _SaveData victory = _SaveSystem.ReloadFromDisk();
                    Require(battle.EarnedStars >= 1 && battle.EarnedStars <= 3 &&
                        victory.Get("stage_03").bestStars == battle.EarnedStars && victory.battlesWon == 1 &&
                        victory.coin == coinsAfterWardrobe + battle.ActiveStage.GetRewardCoin(battle.ActiveDifficulty) &&
                        victory.gem == battle.ActiveStage.GetFirstClearGem(), "Victory persists stars and rewards");
                    if (!CheckResultAndClick(true, "nextButton")) return;
                    step++;
                    break;
                case 3:
                    var map = UnityEngine.Object.FindFirstObjectByType<IslandPlaceManager>();
                    var islands = UnityEngine.Object.FindFirstObjectByType<IslandStageManager>();
                    if (map == null || islands == null || islands.CurrentIndex < 0) return;
                    Require(map.CurrentPlace == 1, "LV3 returns to the first region");
                    Require(map.IsPlace1Completed(), "Three cleared land islands unlock the ice region");
                    map.NextPlace();
                    Require(map.CurrentPlace == 2, "Ice region opens");
                    Require(islands.IsIslandUnlocked(3), "ICE1 is playable");
                    Require(!islands.IsIslandUnlocked(4), "ICE2 begins locked");
                    deadline = EditorApplication.timeSinceStartup + 60;
                    GameSession.CurrentStage = islands.GetIsland(3).Data;
                    SceneManager.LoadScene(GameSession.CurrentStage.sceneToLoad);
                    step++;
                    break;
                case 4:
                    var ice = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    // CurrentRound defaults to 1 before RoundManager.Start has spawned the enemy,
                    // attached ArenaEffects and prepared the first intent. Wait for the real
                    // player-turn cue instead of treating scene-load timing as a gameplay failure.
                    if (ice == null || ice.ActiveStage == null || ice.CurrentRound != 1) return;
                    if (!ice.BattleFinished)
                        Require(ArenaEffects.HasEnemyIntentPreview,
                            "ICE1 shows the enemy action and damage preview during the player turn");
                    if (!ice.BattleFinished) ice.PlayerDefeated();
                    _SaveData defeat = _SaveSystem.ReloadFromDisk();
                    Require(!defeat.Get("stage_04").cleared && defeat.battlesWon == 1 && defeat.battlesPlayed == 2,
                        "Defeat records attempt without clearing ICE1");
                    battle = ice;
                    if (!CheckResultAndClick(false, "againButton")) return;
                    step++;
                    break;
                case 5:
                    var retry = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (retry == null || retry == battle || retry.CurrentRound != 1) return;
                    Require(!retry.BattleFinished, "Retry starts a fresh battle");
                    battle = retry;
                    var warrior = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>();
                    Require(warrior != null, "Retry has a player animation controller");
                    SpriteRenderer playerRenderer = warrior.GetComponentInChildren<SpriteRenderer>();
                    Require(playerRenderer != null, "Retry has a player sprite renderer");
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    var retryEffects = cards != null ? cards.cardEffectManager : null;
                    var retryStatuses = retryEffects != null
                        ? retryEffects.GetComponent<PlayerStatusController>() : null;
                    Require(retryStatuses != null, "Retry has player defensive status controller");
                    var stunCleanse = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_stun_cleanse.asset");
                    Require(stunCleanse != null && cards.handManager != null && cards.deckManager != null,
                        "Stun Cleanse data and battle hand are available");
                    var blockedCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_stone_shield.asset");
                    Require(blockedCard != null, "A defensive card is available for status restriction checks");
                    cards.deckManager.hand.Clear();
                    cards.deckManager.hand.Add(blockedCard);
                    cards.handManager.RefreshHand();
                    cards.turnManager.RecoverEnergy(cards.turnManager.MaxEnergy);
                    int manaBeforeStunBlock = cards.turnManager.CurrentEnergy;
                    retryStatuses.ApplyStun(1);
                    Require(ClickCardInput(blockedCard), "A card click is dispatched while Stunned");
                    Require(!cards.IsUsingCard && cards.deckManager.hand.Contains(blockedCard) &&
                        cards.turnManager.CurrentEnergy == manaBeforeStunBlock &&
                        HasCombatPopup("STUNNED - USE CLEANSE"),
                        "Stun explains the restriction without spending Mana or removing the card");
                    cards.deckManager.hand.Clear();
                    cards.deckManager.hand.Add(stunCleanse);
                    cards.handManager.RefreshHand();
                    manaAfterPayment = startingMana = cards.turnManager.CurrentEnergy;
                    cards.turnManager.OnEnergyChanged += () =>
                        manaAfterPayment = Math.Min(manaAfterPayment, cards.turnManager.CurrentEnergy);
                    Require(cards.battleStateMachine.IsPlayerTurn() && ClickSupportCard(stunCleanse),
                        "Stun Cleanse can be clicked during a real stunned player turn");
                    step = 65;
                    break;
                case 65:
                    if (cards == null || cards.IsUsingCard || cards.battleStateMachine == null ||
                        !cards.battleStateMachine.IsPlayerTurn() ||
                        UnityEngine.Object.FindFirstObjectByType<OneCardTurnController>().ActionUsedThisTurn ||
                        UnityEngine.Object.FindFirstObjectByType<EndButton>().IsResolvingTurn)
                        return;
                    var cleanseEffects = cards.cardEffectManager;
                    var cleanseStatuses = cleanseEffects.GetComponent<PlayerStatusController>();
                    var cleanCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_stun_cleanse.asset");
                    Require(!cleanseStatuses.HasStun,
                        "Stun Cleanse click removes Stun; remaining turns: " + cleanseStatuses.StunTurns);
                    Require(cards.deckManager.discardPile.Contains(cleanCard) ||
                        cards.deckManager.drawPile.Contains(cleanCard) ||
                        cards.deckManager.hand.Contains(cleanCard) ||
                        cards.deckManager.exhaustedCards.Contains(cleanCard),
                        "Stun Cleanse remains in the valid deck cycle after the automatic reshuffle");
                    Require(manaAfterPayment == startingMana - cleanCard.cost,
                        "Stun Cleanse charges exactly its Mana cost before the turn refresh");
                    var frozenCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_stone_shield.asset");
                    cards.deckManager.hand.Clear();
                    cards.deckManager.hand.Add(frozenCard);
                    cards.handManager.RefreshHand();
                    cards.turnManager.RecoverEnergy(cards.turnManager.MaxEnergy);
                    int manaBeforeFreezeBlock = cards.turnManager.CurrentEnergy;
                    cleanseStatuses.ApplyFreeze(1);
                    bool wasVietnameseAtFreezeBlock = LunaLocalization.IsVietnamese;
                    try
                    {
                        LunaLocalization.SetVietnamese(true);
                        Require(ClickCardInput(frozenCard), "A card click is dispatched while Frozen");
                        Require(!cards.IsUsingCard && cards.deckManager.hand.Contains(frozenCard) &&
                            cards.turnManager.CurrentEnergy == manaBeforeFreezeBlock &&
                            HasCombatPopup("FROZEN - CANNOT PLAY"),
                            "Freeze shows its Vietnamese restriction without spending Mana or removing the card");
                    }
                    finally
                    {
                        LunaLocalization.SetVietnamese(wasVietnameseAtFreezeBlock);
                    }
                    cleanseStatuses.ApplyStun(1);
                    var turnEnd = UnityEngine.Object.FindFirstObjectByType<EndButton>();
                    turnEnd.EndTurn();
                    Require(turnEnd.IsResolvingTurn && cards.battleStateMachine.IsEnemyTurn(),
                        "Combined Freeze and Stun enter the real end-turn sequence");
                    Require(cleanseStatuses.HasStun && cleanseStatuses.HasFreeze,
                        "Stun/Freeze duration remains until the actual skipped player turn, not when End Turn is pressed");
                    step = 66;
                    break;
                case 66:
                    if (UnityEngine.Object.FindFirstObjectByType<EndButton>().IsResolvingTurn ||
                        !cards.battleStateMachine.IsPlayerTurn()) return;
                    var resumedEffects = cards.cardEffectManager;
                    var resumedStatuses = resumedEffects.GetComponent<PlayerStatusController>();
                    Require(!resumedStatuses.HasStun && !resumedStatuses.HasFreeze,
                        "Combined Freeze and Stun consume their durations and return control to the player");
                    resumedStatuses.ApplyStun(1);
                    Require(resumedStatuses.HasPendingStunCleanseGrace &&
                        resumedStatuses.ConsumeStunCleanseGrace() && !resumedStatuses.HasPendingStunCleanseGrace,
                        "A newly applied Stun grants one Cleanse window");
                    Require(!resumedStatuses.ConsumeStunCleanseGrace() &&
                        resumedStatuses.ConsumeSkippedTurn() && !resumedStatuses.HasStun,
                        "An unused Cleanse cannot repeatedly prevent the following Stun skip");
                    Debug.Log("[LUNA Campaign QA] Passed Stun Cleanse card click and combined Freeze/Stun turn recovery.");
                    var statusEffectsAfterTurn = cards.cardEffectManager;
                    var statusesAfterTurn = statusEffectsAfterTurn.GetComponent<PlayerStatusController>();
                    statusesAfterTurn.ApplyPoison(2, 2);
                    statusesAfterTurn.ApplyBurn(3, 2);
                    var purification = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_purification.asset");
                    Require(purification != null, "Purification card data is available");
                    statusEffectsAfterTurn.ExecuteCardEffect(purification);
                    Require(!statusesAfterTurn.HasPoison && !statusesAfterTurn.HasBurn,
                        "Purification removes both damage-over-time effects");
                    var stoneShield = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_stone_shield.asset");
                    Require(stoneShield != null, "Stone Shield card data is available");
                    statusEffectsAfterTurn.ExecuteCardEffect(stoneShield);
                    int hpBeforeDot = statusEffectsAfterTurn.GetPlayerHP();
                    int shieldBeforeDot = statusEffectsAfterTurn.GetPlayerShield();
                    statusesAfterTurn.ApplyPoison(2, 1);
                    statusesAfterTurn.ApplyBurn(3, 1);
                    statusesAfterTurn.ProcessTurnEndEffects();
                    Require(statusEffectsAfterTurn.GetPlayerHP() == hpBeforeDot - 5 &&
                        statusEffectsAfterTurn.GetPlayerShield() == shieldBeforeDot &&
                        !statusesAfterTurn.HasPoison && !statusesAfterTurn.HasBurn,
                        "Poison and Burn tick once, bypass Shield, and expire cleanly");
                    var timeStop = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_time_stop.asset");
                    Require(timeStop != null, "Time Stop card data is available");
                    statusEffectsAfterTurn.ExecuteCardEffect(timeStop);
                    Require(statusEffectsAfterTurn.ConsumeEnemyTimeStop() && !statusEffectsAfterTurn.ConsumeEnemyTimeStop(),
                        "Time Stop cancels exactly one enemy action");
                    statusesAfterTurn.ApplyImmortality(1);
                    statusEffectsAfterTurn.TakeAttackDamage(int.MaxValue, false);
                    Require(statusEffectsAfterTurn.GetPlayerHP() == 1 && !battle.BattleFinished &&
                        statusEffectsAfterTurn.GetComponentsInChildren<TextMeshPro>().Any(label =>
                            label.gameObject.name == "Combat Popup" &&
                            label.text == LunaLocalization.Translate("IMMORTAL")),
                        "Immortality holds the player at 1 HP and reports the save clearly");
                    statusesAfterTurn.FinishEnemyAction();
                    statusesAfterTurn.ApplyRevive(0.35f);
                    statusEffectsAfterTurn.TakeAttackDamage(int.MaxValue, false);
                    int revivedHp = Mathf.CeilToInt(statusEffectsAfterTurn.GetMaxPlayerHP() * 0.35f);
                    Require(statusEffectsAfterTurn.GetPlayerHP() == revivedHp && !statusesAfterTurn.HasRevive &&
                        !battle.BattleFinished && statusEffectsAfterTurn.GetComponentsInChildren<TextMeshPro>().Any(label =>
                            label.gameObject.name == "Combat Popup" && label.text == $"REVIVE +{revivedHp} HP"),
                        "Revive restores its configured HP once and displays the restored amount");
                    int regenAmount = Mathf.CeilToInt(statusEffectsAfterTurn.GetMaxPlayerHP() * 0.08f);
                    statusesAfterTurn.ApplyRegeneration(0.08f, 1);
                    statusesAfterTurn.FinishEnemyAction();
                    Require(statusEffectsAfterTurn.GetPlayerHP() == revivedHp + regenAmount &&
                        statusesAfterTurn.RegenerationTurns == 0,
                        "Regeneration heals once at enemy-turn end and expires at its duration");
                    var immunity = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_immunity.asset");
                    Require(immunity != null, "Immunity card data is available");
                    statusEffectsAfterTurn.ExecuteCardEffect(immunity);
                    statusesAfterTurn.ApplyPoison(9, 2);
                    statusesAfterTurn.ApplyStun(2);
                    Require(statusesAfterTurn.ImmunityTurns == immunity.statusDuration &&
                        !statusesAfterTurn.HasPoison && !statusesAfterTurn.HasStun,
                        "Immunity card prevents incoming Poison and Stun");
                    statusesAfterTurn.FinishEnemyAction();
                    Require(statusesAfterTurn.ImmunityTurns == immunity.statusDuration - 1,
                        "Immunity duration advances once after an enemy action");
                    statusesAfterTurn.RemoveStun();

                    var mephiles = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_mephiles.asset");
                    Require(mephiles != null, "Mephiles summon card data is available");
                    statusEffectsAfterTurn.ExecuteCardEffect(mephiles);
                    int guardedHp = statusEffectsAfterTurn.GetPlayerHP();
                    statusEffectsAfterTurn.TakeAttackDamage(5, true);
                    Require(statusEffectsAfterTurn.GetPlayerHP() == guardedHp &&
                        statusesAfterTurn.PhysicalBlocks == 0 && HasCombatPopup("GUARDED"),
                        "Mephiles blocks one physical hit and reports the guard");
                    statusEffectsAfterTurn.TakeAttackDamage(1, false);
                    Require(statusEffectsAfterTurn.GetPlayerHP() == guardedHp - 1,
                        "Mephiles physical guard does not block a magical hit");
                    Debug.Log("[LUNA Campaign QA] Passed Freeze, Stun Cleanse, Purification, DoT/Shield, Time Stop, Immunity, Mephiles Guard, Immortality, Revive and Regeneration status checks.");

                    var earthBinding = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_binding.asset");
                    var earthCurse = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_curse.asset");
                    var flameSlash = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_fire_flame_slash.asset");
                    var enemyBar = UnityEngine.Object.FindFirstObjectByType<EnemyHPBar>();
                    Require(earthBinding != null && earthBinding.baseDamage > 0 && earthCurse != null && flameSlash != null && enemyBar != null,
                        "Earth Curse, follow-up attack and enemy status HUD are available");
                    int enemyHpBeforeBinding = statusEffectsAfterTurn.GetEnemyHP();
                    statusEffectsAfterTurn.ExecuteCardEffect(earthBinding);
                    Require(statusEffectsAfterTurn.GetEnemyHP() == enemyHpBeforeBinding - earthBinding.baseDamage,
                        "Earth Binding deals authored damage when its control effect resolves");
                    Require(statusEffectsAfterTurn.IsEnemyRooted &&
                        statusEffectsAfterTurn.EnemyRootTurns == earthBinding.statusDuration,
                        "Earth Binding applies its authored Root duration after dealing damage to a melee enemy");
                    statusEffectsAfterTurn.AdvanceEnemyControlDurations();
                    Require(!statusEffectsAfterTurn.IsEnemyRooted && statusEffectsAfterTurn.EnemyRootTurns == 0,
                        "Earth Binding Root expires after its configured enemy action");
                    // Keep the later exact-damage assertion independent from Earth Binding's hit.
                    // Otherwise a 35 HP campaign enemy can die before the 18 + 15 damage check.
                    EnemyHealth breakTestEnemy = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(breakTestEnemy != null && !breakTestEnemy.IsDead,
                        "A live enemy is available for the Break damage check");
                    breakTestEnemy.Heal(breakTestEnemy.MaxHP);
                    int enemyHpBeforeCurse = statusEffectsAfterTurn.GetEnemyHP();
                    statusEffectsAfterTurn.ApplyEnemyShield(20);
                    statusEffectsAfterTurn.ExecuteCardEffect(earthCurse);
                    Require(statusEffectsAfterTurn.GetEnemyHP() == enemyHpBeforeCurse - 18 &&
                        statusEffectsAfterTurn.GetEnemyShield() == 0 &&
                        statusEffectsAfterTurn.EnemyBreakTurns == 1,
                        "Earth Curse deals capped direct damage, shatters Shield and applies one-turn Break");
                    statusEffectsAfterTurn.ExecuteCardEffect(flameSlash);
                    Require(statusEffectsAfterTurn.GetEnemyHP() == enemyHpBeforeCurse - 33,
                        "Break increases the following 12-damage card to 15 damage");
                    enemyBar.SetStatusReadout("<color=#FF8C5A>Break 1</color>");
                    Transform badgeRow = enemyBar.GetComponentsInChildren<Transform>(true)
                        .FirstOrDefault(t => t.name == "Status Badge Row");
                    Require(badgeRow != null && badgeRow.GetComponentsInChildren<Image>(true)
                        .Any(image => image.name == "Icon" && image.sprite != null),
                        "Enemy status HUD builds a Break badge with its authored sprite icon");
                    ValidateStunTooltip(enemyBar, badgeRow);
                    statusEffectsAfterTurn.AdvanceEnemyControlDurations();
                    Require(statusEffectsAfterTurn.EnemyBreakTurns == 0,
                        "Break expires at the end of the enemy action");

                    CardData weakQaCard = ScriptableObject.CreateInstance<CardData>();
                    weakQaCard.cardID = "qa_weak_status";
                    weakQaCard.effectType = CardEffectType.ApplyStatus;
                    weakQaCard.targetType = CardTargetType.SingleEnemy;
                    weakQaCard.statusEffect = StatusEffectType.Weak;
                    weakQaCard.statusDuration = 2;
                    weakQaCard.effectChance = 100f;
                    int unweakenedAttack = statusEffectsAfterTurn.CalculateEnemyAttackDamage(20);
                    statusEffectsAfterTurn.ExecuteCardEffect(weakQaCard);
                    int weakenedAttack = statusEffectsAfterTurn.CalculateEnemyAttackDamage(20);
                    int expectedWeakAttack = Mathf.Max(1, Mathf.RoundToInt(
                        20 * StageData.EnemyAttackMultiplier(battle.ActiveDifficulty) * 0.75f));
                    Require(statusEffectsAfterTurn.EnemyWeakTurns == 2 &&
                        weakenedAttack == expectedWeakAttack && weakenedAttack < unweakenedAttack,
                        "Weak reduces enemy attack damage by 25% and uses its authored duration");
                    enemyBar.SetStatusReadout("<color=#B7B8FF>Weak 2</color>");
                    Require(badgeRow.GetComponentsInChildren<Image>(true)
                        .Any(image => image.name == "Icon" && image.sprite != null),
                        "Weak status HUD builds a visible status icon");
                    statusEffectsAfterTurn.AdvanceEnemyControlDurations();
                    Require(statusEffectsAfterTurn.EnemyWeakTurns == 1 &&
                        statusEffectsAfterTurn.CalculateEnemyAttackDamage(20) == weakenedAttack,
                        "Weak persists for the remaining enemy action");
                    statusEffectsAfterTurn.AdvanceEnemyControlDurations();
                    Require(statusEffectsAfterTurn.EnemyWeakTurns == 0 &&
                        statusEffectsAfterTurn.CalculateEnemyAttackDamage(20) == unweakenedAttack,
                        "Weak expires after its configured enemy actions");
                    UnityEngine.Object.DestroyImmediate(weakQaCard);
                    Debug.Log("[LUNA Campaign QA] Passed Earth Curse Break, Weak damage reduction and duration, shield shatter, +25% direct card damage, expiry and status badge creation.");

                    timeStopClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_time_stop.asset");
                    Require(timeStopClickCard != null, "Time Stop card is available for click-path QA");
                    cards.deckManager.hand.Clear();
                    cards.deckManager.hand.Add(timeStopClickCard);
                    cards.handManager.RefreshHand();
                    cards.turnManager.RecoverEnergy(cards.turnManager.MaxEnergy);
                    playerHpBeforeTimeStopClick = statusEffectsAfterTurn.GetPlayerHP();
                    Require(ClickSupportCard(timeStopClickCard), "Time Stop is clicked through the battle hand UI");
                    step = 69;
                    break;
                case 67:
                    var remainingEffects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    var effectEnemy = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(remainingEffects != null && effectEnemy != null && !effectEnemy.IsDead,
                        "A live battle is available for official card effect regression");

                    var rockThrow = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_rock_throw.asset");
                    var burningMagic = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_fire_burning_magic.asset");
                    Require(rockThrow != null && burningMagic != null,
                        "Rock Throw and Burning Magic card data are available");
                    effectEnemy.Heal(effectEnemy.MaxHP);
                    int hpBeforeRock = effectEnemy.CurrentHP;
                    remainingEffects.ExecuteCardEffect(rockThrow);
                    Require(effectEnemy.CurrentHP == hpBeforeRock - rockThrow.baseDamage,
                        "Rock Throw deals its authored damage on impact");
                    effectEnemy.Heal(effectEnemy.MaxHP);
                    int hpBeforeBurn = effectEnemy.CurrentHP;
                    remainingEffects.ExecuteCardEffect(burningMagic);
                    Require(effectEnemy.CurrentHP == hpBeforeBurn - burningMagic.baseDamage &&
                        remainingEffects.EnemyBurnTurns == burningMagic.statusDuration,
                        "Burning Magic deals direct damage and applies its authored Burn duration");

                    var greaterHeal = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_greater_heal.asset");
                    var regeneration = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_regeneration.asset");
                    var immortality = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_immortality.asset");
                    var lisa = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_lisa.asset");
                    var kuriana = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_kuriana.asset");
                    var nala = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_nala.asset");
                    Require(greaterHeal != null && regeneration != null && immortality != null &&
                        lisa != null && kuriana != null && nala != null,
                        "Remaining official heal and Metal summon cards are available");

                    var playerStatuses = remainingEffects.GetComponent<PlayerStatusController>();
                    int hpToHeal = remainingEffects.GetPlayerHP();
                    if (remainingEffects.GetPlayerShield() > 0)
                        remainingEffects.TakeAttackDamage(remainingEffects.GetPlayerShield() + 10, false);
                    else if (hpToHeal >= remainingEffects.GetMaxPlayerHP())
                        remainingEffects.TakeAttackDamage(10, false);
                    hpToHeal = remainingEffects.GetPlayerHP();
                    int expectedGreaterHeal = Mathf.Min(remainingEffects.GetMaxPlayerHP(),
                        hpToHeal + Mathf.CeilToInt(remainingEffects.GetMaxPlayerHP() * greaterHeal.healPercentage));
                    remainingEffects.ExecuteCardEffect(greaterHeal);
                    Require(remainingEffects.GetPlayerHP() == expectedGreaterHeal,
                        "Greater Heal restores its authored 20% max HP");

                    int hpBeforeRegeneration = remainingEffects.GetPlayerHP();
                    remainingEffects.ExecuteCardEffect(regeneration);
                    Require(playerStatuses.RegenerationTurns == regeneration.statusDuration,
                        "Regeneration card applies its configured duration");
                    playerStatuses.FinishEnemyAction();
                    int expectedRegeneration = Mathf.Min(remainingEffects.GetMaxPlayerHP(), hpBeforeRegeneration +
                        Mathf.CeilToInt(remainingEffects.GetMaxPlayerHP() * regeneration.healPercentage));
                    Require(remainingEffects.GetPlayerHP() == expectedRegeneration &&
                        playerStatuses.RegenerationTurns == regeneration.statusDuration - 1,
                        "Regeneration card heals once and advances one turn");

                    remainingEffects.ExecuteCardEffect(immortality);
                    Require(playerStatuses.ImmortalityTurns == immortality.statusDuration,
                        "Immortality card applies its authored fatal protection");
                    playerStatuses.FinishEnemyAction();
                    remainingEffects.ExecuteCardEffect(lisa);
                    Require(playerStatuses.HasRevive, "Lisa arms her one-time revival");
                    remainingEffects.TakeAttackDamage(int.MaxValue, false);
                    Require(!remainingEffects.IsPlayerDefeated && !battle.BattleFinished && !playerStatuses.HasRevive &&
                        remainingEffects.GetPlayerHP() == Mathf.CeilToInt(remainingEffects.GetMaxPlayerHP() * lisa.healPercentage),
                        "Lisa revives the player at her configured HP before Defeat");

                    remainingEffects.ExecuteCardEffect(kuriana);
                    Require(remainingEffects.IsEnemySkillLocked,
                        "Kuriana blocks enemy skills while preserving normal attacks");
                    remainingEffects.AdvanceEnemyControlDurations();
                    Require(remainingEffects.IsEnemySkillLocked,
                        "Kuriana skill lock remains active for the configured duration");
                    remainingEffects.AdvanceEnemyControlDurations();
                    Require(!remainingEffects.IsEnemySkillLocked,
                        "Kuriana skill lock expires after its configured enemy actions");

                    effectEnemy.Heal(effectEnemy.MaxHP);
                    remainingEffects.ApplyEnemyShield(50);
                    nalaShieldBefore = remainingEffects.GetEnemyShield();
                    nalaHpBefore = effectEnemy.CurrentHP;
                    nalaCard = nala;
                    remainingEffects.ExecuteCardEffect(nalaCard);
                    step = 68;
                    break;
                case 68:
                    var nalaEffects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    var nalaEnemy = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    if (nalaEffects == null || nalaEffects.IsResolvingCardEffect) return;
                    Require(nalaEnemy != null &&
                        nalaEffects.GetEnemyShield() == nalaShieldBefore - nalaCard.baseDamage * nalaCard.EffectiveHitCount &&
                        nalaEnemy.CurrentHP == nalaHpBefore,
                        "Nala performs all three authored attacks before leaving the shielded target alive");
                    Debug.Log("[LUNA Campaign QA] Passed Rock Throw, Burning Magic, Greater Heal, Regeneration, Immortality, Lisa, Kuriana and all three Nala hits through their official CardData effects.");

                    earthBindingClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_binding.asset");
                    Require(earthBindingClickCard != null && earthBindingClickCard.baseDamage > 0,
                        "Earth Binding click-path card and authored damage are available");
                    EnemyHealth bindingTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    PlayerAnimationController bindingActor = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>();
                    EnemyAttack bindingAttack = bindingTarget != null
                        ? bindingTarget.GetComponentInParent<EnemyAttack>() ?? bindingTarget.GetComponentInChildren<EnemyAttack>(true)
                        : null;
                    Require(bindingTarget != null && bindingActor != null && bindingAttack != null,
                        "Earth Binding has a real enemy attack and player target");
                    bindingTarget.Heal(bindingTarget.MaxHP);
                    ClearEnemyDamageOverTimeForIsolatedCardCheck(UnityEngine.Object.FindFirstObjectByType<CardEffectManager>());
                    earthBindingClickHpBefore = bindingTarget.CurrentHP;
                    earthBindingClickShieldBefore = nalaEffects.GetEnemyShield();
                    int expectedBindingDamage = earthBindingClickCard.baseDamage;
                    if (nalaEffects.EnemyBreakTurns > 0)
                        expectedBindingDamage = Mathf.Max(1, Mathf.CeilToInt(expectedBindingDamage * 1.25f));
                    earthBindingClickExpectedHp = Mathf.Max(0, earthBindingClickHpBefore - expectedBindingDamage);
                    earthBindingClickExpectedDurabilityAfter = earthBindingClickHpBefore + earthBindingClickShieldBefore - expectedBindingDamage;
                    earthBindingClickExpectedRoot = !bindingAttack.IsRanged;
                    earthBindingClickDistanceBefore = Mathf.Abs(
                        bindingTarget.transform.root.position.x - bindingActor.transform.root.position.x);
                    sawEarthBindingClickDamage = false;
                    sawEarthBindingClickRoot = false;
                    sawEarthBindingClickPull = false;
                    sawEarthBindingClickVfx = false;
                    SetSupportCardInHand(earthBindingClickCard);
                    Require(ClickSupportCard(earthBindingClickCard),
                        "Earth Binding is clicked through the battle hand UI");
                    step = 76;
                    break;
                case 76:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth bindingResolved = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(bindingResolved != null &&
                        bindingResolved.CurrentHP + cards.cardEffectManager.GetEnemyShield() == earthBindingClickExpectedDurabilityAfter &&
                        sawEarthBindingClickDamage,
                        $"Earth Binding UI click deals its authored damage through HP and Shield (HP {earthBindingClickHpBefore}->{bindingResolved?.CurrentHP}, Shield {earthBindingClickShieldBefore}->{cards.cardEffectManager.GetEnemyShield()})");
                    Require(!earthBindingClickExpectedRoot || (sawEarthBindingClickRoot && sawEarthBindingClickPull),
                        "Earth Binding UI click pulls and roots its melee target");
                    Require(sawEarthBindingClickVfx,
                        "Earth Binding UI click plays its authored VFX");
                    CheckSupportCostAndDiscard(earthBindingClickCard);
                    Debug.Log("[LUNA Campaign QA] Passed Earth Binding through the real hand click: exact effective damage, Mana, discard, pull, Root and VFX.");
                    step = 78;
                    break;
                case 78:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    immunityClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_immunity.asset");
                    PlayerStatusController immunityTarget = UnityEngine.Object.FindFirstObjectByType<PlayerStatusController>();
                    CardEffectManager immunityEffects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    Require(immunityClickCard != null && immunityTarget != null && immunityEffects != null,
                        "Immunity card and live player status controller are available for a UI click");
                    immunityEffects.HealPlayer(immunityEffects.GetMaxPlayerHP());
                    immunityTarget.RemovePoison();
                    immunityTarget.RemoveBurn();
                    immunityTarget.RemoveStun();
                    FieldInfo immunityTurnsField = typeof(PlayerStatusController).GetField(
                        "immunityTurns", BindingFlags.Instance | BindingFlags.NonPublic);
                    Require(immunityTurnsField != null, "Immunity click QA can isolate player Immunity");
                    immunityTurnsField.SetValue(immunityTarget, 0);
                    sawImmunityClickVfx = false;
                    checkedImmunityClickCycle = false;
                    SetSupportCardInHand(immunityClickCard);
                    Require(ClickSupportCard(immunityClickCard), "Immunity is clicked through the battle hand UI");
                    step = 79;
                    break;
                case 79:
                    if (!checkedImmunityClickCycle && !cards.IsUsingCard &&
                        cards.battleStateMachine.IsEnemyTurn())
                    {
                        // Verify discard before the following turn can reshuffle the small
                        // isolated deck and draw the same CardData instance again.
                        CheckSupportCostAndDiscard(immunityClickCard);
                        checkedImmunityClickCycle = true;
                    }
                    // Confirm the enemy action has completed and the next player action is
                    // available; merely observing EnemyTurn can race before duration ticks.
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsPlayerTurn() ||
                        !CanClickCardThisTurn()) return;
                    PlayerStatusController immunePlayer = UnityEngine.Object.FindFirstObjectByType<PlayerStatusController>();
                    Require(immunePlayer != null && immunePlayer.ImmunityTurns == immunityClickCard.statusDuration - 1,
                        "Immunity remains active for the authored duration after one enemy action");
                    immunePlayer.ApplyPoison(3, 2);
                    immunePlayer.ApplyStun(2);
                    Require(!immunePlayer.HasPoison && !immunePlayer.HasStun,
                        "The UI-applied Immunity blocks incoming Poison and Stun");
                    Require(sawImmunityClickVfx, "Immunity UI click plays its authored VFX");
                    Debug.Log("[LUNA Campaign QA] Passed Immunity through the real hand click: incoming debuffs blocked, duration, Mana, discard and VFX.");
                    step = 80;
                    break;
                case 80:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    purificationClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_purification.asset");
                    var purificationStatus = UnityEngine.Object.FindFirstObjectByType<PlayerStatusController>();
                    CardEffectManager purificationEffects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    Require(purificationClickCard != null && purificationStatus != null && purificationEffects != null,
                        "Purification card and player status controller are available for a UI click");
                    purificationEffects.HealPlayer(purificationEffects.GetMaxPlayerHP());
                    purificationStatus.RemovePoison();
                    purificationStatus.RemoveBurn();
                    FieldInfo immunityField = typeof(PlayerStatusController).GetField(
                        "immunityTurns", BindingFlags.Instance | BindingFlags.NonPublic);
                    Require(immunityField != null, "Purification click QA can isolate player Immunity");
                    immunityField.SetValue(purificationStatus, 0);
                    purificationStatus.ApplyPoison(3, 2);
                    purificationStatus.ApplyBurn(4, 2);
                    Require(purificationStatus.PoisonTurns > 0 && purificationStatus.BurnTurns > 0,
                        "Purification click test begins with both harmful statuses active");
                    sawPurificationClickVfx = false;
                    SetSupportCardInHand(purificationClickCard);
                    Require(ClickSupportCard(purificationClickCard),
                        "Purification is clicked through the battle hand UI");
                    step = 81;
                    break;
                case 81:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    var purifiedPlayer = UnityEngine.Object.FindFirstObjectByType<PlayerStatusController>();
                    Require(purifiedPlayer != null && purifiedPlayer.PoisonTurns == 0 && purifiedPlayer.BurnTurns == 0,
                        "Purification UI click removes Poison and Burn from the player");
                    Require(sawPurificationClickVfx, "Purification UI click plays its authored VFX");
                    CheckSupportCostAndDiscard(purificationClickCard);
                    Debug.Log("[LUNA Campaign QA] Passed Purification through the real hand click: Poison/Burn removed, Mana paid, discard and VFX.");
                    step = 82;
                    break;
                case 82:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    earthCurseClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_curse.asset");
                    EnemyHealth curseTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    CardEffectManager curseEffects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    Require(earthCurseClickCard != null && curseTarget != null && curseEffects != null,
                        "Earth Curse card and live target are available for a UI click");
                    curseEffects.HealPlayer(curseEffects.GetMaxPlayerHP());
                    curseTarget.Heal(curseTarget.MaxHP);
                    ClearEnemyDamageOverTimeForIsolatedCardCheck(curseEffects);
                    curseEffects.ApplyEnemyShield(20);
                    int expectedCurseDamage = earthCurseClickCard.healthReduction;
                    StageData curseStage = battle.ActiveStage;
                    if (curseStage != null && curseStage.isBossStage && battle.CurrentRound == curseStage.RoundCount)
                        expectedCurseDamage = Mathf.Min(expectedCurseDamage,
                            Mathf.Max(1, Mathf.CeilToInt(curseTarget.MaxHP * 0.2f)));
                    earthCurseClickExpectedHp = Mathf.Max(0, curseTarget.CurrentHP - expectedCurseDamage);
                    sawEarthCurseClickVfx = false;
                    SetSupportCardInHand(earthCurseClickCard);
                    Require(ClickSupportCard(earthCurseClickCard),
                        "Earth Curse is clicked through the battle hand UI");
                    step = 83;
                    break;
                case 83:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth cursedTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    CardEffectManager curseResult = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
                    Require(cursedTarget != null && cursedTarget.CurrentHP == earthCurseClickExpectedHp &&
                        curseResult != null && curseResult.GetEnemyShield() == 0 && curseResult.EnemyBreakTurns > 0,
                        "Earth Curse UI click reduces enemy HP, breaks Shield and applies Break");
                    Require(sawEarthCurseClickVfx, "Earth Curse UI click plays its authored VFX");
                    CheckSupportCostAndDiscard(earthCurseClickCard);
                    Debug.Log("[LUNA Campaign QA] Passed Earth Curse through the real hand click: direct HP reduction, shield shatter, Break, Mana, discard and VFX.");
                    step = 77;
                    break;
                case 77:
                    if (battle != null && battle.BattleFinished)
                    {
                        step = 25;
                        break;
                    }
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    sawMainCharacterDeathStart = false;
                    cards.cardEffectManager.TakeAttackDamage(int.MaxValue, false);
                    Require(!battle.BattleFinished, "Lethal damage waits for the death animation");
                    step = 25;
                    break;
                case 69:
                    var stoppedActionEnd = UnityEngine.Object.FindFirstObjectByType<EndButton>();
                    var stoppedActionLimit = UnityEngine.Object.FindFirstObjectByType<OneCardTurnController>();
                    if (cards == null || cards.IsUsingCard || stoppedActionEnd == null ||
                        stoppedActionEnd.IsResolvingTurn || stoppedActionLimit == null ||
                        stoppedActionLimit.ActionUsedThisTurn || !cards.battleStateMachine.IsPlayerTurn()) return;
                    Require(cards.cardEffectManager.GetPlayerHP() == playerHpBeforeTimeStopClick,
                        "Time Stop click cancels the enemy's actual attack instead of damaging the player");
                    Require(cards.deckManager.discardPile.Contains(timeStopClickCard) ||
                        cards.deckManager.drawPile.Contains(timeStopClickCard) ||
                        cards.deckManager.hand.Contains(timeStopClickCard) ||
                        cards.deckManager.exhaustedCards.Contains(timeStopClickCard),
                        "Time Stop remains in a valid deck cycle after its skipped enemy action");
                    Require(manaAfterPayment == startingMana - timeStopClickCard.cost,
                        "Time Stop charges its Mana cost exactly once");
                    CheckManaHud();
                    Debug.Log("[LUNA Campaign QA] Passed Time Stop real card click, one skipped enemy action, fresh player action, Mana charge and deck-cycle retention.");
                    step = 67;
                    break;
                case 25:
                    sawMainCharacterDeathStart |=
                        UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>()?.IsDead == true;
                    if (!battle.BattleFinished) return;
                    Require(sawMainCharacterDeathStart,
                        "The active player rig enters its death animation state before the defeat result");
                    if (!CheckResultAndClick(false, "homeButton")) return;
                    Debug.Log("[LUNA Campaign QA] Active player rig entered death state before the Defeat result.");
                    step = 6;
                    break;
                case 6:
                    var returnMap = UnityEngine.Object.FindFirstObjectByType<IslandPlaceManager>();
                    if (returnMap == null || returnMap.CurrentPlace != 2) return;
                    Require(!UnityEngine.Object.FindFirstObjectByType<IslandStageManager>().IsIslandUnlocked(4),
                        "ICE2 remains locked after defeat");
                    deadline = EditorApplication.timeSinceStartup + 60;
                    GameSession.CurrentStage = null;
                    SceneManager.LoadScene("ICE3");
                    step = 26;
                    break;
                case 26:
                    if (SceneManager.GetActiveScene().name != "ICE3") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (battle == null || battle.ActiveStage == null || battle.CurrentRound != 1 ||
                        !ArenaEffects.HasEnemyIntentPreview) return;
                    var elsa = UnityEngine.Object.FindFirstObjectByType<ElsaBossHealth>();
                    Require(elsa != null && elsa.CurrentPhase == 1 && elsa.CurrentHP > 0, "ICE3 starts with base Elsa");
                    Require(ArenaEffects.HasEnemyIntentPreview,
                        "ICE3 shows Elsa's next action during the player turn");
                    EnemyAttack elsaAttack = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>()
                        .GetCurrentEnemyAttack();
                    var attackType = typeof(EnemyAttack);
                    var authoredSkills = (EnemySkillBase[])attackType.GetField("skills",
                        BindingFlags.Instance | BindingFlags.NonPublic).GetValue(elsaAttack);
                    EnemySkillBase[] usableSkills = authoredSkills.Where(skill => skill != null).ToArray();
                    Require(usableSkills.Length >= 2, "Elsa has at least two authored base-phase skills for decision-variety QA");
                    var skillChanceField = attackType.GetField("skillChance", BindingFlags.Instance | BindingFlags.NonPublic);
                    var previousSkillField = attackType.GetField("lastSelectedSkill", BindingFlags.Instance | BindingFlags.NonPublic);
                    var selectedSkillField = attackType.GetField("selectedSkill", BindingFlags.Instance | BindingFlags.NonPublic);
                    float previousChance = (float)skillChanceField.GetValue(elsaAttack);
                    object previousSkill = previousSkillField.GetValue(elsaAttack);
                    object selectedSkill = selectedSkillField.GetValue(elsaAttack);
                    try
                    {
                        skillChanceField.SetValue(elsaAttack, 100f);
                        previousSkillField.SetValue(elsaAttack, usableSkills[0]);
                        Require(!elsaAttack.RandomAction() && elsaAttack.SelectedSkill != usableSkills[0],
                            "Elsa selects a different authored skill instead of repeating when another is available");
                        Debug.Log("[LUNA Campaign QA] Passed enemy intent variety: consecutive skill selection avoids repeating an available skill.");
                    }
                    finally
                    {
                        skillChanceField.SetValue(elsaAttack, previousChance);
                        previousSkillField.SetValue(elsaAttack, previousSkill);
                        selectedSkillField.SetValue(elsaAttack, selectedSkill);
                    }
                    var phaseLabel = new SerializedObject(battle).FindProperty("roundText").objectReferenceValue as TMP_Text;
                    Require(phaseLabel != null && phaseLabel.text == "PHASE:\n1/2", "Finale HUD labels the first phase");
                    var bossHealth = elsa.GetComponent<EnemyHealth>();
                    bossHealth.TakeDamage(bossHealth.CurrentHP);
                    Require(elsa.CurrentPhase == 2 && bossHealth.CurrentHP == bossHealth.MaxHP &&
                        !battle.BattleFinished && !_SaveSystem.Load().Get("stage_06").cleared,
                        "First lethal hit awakens Elsa without awarding victory");
                    Require(phaseLabel.text == "PHASE:\n2/2", "Finale HUD updates when Elsa awakens");
                    var arenaFx = battle.GetComponents<MonoBehaviour>().FirstOrDefault(component => component.GetType().Name == "ArenaEffects");
                    Require(arenaFx != null && (bool)arenaFx.GetType().GetField("awakened",
                        BindingFlags.Instance | BindingFlags.NonPublic).GetValue(arenaFx),
                        "Elsa awakening strengthens the arena blizzard");
                    resultVisibleUntil = EditorApplication.timeSinceStartup + 1;
                    step = 29;
                    break;
                case 29:
                    if (EditorApplication.timeSinceStartup < resultVisibleUntil) return;
                    resultVisibleUntil = 0;
                    EnemyHealth awakened = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
                    awakened.TakeDamage(awakened.CurrentHP);
                    step = 27;
                    break;
                case 27:
                    _SaveData finale = _SaveSystem.Load();
                    if (!finale.Get("stage_06").cleared) return;
                    Require(finale.battlesWon == 2 && battle.EarnedGems == battle.ActiveStage.GetFirstClearGem(),
                        "Awakened Elsa's defeat records the finale reward once");
                    if (!CheckResultAndClick(true, "nextButton")) return;
                    step = 28;
                    break;
                case 28:
                    if (SceneManager.GetActiveScene().name != "SelectMap1(n)") return;
                    Debug.Log("[LUNA Campaign QA] Passed campaign flow and ICE3 Elsa awakening, victory reward and return to map.");
                    SceneManager.LoadScene("shop");
                    step = 30;
                    break;
                case 30:
                    if (SceneManager.GetActiveScene().name != "shop" || GameObject.Find("Summon Label") == null) return;
                    ValidateShopAudio();
                    StoreManager store = UnityEngine.Object.FindFirstObjectByType<StoreManager>();
                    var inventory = CardInventory.Instance;
                    var equippedDeck = EquippedDeckManager.Instance;
                    if (store == null || inventory == null || equippedDeck == null) return;
                    CardData purchase = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_time_stop.asset");
                    Require(purchase != null, "Shop card exists");
                    int wallet = _SaveSystem.Load().coin;
                    int gems = _SaveSystem.Load().gem;
                    int owned = inventory.GetCardQuantity(purchase);
                    if (owned == 0)
                        Require(!equippedDeck.EquipCard(purchase), "Unowned card cannot be equipped");
                    Require(store.BuyCard(purchase) == PurchaseResult.Success &&
                        inventory.GetCardQuantity(purchase) == owned + 1, "Shop delivers the purchased card");
                    Require(equippedDeck.EquipCard(purchase), "Purchased card can be equipped");
                    _SaveData stored = _SaveSystem.ReloadFromDisk();
                    Require(stored.coin == wallet - purchase.moneyCost &&
                        stored.gem == gems - purchase.gemCost &&
                        stored.cardInventory.Any(stack => stack != null && stack.cardId == purchase.cardID &&
                            stack.quantity == owned + 1) &&
                        EquippedDeckManager.ReadSavedDeck(stored).Contains(purchase),
                        "Reload retains the card, deck, and exact Coin debit");
                    Debug.Log("[LUNA Campaign QA] Passed saved deck without Shop, and Shop purchase, equip and reload.");
                    Require(ClickGachaNavigation("Gacha Event"), "Shop opens Gacha through its on-screen button");
                    gachaVisibleUntil = 0;
                    step = 43;
                    break;
                case 43:
                    if (SceneManager.GetActiveScene().name != "Gacha" || GameObject.Find("Pull One") == null) return;
                    Require(UnityEngine.Object.FindFirstObjectByType<ShopScreen>() == null, "Gacha opens in a separate scene");
                    if (gachaVisibleUntil == 0)
                    {
                        CheckGachaGallery(4);
                        gachaVisibleUntil = EditorApplication.timeSinceStartup + 4;
                        Debug.Log("[LUNA Campaign QA] Gacha featured gallery is visible for visual review.");
                    }
                    if (EditorApplication.timeSinceStartup < gachaVisibleUntil) return;
                    _SaveData summonSave = _SaveSystem.Load();
                    summonSave.gem = 0;
                    _SaveSystem.Save();
                    int pulls = summonSave.gachaPulls;
                    int quantity = summonSave.cardInventory.Sum(stack => stack.quantity);
                    int coinsBeforePull = summonSave.coin;
                    Require(ClickWardrobeButton("Pull One"), "Gacha x1 is available");
                    summonSave = _SaveSystem.ReloadFromDisk();
                    Require(summonSave.gem == 0 && summonSave.coin == coinsBeforePull && summonSave.gachaPulls == pulls &&
                        summonSave.cardInventory.Sum(stack => stack.quantity) == quantity,
                        "Gacha with insufficient Gem preserves the saved inventory and pull count");
                    summonSave.gem = 100;
                    _SaveSystem.Save();
                    Require(ClickWardrobeButton("Pull One"), "Gacha x1 accepts a funded wallet");
                    bool summonCuePlaying = UnityEngine.Object.FindObjectsByType<AudioSource>(FindObjectsSortMode.None).Any(source => source != null &&
                        source.gameObject.scene.name == "Gacha" && source.isPlaying);
                    Require(summonCuePlaying, "Gacha pull plays an SFX cue in the Gacha scene");
                    _SaveData single = _SaveSystem.ReloadFromDisk();
                    int singleQuantity = single.cardInventory.Sum(stack => stack.quantity);
                    bool singleDelivered = singleQuantity == quantity + 1 && single.coin == coinsBeforePull;
                    bool singleCompensated = singleQuantity == quantity && single.coin == coinsBeforePull + GameEconomy.DuplicateCardCoins;
                    Require(single.gem == 90 && single.gachaPulls == pulls + 1 &&
                        (singleDelivered || singleCompensated) &&
                        !ClickWardrobeButton("Pull Ten"),
                        "Gacha x1 saves the card and debit and locks pulls during the reveal");
                    step = 36;
                    break;
                case 36:
                    if (!GameObject.Find("Pull Ten").GetComponent<Button>().IsInteractable()) return;
                    CheckGachaGallery(1);
                    _SaveData beforeTen = _SaveSystem.Load();
                    int beforeTenCoins = beforeTen.coin;
                    int beforeTenPulls = beforeTen.gachaPulls;
                    int beforeTenQuantity = beforeTen.cardInventory.Sum(stack => stack.quantity);
                    if (!ClickWardrobeButton("Pull Ten")) return;
                    _SaveData ten = _SaveSystem.ReloadFromDisk();
                    int overflowCoins = ten.coin - beforeTenCoins;
                    Require(ten.gem == 0 && ten.gachaPulls == beforeTenPulls + 10 &&
                        overflowCoins >= 0 && overflowCoins % GameEconomy.DuplicateCardCoins == 0 &&
                        ten.cardInventory.Sum(stack => stack.quantity) - beforeTenQuantity +
                            overflowCoins / GameEconomy.DuplicateCardCoins == 10,
                        "Gacha x10 saves the debit and grants ten cards or duplicate compensations");
                    gachaVisibleUntil = 0;
                    step = 37;
                    break;
                case 37:
                    Button pullOne = GameObject.Find("Pull One")?.GetComponent<Button>();
                    if (pullOne == null || !pullOne.IsInteractable()) return;
                    if (gachaVisibleUntil == 0)
                    {
                        gachaVisibleUntil = EditorApplication.timeSinceStartup + 4;
                        Debug.Log("[LUNA Campaign QA] Gacha x10 gallery is visible for visual review.");
                    }
                    if (EditorApplication.timeSinceStartup < gachaVisibleUntil) return;
                    CheckGachaGallery(10);
                    Require(ClickWardrobeButton("Reward 10"), "Reward cards can be selected for inspection");
                    Image gachaPreview = GameObject.Find("Preview Art").GetComponent<Image>();
                    selectedGachaArt = GameObject.Find("Reward 10").transform.Find("Card Art").GetComponent<Image>().sprite;
                    Require(gachaPreview.sprite == selectedGachaArt, "Selecting a reward updates its large preview");
                    Require(ClickGachaNavigation("Close Event"), "Gacha navigates back through its on-screen button");
                    step = 44;
                    break;
                case 44:
                    if (SceneManager.GetActiveScene().name != "shop" || GameObject.Find("Summon Label") == null ||
                        !ClickGachaNavigation("Gacha Event")) return;
                    step = 45;
                    break;
                case 45:
                    if (SceneManager.GetActiveScene().name != "Gacha" || GameObject.Find("Pull One") == null) return;
                    Require(GameObject.Find("Preview Art").GetComponent<Image>().sprite == selectedGachaArt &&
                        GameObject.Find("Drop Rates") != null, "Gacha keeps the last reveal after reopening");
                    var officialCards = Resources.Load<CardDatabase>("OfficialCardDatabase");
                    Require(officialCards != null, "Official Gacha catalog exists");
                    var cappedInventory = CardInventory.Instance;
                    foreach (CardData card in officialCards.GetStoreCards().Where(card => card != null && card.IsOfficialCard))
                    {
                        int missingCopies = card.maxQuantity - cappedInventory.GetCardQuantity(card);
                        for (int copy = 0; copy < missingCopies; copy++)
                            Require(cappedInventory.AddCard(card, persist: false), "Fixture fills ownership limit");
                    }
                    _SaveData capped = _SaveSystem.Load();
                    capped.gem = 10;
                    _SaveSystem.Save();
                    int cappedCoins = capped.coin;
                    int cappedPulls = capped.gachaPulls;
                    int cappedQuantity = capped.cardInventory.Sum(stack => stack.quantity);
                    Require(ClickWardrobeButton("Pull One"), "Full inventory accepts a compensated pull");
                    _SaveData compensated = _SaveSystem.ReloadFromDisk();
                    Require(compensated.gem == 0 && compensated.coin == cappedCoins + 15 &&
                        compensated.gachaPulls == cappedPulls + 1 &&
                        compensated.cardInventory.Sum(stack => stack.quantity) == cappedQuantity,
                        "A capped Gacha reward saves exactly 15 Coin and leaves quantities unchanged");
                    Debug.Log("[LUNA Campaign QA] Passed Gacha compensation at the ownership limit.");
                    Debug.Log("[LUNA Campaign QA] Passed Gacha x1 and x10, insufficient Gem, reveal lock, saved rewards and reopening.");
                    _SaveSystem.Reset();
                    GameSession.CurrentStage = null;
                    SceneManager.LoadScene("LV1");
                    step = 31;
                    break;
                case 31:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    Require(RoundManager.CalculateBattleScore(50, 1) == 450 &&
                        RoundManager.CalculateBattleScore(100, 2) == 450 &&
                        RoundManager.CalculateBattleScore(100, 1) == 300,
                        "Stage stars normalize damage against the authored encounter count");
                    var starterDeck = UnityEngine.Object.FindFirstObjectByType<DeckManager>();
                    if (starterDeck == null || starterDeck.hand.Count == 0) return;
                    _SaveData fresh = _SaveSystem.ReloadFromDisk();
                    Require(fresh.coin == 0 && fresh.cardInventory.Count == 4 &&
                        fresh.equippedCardIds.Count == 4 && starterDeck.hand.Count == 4 &&
                        starterDeck.hand.All(card => fresh.equippedCardIds.Contains(card.cardID) &&
                            fresh.cardInventory.Any(stack => stack.cardId == card.cardID && stack.quantity == 1)),
                        "Fresh profile enters LV1 with exactly four owned and equipped starter cards");
                    Debug.Log("[LUNA Campaign QA] Passed fresh profile starter inventory and LV1 hand.");
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    sawStarterProjectile = false;
                    sawStarterManaSpend = false;
                    deadline = EditorApplication.timeSinceStartup + 75;
                    step = 32;
                    break;
                case 32:
                    sawStarterProjectile |= GameObject.Find("FireballProjectile(Clone)") != null;
                    CheckManaHud();
                    sawStarterManaSpend |= cards.IsUsingCard &&
                        cards.turnManager.CurrentEnergy < cards.turnManager.MaxEnergy;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    Require(sawStarterProjectile, "Fireball launches its animated projectile");
                    Require(sawStarterManaSpend, "A starter card visibly spends Mana in LV1");
                    _SaveData firstWin = _SaveSystem.ReloadFromDisk();
                    Require(firstWin.Get("stage_01").cleared && firstWin.battlesWon == 1 &&
                        battle.CurrentRound == 2 && firstWin.playerLevel == 2 && firstWin.exp == 25 &&
                        firstWin.coin == 150 && firstWin.gem == 5,
                        "Starter cards win LV1 and the profile stores exact Coin, Gem and remaining EXP");
                    Require(firstWin.Get("stage_01").normalStars == battle.EarnedStars &&
                        firstWin.Get("stage_01").easyStars == 0 && firstWin.Get("stage_01").hardStars == 0,
                        "Normal victory records only Normal stars");
                    if (!CheckResultAndClick(true, "nextButton")) return;
                    step = 33;
                    break;
                case 33:
                    if (SceneManager.GetActiveScene().name != "SelectMap1(n)") return;
                    var firstMap = UnityEngine.Object.FindFirstObjectByType<IslandStageManager>();
                    if (firstMap == null || firstMap.CurrentIndex < 0) return;
                    var islandSelector = UnityEngine.Object.FindFirstObjectByType<IslandSelector>();
                    if (islandSelector == null || islandSelector.InputLocked) return;
                    Require(firstMap.IsIslandUnlocked(1) && !firstMap.IsIslandUnlocked(2),
                        "LV1 victory unlocks LV2 and keeps LV3 locked");
                    IslandStage lockedIsland = firstMap.Islands.FirstOrDefault(island => island != null &&
                        island.isActiveAndEnabled && island.State == IslandState.Locked);
                    Require(lockedIsland != null && lockedIsland.Data.stageId == "stage_03",
                        "The locked LV3 island can be selected for an unlock explanation");
                    islandSelector.SelectIsland(lockedIsland);
                    step = 98;
                    break;
                case 98:
                    var lockedPanel = UnityEngine.Object.FindFirstObjectByType<IslandStagePanel>();
                    if (lockedPanel == null) return;
                    var lockedPanelType = typeof(IslandStagePanel);
                    var lockedGroup = (CanvasGroup)lockedPanelType.GetField("group", BindingFlags.Instance | BindingFlags.NonPublic)
                        .GetValue(lockedPanel);
                    if (lockedGroup == null || lockedGroup.alpha < 0.99f) return;
                    TMP_Text lockedRequirement = (TMP_Text)lockedPanelType.GetField("bestText", BindingFlags.Instance | BindingFlags.NonPublic)
                        .GetValue(lockedPanel);
                    TMP_Text lockedTitle = (TMP_Text)lockedPanelType.GetField("titleText", BindingFlags.Instance | BindingFlags.NonPublic)
                        .GetValue(lockedPanel);
                    Button lockedStart = (Button)lockedPanelType.GetField("startButton", BindingFlags.Instance | BindingFlags.NonPublic)
                        .GetValue(lockedPanel);
                    Button[] lockedDifficultyButtons = new[] { "easyButton", "normalButton", "hardButton" }
                        .Select(fieldName => (Button)lockedPanelType.GetField(fieldName, BindingFlags.Instance | BindingFlags.NonPublic)
                            .GetValue(lockedPanel)).ToArray();
                    bool originalMapLanguage = LunaLocalization.IsVietnamese;
                    LunaLocalization.SetVietnamese(false);
                    string englishUnlockRequirement = lockedRequirement.text;
                    lockedRequirement.ForceMeshUpdate();
                    bool englishRequirementFits = !lockedRequirement.isTextOverflowing;
                    lockedTitle.ForceMeshUpdate();
                    bool englishTitleFits = !lockedTitle.isTextOverflowing;
                    LunaLocalization.SetVietnamese(true);
                    string vietnameseUnlockRequirement = lockedRequirement.text;
                    lockedRequirement.ForceMeshUpdate();
                    bool vietnameseRequirementFits = !lockedRequirement.isTextOverflowing;
                    lockedTitle.ForceMeshUpdate();
                    bool vietnameseTitleFits = !lockedTitle.isTextOverflowing;
                    LunaLocalization.SetVietnamese(originalMapLanguage);
                    Require(englishUnlockRequirement == "Clear previous island: Graveyard Card." &&
                        vietnameseUnlockRequirement == "Hoàn thành đảo trước: Nghĩa Địa Thẻ Bài." &&
                        englishRequirementFits && vietnameseRequirementFits && englishTitleFits && vietnameseTitleFits &&
                        !lockedStart.IsInteractable() && lockedDifficultyButtons.All(button => !button.IsInteractable()),
                        "Locked-island requirement and title fit in EN/VI, and battle/difficulty controls stay disabled");
                    Debug.Log("[LUNA Campaign QA] Passed locked-island requirement panel and language switching.");
                    var closeLockedPreview = (Button)lockedPanelType.GetField("closeButton", BindingFlags.Instance | BindingFlags.NonPublic)
                        .GetValue(lockedPanel);
                    closeLockedPreview.onClick.Invoke();
                    step = 99;
                    break;
                case 99:
                    var closedLockedPanel = UnityEngine.Object.FindFirstObjectByType<IslandStagePanel>();
                    if (closedLockedPanel == null) return;
                    var closedGroup = (CanvasGroup)typeof(IslandStagePanel)
                        .GetField("group", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(closedLockedPanel);
                    if (closedGroup != null && closedGroup.alpha > 0.01f) return;
                    var unlockedSelector = UnityEngine.Object.FindFirstObjectByType<IslandSelector>();
                    Require(unlockedSelector != null && !unlockedSelector.InputLocked,
                        "Closing the locked-stage preview restores map input");
                    Debug.Log("[LUNA Campaign QA] Passed the ten-point Mana HUD and card spending in LV1 and LV3.");
                    Debug.Log("[LUNA Campaign QA] Passed both LV1 rounds using actual starter card clicks. LV2 unlocked.");
                    GameSession.CurrentStage = null;
                    GameSession.CurrentDifficulty = Difficulty.Easy;
                    SceneManager.LoadScene("LV1");
                    step = 34;
                    break;
                case 34:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    // LV1 Slime's authored base HP is 35: Easy = round(35 * 0.8) = 28.
                    if (!CheckEncounterDifficulty(Difficulty.Easy, 28, 8)) return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    var difficultyFixture = _SaveSystem.Load().Get("stage_01");
                    bool wasUnlocked = difficultyFixture.CanPlay(Difficulty.Hard);
                    difficultyFixture.RecordStars(Difficulty.Easy, 3);
                    Require(difficultyFixture.CanPlay(Difficulty.Hard) == wasUnlocked, "Easy stars cannot change the Hard unlock");
                    _SaveSystem.ReportStageResult("stage_01", 3, 450);
                    Require(_SaveSystem.ReloadFromDisk().Get("stage_01").CanPlay(Difficulty.Hard),
                        "Three Normal stars unlock Hard after reload");
                    GameSession.CurrentDifficulty = Difficulty.Hard;
                    SceneManager.LoadScene("LV1");
                    step = 35;
                    break;
                case 35:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    if (UnityEngine.Object.FindFirstObjectByType<RoundManager>() == battle) return;
                    // Hard = round(35 * 1.25) = 44.
                    if (!CheckEncounterDifficulty(Difficulty.Hard, 44, 12)) return;
                    Debug.Log("[LUNA Campaign QA] Passed Easy and Hard enemy HP, attack damage and map preview.");
                    BeginStarterProgressionProbe("stage_02", "LV2");
                    deadline = EditorApplication.timeSinceStartup + 90;
                    step = 100;
                    break;
                case 100:
                    if (SceneManager.GetActiveScene().name != "LV2") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    if (battle == null || cards == null || battle.CurrentRound < 1) return;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    _SaveData lv2StarterResult = _SaveSystem.ReloadFromDisk();
                    int lv2DamageTaken = UnityEngine.Object.FindFirstObjectByType<BattleResultTracker>()?.DamageReceived ?? 0;
                    bool clearedLv2 = lv2StarterResult.Get("stage_02").cleared;
                    Debug.Log($"[LUNA Progression Probe] Fresh four-card deck at LV2 Normal: " +
                        $"clear={clearedLv2}, stars={battle.EarnedStars}, damageTaken={lv2DamageTaken}, " +
                        $"playerLevel={lv2StarterResult.playerLevel}, HP=" +
                        $"{UnityEngine.Object.FindFirstObjectByType<CardEffectManager>()?.GetPlayerHP() ?? 0}/100.");
                    if (!clearedLv2)
                    {
                        Debug.LogWarning("[LUNA Progression Probe] Fresh starter deck cannot clear LV2 Normal without collection upgrades.");
                        PrepareQuestChecks();
                        SceneManager.LoadScene("ChaosCardLobbyScene");
                        break;
                    }
                    StageData lv3ProbeStage = AssetDatabase.LoadAssetAtPath<StageData>(
                        "Assets/ScriptableObjects/Stages/Stage_03.asset");
                    Require(lv3ProbeStage != null && lv2StarterResult.playerLevel >= lv3ProbeStage.requiredPlayerLevel,
                        "The actual LV2 starter-deck win reaches LV3's player-level gate");
                    BeginStarterProgressionProbe("stage_03", "LV3");
                    deadline = EditorApplication.timeSinceStartup + 120;
                    step = 101;
                    break;
                case 101:
                    if (SceneManager.GetActiveScene().name != "LV3") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    if (battle == null || cards == null || battle.CurrentRound < 1) return;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    _SaveData lv3StarterResult = _SaveSystem.ReloadFromDisk();
                    int lv3DamageTaken = UnityEngine.Object.FindFirstObjectByType<BattleResultTracker>()?.DamageReceived ?? 0;
                    bool clearedLv3 = lv3StarterResult.Get("stage_03").cleared;
                    Debug.Log($"[LUNA Progression Probe] Fresh four-card deck at LV3 Normal: " +
                        $"clear={clearedLv3}, stars={battle.EarnedStars}, damageTaken={lv3DamageTaken}, " +
                        $"playerLevel={lv3StarterResult.playerLevel}, HP=" +
                        $"{UnityEngine.Object.FindFirstObjectByType<CardEffectManager>()?.GetPlayerHP() ?? 0}/100.");
                    Require(clearedLv3 && battle.EarnedStars == 3 &&
                        lv3StarterResult.Get("stage_03").normalStars == 3,
                        "The real four-card starter deck can clear LV3 Normal with three stars and unlock its Hard route");
                    Debug.Log("[LUNA Progression Probe] Fresh starter deck clears LV1–LV3 on Normal and earns the LV3 three-star unlock.");
                    BeginStarterProgressionProbe("stage_04", "ICE1");
                    deadline = EditorApplication.timeSinceStartup + 150;
                    step = 102;
                    break;
                case 102:
                    if (SceneManager.GetActiveScene().name != "ICE1") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    if (battle == null || cards == null || battle.CurrentRound < 1) return;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    _SaveData ice1Result = _SaveSystem.ReloadFromDisk();
                    bool clearedIce1 = ice1Result.Get("stage_04").cleared;
                    int ice1Damage = UnityEngine.Object.FindFirstObjectByType<BattleResultTracker>()?.DamageReceived ?? 0;
                    Debug.Log($"[LUNA Progression Probe] Fresh four-card deck at ICE1 Normal: " +
                        $"clear={clearedIce1}, stars={battle.EarnedStars}, damageTaken={ice1Damage}, " +
                        $"playerLevel={ice1Result.playerLevel}.");
                    if (!clearedIce1)
                    {
                        ResetIceProbeProgress();
                        PrepareQuestChecks();
                        SceneManager.LoadScene("ChaosCardLobbyScene");
                        break;
                    }
                    BeginStarterProgressionProbe("stage_05", "ICE2");
                    deadline = EditorApplication.timeSinceStartup + 150;
                    step = 103;
                    break;
                case 103:
                    if (SceneManager.GetActiveScene().name != "ICE2") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    if (battle == null || cards == null || battle.CurrentRound < 1) return;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    _SaveData ice2Result = _SaveSystem.ReloadFromDisk();
                    bool clearedIce2 = ice2Result.Get("stage_05").cleared;
                    int ice2Damage = UnityEngine.Object.FindFirstObjectByType<BattleResultTracker>()?.DamageReceived ?? 0;
                    Debug.Log($"[LUNA Progression Probe] Fresh four-card deck at ICE2 Normal: " +
                        $"clear={clearedIce2}, stars={battle.EarnedStars}, damageTaken={ice2Damage}, " +
                        $"playerLevel={ice2Result.playerLevel}.");
                    if (!clearedIce2)
                    {
                        ResetIceProbeProgress();
                        PrepareQuestChecks();
                        SceneManager.LoadScene("ChaosCardLobbyScene");
                        break;
                    }
                    PrepareFreeCoinDeckUpgrade();
                    BeginStarterProgressionProbe("stage_06", "ICE3");
                    deadline = EditorApplication.timeSinceStartup + 180;
                    step = 104;
                    break;
                case 104:
                    if (SceneManager.GetActiveScene().name != "ICE3") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
                    if (battle == null || cards == null || battle.CurrentRound < 1) return;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    _SaveData ice3Result = _SaveSystem.ReloadFromDisk();
                    bool clearedIce3 = ice3Result.Get("stage_06").cleared;
                    int ice3Damage = UnityEngine.Object.FindFirstObjectByType<BattleResultTracker>()?.DamageReceived ?? 0;
                    Debug.Log($"[LUNA Progression Probe] Fresh four-card deck at ICE3 Normal: " +
                        $"clear={clearedIce3}, stars={battle.EarnedStars}, damageTaken={ice3Damage}, " +
                        $"playerLevel={ice3Result.playerLevel}.");
                    ResetIceProbeProgress();
                    PrepareQuestChecks();
                    SceneManager.LoadScene("ChaosCardLobbyScene");
                    break;
                case 46:
                    if (SceneManager.GetActiveScene().name != "ChaosCardLobbyScene") return;
                    if (!OpenQuestJournalFromLobby()) return;
                    step = 47;
                    break;
                case 47:
                    if (SceneManager.GetActiveScene().name != "Quests" || GameObject.Find("main_stage_01") == null) return;
                    if (mainQuestsVisibleUntil == 0)
                    {
                        mainQuestsVisibleUntil = EditorApplication.timeSinceStartup + 4;
                        Debug.Log("[LUNA Campaign QA] Main quests are visible for visual review.");
                    }
                    if (EditorApplication.timeSinceStartup < mainQuestsVisibleUntil) return;
                    Require(ClickGachaNavigation("main_stage_06") &&
                        !GameObject.Find("Claim Reward").GetComponent<Button>().IsInteractable() &&
                        !GameObject.Find("Quest Destination").GetComponent<Button>().IsInteractable(),
                        "An unopened campaign chapter is locked in the journal");
                    Require(ClickGachaNavigation("main_stage_01") && ClickGachaNavigation("Claim Reward"),
                        "Clearing LV1 unlocks its main quest reward");
                    var mainClaimed = _SaveSystem.ReloadFromDisk();
                    Require(mainClaimed.claimedQuestIds.Contains("main_stage_01") &&
                        mainClaimed.coin == coinsBeforeQuests + 85 && mainClaimed.gem == gemsBeforeQuests + 1 &&
                        !GameObject.Find("Claim Reward").GetComponent<Button>().IsInteractable(),
                        "The campaign reward is stored once with its exact Coin and Gems");
                    Require(ClickGachaNavigation("Side Quests"), "The Side Quests tab accepts a click");
                    step = 53;
                    break;
                case 53:
                    if (!ClickGachaNavigation("side_first_summon"))
                    {
                        if (!waitingForSideQuestRow)
                        {
                            Debug.Log("[LUNA Campaign QA] Waiting for the Side Quests list to finish rebuilding.");
                            waitingForSideQuestRow = true;
                        }
                        return;
                    }
                    waitingForSideQuestRow = false;
                    Button sideClaim = GameObject.Find("Claim Reward")?.GetComponent<Button>();
                    if (sideClaim == null || !sideClaim.IsInteractable()) return;
                    Require(ClickGachaNavigation("Claim Reward"), "The side reward can be claimed");
                    var sideClaimed = _SaveSystem.ReloadFromDisk();
                    Require(sideClaimed.claimedQuestIds.Contains("side_first_summon") &&
                        sideClaimed.coin == coinsBeforeQuests + 125 && sideClaimed.gem == gemsBeforeQuests + 1,
                        "The side reward persists independently");
                    resultVisibleUntil = EditorApplication.timeSinceStartup + 4;
                    Debug.Log("[LUNA Campaign QA] Quest Journal is visible for visual review.");
                    step = 48;
                    break;
                case 48:
                    if (EditorApplication.timeSinceStartup < resultVisibleUntil) return;
                    Require(ClickGachaNavigation("side_ice_expedition") && ClickGachaNavigation("Quest Destination"),
                        "The Ice expedition objective opens its campaign destination");
                    step = 49;
                    break;
                case 49:
                    if (SceneManager.GetActiveScene().name != "SelectMap1(n)") return;
                    SceneManager.LoadScene("ChaosCardLobbyScene");
                    step = 50;
                    break;
                case 50:
                    if (SceneManager.GetActiveScene().name != "ChaosCardLobbyScene") return;
                    if (!OpenQuestJournalFromLobby()) return;
                    step = 51;
                    break;
                case 51:
                    if (SceneManager.GetActiveScene().name != "Quests" || GameObject.Find("main_stage_01") == null) return;
                    Require(ClickGachaNavigation("main_stage_01") &&
                        !GameObject.Find("Claim Reward").GetComponent<Button>().IsInteractable() &&
                        ClickGachaNavigation("Back to Lobby"), "Quest claim survives reopening and Back works");
                    step = 52;
                    break;
                case 52:
                    if (SceneManager.GetActiveScene().name != "ChaosCardLobbyScene") return;
                    Debug.Log("[LUNA Campaign QA] Passed Quest Journal navigation, locked chapter, main and side claims, account save and Ice campaign link.");
                    _SaveData walletFixture = _SaveSystem.Load();
                    walletStartingCoins = walletFixture.coin;
                    walletFixture.gem = 25;
                    _SaveSystem.Save();
                    deadline = EditorApplication.timeSinceStartup + 30;
                    SceneManager.LoadScene("shop");
                    step = 54;
                    break;
                case 54:
                    if (SceneManager.GetActiveScene().name != "shop" || GameObject.Find("Summon Label") == null) return;
                    CheckLegendarySale();
                    Require(ClickGachaNavigation("AddCoinsButton"), "Shop opens Coin exchange through the visible plus button");
                    step = 55;
                    break;
                case 55:
                    if (SceneManager.GetActiveScene().name != "Wallet" || GameObject.Find("Wallet Offer 1") == null) return;
                    Require(ClickGachaNavigation("Wallet Offer 3") &&
                        !GameObject.Find("Confirm Wallet Order").GetComponent<Button>().IsInteractable(),
                        "A Coin exchange beyond the Gem balance cannot be confirmed");
                    Require(ClickGachaNavigation("Wallet Offer 1"), "Selects a funded exchange");
                    Debug.Log("[LUNA Campaign QA] Coin exchange is visible for visual review.");
                    walletVisibleUntil = EditorApplication.timeSinceStartup + 4;
                    step = 56;
                    break;
                case 56:
                    if (EditorApplication.timeSinceStartup < walletVisibleUntil) return;
                    Require(ClickGachaNavigation("Confirm Wallet Order"), "The exchange accepts an explicit confirmation");
                    _SaveData exchanged = _SaveSystem.ReloadFromDisk();
                    Require(exchanged.gem == 20 && exchanged.coin == walletStartingCoins + 40 &&
                        exchanged.walletReceipts.Count == 1 && !exchanged.walletReceipts[0].simulated &&
                        !GameObject.Find("Confirm Wallet Order").GetComponent<Button>().IsInteractable(),
                        "Exchange saves exact balances and cannot be repeated without selecting another offer");
                    Require(ClickGachaNavigation("Back to Shop"), "Return to Shop after exchanging");
                    step = 57;
                    break;
                case 57:
                    if (SceneManager.GetActiveScene().name != "shop" || GameObject.Find("Summon Label") == null) return;
                    Require(ClickGachaNavigation("AddGemsButton"), "Shop opens Gem packs through the visible plus button");
                    step = 58;
                    break;
                case 58:
                    if (SceneManager.GetActiveScene().name != "Wallet" || GameObject.Find("Wallet Offer 1") == null) return;
                    Require(ClickGachaNavigation("Wallet Offer 1") &&
                        GameObject.Find("Confirm Wallet Order").GetComponentInChildren<TMP_Text>().text == "Simulate Purchase",
                        "Gem shop displays a clearly labelled test confirmation");
                    if (string.IsNullOrEmpty(LocalPlayerAccount.ActiveId))
                        Require(!GameObject.Find("Confirm Wallet Order").GetComponent<Button>().IsInteractable(),
                            "Gem simulation requires sign-in");
                    Debug.Log("[LUNA Campaign QA] Gem store is visible for visual review.");
                    walletVisibleUntil = EditorApplication.timeSinceStartup + 4;
                    step = 59;
                    break;
                case 59:
                    if (EditorApplication.timeSinceStartup < walletVisibleUntil) return;
                    Require(ClickGachaNavigation("Back to Shop"), "Return from the Gem store");
                    step = 60;
                    break;
                case 60:
                    if (SceneManager.GetActiveScene().name != "shop") return;
                    Debug.Log("[LUNA Campaign QA] Passed wallet plus buttons, exchange quote and saved balances, Gem test storefront, and Shop return.");
                    var replaySave = _SaveSystem.ReloadFromDisk();
                    Require(replaySave.Get("stage_01").cleared, "Economy fixture has a previously cleared island");
                    coinsBeforeReplay = replaySave.coin;
                    gemsBeforeReplay = replaySave.gem;
                    experienceBeforeReplay = TotalProgressionExperience(replaySave);
                    GameSession.CurrentStage = null;
                    GameSession.CurrentDifficulty = Difficulty.Normal;
                    SceneManager.LoadScene("LV1");
                    step = 61;
                    break;
                case 61:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (battle == null || battle.CurrentRound != 1) return;
                    StageData replayStage = battle.ActiveStage;
                    typeof(RoundManager).GetField("rewardRollForEditorQa", BindingFlags.Instance | BindingFlags.NonPublic)
                        .SetValue(battle, (float?)0f);
                    int replayCoinPreview = replayStage.GetRewardCoin(Difficulty.Normal, false);
                    int replayExpPreview = replayStage.GetRewardExp(Difficulty.Normal, false);
                    Require(replayStage.GetRewardCoin(Difficulty.Normal, false) == 52 &&
                        replayStage.GetRewardCoin(Difficulty.Normal) == 150 &&
                        replayStage.GetRewardExp(Difficulty.Normal) == 75 &&
                        replayExpPreview == Mathf.RoundToInt(replayStage.rewardExp *
                            replayStage.GetDifficultyMultiplier(Difficulty.Normal) * GameEconomy.ReplayExpMultiplier) &&
                        replayExpPreview < replayStage.GetRewardExp(Difficulty.Normal) &&
                        replayStage.GetRewardExp(Difficulty.Hard, false) < replayStage.GetRewardExp(Difficulty.Hard) &&
                        replayStage.GetRewardPreview(Difficulty.Normal, true, true, false).Contains($"{replayCoinPreview} Coin") &&
                        replayStage.GetRewardPreview(Difficulty.Normal, true, true, false).Contains($"{replayExpPreview} EXP") &&
                        replayStage.GetRewardPreview(Difficulty.Normal, true).Contains("Gem: 0"),
                        "The map quotes reduced replay Coin/EXP and zero Gems");
                    if (!DefeatReplayEnemy()) return;
                    step = 62;
                    break;
                case 62:
                    if (battle.CurrentRound != 2 || !DefeatReplayEnemy()) return;
                    step = 63;
                    break;
                case 63:
                    if (!battle.BattleFinished || Time.timeScale > 0) return;
                    var replayResult = _SaveSystem.ReloadFromDisk();
                    Require(battle.GetCurrentCoin() == 52 && battle.EarnedGems == 0 &&
                        replayResult.coin == coinsBeforeReplay + 52 && replayResult.gem == gemsBeforeReplay &&
                        TotalProgressionExperience(replayResult) == experienceBeforeReplay + 26,
                        "Replay grants exactly the previewed 52 Coin, 26 EXP and no additional Gem");
                    var replayPanel = UnityEngine.Object.FindFirstObjectByType<ResultRewardUI>();
                    Require(replayPanel != null, "Replay result is visible");
                    CheckRewardTile(new SerializedObject(replayPanel), "gemRewardText", true, 0);
                    CardData dropped = battle.EarnedCard;
                    var notice = GameObject.Find("Card Drop Notification");
                    Require(dropped != null && replayResult.cardInventory.Any(stack => stack.cardId == dropped.cardID) &&
                        notice != null && notice.GetComponentsInChildren<TMP_Text>().Any(label => label.text == dropped.cardName) &&
                        notice.GetComponentsInChildren<Image>().Any(image => image.sprite != null),
                        "Victory displays artwork and name for a drop that survived a disk reload");
                    Debug.Log("[LUNA Campaign QA] Passed card drop, notification and saved difficulty stars.");
                    Debug.Log("[LUNA Campaign QA] Passed economy replay: 52 Coin, no Gem, and matching map preview.");
                    EditorApplication.isPlaying = false;
                    break;
                case 7:
                    var handCard = UnityEngine.Object.FindFirstObjectByType<CardInputHandler>();
                    if (handCard == null || handCard.GetCardUI()?.cardData != attackCard) return;
                    var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
                    TurnManager mana = cards.turnManager;
                    startingMana = mana.CurrentEnergy;
                    mana.SpendEnergy(startingMana);
                    ExecuteEvents.Execute(handCard.gameObject, click, ExecuteEvents.pointerClickHandler);
                    Require(!cards.IsUsingCard && cards.deckManager.hand.Contains(attackCard),
                        "Unaffordable card does not start or leave the hand");
                    mana.RecoverEnergy(startingMana);
                    manaAfterPayment = startingMana;
                    sawCardVfx = false;
                    var mainAnimator = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>()
                        ?.GetComponentInChildren<Animator>();
                    Require(mainAnimator != null && mainAnimator.runtimeAnimatorController != null &&
                        mainAnimator.runtimeAnimatorController.name == "MainCharacter" &&
                        !(mainAnimator.runtimeAnimatorController is AnimatorOverrideController),
                        "A legacy equipped-skin save cannot replace the sole MainCharacter controller");
                    mana.OnEnergyChanged += () => manaAfterPayment = Math.Min(manaAfterPayment, mana.CurrentEnergy);
                    ExecuteEvents.Execute(handCard.gameObject, click, ExecuteEvents.pointerClickHandler);
                    Require(cards.IsUsingCard, "Affordable card click starts the action");
                    step = 8;
                    break;
                case 8:
                    sawCardVfx |= GameObject.Find(attackCard.vfxPrefab.name + "_Runtime") != null;
                    if (!cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
                    Require(enemy.CurrentHP == Mathf.Max(0,
                            enemy.MaxHP - attackCard.baseDamage * attackCard.EffectiveHitCount) &&
                        attackCard.EffectiveHitCount == 2 && cards.deckManager.discardPile.Contains(attackCard),
                        "Duo Slash resolves both authored hits for exact damage and goes to the discard pile");
                    Require(manaAfterPayment == startingMana - attackCard.cost, "The card charges its mana cost once");
                    CheckManaHud();
                    Require(sawCardVfx, "The card spawns its authored effect during the action");
                    step = 9;
                    break;
                case 9:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    shieldCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_stone_shield.asset");
                    healCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_minor_heal.asset");
                    Require(shieldCard != null && healCard != null, "Support cards are available");
                    cards.deckManager.masterDeck.Clear();
                    cards.deckManager.masterDeck.Add(shieldCard);
                    cards.deckManager.masterDeck.Add(healCard);
                    cards.deckManager.InitializeDeck();
                    sawShieldBreak = false;
                    sawHeal = false;
                    step = 38;
                    break;
                case 38:
                    if (!ClickSupportCard(shieldCard)) return;
                    step = 39;
                    break;
                case 39:
                    var effects = cards.cardEffectManager;
                    if (!sawShieldBreak && effects.GetPlayerShield() == shieldCard.shieldValue)
                    {
                        var visual = GameObject.Find("ShieldVFX_Runtime");
                        Require(visual != null, "Stone Shield displays its protection");
                        Require(HasCombatPopup($"+{shieldCard.shieldValue} SHIELD"), "Stone Shield displays its strength");
                        int shieldedHp = effects.GetPlayerHP();
                        effects.TakeAttackDamage(shieldCard.shieldValue + 1, false);
                        Require(effects.GetPlayerShield() == 0 && effects.GetPlayerHP() == shieldedHp - 1 &&
                            !visual.activeSelf, "Stone Shield absorbs damage and removes its visual upon breaking");
                        sawShieldBreak = true;
                    }
                    if (!cards.battleStateMachine.IsEnemyTurn()) return;
                    CheckSupportCostAndDiscard(shieldCard);
                    Require(sawShieldBreak, "Stone Shield protection was exercised");
                    step = 40;
                    break;
                case 40:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    woundedHp = cards.cardEffectManager.GetPlayerHP();
                    if (!ClickSupportCard(healCard)) return;
                    step = 41;
                    break;
                case 41:
                    int maxHp = cards.cardEffectManager.GetMaxPlayerHP();
                    int healedHp = Mathf.Min(maxHp, woundedHp + Mathf.Max(healCard.healValue,
                        Mathf.CeilToInt(maxHp * healCard.healPercentage)));
                    bool healVfxActive = healedHp > woundedHp && cards.cardEffectManager.GetPlayerHP() == healedHp &&
                        HasCombatPopup($"+{healedHp - woundedHp}") &&
                        GameObject.Find(healCard.vfxPrefab.name + "_Runtime") != null;
                    sawHeal |= healVfxActive;
                    if (!cards.battleStateMachine.IsEnemyTurn()) return;
                    CheckSupportCostAndDiscard(healCard);
                    Require(sawHeal, "Minor Heal restores lost HP and plays its aura");
                    Debug.Log("[LUNA Campaign QA] Passed Stone Shield and Minor Heal through card clicks, Mana, discard and VFX.");
                    step = 42;
                    break;
                case 42:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    if (!CanClickCardThisTurn()) return;
                    var fullHealth = cards.cardEffectManager;
                    fullHealth.HealPlayer(fullHealth.GetMaxPlayerHP());
                    fullHealth.ApplyHeal(healCard);
                    Require(fullHealth.GetPlayerHP() == fullHealth.GetMaxPlayerHP() && HasCombatPopup("HP FULL"),
                        "Healing at maximum HP reports that health is full");
                    greaterHealCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_greater_heal.asset");
                    regenerationCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_regeneration.asset");
                    Require(greaterHealCard != null && regenerationCard != null,
                        "Greater Heal and Regeneration data are available");
                    fullHealth.ExecuteCardEffect(AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_water_time_stop.asset"));
                    fullHealth.TakeAttackDamage(25, false);
                    greaterHealStartHp = fullHealth.GetPlayerHP();
                    clickExpectedGreaterHeal = Mathf.Min(fullHealth.GetMaxPlayerHP(), greaterHealStartHp +
                        Mathf.CeilToInt(fullHealth.GetMaxPlayerHP() * greaterHealCard.healPercentage));
                    SetSupportCardInHand(greaterHealCard);
                    Require(ClickSupportCard(greaterHealCard), "Greater Heal is clicked through the battle hand UI");
                    step = 70;
                    break;
                case 70:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsPlayerTurn()) return;
                    int greaterHealAmount = clickExpectedGreaterHeal - greaterHealStartHp;
                    Require(cards.cardEffectManager.GetPlayerHP() == clickExpectedGreaterHeal && greaterHealAmount > 0 &&
                        sawGreaterHealPopup && sawGreaterHealVfx,
                        "Greater Heal restores its authored 20% Max HP and displays healing VFX");
                    CheckSupportCostAndDiscard(greaterHealCard);
                    step = 71;
                    break;
                case 71:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    if (!CanClickCardThisTurn()) return;
                    var regenerationEffects = cards.cardEffectManager;
                    regenerationEffects.TakeAttackDamage(20, false);
                    expectedRegenerationHeal = Mathf.CeilToInt(regenerationEffects.GetMaxPlayerHP() *
                        regenerationCard.healPercentage);
                    SetSupportCardInHand(regenerationCard);
                    Require(ClickSupportCard(regenerationCard), "Regeneration is clicked through the battle hand UI");
                    step = 72;
                    break;
                case 72:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    var regenerationAfterClick = cards.cardEffectManager.GetComponent<PlayerStatusController>();
                    Require(regenerationAfterClick.RegenerationTurns == regenerationCard.statusDuration,
                        "Regeneration click applies its full authored duration before the enemy action");
                    Require(sawRegenerationVfx,
                        "Regeneration displays its authored VFX during its click path");
                    CheckSupportCostAndDiscard(regenerationCard);
                    step = 73;
                    break;
                case 73:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    if (!CanClickCardThisTurn()) return;
                    var regenerationResolved = cards.cardEffectManager.GetComponent<PlayerStatusController>();
                    Require(regenerationResolved.RegenerationTurns == regenerationCard.statusDuration - 1 &&
                        sawRegenerationPopup,
                        "Regeneration heals once after the enemy action and consumes one duration");
                    Debug.Log("[LUNA Campaign QA] Passed Greater Heal and Regeneration through real card clicks, Mana, discard, VFX, healing and duration.");
                    immortalityClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_wood_immortality.asset");
                    Require(immortalityClickCard != null, "Immortality card data is available");
                    SetSupportCardInHand(immortalityClickCard);
                    Require(ClickSupportCard(immortalityClickCard), "Immortality is clicked through the battle hand UI");
                    step = 84;
                    break;
                case 84:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    var immortalityStatus = cards.cardEffectManager.GetComponent<PlayerStatusController>();
                    Require(immortalityStatus.ImmortalityTurns == immortalityClickCard.statusDuration,
                        "Immortality click applies the authored duration before the enemy action");
                    Require(GameObject.Find(immortalityClickCard.vfxPrefab.name + "_Runtime") != null,
                        "Immortality click displays its configured VFX");
                    CheckSupportCostAndDiscard(immortalityClickCard);
                    cards.cardEffectManager.TakeAttackDamage(cards.cardEffectManager.GetMaxPlayerHP() * 2, false);
                    Require(cards.cardEffectManager.GetPlayerHP() == 1 && !battle.BattleFinished &&
                        !cards.cardEffectManager.IsPlayerDefeated && HasCombatPopup("IMMORTAL"),
                        "Immortality prevents a lethal incoming hit and leaves the player at 1 HP");
                    step = 85;
                    break;
                case 85:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    if (!CanClickCardThisTurn()) return;
                    Debug.Log("[LUNA Campaign QA] Passed Immortality through real card click, Mana, discard, VFX and lethal-hit prevention.");
                    lisaClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_lisa.asset");
                    Require(lisaClickCard != null, "Summon Lisa card data is available");
                    SetSupportCardInHand(lisaClickCard);
                    Require(ClickSupportCard(lisaClickCard), "Summon Lisa is clicked through the battle hand UI");
                    step = 86;
                    break;
                case 86:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    var lisaStatus = cards.cardEffectManager.GetComponent<PlayerStatusController>();
                    Require(lisaStatus.HasRevive, "Summon Lisa click arms its one-time revive");
                    Require(GameObject.Find(lisaClickCard.vfxPrefab.name + "_Runtime") != null,
                        "Summon Lisa click displays its configured VFX");
                    Require(manaAfterPayment == startingMana - lisaClickCard.cost,
                        "Summon Lisa charges its Mana cost once");
                    Require(cards.deckManager.exhaustedCards.Contains(lisaClickCard),
                        "One-time Summon Lisa moves to Exhausted instead of returning to discard");
                    int expectedRevivedHp = Mathf.Max(1,
                        Mathf.CeilToInt(cards.cardEffectManager.GetMaxPlayerHP() * lisaClickCard.healPercentage));
                    cards.cardEffectManager.TakeAttackDamage(cards.cardEffectManager.GetMaxPlayerHP() * 2, false);
                    Require(cards.cardEffectManager.GetPlayerHP() == expectedRevivedHp && !lisaStatus.HasRevive &&
                        !battle.BattleFinished && !cards.cardEffectManager.IsPlayerDefeated &&
                        HasCombatPopup($"REVIVE +{expectedRevivedHp} HP"),
                        "Summon Lisa consumes its revive and returns the player at 35% Max HP");
                    step = 87;
                    break;
                case 87:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    if (!CanClickCardThisTurn()) return;
                    Debug.Log("[LUNA Campaign QA] Passed Summon Lisa through real card click, Mana, VFX and one-time revive.");
                    mephilesClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_mephiles.asset");
                    Require(mephilesClickCard != null, "Summon Mephiles card data is available");
                    SetSupportCardInHand(mephilesClickCard);
                    Require(ClickSupportCard(mephilesClickCard), "Summon Mephiles is clicked through the battle hand UI");
                    step = 88;
                    break;
                case 88:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    var mephilesStatus = cards.cardEffectManager.GetComponent<PlayerStatusController>();
                    Require(mephilesStatus.PhysicalBlocks == 1,
                        "Summon Mephiles click arms one physical block");
                    Require(GameObject.Find(mephilesClickCard.vfxPrefab.name + "_Runtime") != null,
                        "Summon Mephiles click displays its configured VFX");
                    Require(manaAfterPayment == startingMana - mephilesClickCard.cost,
                        "Summon Mephiles charges its Mana cost once");
                    Require(cards.deckManager.exhaustedCards.Contains(mephilesClickCard),
                        "One-time Summon Mephiles moves to Exhausted");
                    int hpBeforeMephilesBlock = cards.cardEffectManager.GetPlayerHP();
                    cards.cardEffectManager.TakeAttackDamage(cards.cardEffectManager.GetMaxPlayerHP() * 2, true);
                    Require(cards.cardEffectManager.GetPlayerHP() == hpBeforeMephilesBlock &&
                        mephilesStatus.PhysicalBlocks == 0 && HasCombatPopup("GUARDED"),
                        "Summon Mephiles blocks one physical attack without HP loss");
                    step = 89;
                    break;
                case 89:
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    Debug.Log("[LUNA Campaign QA] Passed Summon Mephiles through real card click, Mana, Exhausted disposition, VFX and one physical block.");
                    rockThrowClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_earth_rock_throw.asset");
                    EnemyHealth rockTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(rockThrowClickCard != null && rockTarget != null && !rockTarget.IsDead,
                        "Rock Throw card and living click-path target are available");
                    cards.cardEffectManager.HealPlayer(cards.cardEffectManager.GetMaxPlayerHP());
                    cards.cardEffectManager.GetComponent<PlayerStatusController>().ApplyImmortality(100);
                    rockTarget.Heal(rockTarget.MaxHP);
                    rockThrowClickDurabilityBefore = rockTarget.CurrentHP + cards.cardEffectManager.GetEnemyShield();
                    sawRockThrowClickVfx = false;
                    SetSupportCardInHand(rockThrowClickCard);
                    Require(ClickSupportCard(rockThrowClickCard), "Rock Throw is clicked through the battle hand UI");
                    step = 90;
                    break;
                case 90:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth rockClickTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    int rockDurabilityAfter = rockClickTarget.CurrentHP + cards.cardEffectManager.GetEnemyShield();
                    Require(rockClickTarget != null && rockDurabilityAfter <=
                        rockThrowClickDurabilityBefore - rockThrowClickCard.baseDamage && sawRockThrowClickVfx,
                        "Rock Throw click deals its authored damage and shows the configured VFX");
                    CheckSupportCostAndDiscard(rockThrowClickCard);
                    step = 91;
                    break;
                case 91:
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    burningMagicClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_fire_burning_magic.asset");
                    EnemyHealth burnTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(burningMagicClickCard != null && burnTarget != null && !burnTarget.IsDead,
                        "Burning Magic card and living click-path target are available");
                    cards.cardEffectManager.HealPlayer(cards.cardEffectManager.GetMaxPlayerHP());
                    cards.cardEffectManager.GetComponent<PlayerStatusController>().ApplyImmortality(100);
                    burnTarget.Heal(burnTarget.MaxHP);
                    ClearEnemyDamageOverTimeForIsolatedCardCheck(cards.cardEffectManager);
                    burningMagicClickDurabilityBefore = burnTarget.CurrentHP + cards.cardEffectManager.GetEnemyShield();
                    sawBurningMagicClickVfx = false;
                    SetSupportCardInHand(burningMagicClickCard);
                    Require(ClickSupportCard(burningMagicClickCard),
                        "Burning Magic is clicked through the battle hand UI");
                    step = 92;
                    break;
                case 92:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth burnedClickTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    int burnedDurabilityAfter = burnedClickTarget.CurrentHP + cards.cardEffectManager.GetEnemyShield();
                    Require(burnedClickTarget != null && burnedDurabilityAfter <=
                        burningMagicClickDurabilityBefore - burningMagicClickCard.baseDamage &&
                        cards.cardEffectManager.EnemyBurnTurns >= burningMagicClickCard.statusDuration - 1 &&
                        sawBurningMagicClickVfx,
                        "Burning Magic click deals direct damage, applies Burn and displays its VFX");
                    CheckSupportCostAndDiscard(burningMagicClickCard);
                    step = 93;
                    break;
                case 93:
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    Debug.Log("[LUNA Campaign QA] Passed Rock Throw and Burning Magic through real hand clicks: damage, Mana, discard, VFX and Burn duration.");
                    kurianaClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_kuriana.asset");
                    EnemyHealth kurianaTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(kurianaClickCard != null && kurianaTarget != null && !kurianaTarget.IsDead,
                        "Summon Kuriana and living click-path target are available");
                    cards.cardEffectManager.HealPlayer(cards.cardEffectManager.GetMaxPlayerHP());
                    cards.cardEffectManager.GetComponent<PlayerStatusController>().ApplyImmortality(100);
                    kurianaTarget.Heal(kurianaTarget.MaxHP);
                    ClearEnemyDamageOverTimeForIsolatedCardCheck(cards.cardEffectManager);
                    sawKurianaClickVfx = false;
                    SetSupportCardInHand(kurianaClickCard);
                    Require(ClickSupportCard(kurianaClickCard),
                        "Summon Kuriana is clicked through the battle hand UI");
                    step = 94;
                    break;
                case 94:
                    if (cards.IsUsingCard || !cards.battleStateMachine.IsEnemyTurn()) return;
                    Require(cards.cardEffectManager.IsEnemySkillLocked && sawKurianaClickVfx &&
                        manaAfterPayment == startingMana - kurianaClickCard.cost &&
                        cards.deckManager.exhaustedCards.Contains(kurianaClickCard),
                        "Summon Kuriana click locks enemy skills, charges Mana, exhausts the one-time card and shows VFX");
                    step = 95;
                    break;
                case 95:
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    Require(cards.cardEffectManager.IsEnemySkillLocked,
                        "Summon Kuriana skill lock survives the first enemy action");
                    nalaClickCard = AssetDatabase.LoadAssetAtPath<CardData>(
                        "Assets/ScriptableObjects/Generated/CardData_metal_summon_nala.asset");
                    EnemyHealth nalaClickTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(nalaClickCard != null && nalaClickTarget != null && !nalaClickTarget.IsDead,
                        "Summon Nala and living click-path target are available");
                    cards.cardEffectManager.HealPlayer(cards.cardEffectManager.GetMaxPlayerHP());
                    cards.cardEffectManager.GetComponent<PlayerStatusController>().ApplyImmortality(100);
                    nalaClickTarget.Heal(nalaClickTarget.MaxHP);
                    ClearEnemyDamageOverTimeForIsolatedCardCheck(cards.cardEffectManager);
                    nalaClickShieldBefore = cards.cardEffectManager.GetEnemyShield();
                    nalaClickHpBefore = nalaClickTarget.CurrentHP;
                    cards.cardEffectManager.ApplyEnemyShield(50);
                    nalaClickShieldBefore = cards.cardEffectManager.GetEnemyShield();
                    sawNalaClickVfx = false;
                    SetSupportCardInHand(nalaClickCard);
                    Require(ClickSupportCard(nalaClickCard),
                        "Summon Nala is clicked through the battle hand UI");
                    step = 96;
                    break;
                case 96:
                    if (cards.IsUsingCard || cards.cardEffectManager.IsResolvingCardEffect ||
                        !cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth nalaResolvedTarget = UnityEngine.Object.FindFirstObjectByType<EnemyHealth>();
                    Require(nalaResolvedTarget != null &&
                        nalaResolvedTarget.CurrentHP == nalaClickHpBefore &&
                        cards.cardEffectManager.GetEnemyShield() == nalaClickShieldBefore -
                            nalaClickCard.baseDamage * nalaClickCard.EffectiveHitCount && sawNalaClickVfx &&
                        manaAfterPayment == startingMana - nalaClickCard.cost &&
                        cards.deckManager.exhaustedCards.Contains(nalaClickCard),
                        "Summon Nala click resolves all three hits into Shield, charges Mana, exhausts and plays VFX");
                    step = 97;
                    break;
                case 97:
                    if (!cards.battleStateMachine.IsPlayerTurn() || !CanClickCardThisTurn()) return;
                    Debug.Log("[LUNA Campaign QA] Passed Summon Kuriana and Summon Nala through real hand clicks: skill lock, three hits, Mana, Exhausted disposition and VFX.");
                    step = 75;
                    break;
                case 75:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    Require(!battle.BattleFinished, "Immortality keeps the player in battle after the enemy action");
                    DefeatEnemy("Qua");
                    Require(!_SaveSystem.Load().Get("stage_03").cleared, "Round one grants no clear");
                    step = 1;
                    break;
                case 20:
                    var home = UnityEngine.Object.FindFirstObjectByType<HomeButton>();
                    Require(home != null && EventSystem.current != null, "Lobby has a Home button and EventSystem");
                    Require(LunaLocalization.Translate("Difficulty: 3 / 5", true) == "Độ khó: 3 / 5" &&
                        LunaLocalization.Translate("Độ khó: 3 / 5", false) == "Difficulty: 3 / 5",
                        "Island difficulty labels translate both ways without changing the rating");
                    ValidateLobbyProfile();
                    Require(ClickWardrobeButton(home.name), "Lobby Home is interactable");
                    step = 24;
                    break;
                case 24:
                    if (!ClickWardrobeButton("Btn_Collection")) return;
                    step = 21;
                    break;
                case 21:
                    if (SceneManager.GetActiveScene().name != "Wardrobe") return;
                    ValidateWardrobeLocalization();
                    var preview = GameObject.Find("Main Character Preview")?.GetComponent<Image>();
                    Require(preview != null && preview.sprite != null &&
                        AssetDatabase.GetAssetPath(preview.sprite).EndsWith("Main_Character.png", StringComparison.Ordinal),
                        "Profile shows the actual MainCharacter art");
                    Require(GameObject.Find("Next Skin") == null && GameObject.Find("Previous Skin") == null &&
                        GameObject.Find("Equip Skin") == null,
                        "The fixed hero profile has no alternate-skin or purchase controls");
                    _SaveData profile = _SaveSystem.ReloadFromDisk();
                    Require(profile.coin == WardrobeBudget && profile.equippedSkinId == "dragon" &&
                        profile.ownedSkinIds.Contains("dragon"),
                        "Opening the profile leaves wallet and legacy save data untouched");
                    coinsAfterWardrobe = profile.coin;
                    Require(ClickWardrobeButton("Back to Lobby"), "Wardrobe Back is available");
                    step++;
                    break;
                case 22:
                    if (SceneManager.GetActiveScene().name != "ChaosCardLobbyScene") return;
                    GameSession.CurrentStage = AssetDatabase.LoadAssetAtPath<StageData>(
                        "Assets/ScriptableObjects/Stages/Stage_03.asset");
                    Require(GameSession.CurrentStage != null, "LV3 QA stage data is available");
                    SceneManager.LoadScene("LV3");
                    step++;
                    break;
                case 23:
                    if (SceneManager.GetActiveScene().name != "LV3") return;
                    var player = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>();
                    if (player == null) return;
                    var animator = player.GetComponentInChildren<Animator>();
                    var sprite = player.GetComponentInChildren<SpriteRenderer>();
                    Require(animator != null && animator.runtimeAnimatorController != null &&
                        animator.runtimeAnimatorController.name == "MainCharacter" &&
                        !(animator.runtimeAnimatorController is AnimatorOverrideController),
                        "Battle always uses the original MainCharacter animation controller");
                    if (sprite == null || sprite.sprite == null ||
                        !AssetDatabase.GetAssetPath(sprite.sprite).EndsWith("Main_Character.png", StringComparison.Ordinal)) return;
                    Debug.Log("[LUNA Campaign QA] Passed fixed MainCharacter profile, ignored legacy skin save and original Battle sprite/controller.");
                    step = 0;
                    break;
            }

            // Each wait step gets its own timeout. The campaign now covers
            // menu account setup and profile navigation before combat, so a
            // single deadline inherited from Play Mode startup could expire
            // during a later, healthy battle action. Preserve longer explicit
            // deadlines assigned by long-running progression/economy probes.
            if (step != stepAtTickStart && deadline == deadlineAtTickStart)
                deadline = EditorApplication.timeSinceStartup + 60;
        }
        catch (Exception error)
        {
            Abort(error);
        }
    }

    private static bool CheckEncounterDifficulty(Difficulty difficulty, int expectedHp, int expectedDamage)
    {
        var manager = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
        if (manager == null || manager.CurrentRound != 1) return false;
        Require(manager.ActiveDifficulty == difficulty, "Battle uses selected difficulty");
        EnemyHealth enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
        Require(enemy != null && enemy.MaxHP == expectedHp && enemy.CurrentHP == expectedHp,
            $"Difficulty scales the spawned enemy (expected {expectedHp} HP, actual {enemy?.CurrentHP}/{enemy?.MaxHP})");
        var effects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
        int hp = effects.GetPlayerHP();
        effects.TakeAttackDamage(10, false);
        Require(hp - effects.GetPlayerHP() == expectedDamage, "Difficulty scales incoming attacks");
        string preview = manager.ActiveStage.GetEncounterPreview(difficulty);
        Require(preview.Contains(difficulty == Difficulty.Easy ? "80% HP · 75%" : "125% HP · 120%"),
            "Map preview matches combat multipliers");
        return true;
    }

    private static void PlayStarterTurn()
    {
        if (!battle.CanPauseBattle || cards.IsUsingCard || EventSystem.current == null) return;
        var turn = UnityEngine.Object.FindFirstObjectByType<OneCardTurnController>();
        if (turn == null || !turn.CanUseCard()) return;
        var enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>()?.GetCurrentEnemyHealth();
        if (enemy == null || enemy.IsDead) return;
        var affordable = UnityEngine.Object.FindObjectsByType<CardInputHandler>(FindObjectsSortMode.None)
            .Where(input => cards.turnManager.CanAfford(input.GetCardUI()?.cardData))
            .ToList();
        int currentHP = cards.cardEffectManager.GetPlayerHP();
        bool finalBossProbe = GameSession.CurrentStage != null &&
            GameSession.CurrentStage.stageId == "stage_06";
        CardInputHandler candidate = null;
        if (finalBossProbe)
        {
            CardInputHandler lethalAttack = affordable
                .Where(input => input.GetCardUI()?.cardData != null)
                .Where(input => GetImmediateCardDamage(input.GetCardUI().cardData, enemy) >= enemy.CurrentHP)
                .OrderBy(input => input.GetCardUI().cardData.cost)
                .FirstOrDefault();
            candidate = lethalAttack;

            if (candidate == null && currentHP <= 25)
            {
                candidate = affordable
                    .Where(input => input.GetCardUI()?.cardData?.healPercentage > 0f)
                    .OrderByDescending(input => input.GetCardUI().cardData.healPercentage)
                    .FirstOrDefault();
            }
            if (candidate == null && enemy.CurrentHP >= enemy.MaxHP * 0.7f &&
                cards.cardEffectManager.EnemyBreakTurns <= 0)
            {
                candidate = affordable.FirstOrDefault(input =>
                    input.GetCardUI()?.cardData?.cardID == "earth_curse");
            }
            if (candidate == null)
            {
                candidate = affordable.FirstOrDefault(input =>
                    input.GetCardUI()?.cardData?.cardID == "water_time_stop");
            }
            if (candidate == null && currentHP <= 45)
            {
                candidate = affordable
                    .Where(input => input.GetCardUI()?.cardData?.healPercentage > 0f)
                    .OrderByDescending(input => input.GetCardUI().cardData.healPercentage)
                    .FirstOrDefault();
            }
        }
        candidate ??= affordable
            .Where(input => input.GetCardUI()?.cardData != null)
            .OrderByDescending(input => Mathf.Min(
                EstimateCardDamage(input.GetCardUI().cardData, enemy), enemy.CurrentHP))
            .ThenBy(input => input.GetCardUI().cardData.cost)
            .FirstOrDefault();
        if (candidate != null)
        {
            CardData selectedCard = candidate.GetCardUI()?.cardData;
            if (finalBossProbe && selectedCard != null)
                Debug.Log($"[LUNA Progression Probe] ICE3 turn: playerHP={currentHP}, enemyHP={enemy.CurrentHP}/{enemy.MaxHP}, card={selectedCard.cardID}, immediateDamage={GetImmediateCardDamage(selectedCard, enemy)}, estimatedDamage={EstimateCardDamage(selectedCard, enemy)}, enemyWeakTurns={cards.cardEffectManager.EnemyWeakTurns}.");
            ExecuteEvents.Execute(candidate.gameObject,
                new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left },
                ExecuteEvents.pointerClickHandler);
        }
    }

    private static int GetImmediateCardDamage(CardData card, EnemyHealth enemy)
    {
        if (card == null) return 0;
        int damage = Mathf.Max(0, card.baseDamage) * Mathf.Max(1, card.EffectiveHitCount);
        if (card.healthReduction > 0)
        {
            int reduction = card.healthReduction;
            StageData stage = GameSession.CurrentStage;
            if (enemy != null && stage != null && stage.isBossStage)
                reduction = Mathf.Min(reduction, Mathf.Max(1, Mathf.CeilToInt(enemy.MaxHP * 0.2f)));
            damage += reduction;
        }
        return damage;
    }

    private static float EstimateCardDamage(CardData card, EnemyHealth enemy)
    {
        if (card == null) return 0f;

        float damage = GetImmediateCardDamage(card, enemy);

        if (card.statusEffect == StatusEffectType.Poison || card.statusEffect == StatusEffectType.Burn)
        {
            float statusDamage = Mathf.Max(1, card.statusDamagePerTurn) * Mathf.Max(0, card.statusDuration);
            damage += statusDamage * Mathf.Clamp01(card.effectChance / 100f);
        }

        return damage;
    }

    private static void PrepareFreeCoinDeckUpgrade()
    {
        _SaveData before = _SaveSystem.ReloadFromDisk();
        // Stage reward and fixture setup should present an already initialized
        // account wallet to StoreManager; do not let a first-use grant mutate
        // the balance between this baseline and the first purchase.
        before.hasWallet = true;
        _SaveSystem.Save();
        int startingCoin = before.coin;
        Require(CurrencyManager.Instance != null && CurrencyManager.Instance.GetMoney() == startingCoin,
            $"The progression purchase baseline matches the initialized account wallet ({startingCoin})");
        // Equip a defensive ICE3 route to measure whether the authored boss
        // can award three stars when the player uses the shield, heal and CC
        // cards that its telegraphs are designed to encourage.
        // Keep this progression probe on Coin-only cards. Stone Shield is a
        // Gem purchase in the official catalog and must not enter this flow.
        string[] availableUpgrades = { "earth_curse", "water_time_stop", "wood_greater_heal" };
        string[] cardIds = availableUpgrades.Take(Mathf.Min(availableUpgrades.Length, startingCoin / 500)).ToArray();
        Require(cardIds.Length > 0, $"LV1–LV3 and ICE1–ICE2 Normal rewards leave enough Coin for a 500 Coin card upgrade (balance={startingCoin})");
        CardDatabase database = Resources.Load<CardDatabase>("OfficialCardDatabase");
        Require(database != null, "Free progression upgrades resolve through the official card catalog");
        EquippedDeckManager deck = EquippedDeckManager.Instance;
        Require(deck != null && deck.EquippedCount + cardIds.Length <= EquippedDeckManager.MaxEquippedCards,
            "The free progression upgrade fits the saved equipped deck");

        GameObject probeStoreObject = new GameObject("LUNA Progression Store Probe");
        StoreManager store = probeStoreObject.AddComponent<StoreManager>();
        foreach (string cardId in cardIds)
        {
            CardData card = database.GetById(cardId);
            Require(card != null && card.purchaseType == PurchaseType.Money && card.moneyCost == 500,
                "The stage-reward upgrade is a Coin-only 500 Coin card: " + cardId);
            Require(store.BuyCard(card) == PurchaseResult.Success && deck.EquipCard(card),
                "The player can buy and equip the free-progression upgrade: " + cardId);
            Debug.Log($"[LUNA Progression Probe] Bought {cardId}: wallet={CurrencyManager.Instance?.GetMoney()}, profile={LocalPlayerAccount.ActiveId ?? "guest"}, save={_SaveSystem.FilePath}");
        }
        UnityEngine.Object.Destroy(probeStoreObject);

        _SaveData upgraded = _SaveSystem.ReloadFromDisk();
        bool coinPersisted = upgraded.coin == startingCoin - cardIds.Length * 500;
        bool cardsPersisted = cardIds.All(id => upgraded.equippedCardIds.Contains(id) &&
                upgraded.cardInventory.Any(stack => stack.cardId == id && stack.quantity > 0));
        Debug.Log($"[LUNA Progression Probe] Save diagnostic start={startingCoin} expected={startingCoin - cardIds.Length * 500} after={upgraded.coin}; purchases={cardIds.Length}; coinPersisted={coinPersisted}; cardsPersisted={cardsPersisted}; equipped=[{string.Join(",", upgraded.equippedCardIds)}]; inventory=[{string.Join(",", upgraded.cardInventory.Select(stack => stack == null ? "null" : $"{stack.cardId}:{stack.quantity}"))}]; flags inventory={upgraded.hasCardInventory} deck={upgraded.hasEquippedDeck}");
        Require(coinPersisted && cardsPersisted,
            "Coin purchases and equipped deck persist on the active player account");
        Debug.Log($"[LUNA Progression Probe] Used {startingCoin - upgraded.coin} earned Coin to buy/equip {string.Join(", ", cardIds)} before ICE3.");
    }

    private static void BeginStarterProgressionProbe(string stageId, string sceneName)
    {
        StageData stage = AssetDatabase.FindAssets("t:StageData", new[] { "Assets/ScriptableObjects/Stages" })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Select(AssetDatabase.LoadAssetAtPath<StageData>)
            .FirstOrDefault(candidate => candidate != null && candidate.stageId == stageId);
        Require(stage != null && stage.sceneToLoad == sceneName,
            $"Fresh-deck progression probe resolves {stageId} to its authored battle scene");
        GameSession.CurrentStage = stage;
        GameSession.RememberDifficulty(Difficulty.Normal);
        SceneManager.LoadScene(sceneName);
    }

    private static bool ClickWardrobeButton(string name)
    {
        Button button = GameObject.Find(name)?.GetComponent<Button>();
        if (button == null || !button.IsInteractable()) return false;
        button.onClick.Invoke();
        return true;
    }

    private static void CheckGachaGallery(int expected)
    {
        var gallery = GameObject.Find("Reward Grid");
        GameObject oddsPanel = GameObject.Find("Drop Rates");
        Require(gallery != null && oddsPanel != null, "Gacha includes its gallery and drop rates");
        TMP_Text[] oddsLabels = oddsPanel.GetComponentsInChildren<TMP_Text>(true);
        TMP_Text ratesLabel = oddsLabels.FirstOrDefault(label => label != null && label.text.Contains("%"));
        string duplicateSource = $"Duplicate cards convert to {GameEconomy.DuplicateCardCoins} Coin each.";
        string duplicateExpected = LunaLocalization.Translate(duplicateSource);
        TMP_Text duplicateLabel = oddsLabels.FirstOrDefault(label => label != null && label.text == duplicateExpected);
        string duplicateVietnamese = $"Thẻ trùng đổi thành {GameEconomy.DuplicateCardCoins} xu mỗi thẻ.";
        Require(ratesLabel != null && duplicateLabel != null, "Gacha displays readable odds and duplicate conversion copy");
        ratesLabel.ForceMeshUpdate();
        duplicateLabel.ForceMeshUpdate();
        Require(ratesLabel.textInfo.lineCount == 2 && !ratesLabel.isTextOverflowing && ratesLabel.fontSize >= 21f,
            "Gacha odds stay on two readable lines without clipping");
        Require(duplicateLabel.textInfo.lineCount == 1 && !duplicateLabel.isTextOverflowing &&
            LunaLocalization.Translate(duplicateSource, false) == duplicateSource &&
            LunaLocalization.Translate(duplicateSource, true) == duplicateVietnamese,
            "Gacha duplicate conversion fits and is translated in both languages");
        foreach (string name in new[] { "Pull One", "Pull Ten" })
        {
            var pull = GameObject.Find(name).GetComponent<Button>();
            var labels = pull.GetComponentsInChildren<TMP_Text>();
            Require(labels.Length == 2 && pull.targetGraphic is Image skin && skin.sprite != null,
                "Summon buttons show action and cost in two aligned rows over a game-style sprite");
            foreach (TMP_Text label in labels)
            {
                label.ForceMeshUpdate();
                Require(label.textInfo.lineCount == 1 && !label.isTextOverflowing, "Summon button labels fit their rows");
            }
        }
        var tiles = gallery.GetComponentsInChildren<CanvasGroup>();
        Require(tiles.Length == expected, "Gacha shows a tile per reward");
        foreach (CanvasGroup tile in tiles)
        {
            var art = tile.transform.Find("Card Art").GetComponent<Image>();
            var button = tile.GetComponent<Button>();
            Require(art.sprite != null && tile.transform.Find("Card Surface") != null &&
                tile.alpha == 1f && button.IsInteractable(), "Every revealed reward has artwork and a selectable frame");
        }
    }

    private static void PrepareQuestChecks()
    {
        _SaveData fixture = _SaveSystem.Load();
        fixture.hasWallet = true;
        fixture.gachaPulls = 1;
        _SaveSystem.Save();
        coinsBeforeQuests = fixture.coin;
        gemsBeforeQuests = fixture.gem;
        mainQuestsVisibleUntil = 0;
        waitingForSideQuestRow = false;
        deadline = EditorApplication.timeSinceStartup + 25;
        step = 46;
    }

    private static void ResetIceProbeProgress()
    {
        _SaveData fixture = _SaveSystem.Load();
        fixture.stages.RemoveAll(progress => progress != null &&
            (progress.stageId == "stage_04" || progress.stageId == "stage_05" || progress.stageId == "stage_06"));
        _SaveSystem.Save();
    }

    private static bool OpenQuestJournalFromLobby()
    {
        if (GameObject.Find("Btn_Quests") == null)
        {
            var home = UnityEngine.Object.FindFirstObjectByType<HomeButton>();
            if (home != null) ClickWardrobeButton(home.name);
            return false;
        }
        return ClickGachaNavigation("Btn_Quests");
    }

    private static void CheckLegendarySale()
    {
        var banner = GameObject.Find("Legendary Sale");
        Require(banner != null, "The Legendary Sale banner exists");
        var lines = banner.GetComponentsInChildren<TMP_Text>();
        Require(lines.Length == 2, "The banner has separate title and schedule lines");
        foreach (TMP_Text label in lines)
        {
            label.ForceMeshUpdate();
            Require(label.textInfo.lineCount == 1 && !label.isTextOverflowing,
                "Each sale line fits inside the banner");
        }
        Require(ClickGachaNavigation("Legendary Sale"), "The visible sale banner opens the legendary catalog");
        var offers = UnityEngine.Object.FindObjectsByType<ShopCardItem>(FindObjectsSortMode.None);
        Require(offers.Length == 8 && offers.All(item => item.Card.rarity == CardRarity.Legendary),
            "The sale lists all eight legendary cards across elements");
        var store = UnityEngine.Object.FindFirstObjectByType<StoreManager>();
        var purchase = typeof(StoreManager).GetMethod("BuyCard", BindingFlags.Instance | BindingFlags.NonPublic);
        var card = offers[0].Card;
        _SaveData save = _SaveSystem.Load();
        int coin = save.coin;
        int gem = save.gem;
        var closing = new DateTime(2026, 12, 8, 15, 0, 0, DateTimeKind.Utc);
        Require((PurchaseResult)purchase.Invoke(store, new object[] { card, closing }) == PurchaseResult.EventClosed &&
            save.coin == coin && save.gem == gem, "Legendary checkout rejects the exact closing time without debit");
        var opening = closing.AddHours(-4);
        Require((PurchaseResult)purchase.Invoke(store, new object[] { card, opening }) != PurchaseResult.EventClosed,
            "Legendary checkout opens at the exact opening time");
        Require(ClickGachaNavigation("Legendary Sale"), "The same banner exits the event catalog");
        Debug.Log("[LUNA Campaign QA] Passed Legendary Sale catalog, UTC opening and closing boundaries.");
    }

    private static bool ClickGachaNavigation(string name)
    {
        Button button = GameObject.Find(name)?.GetComponent<Button>();
        if (button == null)
        {
            Debug.LogWarning($"[LUNA Campaign QA] Navigation '{name}' not found in scene '{SceneManager.GetActiveScene().name}'.");
            return false;
        }
        if (!button.IsInteractable() || EventSystem.current == null)
        {
            Debug.LogWarning($"[LUNA Campaign QA] Navigation '{name}' is not interactable ({button.IsInteractable()}) " +
                $"or has no active EventSystem ({EventSystem.current != null}).");
            return false;
        }
        var rect = (RectTransform)button.transform;
        Canvas canvas = button.GetComponentInParent<Canvas>().rootCanvas;
        Camera camera = canvas.renderMode == RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera;
        Canvas.ForceUpdateCanvases();
        var pointer = new PointerEventData(EventSystem.current)
        {
            button = PointerEventData.InputButton.Left,
            position = RectTransformUtility.WorldToScreenPoint(camera, rect.TransformPoint(rect.rect.center))
        };
        var hits = new System.Collections.Generic.List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, hits);
        if (hits.Count == 0 || hits[0].gameObject.GetComponentInParent<Button>() != button)
        {
            string topHits = string.Join(" | ", hits.Take(8).Select(hit =>
                $"{GetHierarchyPath(hit.gameObject.transform)} (button={hit.gameObject.GetComponentInParent<Button>()?.name ?? "none"})"));
            RectTransformUtility.ScreenPointToLocalPointInRectangle(rect, pointer.position, camera, out var localPoint);
            Vector3[] corners = new Vector3[4];
            rect.GetWorldCorners(corners);
            string bounds = string.Join(";", corners.Select(point => RectTransformUtility.WorldToScreenPoint(camera, point).ToString("F0")));
            string raycasters = string.Join(" | ", UnityEngine.Object.FindObjectsByType<GraphicRaycaster>(FindObjectsSortMode.None)
                .Select(r => $"{GetHierarchyPath(r.transform)} active={r.isActiveAndEnabled} " +
                    $"root={r.GetComponentInParent<Canvas>()?.rootCanvas?.name ?? "none"}"));
            Debug.LogWarning($"[LUNA Campaign QA] Navigation '{name}' raycast missed at {pointer.position}; " +
                $"screen={Screen.width}x{Screen.height}, canvas={canvas.name}/{canvas.renderMode} pixelRect={canvas.pixelRect}, " +
                $"buttonRect={rect.rect} localPoint={localPoint} screenBounds=[{bounds}] " +
                $"targetGraphic={button.targetGraphic?.GetType().Name ?? "none"}/{button.targetGraphic?.raycastTarget.ToString() ?? "none"}, " +
                $"raycasters=[{raycasters}], results={hits.Count}, top=[{topHits}].");
            return false;
        }
        bool executed = ExecuteEvents.Execute(button.gameObject, pointer, ExecuteEvents.pointerClickHandler);
        if (!executed) Debug.LogWarning($"[LUNA Campaign QA] Navigation '{name}' raycast succeeded but ExecuteEvents returned false.");
        return executed;
    }

    private static string GetHierarchyPath(Transform transform)
    {
        string path = transform.name;
        while (transform.parent != null)
        {
            transform = transform.parent;
            path = transform.name + "/" + path;
        }
        return path;
    }

    private static bool ClickSupportCard(CardData card)
    {
        var actionLimit = UnityEngine.Object.FindFirstObjectByType<OneCardTurnController>();
        if (actionLimit == null || !actionLimit.CanUseCard())
        {
            Debug.Log($"[LUNA Campaign QA] Waiting for player action before clicking {card?.cardName}; " +
                $"turn={cards?.battleStateMachine?.CurrentState}, actionUsed={actionLimit?.ActionUsedThisTurn}.");
            return false;
        }
        var target = UnityEngine.Object.FindObjectsByType<CardInputHandler>(FindObjectsSortMode.None)
            .FirstOrDefault(handler => handler.GetCardUI()?.cardData == card);
        if (target == null)
        {
            Debug.Log($"[LUNA Campaign QA] Card {card?.cardName} was not rendered in hand. " +
                $"Current hand: {string.Join(", ", cards.deckManager.hand.Select(item => item?.cardName ?? "NULL"))}.");
            return false;
        }
        cards.turnManager.RecoverEnergy(cards.turnManager.MaxEnergy);
        startingMana = manaAfterPayment = cards.turnManager.CurrentEnergy;
        var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        cards.turnManager.OnEnergyChanged -= TrackSupportCardMana;
        cards.turnManager.OnEnergyChanged += TrackSupportCardMana;
        ExecuteEvents.Execute(target.gameObject, click, ExecuteEvents.pointerClickHandler);
        Require(cards.IsUsingCard, card.cardName + " click starts its action");
        return true;
    }

    private static void TrackSupportCardMana()
    {
        if (cards != null && cards.turnManager != null)
            manaAfterPayment = Math.Min(manaAfterPayment, cards.turnManager.CurrentEnergy);
    }

    private static bool CanClickCardThisTurn()
    {
        var actionLimit = UnityEngine.Object.FindFirstObjectByType<OneCardTurnController>();
        return actionLimit != null && actionLimit.CanUseCard();
    }

    private static void SetSupportCardInHand(CardData card)
    {
        Require(card != null && cards != null && cards.deckManager != null && cards.handManager != null,
            "Support card can be placed in the live battle hand");
        // Isolate the injected copy from its normal draw/discard cycle. Without this,
        // a starter-deck copy can be drawn again during the enemy turn before assertions.
        cards.deckManager.drawPile.RemoveAll(candidate => candidate == card);
        cards.deckManager.discardPile.RemoveAll(candidate => candidate == card);
        cards.deckManager.exhaustedCards.RemoveAll(candidate => candidate == card);
        cards.deckManager.hand.Clear();
        cards.deckManager.hand.Add(card);
        cards.handManager.RefreshHand();
    }

    private static void ClearEnemyDamageOverTimeForIsolatedCardCheck(CardEffectManager effects)
    {
        const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        foreach (string fieldName in new[] { "enemyPoisonTurns", "enemyPoisonDamage", "enemyBurnTurns", "enemyBurnDamage" })
        {
            FieldInfo field = typeof(CardEffectManager).GetField(fieldName, flags);
            Require(field != null, "Enemy DoT state is available for isolated Earth Binding click QA: " + fieldName);
            field.SetValue(effects, 0);
        }
    }

    private static bool ClickCardInput(CardData card)
    {
        var target = UnityEngine.Object.FindObjectsByType<CardInputHandler>(FindObjectsSortMode.None)
            .FirstOrDefault(handler => handler.GetCardUI()?.cardData == card);
        if (target == null || EventSystem.current == null) return false;
        var click = new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left };
        return ExecuteEvents.Execute(target.gameObject, click, ExecuteEvents.pointerClickHandler);
    }

    private static void CheckManaHud()
    {
        TurnManager energy = cards.turnManager;
        var mana = UnityEngine.Object.FindFirstObjectByType<PlayerManaBar>();
        Require(mana != null && mana.GetCurrentMana() == energy.CurrentEnergy &&
            mana.GetMaxMana() == 10 && energy.MaxEnergy == 10, "Mana HUD follows the ten-point wallet");
        var fill = mana.transform.Find("Mana Fill").GetComponent<Image>();
        var label = mana.transform.Find("Mana Value").GetComponent<TMP_Text>();
        float expectedFill = energy.CurrentEnergy == 10 ? 1f : Mathf.Lerp(0.145f, 0.95f, energy.CurrentEnergy / 10f);
        Require(label.text == $"{energy.CurrentEnergy}/10" &&
            fill.enabled == (energy.CurrentEnergy > 0) &&
            Mathf.Approximately(fill.fillAmount, expectedFill), "Mana readout and blue fill match the current Mana");
    }

    private static void CheckSupportCostAndDiscard(CardData card)
    {
        Require(manaAfterPayment == startingMana - card.cost && cards.deckManager.discardPile.Contains(card),
            card.cardName + " charges Mana once and goes to discard");
    }

    private static bool HasCombatPopup(string message)
    {
        string localizedMessage = LunaLocalization.Translate(message);
        return cards != null && cards.cardEffectManager != null &&
            cards.cardEffectManager.GetComponentsInChildren<TextMeshPro>()
            .Any(label => label.gameObject.name == "Combat Popup" && label.text == localizedMessage);
    }

    private static bool CheckResultAndClick(bool victory, string buttonField)
    {
        if (resultVisibleUntil == 0)
            resultVisibleUntil = EditorApplication.timeSinceStartup + 2;
        if (EditorApplication.timeSinceStartup < resultVisibleUntil)
            return false;

        ResultRewardUI panel = UnityEngine.Object.FindFirstObjectByType<ResultRewardUI>();
        Require(panel != null, "Result panel is visible");
        TMP_Text heading = panel.transform.Find("Battle Outcome")?.GetComponent<TMP_Text>();
        Require(heading != null && heading.text == (victory ? "VICTORY" : "DEFEAT"), "Correct outcome heading");
        var fields = new SerializedObject(panel);
        var rewardsSource = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
        CheckRewardTile(fields, "goldRewardText", victory, rewardsSource.GetCurrentCoin());
        CheckRewardTile(fields, "expRewardText", victory, rewardsSource.GetCurrentExp());
        CheckRewardTile(fields, "gemRewardText", victory, rewardsSource.EarnedGems);
        var buttonObject = fields.FindProperty(buttonField).objectReferenceValue as GameObject;
        Button button = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
        Require(button != null && button.isActiveAndEnabled && button.IsInteractable(), "Result navigation " + buttonField);
        button.onClick.Invoke();
        resultVisibleUntil = 0;
        return true;
    }

    private static bool DefeatReplayEnemy()
    {
        EnemyHealth enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>()?.GetCurrentEnemyHealth();
        if (enemy == null || enemy.IsDead) return false;
        enemy.TakeDamage(int.MaxValue);
        return true;
    }

    private static void CheckRewardTile(SerializedObject panel, string field, bool victory, int amount)
    {
        var text = panel.FindProperty(field).objectReferenceValue as TMP_Text;
        Require(text != null && text.gameObject.activeInHierarchy &&
            text.text == (victory ? amount : 0).ToString("N0") &&
            text.fontSize >= 32f && text.fontStyle == FontStyles.Bold &&
            text.alignment == TextAlignmentOptions.Center,
            field + " clearly shows the earned amount or 0 on defeat");
    }

    private static void DefeatEnemy(string expectedName)
    {
        EnemyHealth health = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
        Require(health != null && health.transform.root.name == expectedName + "(Clone)", "Expected " + expectedName);
        health.TakeDamage(health.CurrentHP);
    }

    private static long TotalProgressionExperience(_SaveData save)
    {
        decimal level = Math.Max(1, save.playerLevel) - 1m;
        decimal total = Math.Max(0, save.exp) + 25m * level * (level + 1m);
        return total >= long.MaxValue ? long.MaxValue : (long)total;
    }

    private static void ValidateStunTooltip(EnemyHPBar enemyBar, Transform badgeRow)
    {
        bool priorLanguage = LunaLocalization.IsVietnamese;
        try
        {
            enemyBar.SetStatusReadout("<color=#9E72FF>Stun 1</color>");
            Transform badge = badgeRow.GetComponentsInChildren<Transform>(true)
                .FirstOrDefault(transform => transform.name == "Status Badge");
            EventTrigger trigger = badge != null ? badge.GetComponent<EventTrigger>() : null;
            EventTrigger.Entry enter = trigger?.triggers.FirstOrDefault(entry =>
                entry.eventID == EventTriggerType.PointerEnter);
            BindingFlags privateInstance = BindingFlags.Instance | BindingFlags.NonPublic;
            Image healthBar = (Image)typeof(EnemyHPBar).GetField("hpImage", privateInstance)?.GetValue(enemyBar);
            Component statusReadout = healthBar != null
                ? healthBar.GetComponents<Component>().FirstOrDefault(component =>
                    component.GetType().Name == "BattleStatusReadoutRow")
                : null;
            RectTransform tooltipRect = statusReadout != null
                ? statusReadout.GetType().GetField("tooltipRect", privateInstance)?.GetValue(statusReadout) as RectTransform
                : null;
            Transform tooltip = tooltipRect != null ? tooltipRect.transform : null;
            TMP_Text tooltipText = tooltip != null
                ? tooltip.Find("Tooltip Text")?.GetComponent<TMP_Text>()
                : null;
            Require(enter != null && tooltipText != null, "Stun badge has a hover tooltip");
            var pointer = new PointerEventData(EventSystem.current)
            {
                position = new Vector2(Screen.width * 0.5f, Screen.height * 0.5f)
            };

            LunaLocalization.SetVietnamese(false);
            enter.callback.Invoke(pointer);
            Debug.Log($"[LUNA Campaign QA] Stun tooltip probe EN: visible={tooltip.gameObject.activeInHierarchy}, text='{tooltipText.text}'");
            Require(tooltip.gameObject.activeInHierarchy && tooltipText.text.Contains("STUN") &&
                tooltipText.text.Contains("1 turn(s) remaining") &&
                tooltipText.text.Contains("Skips the player's next turn."),
                "English Stun tooltip explains the remaining duration and lost turn");

            LunaLocalization.SetVietnamese(true);
            enter.callback.Invoke(pointer);
            Require(tooltipText.text.Contains("CHOÁNG") && tooltipText.text.Contains("Còn 1 lượt") &&
                tooltipText.text.Contains("Bỏ qua lượt kế tiếp của người chơi."),
                "Vietnamese Stun tooltip explains the remaining duration and lost turn");
            Debug.Log("[LUNA Campaign QA] Passed Stun badge tooltip content in English and Vietnamese.");
        }
        finally
        {
            LunaLocalization.SetVietnamese(priorLanguage);
            enemyBar.SetStatusReadout("<color=#E6A9FF>Break 1</color>");
        }
    }

    private static void ValidateLobbyProfile()
    {
        var profile = UnityEngine.Object.FindFirstObjectByType<ChaosMiniProfile.ChaosProfile>();
        Require(profile != null && profile.popup != null && profile.nameInput != null &&
            profile.details != null, "Lobby profile UI and its editable name/stat fields are wired");

        profile.Toggle();
        Require(profile.popup.activeInHierarchy && profile.infoPage.activeInHierarchy &&
            profile.nameInput.text == "Player" && profile.nameInput.textComponent != null &&
            profile.nameInput.textComponent.isActiveAndEnabled &&
            !string.IsNullOrWhiteSpace(profile.details.text),
            "Profile opens with a readable default name and player stats");

        bool priorLanguage = LunaLocalization.IsVietnamese;
        try
        {
            LunaLocalization.SetVietnamese(false);
            var english = profile.popup.GetComponentsInChildren<TMP_Text>(true)
                .Select(label => label.text).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Require(english.Contains("Info") && english.Contains("Avatar") && english.Contains("Frame") &&
                profile.details.text.Contains("Matches") && profile.details.text.Contains("Stages cleared"),
                "Profile tabs and player statistics render in English");

            LunaLocalization.SetVietnamese(true);
            var vietnamese = profile.popup.GetComponentsInChildren<TMP_Text>(true)
                .Select(label => label.text).ToHashSet(StringComparer.OrdinalIgnoreCase);
            Require(vietnamese.Contains("Thông tin") && vietnamese.Contains("Ảnh đại diện") &&
                vietnamese.Contains("Khung") && profile.details.text.Contains("Trận đấu") &&
                profile.details.text.Contains("Màn đã qua"),
                "Profile tabs and player statistics render in Vietnamese");
        }
        finally
        {
            LunaLocalization.SetVietnamese(priorLanguage);
            profile.Close();
        }

        ValidateMenuAccountSignOut(profile);
    }

    private static void ValidateMenuAccountSignOut(ChaosMiniProfile.ChaosProfile profile)
    {
        profile.Toggle();
        Transform actionTransform = profile.infoPage.transform.Find("Menu Account Action");
        Button action = actionTransform != null ? actionTransform.GetComponent<Button>() : null;
        TMP_Text actionLabel = actionTransform != null ? actionTransform.GetComponentInChildren<TMP_Text>(true) : null;
        Transform accountPage = profile.popup.transform.Find("Menu Account Page");
        Require(action != null && actionLabel != null && accountPage != null &&
            actionLabel.text == "ACCOUNT" && string.IsNullOrEmpty(LocalPlayerAccount.ActiveId),
            "Guest menu exposes the account action");

        action.onClick.Invoke();
        TMP_InputField username = accountPage.Find("Account Username")?.GetComponent<TMP_InputField>();
        TMP_InputField password = accountPage.Find("Account Password")?.GetComponent<TMP_InputField>();
        Button register = accountPage.Find("Account Register")?.GetComponent<Button>();
        Require(accountPage.gameObject.activeInHierarchy && username != null && password != null && register != null,
            "Menu account action opens the local account form");
        username.SetTextWithoutNotify("qa_menu_signout");
        password.SetTextWithoutNotify("luna-qa-only-928");
        register.onClick.Invoke();
        string registeredId = LocalPlayerAccount.ActiveId;
        Require(!string.IsNullOrEmpty(registeredId) && actionLabel.text == "SIGN OUT" &&
            profile.infoPage.activeInHierarchy,
            "Successful menu registration updates the action to Sign Out");

        action.onClick.Invoke();
        Require(string.IsNullOrEmpty(LocalPlayerAccount.ActiveId) && actionLabel.text == "ACCOUNT" &&
            profile.infoPage.activeInHierarchy && !accountPage.gameObject.activeSelf,
            "Menu Sign Out returns to the guest profile without leaving the lobby");

        action.onClick.Invoke();
        username.SetTextWithoutNotify("qa_menu_signout");
        password.SetTextWithoutNotify("luna-qa-only-928");
        Button signIn = accountPage.Find("Account Sign In")?.GetComponent<Button>();
        Require(signIn != null, "Menu account form has a sign-in action");
        signIn.onClick.Invoke();
        Require(LocalPlayerAccount.ActiveId == registeredId && actionLabel.text == "SIGN OUT",
            "Menu sign-in restores the saved local account and Sign Out action");
        action.onClick.Invoke();
        Require(string.IsNullOrEmpty(LocalPlayerAccount.ActiveId) && actionLabel.text == "ACCOUNT",
            "Menu Sign Out returns the isolated QA profile to Guest");
        profile.Close();
        Debug.Log("[LUNA Campaign QA] Passed menu local-account registration, sign-out and re-sign-in flow.");
    }

    private static void ValidateWardrobeLocalization()
    {
        WardrobeSceneController profile = UnityEngine.Object.FindFirstObjectByType<WardrobeSceneController>();
        Require(profile != null, "MainCharacter profile scene controller is present");
        bool priorLanguage = LunaLocalization.IsVietnamese;
        try
        {
            LunaLocalization.SetVietnamese(false);
            TMP_Text[] englishLabels = profile.GetComponentsInChildren<TMP_Text>(true);
            Require(englishLabels.Any(label => label.text == "YOUR MAIN CHARACTER") &&
                englishLabels.Any(label => label.text == "LUNA'S CHAMPION") &&
                englishLabels.Any(label => label.text == "ONE HERO  ·  SIX ISLANDS") &&
                englishLabels.Any(label => label.text.Contains("The same hero travels with you across every island.")) &&
                englishLabels.Any(label => label.text.Contains("Build your strategy with cards, skills and upgrades.")) &&
                englishLabels.Any(label => label.text == "BACK TO LOBBY"),
                "Fixed hero profile content renders in English");

            LunaLocalization.SetVietnamese(true);
            TMP_Text[] vietnameseLabels = profile.GetComponentsInChildren<TMP_Text>(true);
            Require(vietnameseLabels.Any(label => label.text == "NHÂN VẬT CHÍNH CỦA BẠN") &&
                vietnameseLabels.Any(label => label.text == "CHIẾN BINH CỦA LUNA") &&
                vietnameseLabels.Any(label => label.text == "MỘT ANH HÙNG  ·  SÁU HÒN ĐẢO") &&
                vietnameseLabels.Any(label => label.text.Contains("Cùng một anh hùng đồng hành với bạn qua mọi hòn đảo.")) &&
                vietnameseLabels.Any(label => label.text.Contains("Xây dựng chiến thuật bằng thẻ bài, kỹ năng và nâng cấp.")) &&
                vietnameseLabels.Any(label => label.text == "QUAY VỀ SẢNH"),
                "Fixed hero profile content updates live in Vietnamese");
            Debug.Log("[LUNA Campaign QA] Passed MainCharacter profile EN/VI live localization.");
        }
        finally
        {
            LunaLocalization.SetVietnamese(priorLanguage);
        }
    }

    private static void ValidateShopAudio()
    {
        ShopScreen shop = UnityEngine.Object.FindFirstObjectByType<ShopScreen>();
        Require(shop != null, "Shop audio controller is present");
        BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
        AudioSource source = (AudioSource)typeof(ShopScreen).GetField("interactionAudio", flags)?.GetValue(shop);
        string[] clipFields = { "openClip", "closeClip", "hoverClip", "purchaseClip", "rejectionClip", "interactionClip" };
        Require(source != null && source.isActiveAndEnabled && clipFields.All(field =>
                typeof(ShopScreen).GetField(field, flags)?.GetValue(shop) is AudioClip clip && clip != null),
            "Shop open/close/hover/purchase/rejection/interaction cues are assigned to an active SFX source");
        shop.PlayCardHover();
        Require(source.isPlaying, "Shop card hover triggers an AudioSource one-shot");
        Debug.Log("[LUNA Campaign QA] Passed Shop audio routing and hover SFX playback.");
    }

    private static void Require(bool condition, string scenario)
    {
        if (!condition)
            throw new InvalidOperationException(scenario);
    }

    private static void Abort(Exception error)
    {
        SessionState.SetBool(Running, false);
        EditorApplication.update -= Tick;
        Debug.LogError("[LUNA Campaign QA] " + error);
        EditorApplication.isPlaying = false;
    }
}
[InitializeOnLoad]
internal static class BattlePausePlayModeQA
{
    private const string Running = "LUNA.PauseQA";
    private const string Prefs = "FantasySettings.";
    private static readonly string[] Arenas = { "LV1", "LV2", "LV3", "ICE1", "ICE2", "ICE3" };
    private static int arena, step;
    private static double deadline;
    private static RoundManager battle;
    private static int round, hp;
    private static CardData[] hand;
    private static bool wasMuted;
    private static Camera shakeCamera;
    private static Matrix4x4 cameraAtRest;
    private static int originalShake;
    private static double shakeCheckUntil;
    private static double arenaPreviewUntil;
    private static bool sawIceTrail;
    private static int iceHpBefore;

    static BattlePausePlayModeQA()
    {
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    [MenuItem("Chaos Card/Game Completion/Run Pause QA %#F5")]
    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (string key in new[] { "Music", "SFX", "Shake", "MusicEnabled" })
        {
            SessionState.SetBool(Running + key, PlayerPrefs.HasKey(Prefs + key));
            SessionState.SetFloat(Running + key, key is "Shake" or "MusicEnabled"
                ? PlayerPrefs.GetInt(Prefs + key, 1)
                : PlayerPrefs.GetFloat(Prefs + key, 0.8f));
        }
        PlayerPrefs.SetInt(Prefs + "MusicEnabled", 1);
        PlayerPrefs.Save();
        EditorSceneManager.OpenScene("Assets/Scenes/LV1.unity");
        SessionState.SetBool(Running, true);
        EditorApplication.isPlaying = true;
    }

    private static void OnPlayMode(PlayModeStateChange change)
    {
        if (!SessionState.GetBool(Running, false)) return;
        if (change == PlayModeStateChange.EnteredPlayMode)
        {
            wasMuted = AudioListener.pause;
            AudioListener.pause = false;
            PlayerPrefs.SetInt(Prefs + "MusicEnabled", 1);
            FantasyAudioChannelSource.SetMusicEnabled(true);
            arena = step = 0;
            deadline = EditorApplication.timeSinceStartup + 75;
            EditorApplication.update += Tick;
        }
        else if (change == PlayModeStateChange.ExitingPlayMode)
        {
            EditorApplication.update -= Tick;
            AudioListener.pause = wasMuted;
        }
        else if (change == PlayModeStateChange.EnteredEditMode)
        {
            foreach (string key in new[] { "Music", "SFX", "Shake", "MusicEnabled" })
            {
                if (!SessionState.GetBool(Running + key, false)) PlayerPrefs.DeleteKey(Prefs + key);
                else if (key is "Shake" or "MusicEnabled")
                    PlayerPrefs.SetInt(Prefs + key, (int)SessionState.GetFloat(Running + key, 1f));
                else PlayerPrefs.SetFloat(Prefs + key, SessionState.GetFloat(Running + key, 0.8f));
            }
            PlayerPrefs.Save();
            FantasyAudioChannelSource.SetMusicEnabled(PlayerPrefs.GetInt(Prefs + "MusicEnabled", 1) != 0);
            SessionState.EraseBool(Running);
        }
    }

    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup > deadline)
                throw new InvalidOperationException($"Timeout in {Arenas[arena]}, step {step}");
            switch (step)
            {
                case 0:
                    if (SceneManager.GetActiveScene().name != Arenas[arena]) return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    var pause = FindControl<Button>(Arenas[arena], "PauseGame");
                    if (battle == null || !battle.CanPauseBattle || pause == null || !pause.IsInteractable()) return;
                    Check(UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)
                        .Count(sprite => sprite.name == "Arena Mote") == 28,
                        "Each campaign arena loads its ambient VFX");
                    string expectedScenery = Arenas[arena] switch
                    {
                        "LV3" => "Chaos Gate Sunset Arena",
                        "ICE2" => "Frostworks Forge Arena",
                        _ => null
                    };
                    if (expectedScenery != null)
                        Check(UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)
                            .Any(sprite => sprite.sprite != null && sprite.sprite.name == expectedScenery),
                            Arenas[arena] + " loads its unique campaign artwork");
                    if (Arenas[arena] == "LV2")
                    {
                        var scenery = GameObject.Find("Graveyard Dusk Arena")?.GetComponent<SpriteRenderer>();
                        Check(scenery != null && scenery.sprite != null && scenery.sprite.name == "Graveyard Dusk Arena",
                            "LV2 loads the graveyard artwork");
                        arenaPreviewUntil = EditorApplication.timeSinceStartup + 4;
                        Debug.Log("[LUNA Pause QA] LV2 graveyard and ambient VFX ready for visual review.");
                        step = 16;
                        break;
                    }
                    if (arena == 0)
                    {
                        shakeCamera = Camera.main;
                        Check(shakeCamera != null, "Battle camera is present");
                        cameraAtRest = shakeCamera.worldToCameraMatrix;
                        originalShake = PlayerPrefs.GetInt(Prefs + "Shake", 1);
                        PlayerPrefs.SetInt(Prefs + "Shake", 0);
                        UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().TakeAttackDamage(1, false);
                        Check(UnityEngine.Object.FindObjectsByType<SpriteRenderer>(FindObjectsSortMode.None)
                            .Any(sprite => sprite.name == "Battle Spark" && sprite.enabled),
                            "A hit spawns visible combat sparks");
                        shakeCheckUntil = EditorApplication.timeSinceStartup + 0.2;
                        step = 10;
                        return;
                    }
                    if (arena >= 3)
                    {
                        var spawner = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>();
                        var enemy = spawner.GetCurrentEnemyAttack();
                        var intent = UnityEngine.Object.FindFirstObjectByType<EnemyIntentManager>();
                        var breath = enemy.GetComponentInChildren<FreezeBreathSkill>();
                    if (arena == 3 || arena == 4)
                        Check(enemy.name.StartsWith("FrostMedusa", StringComparison.Ordinal) && breath != null,
                            Arenas[arena] + " begins with Frost Medusa and its freeze skill");
                    if (arena == 5)
                        Check(enemy.GetComponent<ElsaBossHealth>() != null,
                            "ICE3 begins with the Elsa boss");
                        bool useSkill = arena != 4 && breath != null;
                        typeof(EnemyIntentManager).GetField("preparedIsAttack", BindingFlags.Instance | BindingFlags.NonPublic)
                            .SetValue(intent, !useSkill);
                        if (useSkill)
                            typeof(EnemyAttack).GetField("selectedSkill", BindingFlags.Instance | BindingFlags.NonPublic)
                                .SetValue(enemy, breath);

                        ArenaEffects.ShowEnemyIntent(enemy, useSkill ? breath : null, !useSkill);
                        string iceTelegraphText = ArenaEffects.EnemyIntentPreviewText;
                        string expectedIceIntent = useSkill ? "FREEZE BREATH" : "ICE STRIKE";
                        string localizedIceIntent = LunaLocalization.Translate(expectedIceIntent);
                        Check(iceTelegraphText != null &&
                            iceTelegraphText.IndexOf(localizedIceIntent, StringComparison.OrdinalIgnoreCase) >= 0,
                            $"{Arenas[arena]} intent preview '{iceTelegraphText}' matches {localizedIceIntent} before the hit");
                        if (arena == 3)
                        {
                            bool wasVietnamese = LunaLocalization.IsVietnamese;
                            string vietnamesePreview;
                            try
                            {
                                LunaLocalization.SetVietnamese(true);
                                ArenaEffects.ShowEnemyIntent(enemy, useSkill ? breath : null, !useSkill);
                                vietnamesePreview = ArenaEffects.EnemyIntentPreviewText;
                            }
                            finally
                            {
                                LunaLocalization.SetVietnamese(wasVietnamese);
                                ArenaEffects.ShowEnemyIntent(enemy, useSkill ? breath : null, !useSkill);
                            }
                            string vietnameseIntent = LunaLocalization.Translate(expectedIceIntent, true);
                            Check(vietnamesePreview != null &&
                                vietnamesePreview.IndexOf(vietnameseIntent, StringComparison.OrdinalIgnoreCase) >= 0 &&
                                vietnamesePreview.IndexOf("SÁT THƯƠNG", StringComparison.OrdinalIgnoreCase) >= 0,
                                "ICE telegraph title and damage details localize in Vietnamese");
                        }
                        iceHpBefore = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP();
                        UnityEngine.Object.FindFirstObjectByType<EndButton>().EndTurn();
                        Check(UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP() == iceHpBefore,
                            "Enemy warning precedes damage");
                        sawIceTrail = false;
                        step = 17;
                        break;
                    }
                    step = 12;
                    break;
                case 17:
                    sawIceTrail |= GameObject.Find("Ice Attack Trail") != null;
                    if (!battle.CanPauseBattle ||
                        UnityEngine.Object.FindFirstObjectByType<EndButton>().IsResolvingTurn) return;
                    Check(sawIceTrail && UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP() < iceHpBefore,
                        "The ice action visibly travels and damages the player");
                    Debug.Log($"[LUNA Pause QA] {Arenas[arena]} passed enemy warning, moving VFX and impact.");
                    if (arena == 4 && battle.CurrentRound == 1)
                    {
                        var medusa = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
                        medusa.TakeDamage(medusa.CurrentHP);
                        step = 18;
                        break;
                    }
                    step = 12;
                    break;
                case 18:
                    if (battle.CurrentRound != 2 || !battle.CanPauseBattle) return;
                    var mecha = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyAttack();
                    Check(mecha != null && mecha.name.StartsWith("MechaFrost", StringComparison.Ordinal),
                        "Frostworks round two spawns Mecha Frost");
                    Check(mecha.HasAlternateSkill && mecha.AlternateActionName == "FROST CANNON" &&
                        mecha.AlternateTotalDamage > 0,
                        "Mecha Frost has a distinct, damage-bearing cannon skill");
                    var cannonIntent = UnityEngine.Object.FindFirstObjectByType<EnemyIntentManager>();
                    typeof(EnemyIntentManager).GetField("preparedIsAttack", BindingFlags.Instance | BindingFlags.NonPublic)
                        .SetValue(cannonIntent, false);
                    ArenaEffects.ShowEnemyIntent(mecha, null, false);
                    string cannonTelegraphText = ArenaEffects.EnemyIntentPreviewText;
                    string localizedCannonIntent = LunaLocalization.Translate(mecha.AlternateActionName);
                    Check(cannonTelegraphText != null &&
                        cannonTelegraphText.IndexOf(localizedCannonIntent, StringComparison.OrdinalIgnoreCase) >= 0,
                        "Mecha Frost announces its cannon attack before the hit");
                    iceHpBefore = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP();
                    UnityEngine.Object.FindFirstObjectByType<EndButton>().EndTurn();
                    Check(UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP() == iceHpBefore,
                        "Mecha Frost warning precedes damage");
                    sawIceTrail = false;
                    step = 17;
                    break;
                case 16:
                    if (EditorApplication.timeSinceStartup < arenaPreviewUntil) return;
                    step = 12;
                    break;
                case 12:
                    round = battle.CurrentRound;
                    hp = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP();
                    hand = UnityEngine.Object.FindFirstObjectByType<DeckManager>().hand.ToArray();
                    if (!Click(Arenas[arena], "PauseGame")) return;
                    step = 19;
                    break;
                case 19:
                    if (!Click("BattlePause", "Battle guide")) return;
                    CheckGuidePage(1, "Your turn", "one card");
                    Check(Click("BattlePause", "Next"), "Guide can advance to the next page");
                    step++;
                    break;
                case 20:
                    CheckGuidePage(2, "Mana and cards", "10 Mana");
                    Check(Click("BattlePause", "Next"), "Guide advances to the enemy-intent page");
                    step++;
                    break;
                case 21:
                    CheckGuidePage(3, "Read enemy intent", "intent banner");
                    Check(Click("BattlePause", "Next"), "Guide advances to defensive status effects");
                    step = 23;
                    break;
                case 23:
                    CheckGuidePage(4, "Defend and recover", "Stun");
                    Check(Click("BattlePause", "Previous"), "Guide returns from the final page");
                    step = 24;
                    break;
                case 24:
                    CheckGuidePage(3, "Read enemy intent", "intent banner");
                    Check(Click("BattlePause", "Previous"), "Guide navigates back through its pages");
                    step = 25;
                    break;
                case 25:
                    CheckGuidePage(2, "Mana and cards", "10 Mana");
                    Check(Click("BattlePause", "Previous"), "Guide returns to the first page");
                    step = 26;
                    break;
                case 26:
                    CheckGuidePage(1, "Your turn", "one card");
                    Check(Click("BattlePause", "Back to pause"), "Guide returns to pause controls");
                    step = 22;
                    break;
                case 22:
                    if (GameObject.Find("Battle Guide Frame")?.activeInHierarchy == true ||
                        !Click("BattlePause", "Settings")) return;
                    step = 2;
                    break;
                case 1:
                    if (!Click("BattlePause", "Settings")) return;
                    Check(Time.timeScale == 0f, "A pause overlay stops battle time");
                    step++;
                    break;
                case 2:
                    var back = FindControl<Button>("BattlePauseSettings", "Back to pause");
                    if (back == null || !back.IsInteractable() || SceneManager.GetSceneByName("BattlePause").isLoaded) return;
                    CheckSettings();
                    back.onClick.Invoke();
                    step++;
                    break;
                case 3:
                    if (SceneManager.GetSceneByName("BattlePauseSettings").isLoaded ||
                        !Click("BattlePause", "Continue")) return;
                    step++;
                    break;
                case 4:
                    if (Time.timeScale <= 0f) return;
                    Check(SceneManager.GetActiveScene().name == Arenas[arena] &&
                        battle.CurrentRound == round &&
                        UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP() == hp &&
                        UnityEngine.Object.FindFirstObjectByType<DeckManager>().hand.SequenceEqual(hand),
                        "Continue preserves arena, round, HP and hand");
                    if (!Click(Arenas[arena], "PauseGame")) return;
                    step++;
                    break;
                case 5:
                    if (!Click("BattlePause", "Exit")) return;
                    step++;
                    break;
                case 6:
                    if (SceneManager.GetSceneByName("BattlePause").isLoaded ||
                        !Click("BattlePauseExit", "Stay in battle")) return;
                    step++;
                    break;
                case 7:
                    if (SceneManager.GetSceneByName("BattlePauseExit").isLoaded ||
                        !Click("BattlePause", "Exit")) return;
                    step++;
                    break;
                case 8:
                    if (SceneManager.GetSceneByName("BattlePause").isLoaded ||
                        !Click("BattlePauseExit", "Exit to map")) return;
                    step++;
                    break;
                case 9:
                    if (SceneManager.GetActiveScene().name != "SelectMap1(n)") return;
                    Check(!SceneManager.GetSceneByName(Arenas[arena]).isLoaded && Time.timeScale > 0f,
                        "Exit unloads the battle and restores gameplay time");
                    Debug.Log($"[LUNA Pause QA] {Arenas[arena]} passed Settings, Continue, cancel and Exit.");
                    if (++arena == Arenas.Length)
                    {
                        Debug.Log("[LUNA Pause QA] Passed all six arenas.");
                        EditorApplication.isPlaying = false;
                        return;
                    }
                    GameSession.CurrentStage = null;
                    SceneManager.LoadScene(Arenas[arena]);
                    step = 0;
                    break;
                case 10:
                    Check(shakeCamera.worldToCameraMatrix == cameraAtRest, "Damage does not shake with the setting off");
                    if (EditorApplication.timeSinceStartup < shakeCheckUntil) return;
                    PlayerPrefs.SetInt(Prefs + "Shake", 1);
                    UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().TakeAttackDamage(1, false);
                    shakeCheckUntil = EditorApplication.timeSinceStartup + 1;
                    step = 11;
                    break;
                case 11:
                    if (shakeCamera.worldToCameraMatrix == cameraAtRest)
                    {
                        Check(EditorApplication.timeSinceStartup < shakeCheckUntil, "Damage shakes with the setting on");
                        return;
                    }
                    step = 13;
                    break;
                case 13:
                    if (shakeCamera.worldToCameraMatrix != cameraAtRest) return;
                    PlayerPrefs.SetInt(Prefs + "Shake", originalShake);
                    Debug.Log("[LUNA Pause QA] Incoming damage respects Camera Shake and restores the camera.");
                    step = 12;
                    break;
            }
        }
        catch (Exception error)
        {
            Debug.LogError("[LUNA Pause QA] " + error);
            EditorApplication.isPlaying = false;
        }
    }

    private static void CheckSettings()
    {
        Slider music = FindControl<Slider>("BattlePauseSettings", "Music volume");
        Slider sfx = FindControl<Slider>("BattlePauseSettings", "SFX volume");
        RectTransform frame = music != null ? music.transform.parent as RectTransform : null;
        Check(frame != null, "Settings frame is available");
        var corners = new Vector3[4];
        frame.GetWorldCorners(corners);
        Check(corners[0].x >= 0 && corners[0].y >= 0 &&
            corners[2].x <= Screen.width && corners[2].y <= Screen.height,
            "Settings fits the active Game View");
        HandManager hand = battle.GetComponentInChildren<HandManager>(true);
        int visibleCards = 0;
        bool cardsFit = true;
        if (hand != null && hand.handContainer != null)
        {
            for (int i = 0; i < hand.handContainer.childCount; i++)
            {
                RectTransform card = hand.handContainer.GetChild(i) as RectTransform;
                if (card == null || !card.gameObject.activeInHierarchy) continue;
                card.GetWorldCorners(corners);
                visibleCards++;
                if (corners[0].x < 0 || corners[0].y < 0 ||
                    corners[2].x > Screen.width || corners[2].y > Screen.height)
                {
                    cardsFit = false;
                    break;
                }
            }
        }
        if (visibleCards > 0)
            Check(cardsFit, $"Battle hand cards fit the active Game View ({visibleCards} visible)");
        AudioSource track = GameObject.Find("Campaign Background Music")?.GetComponent<AudioSource>();
        AudioSource[] sources = battle.GetComponents<AudioSource>();
        AudioSource effects = Array.Find(sources, source => !source.loop);
        Check(music != null && sfx != null && track != null && effects != null && track.isPlaying,
            $"Audio setup: musicSlider={music != null}, sfxSlider={sfx != null}, " +
            $"track={track != null}, effects={effects != null}, playing={track != null && track.isPlaying}, " +
            $"listenerMuted={AudioListener.pause}");
        music.value = 1f;
        sfx.value = 1f;
        float trackBase = track.volume, effectsBase = effects.volume;
        music.value = 0.25f;
        Check(Mathf.Approximately(track.volume, trackBase * 0.25f) && Mathf.Approximately(effects.volume, effectsBase),
            "Music adjusts only the soundtrack");
        sfx.value = 0.4f;
        Check(Mathf.Approximately(effects.volume, effectsBase * 0.4f) && Mathf.Approximately(track.volume, trackBase * 0.25f),
            "SFX adjusts only the effects channel");
        int oldShake = PlayerPrefs.GetInt(Prefs + "Shake", 1);
        Check(Click("BattlePauseSettings", "Camera Shake") &&
            PlayerPrefs.GetInt(Prefs + "Shake", 1) != oldShake, "Shake toggle updates preference");
        Check(Click("BattlePauseSettings", "Camera Shake"), "Shake can be restored");
    }

    private static bool Click(string scene, string name)
    {
        Button button = FindControl<Button>(scene, name);
        if (button == null || !button.IsInteractable()) return false;
        button.onClick.Invoke();
        return true;
    }

    private static void CheckGuidePage(int pageNumber, string title, string bodyFragment)
    {
        GameObject frame = GameObject.Find("Battle Guide Frame");
        Check(frame != null && frame.activeInHierarchy, "Battle guide remains visible while paging");
        TMP_Text page = frame.GetComponentsInChildren<TMP_Text>(true)
            .FirstOrDefault(label => label.name == "Guide Page Indicator");
        TMP_Text pageTitle = frame.GetComponentsInChildren<TMP_Text>(true)
            .FirstOrDefault(label => label.name == "Guide Page Title");
        TMP_Text body = frame.GetComponentsInChildren<TMP_Text>(true)
            .FirstOrDefault(label => label.name == "Guide Page Body");
        string localizedFragment = LunaLocalization.IsVietnamese
            ? pageNumber switch
            {
                1 => "một thẻ",
                2 => "10 Mana",
                3 => "biểu ngữ ý đồ",
                _ => "Choáng"
            }
            : bodyFragment;
        Check(page != null && page.text == $"{pageNumber} / 4" &&
            pageTitle != null && pageTitle.text == LunaLocalization.Translate(title) &&
            body != null && body.text.Contains(localizedFragment),
            $"Guide page {pageNumber} renders its title and gameplay advice");
    }

    private static T FindControl<T>(string sceneName, string name) where T : Selectable
    {
        Scene scene = SceneManager.GetSceneByName(sceneName);
        if (!scene.isLoaded) return null;
        foreach (GameObject root in scene.GetRootGameObjects())
        foreach (T control in root.GetComponentsInChildren<T>())
            if (control.name == name) return control;
        return null;
    }

    private static void Check(bool condition, string scenario)
    {
        if (!condition) throw new InvalidOperationException(scenario);
    }
}
#endif
