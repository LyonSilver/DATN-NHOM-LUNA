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
    private static RoundManager battle;
    private static CardManager cards;
    private static CardData attackCard;
    private static int startingMana;
    private static int manaAfterPayment;
    private static bool sawCardVfx;
    private static bool sawWarriorSkill;
    private static bool sawStarterProjectile;
    private static bool sawWarriorDeathStart;
    private static bool sawWarriorDeathFinish;
    private static SpriteRenderer warriorRenderer;
    private const int WardrobeBudget = 400;
    private static int coinsAfterWardrobe;

    static CampaignPlayModeQA()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Chaos Card/Game Completion/Run Isolated Campaign QA %#F9")]
    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/ChaosCardLobbyScene.unity");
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
                save.hasEquippedDeck = true;
                save.equippedCardIds.Clear();
                save.equippedCardIds.Add("fire_duo_slash");
                _SaveSystem.ReportStageResult("stage_01", 2, 350);
                _SaveSystem.ReportStageResult("stage_02", 2, 350);
                step = 20;
                resultVisibleUntil = 0;
                deadline = EditorApplication.timeSinceStartup + 45;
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
            if (Directory.Exists(root))
            {
                foreach (string saveFile in Directory.EnumerateFiles(root, "chaoscard_*.json*"))
                    File.Delete(saveFile);
                Directory.Delete(root);
            }
        }
    }

    private static void Tick()
    {
        try
        {
            if (EditorApplication.timeSinceStartup >= deadline)
                throw new InvalidOperationException("Timed out at step " + step);

            switch (step)
            {
                case 0:
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (battle == null || battle.CurrentRound != 1) return;
                    cards = UnityEngine.Object.FindFirstObjectByType<CardManager>();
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
                    Require(victory.Get("stage_03").bestStars == 3 && victory.battlesWon == 1 &&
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
                    GameSession.CurrentStage = islands.GetIsland(3).Data;
                    SceneManager.LoadScene(GameSession.CurrentStage.sceneToLoad);
                    step++;
                    break;
                case 4:
                    var ice = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (ice == null || ice.CurrentRound != 1) return;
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
                    warriorRenderer = warrior.GetComponentInChildren<SpriteRenderer>();
                    Require(warriorRenderer != null, "Retry has a player sprite renderer");
                    sawWarriorDeathStart = sawWarriorDeathFinish = false;
                    UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().TakeAttackDamage(int.MaxValue, false);
                    Require(!battle.BattleFinished, "Lethal damage waits for the death animation");
                    step = 25;
                    break;
                case 25:
                    string frame = warriorRenderer.sprite != null ? warriorRenderer.sprite.name : "";
                    if (frame.StartsWith("Warrior_Death_", StringComparison.Ordinal))
                    {
                        sawWarriorDeathStart = true;
                        sawWarriorDeathFinish |= frame == "Warrior_Death_11";
                    }
                    if (!battle.BattleFinished) return;
                    Require(sawWarriorDeathStart && sawWarriorDeathFinish,
                        "Warrior reaches the final death frame before the defeat result");
                    if (!CheckResultAndClick(false, "homeButton")) return;
                    Debug.Log("[LUNA Campaign QA] Warrior played through the final Death frame before Defeat.");
                    step = 6;
                    break;
                case 6:
                    var returnMap = UnityEngine.Object.FindFirstObjectByType<IslandPlaceManager>();
                    if (returnMap == null || returnMap.CurrentPlace != 2) return;
                    Require(!UnityEngine.Object.FindFirstObjectByType<IslandStageManager>().IsIslandUnlocked(4),
                        "ICE2 remains locked after defeat");
                    GameSession.CurrentStage = null;
                    SceneManager.LoadScene("ICE3");
                    step = 26;
                    break;
                case 26:
                    if (SceneManager.GetActiveScene().name != "ICE3") return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    if (battle == null || battle.CurrentRound != 1) return;
                    var elsa = UnityEngine.Object.FindFirstObjectByType<ElsaBossHealth>();
                    Require(elsa != null && elsa.CurrentPhase == 1 && elsa.CurrentHP > 0, "ICE3 starts with base Elsa");
                    var phaseLabel = new SerializedObject(battle).FindProperty("roundText").objectReferenceValue as TMP_Text;
                    Require(phaseLabel != null && phaseLabel.text == "PHASE:\n1/2", "Finale HUD labels the first phase");
                    var bossHealth = elsa.GetComponent<EnemyHealth>();
                    bossHealth.TakeDamage(bossHealth.CurrentHP);
                    Require(elsa.CurrentPhase == 2 && bossHealth.CurrentHP == bossHealth.MaxHP &&
                        !battle.BattleFinished && !_SaveSystem.Load().Get("stage_06").cleared,
                        "First lethal hit awakens Elsa without awarding victory");
                    Require(phaseLabel.text == "PHASE:\n2/2", "Finale HUD updates when Elsa awakens");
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
                    if (SceneManager.GetActiveScene().name != "shop") return;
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
                    Require(ClickWardrobeButton("Gacha Event"), "Shop opens the Gacha event");
                    stored.gem = 0;
                    _SaveSystem.Save();
                    int pulls = stored.gachaPulls;
                    int quantity = stored.cardInventory.Sum(stack => stack.quantity);
                    int coinsBeforePull = stored.coin;
                    Require(ClickWardrobeButton("Pull One"), "Gacha x1 is available");
                    stored = _SaveSystem.ReloadFromDisk();
                    Require(stored.gem == 0 && stored.coin == coinsBeforePull && stored.gachaPulls == pulls &&
                        stored.cardInventory.Sum(stack => stack.quantity) == quantity,
                        "Gacha with insufficient Gem preserves the saved inventory and pull count");
                    stored.gem = 100;
                    _SaveSystem.Save();
                    Require(ClickWardrobeButton("Pull One"), "Gacha x1 accepts a funded wallet");
                    _SaveData single = _SaveSystem.ReloadFromDisk();
                    int singleQuantity = single.cardInventory.Sum(stack => stack.quantity);
                    bool singleDelivered = singleQuantity == quantity + 1 && single.coin == coinsBeforePull;
                    bool singleCompensated = singleQuantity == quantity && single.coin == coinsBeforePull + 50;
                    Require(single.gem == 90 && single.gachaPulls == pulls + 1 &&
                        (singleDelivered || singleCompensated) &&
                        !ClickWardrobeButton("Pull Ten"),
                        "Gacha x1 saves the card and debit and locks pulls during the reveal");
                    step = 36;
                    break;
                case 36:
                    _SaveData beforeTen = _SaveSystem.Load();
                    int beforeTenCoins = beforeTen.coin;
                    int beforeTenPulls = beforeTen.gachaPulls;
                    int beforeTenQuantity = beforeTen.cardInventory.Sum(stack => stack.quantity);
                    if (!ClickWardrobeButton("Pull Ten")) return;
                    _SaveData ten = _SaveSystem.ReloadFromDisk();
                    int overflowCoins = ten.coin - beforeTenCoins;
                    Require(ten.gem == 0 && ten.gachaPulls == beforeTenPulls + 10 &&
                        overflowCoins >= 0 && overflowCoins % 50 == 0 &&
                        ten.cardInventory.Sum(stack => stack.quantity) - beforeTenQuantity + overflowCoins / 50 == 10,
                        "Gacha x10 saves the debit and grants ten cards or duplicate compensations");
                    step = 37;
                    break;
                case 37:
                    Button pullOne = GameObject.Find("Pull One")?.GetComponent<Button>();
                    if (pullOne == null || !pullOne.IsInteractable()) return;
                    TMP_Text rewards = GameObject.Find("Rewards").GetComponentInChildren<TMP_Text>();
                    rewards.ForceMeshUpdate();
                    string revealed = rewards.text;
                    Require(revealed.Split(new[] { '\n' }, StringSplitOptions.RemoveEmptyEntries).Length == 10 &&
                        !rewards.isTextOverflowing && GameObject.Find("Drop Rates") != null,
                        "Gacha displays all ten rewards with drop rates still visible");
                    Require(ClickWardrobeButton("Close Event"), "Gacha Close is available after the reveal");
                    Require(GameObject.Find("Gacha Overlay") == null, "Gacha closes back to Shop");
                    Require(ClickWardrobeButton("Gacha Event") && rewards.text == revealed &&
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
                    Require(compensated.gem == 0 && compensated.coin == cappedCoins + 50 &&
                        compensated.gachaPulls == cappedPulls + 1 &&
                        compensated.cardInventory.Sum(stack => stack.quantity) == cappedQuantity,
                        "A capped Gacha reward saves exactly 50 Coin and leaves quantities unchanged");
                    Debug.Log("[LUNA Campaign QA] Passed Gacha compensation at the ownership limit.");
                    Debug.Log("[LUNA Campaign QA] Passed Gacha x1 and x10, insufficient Gem, reveal lock, saved rewards and reopening.");
                    _SaveSystem.Reset();
                    GameSession.CurrentStage = null;
                    SceneManager.LoadScene("LV1");
                    step = 31;
                    break;
                case 31:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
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
                    deadline = EditorApplication.timeSinceStartup + 75;
                    step = 32;
                    break;
                case 32:
                    sawStarterProjectile |= GameObject.Find("FireballProjectile(Clone)") != null;
                    if (!battle.BattleFinished)
                    {
                        PlayStarterTurn();
                        return;
                    }
                    if (Time.timeScale > 0) return;
                    Require(sawStarterProjectile, "Fireball launches its animated projectile");
                    _SaveData firstWin = _SaveSystem.ReloadFromDisk();
                    Require(firstWin.Get("stage_01").cleared && firstWin.battlesWon == 1 &&
                        battle.CurrentRound == 2 && firstWin.playerLevel >= 2,
                        "Starter cards win both LV1 rounds and reach level two");
                    if (!CheckResultAndClick(true, "nextButton")) return;
                    step = 33;
                    break;
                case 33:
                    if (SceneManager.GetActiveScene().name != "SelectMap1(n)") return;
                    var firstMap = UnityEngine.Object.FindFirstObjectByType<IslandStageManager>();
                    if (firstMap == null || firstMap.CurrentIndex < 0) return;
                    Require(firstMap.IsIslandUnlocked(1) && !firstMap.IsIslandUnlocked(2),
                        "LV1 victory unlocks LV2 and keeps LV3 locked");
                    Debug.Log("[LUNA Campaign QA] Passed both LV1 rounds using actual starter card clicks. LV2 unlocked.");
                    GameSession.CurrentStage = null;
                    GameSession.CurrentDifficulty = Difficulty.Easy;
                    SceneManager.LoadScene("LV1");
                    step = 34;
                    break;
                case 34:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    if (!CheckEncounterDifficulty(Difficulty.Easy, 42, 8)) return;
                    battle = UnityEngine.Object.FindFirstObjectByType<RoundManager>();
                    GameSession.CurrentDifficulty = Difficulty.Hard;
                    SceneManager.LoadScene("LV1");
                    step = 35;
                    break;
                case 35:
                    if (SceneManager.GetActiveScene().name != "LV1") return;
                    if (UnityEngine.Object.FindFirstObjectByType<RoundManager>() == battle) return;
                    if (!CheckEncounterDifficulty(Difficulty.Hard, 60, 12)) return;
                    Debug.Log("[LUNA Campaign QA] Passed Easy and Hard enemy HP, attack damage and map preview.");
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
                    sawWarriorSkill = false;
                    mana.OnEnergyChanged += () => manaAfterPayment = Math.Min(manaAfterPayment, mana.CurrentEnergy);
                    ExecuteEvents.Execute(handCard.gameObject, click, ExecuteEvents.pointerClickHandler);
                    Require(cards.IsUsingCard, "Affordable card click starts the action");
                    step = 8;
                    break;
                case 8:
                    sawCardVfx |= GameObject.Find(attackCard.vfxPrefab.name + "_Runtime") != null;
                    sawWarriorSkill |= warriorRenderer.sprite != null &&
                        warriorRenderer.sprite.name.StartsWith("Warrior_Dash-Attack_", StringComparison.Ordinal);
                    if (!cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
                    Require(enemy.CurrentHP < enemy.MaxHP && cards.deckManager.discardPile.Contains(attackCard),
                        "Attack damages the enemy and goes to the discard pile");
                    Require(manaAfterPayment == startingMana - attackCard.cost, "The card charges its mana cost once");
                    Require(sawCardVfx, "The card spawns its authored effect during the action");
                    Require(sawWarriorSkill, "Duo Slash plays Warrior's Skill sprites");
                    step = 9;
                    break;
                case 9:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    CheckSupportCards(cards.cardEffectManager);
                    DefeatEnemy("Qua");
                    Require(!_SaveSystem.Load().Get("stage_03").cleared, "Round one grants no clear");
                    step = 1;
                    break;
                case 20:
                    var home = UnityEngine.Object.FindFirstObjectByType<HomeButton>();
                    Require(home != null && EventSystem.current != null, "Lobby has a Home button and EventSystem");
                    Require(ClickWardrobeButton(home.name), "Lobby Home is interactable");
                    step = 24;
                    break;
                case 24:
                    if (!ClickWardrobeButton("Btn_Collection")) return;
                    step = 21;
                    break;
                case 21:
                    if (SceneManager.GetActiveScene().name != "Wardrobe") return;
                    if (!ClickWardrobeButton("Previous Skin")) return;
                    var preview = GameObject.Find("Skin Preview")?.GetComponent<Image>();
                    Require(preview != null && preview.sprite != null &&
                        AssetDatabase.GetAssetPath(preview.sprite).Contains("Pyromancer"), "Pyromancer uses its own preview");
                    Require(ClickWardrobeButton("Previous Skin") && preview.sprite != null &&
                        AssetDatabase.GetAssetPath(preview.sprite).Contains("/Warrior/"), "Warrior uses its own preview");
                    Require(ClickWardrobeButton("Equip Skin"), "Warrior can be bought from Wardrobe");
                    _SaveData equipped = _SaveSystem.ReloadFromDisk();
                    coinsAfterWardrobe = WardrobeBudget - PlayerSkinCatalog.Get("warrior").Price;
                    Require(equipped.coin == coinsAfterWardrobe && equipped.equippedSkinId == "warrior" &&
                        equipped.ownedSkinIds.Contains("warrior"), "Purchase, equip and ownership persist");
                    Require(!ClickWardrobeButton("Equip Skin"), "Equipped skin cannot charge again");
                    Require(ClickWardrobeButton("Back to Lobby"), "Wardrobe Back is available");
                    step++;
                    break;
                case 22:
                    if (SceneManager.GetActiveScene().name != "ChaosCardLobbyScene") return;
                    SceneManager.LoadScene("LV3");
                    step++;
                    break;
                case 23:
                    if (SceneManager.GetActiveScene().name != "LV3") return;
                    var player = UnityEngine.Object.FindFirstObjectByType<PlayerAnimationController>();
                    if (player == null) return;
                    var animator = player.GetComponentInChildren<Animator>();
                    var sprite = player.GetComponentInChildren<SpriteRenderer>();
                    Require(animator != null && animator.runtimeAnimatorController is AnimatorOverrideController &&
                        animator.runtimeAnimatorController.name == "Warrior", "Battle equips the Warrior controller");
                    if (sprite == null || sprite.sprite == null ||
                        !AssetDatabase.GetAssetPath(sprite.sprite).Contains("/Warrior/")) return;
                    warriorRenderer = sprite;
                    Require(sprite.bounds.size.y >= 3f && sprite.bounds.size.y <= 6f,
                        "Warrior sprite is sized for the battle stage");
                    Debug.Log("[LUNA Campaign QA] Passed Warrior preview, purchase, reload and Battle sprite.");
                    step = 0;
                    break;
            }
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
            "Difficulty scales the spawned enemy");
        var effects = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>();
        int hp = effects.GetPlayerHP();
        effects.TakeAttackDamage(10, false);
        Require(hp - effects.GetPlayerHP() == expectedDamage, "Difficulty scales incoming attacks");
        string preview = manager.ActiveStage.GetEncounterPreview(difficulty);
        Require(preview.Contains(difficulty == Difficulty.Easy ? "85% HP · 80%" : "120% HP · 115%"),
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
        var candidate = UnityEngine.Object.FindObjectsByType<CardInputHandler>(FindObjectsSortMode.None)
            .Where(input => cards.turnManager.CanAfford(input.GetCardUI()?.cardData))
            .OrderByDescending(input =>
            {
                CardData card = input.GetCardUI().cardData;
                if (card.baseDamage >= enemy.CurrentHP) return 100 - card.cost;
                return card.baseDamage;
            })
            .FirstOrDefault();
        if (candidate != null)
        {
            ExecuteEvents.Execute(candidate.gameObject,
                new PointerEventData(EventSystem.current) { button = PointerEventData.InputButton.Left },
                ExecuteEvents.pointerClickHandler);
        }
    }

    private static bool ClickWardrobeButton(string name)
    {
        Button button = GameObject.Find(name)?.GetComponent<Button>();
        if (button == null || !button.IsInteractable()) return false;
        button.onClick.Invoke();
        return true;
    }

    private static void CheckSupportCards(CardEffectManager effects)
    {
        CardData shield = AssetDatabase.LoadAssetAtPath<CardData>(
            "Assets/ScriptableObjects/Generated/CardData_earth_stone_shield.asset");
        CardData heal = AssetDatabase.LoadAssetAtPath<CardData>(
            "Assets/ScriptableObjects/Generated/CardData_wood_minor_heal.asset");
        Require(shield != null && heal != null, "Support cards are available");
        int hp = effects.GetPlayerHP();
        effects.ExecuteCardEffect(shield);
        var visual = GameObject.Find("ShieldVFX_Runtime");
        Require(effects.GetPlayerShield() == shield.shieldValue && visual != null, "Shield grants protection and creates a visual");
        effects.TakeAttackDamage(shield.shieldValue + 1, false);
        Require(effects.GetPlayerShield() == 0 && effects.GetPlayerHP() == hp - 1 && !visual.activeSelf,
            "Shield absorbs damage before HP and removes its visual when broken");
        int woundedHp = effects.GetPlayerHP();
        effects.ExecuteCardEffect(heal);
        Require(effects.GetPlayerHP() > woundedHp && GameObject.Find(heal.vfxPrefab.name + "_Runtime") != null,
            "Heal restores lost HP and creates an aura");
        Debug.Log("[LUNA Campaign QA] Passed Stone Shield damage absorption and Minor Heal with VFX.");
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
        var buttonObject = fields.FindProperty(buttonField).objectReferenceValue as GameObject;
        Button button = buttonObject != null ? buttonObject.GetComponent<Button>() : null;
        Require(button != null && button.isActiveAndEnabled && button.IsInteractable(), "Result navigation " + buttonField);
        button.onClick.Invoke();
        resultVisibleUntil = 0;
        return true;
    }

    private static void DefeatEnemy(string expectedName)
    {
        EnemyHealth health = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
        Require(health != null && health.transform.root.name == expectedName + "(Clone)", "Expected " + expectedName);
        health.TakeDamage(health.CurrentHP);
    }

    private static void Require(bool condition, string scenario)
    {
        if (!condition)
            throw new InvalidOperationException(scenario);
    }

    private static void Abort(Exception error)
    {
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

    static BattlePausePlayModeQA()
    {
        EditorApplication.playModeStateChanged += OnPlayMode;
    }

    [MenuItem("Chaos Card/Game Completion/Run Pause QA")]
    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        foreach (string key in new[] { "Music", "SFX", "Shake" })
        {
            SessionState.SetBool(Running + key, PlayerPrefs.HasKey(Prefs + key));
            SessionState.SetFloat(Running + key, key == "Shake"
                ? PlayerPrefs.GetInt(Prefs + key, 1) : PlayerPrefs.GetFloat(Prefs + key, 0.8f));
        }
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
            foreach (string key in new[] { "Music", "SFX", "Shake" })
            {
                if (!SessionState.GetBool(Running + key, false)) PlayerPrefs.DeleteKey(Prefs + key);
                else if (key == "Shake") PlayerPrefs.SetInt(Prefs + key, (int)SessionState.GetFloat(Running + key, 1f));
                else PlayerPrefs.SetFloat(Prefs + key, SessionState.GetFloat(Running + key, 0.8f));
            }
            PlayerPrefs.Save();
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
                    if (arena == 0)
                    {
                        shakeCamera = Camera.main;
                        Check(shakeCamera != null, "Battle camera is present");
                        cameraAtRest = shakeCamera.worldToCameraMatrix;
                        originalShake = PlayerPrefs.GetInt(Prefs + "Shake", 1);
                        PlayerPrefs.SetInt(Prefs + "Shake", 0);
                        UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().TakeAttackDamage(1, false);
                        shakeCheckUntil = EditorApplication.timeSinceStartup + 0.2;
                        step = 10;
                        return;
                    }
                    step = 12;
                    break;
                case 12:
                    round = battle.CurrentRound;
                    hp = UnityEngine.Object.FindFirstObjectByType<CardEffectManager>().GetPlayerHP();
                    hand = UnityEngine.Object.FindFirstObjectByType<DeckManager>().hand.ToArray();
                    if (!Click(Arenas[arena], "PauseGame")) return;
                    step = 1;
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
        AudioSource[] sources = battle.GetComponents<AudioSource>();
        AudioSource track = Array.Find(sources, source => source.loop && source.clip != null);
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
