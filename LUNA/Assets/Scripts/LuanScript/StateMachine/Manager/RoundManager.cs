
using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;

public class RoundManager : MonoBehaviour
{
    [Header("Battle Systems")]
    [SerializeField] private BattleStateMachine battleStateMachine;
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private EnemyIntentManager enemyIntentManager;
    [SerializeField] private CardManager cardManager;
    [SerializeField] private PlayerCardCinematic playerCardCinematic;
    [SerializeField] private BattleResultTracker battleStats;

    [Header("Stage Test - Optional")]
    [Tooltip("Dùng khi chạy trực tiếp MapBT mà không qua SelectMap")]
    [SerializeField] private StageData testStage;

    [Header("Round")]
    [SerializeField] private float spawnDelay = 2f;

    [Header("Gameplay UI")]
    [SerializeField] private TMP_Text roundText;
    private ElsaBossHealth phaseBoss;

    [FormerlySerializedAs("cardUI")]
    [SerializeField] private GameObject battleHUD;

    [Header("Result UI")]
    [SerializeField] private GameObject finishPanel;
    [SerializeField] private TMP_Text resultTitleText;
    [SerializeField] private ResultRewardUI resultRewardUI;
    [SerializeField] private SkipCutscene victoryCutscene;

    // =====================================
    // STAGE DATA
    // =====================================

    private StageData activeStage;
    private Difficulty activeDifficulty;

    private int currentRound = 1;
    private int maxRound = 1;

    private int currentCoin;
    private int currentExp;
    public int EarnedGems { get; private set; }
    public CardData EarnedCard { get; private set; }
#if UNITY_EDITOR
    private float? rewardRollForEditorQa;
#endif
    public int EarnedStars { get; private set; }
    public int BattleScore { get; private set; }

    // =====================================
    // BATTLE STATES
    // =====================================

    private bool battleFinished;
    private bool isChangingRound;
    private bool enemyRewardClaimed;
    private bool resultPanelShown;
    private bool stageRewardsSaved;
    private bool playerWon;

    // =====================================
    // PUBLIC PROPERTIES
    // =====================================

    public int CurrentRound => currentRound;
    public bool BattleFinished => battleFinished;
    [SerializeField] private AudioClip battleMusic;
    [SerializeField] private AudioClip pauseClick;
    [SerializeField] private AudioClip battleHit;
    [SerializeField] private AudioClip enemyAttackCue;
    [SerializeField] private AudioClip criticalHitCue;
    [SerializeField] private AudioClip shieldBlockCue;
    public bool CanPauseBattle => !battleFinished && !isChangingRound && Time.timeScale > 0f &&
        battleStateMachine != null && battleStateMachine.IsPlayerTurn() && !IsCardActionPlaying();

    public StageData ActiveStage => activeStage != null ? activeStage :
        GameSession.CurrentStage != null ? GameSession.CurrentStage : testStage;
    public Difficulty ActiveDifficulty => activeDifficulty;

    // =====================================
    // START
    // =====================================

