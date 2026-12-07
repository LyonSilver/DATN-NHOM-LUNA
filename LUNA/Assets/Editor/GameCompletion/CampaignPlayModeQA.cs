#if UNITY_EDITOR
using System;
using System.IO;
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

    static CampaignPlayModeQA()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    [MenuItem("Chaos Card/Game Completion/Run Isolated Campaign QA")]
    private static void Run()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode ||
            !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;
        EditorSceneManager.OpenScene("Assets/Scenes/LV3.unity");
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
                _SaveSystem.ReportStageResult("stage_01", 2, 350);
                _SaveSystem.ReportStageResult("stage_02", 2, 350);
                step = 0;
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
                        "Assets/ScriptableObjects/Generated/CardData_fire_flame_slash.asset");
                    Require(cards != null && attackCard != null, "Battle card and manager are available");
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
                        victory.coin == battle.ActiveStage.GetRewardCoin(battle.ActiveDifficulty) &&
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
                    if (resultVisibleUntil == 0)
                    {
                        Require(!retry.BattleFinished, "Retry starts a fresh battle");
                        retry.PlayerDefeated();
                    }
                    if (!CheckResultAndClick(false, "homeButton")) return;
                    step++;
                    break;
                case 6:
                    var returnMap = UnityEngine.Object.FindFirstObjectByType<IslandPlaceManager>();
                    if (returnMap == null || returnMap.CurrentPlace != 2) return;
                    Require(!UnityEngine.Object.FindFirstObjectByType<IslandStageManager>().IsIslandUnlocked(4),
                        "ICE2 remains locked after defeat");
                    Debug.Log("[LUNA Campaign QA] Passed card click, damage, mana, turn handoff, LV3 victory, ice unlock, ICE1 defeat, Retry and Home.");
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
                    mana.OnEnergyChanged += () => manaAfterPayment = Math.Min(manaAfterPayment, mana.CurrentEnergy);
                    ExecuteEvents.Execute(handCard.gameObject, click, ExecuteEvents.pointerClickHandler);
                    Require(cards.IsUsingCard, "Affordable card click starts the action");
                    step = 8;
                    break;
                case 8:
                    sawCardVfx |= GameObject.Find(attackCard.vfxPrefab.name + "_Runtime") != null;
                    if (!cards.battleStateMachine.IsEnemyTurn()) return;
                    EnemyHealth enemy = UnityEngine.Object.FindFirstObjectByType<EnemySpawner>().GetCurrentEnemyHealth();
                    Require(enemy.CurrentHP < enemy.MaxHP && cards.deckManager.discardPile.Contains(attackCard),
                        "Attack damages the enemy and goes to the discard pile");
                    Require(manaAfterPayment == startingMana - attackCard.cost, "The card charges its mana cost once");
                    Require(sawCardVfx, "The card spawns its authored effect during the action");
                    step = 9;
                    break;
                case 9:
                    if (!cards.battleStateMachine.IsPlayerTurn()) return;
                    CheckSupportCards(cards.cardEffectManager);
                    DefeatEnemy("Qua");
                    Require(!_SaveSystem.Load().Get("stage_03").cleared, "Round one grants no clear");
                    step = 1;
                    break;
            }
        }
        catch (Exception error)
        {
            Abort(error);
        }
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
#endif
