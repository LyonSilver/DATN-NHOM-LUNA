using System.Collections;
using UnityEngine;

public class EndButton : MonoBehaviour
{
    [Header("Enemy")]
    [SerializeField] private EnemySpawner enemySpawner;
    [SerializeField] private EnemyIntentManager enemyIntentManager;

    [Header("Card")]
    [SerializeField] private DeckManager deckManager;
    [SerializeField] private CardManager cardManager;
    [SerializeField] private PlayerCardCinematic playerCardCinematic;

    [Header("NPC Ultimate")]
    [SerializeField] private NalaUltimateController nalaUltimateController;

    [Header("Turn")]
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private BattleStateMachine battleStateMachine;
    [SerializeField] private PlayerStatusController playerStatusController;

    [Header("Enemy Animation Duration")]
    [SerializeField] private float attackAnimationDuration = 1f;
    [SerializeField] private float skillAnimationDuration = 1f;

    [Header("Enemy Dash")]
    [SerializeField] private Transform playerTarget;
    [SerializeField] private bool dashOnNormalAttack = true;
    [SerializeField] private bool dashOnSkill = true;

    [Header("Status")]
    [SerializeField] private float skipTurnDelay = 0.5f;

    private EnemyAttack enemyAttack;
    [SerializeField] private CardEffectManager cardEffects;

    private bool isResolvingTurn;
    private bool isSkippingTurn;

    public bool IsResolvingTurn =>
        isResolvingTurn || isSkippingTurn;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Awake()
    {
        if (cardEffects == null)
            cardEffects = FindFirstObjectByType<CardEffectManager>();
        if (nalaUltimateController == null)
        {
            nalaUltimateController =
                FindFirstObjectByType<NalaUltimateController>();
        }
    }

    // =====================================
    // END TURN BUTTON
    // =====================================

    public void EndTurn()
    {
        if (!CanEndTurn())
            return;

        if (!TryGetEnemyIntent(out bool isAttack))
            return;

        isResolvingTurn = true;

        // Xử lý Poison / Burn của Player.
        if (!ProcessPlayerStatus())
        {
            isResolvingTurn = false;
            return;
        }

        battleStateMachine.ChangeState(
            BattleStateMachine.BattleState.EnemyTurn
        );

        BeginEnemyAction(isAttack);
    }

    // =====================================
    // VALIDATE PLAYER TURN
    // =====================================

    private bool CanEndTurn()
    {
        if (battleStateMachine == null ||
            enemySpawner == null ||
            enemyIntentManager == null)
        {
            Debug.LogError(
                "EndButton: Thiếu Battle Systems!"
            );

            return false;
        }

        if (isResolvingTurn || isSkippingTurn)
            return false;

        if (Time.timeScale <= 0f)
            return false;

        if (!battleStateMachine.IsPlayerTurn() ||
            battleStateMachine.IsBattleFinished())
            return false;

        // Không chuyển lượt khi đang sử dụng Card.
        if (cardManager != null &&
            cardManager.IsUsingCard)
            return false;

        // Không chuyển lượt khi đang chạy Cinematic.
        if (playerCardCinematic != null &&
            playerCardCinematic.IsPlaying)
            return false;

        // Không chuyển lượt khi Nala đang Ultimate.
        if (nalaUltimateController != null &&
            nalaUltimateController.IsUsingUltimate)
        {
            Debug.Log(
                "[END TURN] NPC đang sử dụng Ultimate!"
            );

            return false;
        }

        if (!HasLivingEnemy())
            return false;

        return true;
    }

    // =====================================
    // CHECK LIVING ENEMY
    // =====================================

    private bool HasLivingEnemy()
    {
        if (enemySpawner == null)
            return false;

        EnemyHealth enemy =
            enemySpawner.GetCurrentEnemyHealth();

        return enemy != null && !enemy.IsDead;
    }

    // =====================================
    // GET ENEMY INTENT
    // =====================================

    private bool TryGetEnemyIntent(out bool isAttack)
    {
        isAttack = true;

        if (enemyIntentManager == null ||
            !enemyIntentManager.TryConsumeIntent(
                out enemyAttack,
                out isAttack))
        {
            Debug.LogWarning(
                "EndButton: Không lấy được Enemy Intent!"
            );

            return false;
        }

        return true;
    }