    private void Start()
    {
        Time.timeScale = 1f;

        battleFinished = false;
        isChangingRound = false;
        enemyRewardClaimed = false;
        resultPanelShown = false;
        stageRewardsSaved = false;
        playerWon = false;

        currentCoin = 0;
        currentExp = 0;
        EarnedGems = 0;
        EarnedCard = null;
        EarnedStars = 0;
        BattleScore = 0;

        // Lấy Stage từ SelectMap.
        // Nếu chạy trực tiếp MapBT thì dùng Test Stage.
        activeStage = GameSession.CurrentStage;

        if (activeStage == null)
            activeStage = testStage;

        activeDifficulty = GameSession.CurrentDifficulty;
        if (activeStage != null && !_SaveSystem.Load().Get(activeStage.stageId).CanPlay(activeDifficulty))
            activeDifficulty = Difficulty.Normal;

        if (activeStage == null)
        {
            Debug.LogError(
                "RoundManager: Chưa có StageData! " +
                "Hãy chọn Stage ở SelectMap hoặc gán Test Stage."
            );
            return;
        }

        maxRound = activeStage.RoundCount;
        currentRound = 1;

        if (maxRound <= 0)
        {
            Debug.LogError(
                "RoundManager: Enemy Indices đang trống!"
            );
            return;
        }

        if (battleStateMachine == null || enemySpawner == null)
        {
            Debug.LogError(
                "RoundManager: Thiếu FSM hoặc EnemySpawner!"
            );
            return;
        }

        // Reset thống kê trận đấu.
        if (battleStats != null)
            battleStats.ResetStats();

        // Reset UI.
        if (finishPanel != null)
            finishPanel.SetActive(false);

        SetGameplayUI(true);
        UpdateRoundUI();

        // Bắt đầu Round 1.
        if (!SpawnRoundEnemy(currentRound))
            return;

        ArenaEffects.Attach(this, activeStage.order);
        battleStateMachine.StartPlayerTurn();
        PrepareEnemyIntent();
        BattlePauseView.Attach(this, battleMusic, pauseClick, battleHit,
            enemyAttackCue, criticalHitCue, shieldBlockCue);

        Debug.Log(
            $"START STAGE: {activeStage.displayName} | " +
            $"Difficulty: {activeDifficulty} | " +
            $"Rounds: {maxRound}"
        );
    }

    // =====================================
    // SPAWN ENEMY
    // =====================================

    private bool SpawnRoundEnemy(int round)
    {
        if (enemySpawner == null || activeStage == null)
            return false;

        int enemyIndex = activeStage.GetEnemyIndex(round);

        if (enemyIndex < 0)
        {
            Debug.LogError(
                $"RoundManager: Enemy Index không hợp lệ ở Round {round}!"
            );
            return false;
        }

        enemySpawner.SpawnEnemy(enemyIndex, activeDifficulty);

        EnemyHealth health =
            enemySpawner.GetCurrentEnemyHealth();

        EnemyAttack attack =
            enemySpawner.GetCurrentEnemyAttack();

        if (health == null || attack == null)
        {
            Debug.LogError(
                $"RoundManager: Enemy Round {round} " +
                "thiếu EnemyHealth hoặc EnemyAttack!"
            );
            return false;
        }

        if (round == maxRound && activeStage.finalEnemyHasSecondPhase)
            attack.EnableSecondPhase(health);
        phaseBoss = health.GetComponent<ElsaBossHealth>();
        if (phaseBoss != null)
            UpdateRoundUI();

        Debug.Log(
            $"ROUND {round}/{maxRound} | " +
            $"Enemy Index: {enemyIndex} | " +
            $"HP: {health.CurrentHP}/{health.MaxHP}"
        );

        return true;
    }

    // =====================================
    // ENEMY INTENT
    // =====================================

    private void PrepareEnemyIntent()
    {
        if (battleFinished || isChangingRound)
            return;

        if (enemyIntentManager != null)
        {
            enemyIntentManager.PrepareIntent();
        }
    }

    private void ClearEnemyIntent()
    {
        if (enemyIntentManager != null)
            enemyIntentManager.ClearIntent();
    }

    // =====================================
    // CHECK CARD ACTION
    // =====================================

    private bool IsCardActionPlaying()
    {
        if (cardManager != null && cardManager.IsUsingCard)
            return true;

        if (playerCardCinematic != null &&
            playerCardCinematic.IsPlaying)
            return true;

        return false;
    }

    // =====================================
    // WAIT FOR ENEMY DEATH + CINEMATIC
    // =====================================

    private IEnumerator WaitForBattleAction()
    {
        float deathDuration = 0f;

        if (enemySpawner != null)
        {
            EnemyHealth enemy =
                enemySpawner.GetCurrentEnemyHealth();

            if (enemy != null)
            {
                deathDuration = Mathf.Max(
                    0f,
                    enemy.DeathAnimationDuration
                );
            }
        }

        float endTime = Time.unscaledTime + deathDuration;

        while (Time.unscaledTime < endTime ||
               IsCardActionPlaying())
        {
            yield return null;
        }
    }

    // =====================================
    // ENEMY DEFEATED
    // =====================================