    // =====================================
    // PROCESS PLAYER STATUS
    // =====================================

    private bool ProcessPlayerStatus()
    {
        if (playerStatusController != null)
        {
            // Stun/Freeze is consumed only after the enemy action, when the
            // following player turn is actually skipped. Consuming Stun here
            // silently cleared self-applied stun when the player pressed End Turn.
            playerStatusController.ProcessTurnEndEffects();

            if (playerStatusController.IsPlayerDefeated)
                return false;
        }

        return battleStateMachine != null &&
               !battleStateMachine.IsBattleFinished();
    }

    // =====================================
    // BEGIN ENEMY ACTION
    // =====================================

    private void BeginEnemyAction(bool isAttack)
    {
        if (!IsEnemyTurnValid())
        {
            isResolvingTurn = false;
            return;
        }

        if (!HasLivingEnemy())
        {
            isResolvingTurn = false;
            return;
        }

        if (enemyAttack == null ||
            enemyAttack != enemySpawner.GetCurrentEnemyAttack())
        {
            Debug.LogWarning(
                "EndButton: Enemy hiện tại không hợp lệ!"
            );

            CompletePlayerTurnTransition();
            return;
        }

        cardEffects?.ProcessEnemyTurnStatuses();
        if (!HasLivingEnemy())
        {
            isResolvingTurn = false;
            return;
        }
        if (cardEffects != null && cardEffects.ConsumeEnemyTimeStop())
        {
            FinishTurn();
            return;
        }
        if (cardEffects != null && cardEffects.IsEnemySkillLocked)
            isAttack = true;

        StartCoroutine(
            ResolveEnemyAction(enemyAttack, isAttack)
        );
    }

    // =====================================
    // RESOLVE ENEMY ACTION
    // =====================================