    public void EnemyDefeated()
    {
        // Ngăn một Enemy được tính nhiều lần.
        if (battleFinished ||
            isChangingRound ||
            enemyRewardClaimed)
        {
            return;
        }

        enemyRewardClaimed = true;

        ClearEnemyIntent();

        // Ghi Kill Count.
        if (battleStats != null)
            battleStats.AddKill();

        Debug.Log(
            $"Enemy Defeated | Round {currentRound}/{maxRound}"
        );

        // Đã đánh hết Round.
        if (currentRound >= maxRound)
        {
            WinBattle();
            return;
        }

        // Chuyển Round tiếp theo.
        isChangingRound = true;
        StartCoroutine(NextRoundCoroutine());
    }

    // =====================================
    // NEXT ROUND
    // =====================================

    private IEnumerator NextRoundCoroutine()
    {
        // Đợi Player đánh xong và Enemy chết.
        yield return WaitForBattleAction();

        if (battleFinished)
        {
            isChangingRound = false;
            yield break;
        }

        if (battleStateMachine != null)
        {
            battleStateMachine.ChangeState(
                BattleStateMachine.BattleState.NextRound
            );
        }

        // Ẩn HUD tạm thời.
        if (battleHUD != null)
            battleHUD.SetActive(false);

        // Xóa Enemy cũ.
        enemySpawner.DespawnCurrentEnemy();

        // Đợi trước khi Spawn Enemy mới.
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, spawnDelay)
        );

        if (battleFinished)
        {
            isChangingRound = false;
            yield break;
        }

        int nextRound = currentRound + 1;

        if (!SpawnRoundEnemy(nextRound))
        {
            Debug.LogError(
                "RoundManager: Không thể Spawn Enemy mới!"
            );

            isChangingRound = false;
            yield break;
        }

        currentRound = nextRound;
        GetComponent<ArenaEffects>()?.AdvanceRound();

        UpdateRoundUI();

        enemyRewardClaimed = false;
        isChangingRound = false;

        // Hiện lại HUD.
        if (battleHUD != null)
            battleHUD.SetActive(true);

        // A lethal card skips the normal end-turn draw. Refill after the HUD
        // has subscribed again and before any new player-turn effects run.
        DeckManager deck = cardManager != null ? cardManager.deckManager : null;
        if (deck != null)
        {
            while (deck.hand.Count < deck.handLimit)
            {
                int previous = deck.hand.Count;
                deck.DrawCard();
                if (deck.hand.Count <= previous) break;
            }
        }

        // Bắt đầu lượt Player.
        if (battleStateMachine != null)
            battleStateMachine.StartPlayerTurn();

        PrepareEnemyIntent();

        Debug.Log(
            $"========== ROUND {currentRound}/{maxRound} =========="
        );
    }

    // =====================================
    // PLAYER DEFEATED
    // =====================================

    public void PlayerDefeated()
    {
        if (battleFinished)
            return;

        battleFinished = true;
        playerWon = false;
        _SaveData save = _SaveSystem.Load();
        save.battlesPlayed = AddReward(save.battlesPlayed, 1);
        _SaveSystem.Save();

        ClearEnemyIntent();

        if (battleStateMachine != null)
        {
            battleStateMachine.ChangeState(
                BattleStateMachine.BattleState.Defeat
            );
        }

        ShowFinishPanel(false);
    }

    // =====================================
    // VICTORY
    // =====================================

    private void WinBattle()
    {
        if (battleFinished)
            return;

        battleFinished = true;
        playerWon = true;

        ClearEnemyIntent();

        if (battleStateMachine != null)
        {
            battleStateMachine.ChangeState(
                BattleStateMachine.BattleState.Victory
            );
        }

        StartCoroutine(ShowVictoryCoroutine());
    }

    // =====================================
    // SHOW VICTORY
    // =====================================

    private IEnumerator ShowVictoryCoroutine()
    {
        // Đợi Enemy Death và Card Cinematic.
        yield return WaitForBattleAction();

        if (enemySpawner != null)
            enemySpawner.DespawnCurrentEnemy();

        int damageTaken = battleStats != null ? battleStats.DamageReceived : 50;
        BattleScore = CalculateBattleScore(damageTaken, maxRound);
        EarnedStars = BattleScore >= 450 ? 3 : BattleScore >= 250 ? 2 : 1;

        // Use this run's stars, even when the profile already has a better record.
        if (victoryCutscene != null && activeStage != null && activeStage.sceneToLoad == "ChaosRift" &&
            EarnedStars == 3 && SkipCutscene.AllowsStory(activeDifficulty))
        {
            SetGameplayUI(false);
            yield return victoryCutscene.PlayOverlay();
        }

        // Lưu kết quả trận thắng một lần.
        SaveStageVictory();

        // Hiện Result.
        ShowFinishPanel(true);
    }

    // =====================================
    // SAVE STAGE VICTORY
    // =====================================

    private void SaveStageVictory()
    {
        if (stageRewardsSaved || activeStage == null)
            return;

        stageRewardsSaved = true;

        _SaveData save = _SaveSystem.Load();
        StageProgress progress = save.Get(activeStage.stageId);
        bool firstClear = !progress.cleared;
        bool firstClearForDifficulty = progress.Stars(activeDifficulty) == 0;
        currentCoin = activeStage.GetRewardCoin(activeDifficulty,
            firstClear || activeDifficulty == Difficulty.Hard && progress.hardStars == 0);
        currentExp = activeStage.GetRewardExp(activeDifficulty, firstClearForDifficulty);

        // Cộng Coin và EXP.
        save.battlesPlayed = AddReward(save.battlesPlayed, 1);
        save.battlesWon = AddReward(save.battlesWon, 1);
        save.coin = AddReward(save.coin, currentCoin);
        save.exp = AddReward(save.exp, currentExp);
        if (firstClear)
        {
            EarnedGems = activeStage.GetFirstClearGem();
            save.gem = AddReward(save.gem, EarnedGems);
        }

        // Xử lý lên Level theo hệ thống hiện tại.
        save.playerLevel = Mathf.Max(
            1,
            save.playerLevel
        );

        int safety = 0;

        while (safety < 1000)
        {
            long requiredExp = 50L * save.playerLevel;

            if (save.exp < requiredExp)
                break;

            save.exp -= (int)requiredExp;
            save.playerLevel++;

            safety++;
        }

        float roll = Random.value;
#if UNITY_EDITOR
        roll = rewardRollForEditorQa ?? roll;
#endif
        EarnedCard = BattleCardDrop.TryGrant(save, activeDifficulty, roll);

        DailyChallengePayout challengePayout = DailyEventsService.ApplyChallengeVictory(
            save, activeStage.stageId, EarnedStars, activeDifficulty, System.DateTime.UtcNow);
        if (challengePayout.Completed)
        {
            currentCoin = AddReward(currentCoin, challengePayout.BonusCoins);
            save.coin = AddReward(save.coin, challengePayout.BonusCoins);
            Debug.Log(challengePayout.EarnedWinterStar
                ? $"DAILY TRIAL CLEARED | +{challengePayout.BonusCoins} Coin | +1 Winter Star"
                : $"DAILY TRIAL CLEARED | +{challengePayout.BonusCoins} Coin");
        }

        // ReportStageResult đã gọi Save()
        // bên trong _SaveSystem.
        bool saved = _SaveSystem.ReportStageResult(
            activeStage.stageId,
            EarnedStars,
            BattleScore,
            activeDifficulty
        );
        if (!saved && EarnedCard != null)
        {
            SavedCardStack stack = save.cardInventory.Find(item => item != null && item.cardId == EarnedCard.cardID);
            if (--stack.quantity == 0) save.cardInventory.Remove(stack);
            EarnedCard = null;
        }

        Debug.Log(
            $"SAVED STAGE: {activeStage.stageId} | " +
            $"Coin +{currentCoin} | EXP +{currentExp}"
        );
    }

    private static int AddReward(int balance, int amount)
    {
        return (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, balance) + Mathf.Max(0, amount));
    }

    /// <summary>
    /// Rates damage against the average number of encounters in a stage, so
    /// the same per-round performance earns the same score on one- and
    /// multi-round stages.
    /// </summary>
    public static int CalculateBattleScore(int damageTaken, int roundCount)
    {
        int rounds = Mathf.Max(1, roundCount);
        float damagePerRound = Mathf.Clamp(damageTaken, 0, 200 * rounds) / (float)rounds;
        return Mathf.Clamp(Mathf.RoundToInt(600f - damagePerRound * 3f), 0, 600);
    }

    // =====================================
    // RESULT PANEL
    // =====================================

    private void ShowFinishPanel(bool isVictory)
    {
        if (resultPanelShown)
            return;

        if (finishPanel == null)
        {
            Debug.LogError(
                "RoundManager: Chưa gán ResultPanel!"
            );
            return;
        }

        resultPanelShown = true;
        BattlePauseView.PlayGameplayCue(isVictory
            ? "Audio/Gameplay/VictoryCue"
            : "Audio/Gameplay/DefeatCue", 0.7f);
        SetGameplayUI(false);
        finishPanel.SetActive(true);

        // Tiêu đề.
        if (resultTitleText != null)
        {
            resultTitleText.text =
                isVictory ? "VICTORY" : "DEFEAT";
        }

        // Kết quả, sao, phần thưởng, Button.
        // Chỉ ResultRewardUI xử lý giao diện.
        if (resultRewardUI != null)
        {
            resultRewardUI.SetBattleOutcome(isVictory);
        }
        else
        {
            Debug.LogWarning(
                "RoundManager: Chưa gán ResultRewardUI!"
            );
        }

        Time.timeScale = 0f;

        Debug.Log(
            isVictory ? "BATTLE VICTORY" : "BATTLE DEFEAT"
        );
    }

    private void OnDestroy()
    {
        DailyEventsService.ClearActiveChallengeRun();
    }

    // =====================================
    // SHOW / HIDE GAMEPLAY UI
    // =====================================

    private void SetGameplayUI(bool active)
    {
        if (battleHUD != null)
            battleHUD.SetActive(active);

        if (roundText != null)
            roundText.gameObject.SetActive(active);
    }

    // =====================================
    // UPDATE ROUND TEXT
    // =====================================

    public void RefreshBossPhase(EnemyHealth enemy)
    {
        if (phaseBoss != null && enemy.gameObject == phaseBoss.gameObject)
            UpdateRoundUI();
    }

    private void UpdateRoundUI()
    {
        if (roundText != null)
        {
            roundText.text = phaseBoss != null
                ? $"PHASE:\n{phaseBoss.CurrentPhase}/2"
                : $"ROUND:\n{currentRound}/{maxRound}";
        }
    }

    // =====================================
    // RESULT BUTTONS - SCENE NAVIGATION
    // =====================================

    // Next: sau Victory trở về SelectMap.
    public void ContinueToNextScene()
    {
        if (!battleFinished ||
            !playerWon ||
            !resultPanelShown)
        {
            return;
        }

        ReturnToSelectMap();
    }

    // Again: chơi lại Stage hiện tại.
    public void RetryBattle()
    {
        LoadScene(SkipCutscene.RouteStage(SceneManager.GetActiveScene().name, activeDifficulty));
    }

    // Home: trở về SelectMap.
    public void ReturnToSelectMap()
    {
        if (activeStage != null)
            GameSession.CurrentStage = activeStage;

        LoadScene("SelectMap1(n)");
    }

    private void LoadScene(string sceneName)
    {
        if (!Application.CanStreamedLevelBeLoaded(sceneName))
        {
            Debug.LogError(
                $"RoundManager: Scene '{sceneName}' " +
                "chưa được thêm vào Build Profiles!"
            );
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(sceneName);
    }

    // =====================================
    // GETTERS - GIỮ TƯƠNG THÍCH SCRIPT CŨ
    // =====================================

    public int GetCurrentCoin() => currentCoin;
    public int GetCurrentExp() => currentExp;
    public int GetCurrentRound() => currentRound;
    public bool IsBattleFinished() => battleFinished;
    public bool IsChangingRound() => isChangingRound;
}