    private IEnumerator ResolveEnemyAction(
        EnemyAttack actingEnemy,
        bool isAttack)
    {
        if (!CanAct(actingEnemy))
        {
            FinishTurn();
            yield break;
        }

        // =================================
        // GET CURRENT SKILL
        // =================================

        EnemySkillBase currentSkill = null;

        if (!isAttack)
        {
            currentSkill = actingEnemy.SelectedSkill;
        }
        if (ArenaEffects.TelegraphIceAttack(actingEnemy, currentSkill, isAttack))
            yield return new WaitForSeconds(0.42f);
        else
            ArenaEffects.Burst(actingEnemy, isAttack ? new Color32(255, 164, 99, 255)
                : new Color32(231, 127, 255, 255), charge: true);

        if (!CanAct(actingEnemy))
        {
            FinishTurn();
            yield break;
        }

        // Skeleton.
        ArrowRainSkill arrowRain =
            currentSkill as ArrowRainSkill;

        // GreenGoblem.
        CriticalStrikeSkill criticalStrike =
            currentSkill as CriticalStrikeSkill;

        // Medusa.
        FreezeBreathSkill freezeBreath =
            currentSkill as FreezeBreathSkill;

        // =================================
        // SET PLAYER TARGET
        // =================================

        if (arrowRain != null)
        {
            arrowRain.SetPlayerTarget(playerTarget);
        }

        if (freezeBreath != null)
        {
            freezeBreath.SetPlayerTarget(playerTarget);
        }

        if (currentSkill is ChaosEntiSkill entiSkill)
        {
            entiSkill.SetPlayerTarget(playerTarget);
        }

        // =================================
        // ANIMATION DURATION
        // =================================

        float duration = isAttack
            ? attackAnimationDuration
            : currentSkill != null
                ? currentSkill.AnimationDuration
                : skillAnimationDuration;

        // =================================
        // FIND ENEMY DASH MOVEMENT
        // =================================

        EnemyDashMovement movement =
            actingEnemy.GetComponentInParent<EnemyDashMovement>();

        if (movement == null)
        {
            movement =
                actingEnemy.GetComponentInChildren<EnemyDashMovement>();
        }

        // =================================
        // CHECK DASH
        // =================================

        bool allowDash = isAttack
            ? dashOnNormalAttack
            : dashOnSkill &&
              (currentSkill != null ? currentSkill.DashToPlayer : actingEnemy.AlternateDash);

        // Critical Strike bắt buộc lao tới Player.
        if (criticalStrike != null)
        {
            allowDash = true;
        }

        bool dashEligible =
            allowDash &&
            !actingEnemy.IsRanged &&
            (cardEffects == null || !cardEffects.IsEnemyRooted);

        bool useDash =
            dashEligible &&
            movement != null &&
            playerTarget != null;

        // =================================
        // DEBUG DASH
        // =================================

        Debug.Log(
            $"[ENEMY DASH] " +
            $"Enemy: {actingEnemy.gameObject.name} | " +
            $"Skill: {(currentSkill != null ? currentSkill.GetType().Name : "Normal Attack")} | " +
            $"AllowDash: {allowDash} | " +
            $"Movement: {movement != null} | " +
            $"PlayerTarget: {playerTarget != null} | " +
            $"UseDash: {useDash}"
        );

        // =================================
        // DASH TO PLAYER
        // =================================

        if (useDash)
        {
            Debug.Log(
                "[ENEMY DASH] Bắt đầu lao tới Player!"
            );

            yield return movement.DashTo(playerTarget);

            Debug.Log(
                "[ENEMY DASH] Đã hoàn thành Dash!"
            );
        }
        // Dashing is an optional presentation feature. Some enemy prefabs use
        // ranged attacks or have no dash rig; skip the dash when dependencies
        // are absent instead of emitting a warning on every attack.

        // Kiểm tra lại sau khi di chuyển.
        if (!CanAct(actingEnemy))
        {
            FinishTurn();
            yield break;
        }

        // =================================
        // EXECUTE ACTION
        // =================================

        if (isAttack)
        {
            actingEnemy.AttackWithoutTiming();

            Debug.Log(
                $"[ENEMY] Normal Attack | " +
                $"Hit Count: {actingEnemy.HitCount}"
            );
        }
        else
        {
            actingEnemy.UseSkill();

            Debug.Log(
                "[ENEMY] Use Skill!"
            );
        }

        // =================================
        // WAIT FOR ANIMATION
        // =================================

        yield return new WaitForSeconds(
            Mathf.Max(0f, duration)
        );

        while (CanAct(actingEnemy) && actingEnemy.IsUsingAlternateSkill)
            yield return null;

        // =================================
        // WAIT FOR NORMAL ATTACK
        // =================================

        // Chờ Enemy đánh thường đủ số Hit.
        while (isAttack &&
               actingEnemy != null &&
               actingEnemy.IsAttacking &&
               CanAct(actingEnemy))
        {
            yield return null;
        }

        // =================================
        // WAIT FOR ARROW RAIN
        // =================================

        // Chờ Skeleton bắn đủ số Hit.
        while (arrowRain != null &&
               arrowRain.IsAttacking &&
               CanAct(actingEnemy))
        {
            yield return null;
        }

        // =================================
        // WAIT FOR CRITICAL STRIKE
        // =================================

        // Chờ GreenGoblem đánh đủ số Hit.
        while (criticalStrike != null &&
               criticalStrike.IsAttacking &&
               CanAct(actingEnemy))
        {
            yield return null;
        }

        // =================================
        // WAIT FOR FREEZE BREATH
        // =================================

        // Chờ Medusa gây Damage và Freeze.
        while (freezeBreath != null &&
               freezeBreath.IsAttacking &&
               CanAct(actingEnemy))
        {
            yield return null;
        }

        // =================================
        // RETURN TO START
        // =================================

        if (useDash &&
            movement != null &&
            CanAct(actingEnemy))
        {
            Debug.Log(
                "[ENEMY DASH] Quay về vị trí ban đầu!"
            );

            yield return movement.ReturnToStart();
        }

        // =================================
        // FINISH ENEMY TURN
        // =================================

        FinishTurn();
    }

    // =====================================
    // FINISH ENEMY TURN
    // =====================================

    public void FinishTurn()
    {
        if (!isResolvingTurn || isSkippingTurn)
            return;

        if (!IsEnemyTurnValid())
        {
            isResolvingTurn = false;
            return;
        }

        if (!HasLivingEnemy())
        {
            isResolvingTurn = false;
            return;
        }

        cardEffects?.AdvanceEnemyControlDurations();
        playerStatusController?.FinishEnemyAction();

        // A held Stun Cleanse grants exactly one player turn to use it. If it
        // remains unused, Stun skips the next turn instead of granting another
        // free window each time End Turn is pressed. Freeze still blocks all
        // cards and therefore never receives the Stun Cleanse grace.
        bool hasStunCleanseInHand = deckManager != null &&
            deckManager.hand.Exists(card => card != null && card.cardID == "water_stun_cleanse");
        bool grantStunCleanseGrace = playerStatusController != null &&
            !playerStatusController.HasFreeze &&
            hasStunCleanseInHand &&
            playerStatusController.ConsumeStunCleanseGrace();

        if (playerStatusController != null &&
            !grantStunCleanseGrace &&
            playerStatusController.ConsumeSkippedTurn())
        {
            StartCoroutine(SkipPlayerTurn());
            return;
        }

        CompletePlayerTurnTransition();
    }

    // =====================================
    // START NEXT PLAYER TURN
    // =====================================

    private void CompletePlayerTurnTransition()
    {
        if (!IsEnemyTurnValid() || !HasLivingEnemy())
        {
            isResolvingTurn = false;
            isSkippingTurn = false;
            return;
        }

        isResolvingTurn = false;
        isSkippingTurn = false;

        // Reset Deck.
        if (deckManager != null)
        {
            deckManager.DrawCard();
        }

        // Bắt đầu lượt mới.
        if (turnManager != null)
        {
            turnManager.StartTurn();
        }

        // Chuyển sang Player Turn.
        battleStateMachine.ChangeState(
            BattleStateMachine.BattleState.PlayerTurn
        );

        // Chuẩn bị Intent cho lượt tiếp theo.
        if (enemyIntentManager != null &&
            !enemyIntentManager.PrepareIntent())
        {
            Debug.LogWarning(
                "EndButton: Không chuẩn bị được Enemy Intent!"
            );
        }

        Debug.Log(
            "========== PLAYER TURN =========="
        );
    }

    // =====================================
    // SKIP PLAYER TURN
    // STUN / FREEZE
    // =====================================

    private IEnumerator SkipPlayerTurn()
    {
        isSkippingTurn = true;

        Debug.Log(
            "Player bị Stun / Freeze: Mất lượt!"
        );

        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, skipTurnDelay)
        );

        if (!IsEnemyTurnValid() || !HasLivingEnemy())
        {
            isSkippingTurn = false;
            isResolvingTurn = false;

            yield break;
        }

        // DOT vẫn gây Damage khi Player mất lượt.
        if (!ProcessPlayerStatus())
        {
            isSkippingTurn = false;
            isResolvingTurn = false;

            yield break;
        }

        // Chuẩn bị hành động tiếp theo của Enemy.
        if (enemyIntentManager == null ||
            !enemyIntentManager.PrepareIntent())
        {
            isSkippingTurn = false;

            CompletePlayerTurnTransition();

            yield break;
        }

        if (!TryGetEnemyIntent(out bool isAttack))
        {
            isSkippingTurn = false;

            CompletePlayerTurnTransition();

            yield break;
        }

        isSkippingTurn = false;

        // Enemy tiếp tục hành động.
        BeginEnemyAction(isAttack);
    }

    // =====================================
    // VALIDATE ENEMY TURN
    // =====================================

    private bool IsEnemyTurnValid()
    {
        return isResolvingTurn &&
               battleStateMachine != null &&
               !battleStateMachine.IsBattleFinished() &&
               battleStateMachine.CurrentState ==
                   BattleStateMachine.BattleState.EnemyTurn;
    }

    // =====================================
    // CHECK ENEMY CAN ACT
    // =====================================

    private bool CanAct(EnemyAttack actingEnemy)
    {
        return IsEnemyTurnValid() &&
               HasLivingEnemy() &&
               actingEnemy != null &&
               enemySpawner != null &&
               actingEnemy ==
                   enemySpawner.GetCurrentEnemyAttack();
    }
}
