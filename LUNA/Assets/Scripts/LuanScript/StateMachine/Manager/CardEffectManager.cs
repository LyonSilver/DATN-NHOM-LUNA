
using System;
using System.Collections;
using UnityEngine;
using TMPro;

public class CardEffectManager : MonoBehaviour
{
    // =====================================
    // CARD EFFECT TYPES
    // =====================================

    private const CardEffectType DAMAGE = CardEffectType.Damage;
    private const CardEffectType SHIELD = CardEffectType.Shield;
    private const CardEffectType HEAL = CardEffectType.Heal;
    private const CardEffectType POISON = CardEffectType.Poison;
    private const CardEffectType FOCUS = CardEffectType.FocusTiming;
    private const CardEffectType MULTI_HIT = CardEffectType.DoubleHit;
    private const CardEffectType DRAW = CardEffectType.ChaosDraw;
    private const CardEffectType APPLY_STATUS = CardEffectType.ApplyStatus;
    private const CardEffectType CLEANSE = CardEffectType.Cleanse;
    private const CardEffectType TIME_STOP = CardEffectType.TimeStop;
    private const CardEffectType REGENERATION = CardEffectType.Regeneration;
    private const CardEffectType IMMORTALITY = CardEffectType.Immortality;
    private const CardEffectType EARTH_BINDING = CardEffectType.EarthBinding;
    private const CardEffectType HEALTH_REDUCTION = CardEffectType.HealthReduction;
    private const CardEffectType SUMMON_NALA = CardEffectType.SummonNala;
    private const CardEffectType SUMMON_MEPHILES = CardEffectType.SummonMephiles;
    private const CardEffectType SUMMON_LISA = CardEffectType.SummonLisa;
    private const CardEffectType SUMMON_KURIANA = CardEffectType.SummonKuriana;
    private const CardEffectType IMMUNITY = CardEffectType.Immunity;
    private const CardEffectType PROJECTILE_DAMAGE = CardEffectType.ProjectileDamage;

    private const StatusEffectType POISON_STATUS = StatusEffectType.Poison;

    public static bool SupportsEffect(CardEffectType effect)
    {
        switch (effect)
        {
            case DAMAGE:
            case SHIELD:
            case HEAL:
            case POISON:
            case FOCUS:
            case MULTI_HIT:
            case DRAW:
            case APPLY_STATUS:
            case CLEANSE:
            case TIME_STOP:
            case REGENERATION:
            case IMMORTALITY:
            case EARTH_BINDING:
            case HEALTH_REDUCTION:
            case SUMMON_NALA:
            case SUMMON_MEPHILES:
            case SUMMON_LISA:
            case SUMMON_KURIANA:
            case IMMUNITY:
            case PROJECTILE_DAMAGE:
                return true;
            default:
                return false;
        }
    }

    // =====================================
    // PLAYER STATUS
    // =====================================

    [Header("Player HP")]
    [SerializeField] private int playerHP = 100;
    [SerializeField] private int maxPlayerHP = 100;

    [Header("Shield")]
    [SerializeField] private int playerShield;
    [SerializeField] private int enemyShield;

    // =====================================
    // REFERENCES
    // =====================================

    [Header("Battle Systems")]
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private BattleStateMachine battleStateMachine;
    [SerializeField] private BattleResultTracker battleStats;
    [SerializeField] private PlayerStatusController playerStatusController;

    [Header("HP UI")]
    [SerializeField] private PlayerHPBar playerHPBar;
    [SerializeField] private EnemyHPBar enemyHPBar;

    [Header("Player Animation")]
    [SerializeField] private PlayerAnimationController playerAnimation;
    [SerializeField] private float deathAnimationDuration = 1f;
    [SerializeField, Min(0f)] private float popupHeight = 1.75f;
    [SerializeField, Min(0.1f)] private float popupDuration = 0.7f;
    [SerializeField] private bool showCombatPopups = true;

    [Header("Skill VFX")]
    [SerializeField] private CardSkillVFX cardSkillVFX;

    // =====================================
    // CARD SETTINGS
    // =====================================

    [Header("Card Settings")]
    [SerializeField] private int poisonDamagePerTurn = 2;
    [SerializeField] private float multiHitInterval = 0.18f;

    [Range(0f, 100f)]
    [SerializeField] private float negativeEffectChance = 30f;

    [SerializeField] private int negativeEffectDamage = 3;

    // =====================================
    // RUNTIME
    // =====================================

    private EnemyHealth currentEnemyHealth;

    private bool enemyDefeated = true;
    private bool playerDefeated;

    private int enemyPoisonTurns;
    private int enemyPoisonDamage;
    private int enemyBurnTurns;
    private int enemyBurnDamage;
    private int enemyBreakTurns;
    private int enemyWeakTurns;
    [SerializeField, Range(0f, 0.9f)] private float enemyWeakDamageReduction = 0.25f;
    private int enemyTimeStopTurns;
    private int enemyRootTurns;
    private Transform boundEnemy;
    private Vector3 boundEnemyOrigin;
    private int enemySkillLockTurns;

    private int focusBonus;
    private int pendingDrawCards;
    private bool isResolvingCardEffect;
    private int playerStatusSignature = -1;
    private int enemyStatusSignature = -1;

    // =====================================
    // EVENTS / PROPERTIES
    // =====================================

    public event Action<int> OnDrawCardsRequested;
    public event Action<int> OnFocusPrepared;

    public bool IsEnemyDefeated => enemyDefeated;
    public bool IsPlayerDefeated => playerDefeated;

    public int EnemyPoisonTurns => enemyPoisonTurns;
    public int EnemyBurnTurns => enemyBurnTurns;
    public int EnemyBreakTurns => enemyBreakTurns;
    public int EnemyWeakTurns => enemyWeakTurns;
    public int EnemyRootTurns => enemyRootTurns;
    public bool IsEnemyRooted => enemyRootTurns > 0;
    public bool IsEnemySkillLocked => enemySkillLockTurns > 0;
    public bool IsResolvingCardEffect => isResolvingCardEffect;

    public int FocusBonus => focusBonus;

    // =====================================
    // INITIALIZATION
    // =====================================

    private void Start()
    {
        if (playerStatusController == null)
            playerStatusController = GetComponent<PlayerStatusController>();

        maxPlayerHP = Mathf.Max(1, maxPlayerHP);

        playerHP = Mathf.Clamp(
            playerHP,
            0,
            maxPlayerHP
        );

        playerShield = Mathf.Max(0, playerShield);
        enemyShield = Mathf.Max(0, enemyShield);

        UpdateUI();

        if (playerHP <= 0)
            CheckPlayerDead();
    }

    private void OnEnable()
    {
        LunaLocalization.LanguageChanged += RefreshLocalizedStatusReadouts;
        playerStatusSignature = -1;
        enemyStatusSignature = -1;
    }

    private void OnDisable()
    {
        LunaLocalization.LanguageChanged -= RefreshLocalizedStatusReadouts;
    }

    private void RefreshLocalizedStatusReadouts()
    {
        // The underlying status values stay in English as stable IDs; force the
        // badge row to rebuild so abbreviations/tooltips follow the new locale.
        playerStatusSignature = -1;
        enemyStatusSignature = -1;
    }

    // =====================================
    // ENEMY MANAGEMENT
    // =====================================

    public void SetCurrentEnemy(EnemyHealth enemy)
    {
        RestoreBoundEnemy();
        UnsubscribeEnemy();

        currentEnemyHealth = enemy;

        enemyShield = 0;
        enemyPoisonTurns = 0;
        enemyPoisonDamage = 0;
        enemyBurnTurns = 0;
        enemyBurnDamage = 0;
        enemyBreakTurns = 0;
        enemyWeakTurns = 0;
        enemyTimeStopTurns = 0;
        enemyRootTurns = 0;
        enemySkillLockTurns = 0;

        enemyDefeated = enemy == null || enemy.IsDead;

        if (currentEnemyHealth != null)
        {
            currentEnemyHealth.OnHealthChanged +=
                HandleEnemyHealthChanged;

            currentEnemyHealth.OnDied +=
                HandleEnemyDied;
        }

        UpdateUI();
    }

    private void UnsubscribeEnemy()
    {
        if (currentEnemyHealth == null)
            return;

        currentEnemyHealth.OnHealthChanged -=
            HandleEnemyHealthChanged;

        currentEnemyHealth.OnDied -=
            HandleEnemyDied;
    }

    private void HandleEnemyHealthChanged(EnemyHealth enemy)
    {
        if (enemy != currentEnemyHealth) return;
        UpdateUI();
        roundManager?.RefreshBossPhase(enemy);
    }

    private void HandleEnemyDied(EnemyHealth enemy)
    {
        if (enemy != currentEnemyHealth || enemyDefeated)
            return;

        enemyDefeated = true;

        enemyPoisonTurns = 0;
        enemyPoisonDamage = 0;
        enemyBurnTurns = 0;
        enemyBurnDamage = 0;
        enemyBreakTurns = 0;
        enemyWeakTurns = 0;
        enemyTimeStopTurns = 0;
        enemyRootTurns = 0;
        enemySkillLockTurns = 0;

        UpdateUI();

        if (battleStateMachine != null)
        {
            battleStateMachine.ChangeState(
                BattleStateMachine.BattleState.CheckingBattle
            );
        }

        if (enemy.DeathHitMultiplier > 0f)
        {
            StartCoroutine(ResolveDeathHit(enemy));
            return;
        }

        ReportEnemyDefeat();
    }

    private IEnumerator ResolveDeathHit(EnemyHealth enemy)
    {
        var attack = enemy.transform.root.GetComponentInChildren<EnemyAttack>(true);
        int damage = Mathf.RoundToInt((attack != null ? attack.GetDamage() : 10) * enemy.DeathHitMultiplier);
        // The Slime's terminal lunge runs inside the existing death-hit delay.
        if (enemy.DeathBurstVfx != null)
        {
            var movement = enemy.GetComponent<EnemyDashMovement>();
            var player = FindFirstObjectByType<PlayerAnimationController>();
            if (movement != null && player != null)
                movement.StartCoroutine(movement.DashTo(player.transform));
        }
        yield return new WaitForSeconds(Mathf.Min(0.35f, enemy.DeathAnimationDuration));
        if (enemy != currentEnemyHealth || playerDefeated)
            yield break;
        ArenaEffects.PlayAttackPrefab(enemy.DeathBurstVfx, enemy, 1.55f, allowInIce: true,
            anchor: ArenaEffects.HitAnchor.Contact);
        ApplyIncomingHit(damage, false);
        if (!playerDefeated)
            ReportEnemyDefeat();
    }

    private void ReportEnemyDefeat()
    {
        // RoundManager tự ghi Kill Count.
        if (roundManager != null)
            roundManager.EnemyDefeated();
        else
            Debug.LogError("Chưa gán RoundManager!");
    }

    private bool CanDamageEnemy()
    {
        return !playerDefeated &&
               !enemyDefeated &&
               currentEnemyHealth != null &&
               !currentEnemyHealth.IsDead;
    }

    // =====================================
    // EXECUTE CARD
    // =====================================

    public void ExecuteCardEffect(CardData card)
    {
        if (card == null || playerDefeated)
            return;

        CardEffectType effect = card.effectType;

        bool isAttackCard = card.targetType == CardTargetType.SingleEnemy ||
                            card.targetType == CardTargetType.AllEnemies;

        if (isAttackCard && !CanDamageEnemy())
            return;

        // Giữ tương thích với hệ thống Focus cũ.
        if (effect != FOCUS)
            focusBonus = 0;

        // =================================
        // PLAY SKILL VFX
        // =================================

        // VFX tấn công được tạo trước khi gây Damage.
        // Tránh mất Enemy Transform khi Enemy chết.

        // Riêng Shield sẽ tạo VFX sau khi cộng giáp.
        if (cardSkillVFX != null && effect != SHIELD && effect != MULTI_HIT && effect != SUMMON_NALA)
        {
            cardSkillVFX.PlayCardVFX(card);
        }

        // =================================
        // APPLY CARD EFFECT
        // =================================

        switch (effect)
        {
            case DAMAGE:
                ApplyDamage(card);
                break;

            case SHIELD:
                ApplyShield(card);
                break;

            case HEAL:
                ApplyHeal(card);
                break;

            case POISON:
                ApplyPoison(card);
                break;

            case FOCUS:
                ApplyFocus(card);
                break;

            case MULTI_HIT:
                ApplyMultiHit(card);
                break;

            case DRAW:
                ApplyChaosDraw(card);
                break;

            case APPLY_STATUS:
                ApplyEnemyStatusCard(card);
                break;

            case CLEANSE:
                ApplyCleanse(card);
                break;

            case TIME_STOP:
                enemyTimeStopTurns = Mathf.Max(enemyTimeStopTurns, Mathf.Max(1, card.statusDuration));
                break;

            case REGENERATION:
                playerStatusController?.ApplyRegeneration(card.healPercentage, card.statusDuration);
                break;

            case IMMORTALITY:
                playerStatusController?.ApplyImmortality(card.statusDuration);
                break;

            case EARTH_BINDING:
                ApplyEarthBinding(card);
                break;

            case HEALTH_REDUCTION:
                ApplyHealthReduction(card);
                break;

            case SUMMON_NALA:
                ApplyMultiHit(card);
                break;

            case SUMMON_MEPHILES:
                playerStatusController?.ApplyPhysicalBlock(1);
                break;

            case SUMMON_LISA:
                playerStatusController?.ApplyRevive(card.healPercentage);
                break;

            case SUMMON_KURIANA:
                enemySkillLockTurns = Mathf.Max(enemySkillLockTurns, Mathf.Max(1, card.statusDuration));
                break;

            case IMMUNITY:
                playerStatusController?.ApplyImmunity(card.statusDuration);
                break;

            case PROJECTILE_DAMAGE:
                ApplyDamage(card);
                break;

            default:
                Debug.LogWarning(
                    "Card Effect chưa được hỗ trợ: " + effect
                );
                break;
        }
    }

    // =====================================
    // NORMAL DAMAGE / HEAVY HIT
    // =====================================

    public void ApplyDamage(CardData card)
    {
        if (card == null || !CanDamageEnemy())
            return;

        DealEnemyDamage(
            Mathf.Max(0, card.baseDamage)
        );
    }

    // =====================================
    // DOUBLE STRIKE
    // =====================================

    private void ApplyMultiHit(CardData card)
    {
        if (card == null || !CanDamageEnemy())
            return;

        if (isResolvingCardEffect)
            return;

        StartCoroutine(ApplyMultiHitRoutine(card));
    }

    private IEnumerator ApplyMultiHitRoutine(CardData card)
    {
        isResolvingCardEffect = true;
        int count = card.EffectiveHitCount;

        for (int i = 0; i < count; i++)
        {
            if (!CanDamageEnemy())
                break;

            cardSkillVFX?.PlayCardVFX(card, singleHit: true);
            DealEnemyDamage(Mathf.Max(0, card.baseDamage));

            if (i < count - 1)
                yield return new WaitForSeconds(Mathf.Max(0.01f, multiHitInterval));
        }

        isResolvingCardEffect = false;
    }

    // =====================================
    // POISON DART
    // =====================================

    private void ApplyPoison(CardData card)
    {
        if (card == null || !CanDamageEnemy())
            return;

        DealEnemyDamage(
            Mathf.Max(0, card.baseDamage)
        );

        if (!CanDamageEnemy())
            return;

        if (card.statusEffect == POISON_STATUS)
        {
            enemyPoisonDamage = Mathf.Max(enemyPoisonDamage,
                card.statusDamagePerTurn > 0 ? card.statusDamagePerTurn : poisonDamagePerTurn);
            enemyPoisonTurns = Mathf.Max(
                enemyPoisonTurns,
                card.statusDuration
            );
        }
    }

    // Poison gây Damage đầu Enemy Turn.
    public void ProcessEnemyTurnStatuses()
    {
        if (!CanDamageEnemy())
            return;

        if (enemyPoisonTurns > 0)
        {
            DamageEnemyHP(Mathf.Max(1, enemyPoisonDamage));
            enemyPoisonTurns--;
            if (enemyPoisonTurns <= 0) enemyPoisonDamage = 0;
        }

        if (CanDamageEnemy() && enemyBurnTurns > 0)
        {
            DamageEnemyHP(Mathf.Max(1, enemyBurnDamage));
            enemyBurnTurns--;
            if (enemyBurnTurns <= 0) enemyBurnDamage = 0;
        }
    }

    public bool ConsumeEnemyTimeStop()
    {
        if (enemyDefeated || enemyTimeStopTurns <= 0)
            return false;

        enemyTimeStopTurns--;
        return true;
    }

    public void AdvanceEnemyControlDurations()
    {
        if (enemyRootTurns > 0 && --enemyRootTurns == 0)
            RestoreBoundEnemy();
        if (enemySkillLockTurns > 0) enemySkillLockTurns--;
        if (enemyBreakTurns > 0) enemyBreakTurns--;
        if (enemyWeakTurns > 0) enemyWeakTurns--;
    }

    private void ApplyEnemyStatusCard(CardData card)
    {
        if (card.baseDamage > 0)
            DealEnemyDamage(card.baseDamage);
        if (!CanDamageEnemy() || UnityEngine.Random.Range(0f, 100f) >= card.effectChance)
            return;

        switch (card.statusEffect)
        {
            case StatusEffectType.Poison:
                enemyPoisonDamage = Mathf.Max(enemyPoisonDamage, Mathf.Max(1, card.statusDamagePerTurn));
                enemyPoisonTurns = Mathf.Max(enemyPoisonTurns, card.statusDuration);
                break;
            case StatusEffectType.Burn:
                enemyBurnDamage = Mathf.Max(enemyBurnDamage, Mathf.Max(1, card.statusDamagePerTurn));
                enemyBurnTurns = Mathf.Max(enemyBurnTurns, card.statusDuration);
                break;
            case StatusEffectType.Break:
                ApplyBreak(card.statusDuration);
                break;
            case StatusEffectType.Weak:
                enemyWeakTurns = Mathf.Max(enemyWeakTurns, Mathf.Max(1, card.statusDuration));
                break;
        }
    }

    private void ApplyCleanse(CardData card)
    {
        if (playerStatusController == null)
        {
            Debug.LogWarning("Cleanse card has no PlayerStatusController.");
            return;
        }

        if (card.cardID == "water_stun_cleanse" || card.statusEffect == StatusEffectType.Stun)
        {
            playerStatusController.RemoveStun();
            Debug.Log("[STATUS] Stun Cleanse removed Stun.");
        }
        else if (card.cardID == "water_purification")
        {
            playerStatusController.RemovePoison();
            playerStatusController.RemoveBurn();
            Debug.Log("[STATUS] Purification removed Poison and Burn.");
        }
    }

    private void ApplyEarthBinding(CardData card)
    {
        if (!CanDamageEnemy())
            return;

        // The card is an attack/control hybrid: its hit must resolve even when
        // the target cannot be pulled (ranged targets and bosses included).
        if (card.baseDamage > 0)
            DealEnemyDamage(card.baseDamage);
        if (!CanDamageEnemy())
            return;

        EnemyAttack attack = currentEnemyHealth.GetComponentInParent<EnemyAttack>();
        if (attack == null)
            attack = currentEnemyHealth.GetComponentInChildren<EnemyAttack>(true);

        if (attack == null || attack.IsRanged)
        {
            Debug.Log("Earth Binding gây sát thương nhưng không thể kéo Enemy đánh xa.", attack);
            return;
        }

        enemyRootTurns = Mathf.Max(enemyRootTurns, Mathf.Max(1, card.statusDuration));
    }

    public IEnumerator PullBoundEnemy(Transform player)
    {
        if (!IsEnemyRooted || !CanDamageEnemy() || player == null || boundEnemy != null)
            yield break;

        Transform enemy = currentEnemyHealth.transform.root;
        boundEnemy = enemy;
        boundEnemyOrigin = enemy.position;
        Vector3 start = boundEnemyOrigin;
        Vector3 destination = start;
        float distance = start.x - player.position.x;
        destination.x = player.position.x + Mathf.Sign(distance) * Mathf.Min(Mathf.Abs(distance), 1.7f);
        const float duration = 0.25f;
        for (float elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
        {
            if (boundEnemy != enemy || enemy == null || !CanDamageEnemy()) yield break;
            enemy.position = Vector3.Lerp(start, destination, Mathf.SmoothStep(0f, 1f, elapsed / duration));
            yield return null;
        }
        if (boundEnemy == enemy && enemy != null) enemy.position = destination;
    }

    private void RestoreBoundEnemy()
    {
        if (boundEnemy != null) boundEnemy.position = boundEnemyOrigin;
        boundEnemy = null;
    }

    private void ApplyHealthReduction(CardData card)
    {
        if (!CanDamageEnemy())
            return;

        int amount = Mathf.Max(0, card.healthReduction);
        StageData stage = roundManager != null ? roundManager.ActiveStage : null;
        if (stage != null && stage.isBossStage && roundManager.CurrentRound == stage.RoundCount)
            amount = Mathf.Min(amount, Mathf.Max(1, Mathf.CeilToInt(currentEnemyHealth.MaxHP * 0.2f)));
        DamageEnemyHP(amount);
        if (card.statusEffect == StatusEffectType.Break &&
            (card.effectChance >= 100f || UnityEngine.Random.Range(0f, 100f) < card.effectChance))
            ApplyBreak(card.statusDuration);
    }

    // =====================================
    // BREAK
    // =====================================

    private void ApplyBreak(int duration)
    {
        if (!CanDamageEnemy())
            return;

        enemyShield = 0;

        enemyBreakTurns = Mathf.Max(
            enemyBreakTurns,
            duration
        );

        UpdateUI();
    }

    // =====================================
    // PLAYER SHIELD
    // =====================================

    public void ApplyShield(CardData card)
    {
        if (card == null || playerDefeated)
            return;

        int amount = Mathf.Max(0, card.shieldValue);

        if (amount <= 0)
            return;

        // Shield được cộng dồn.
        // Không còn cơ chế Shield tạm thời.
        playerShield += amount;
        ShowCombatPopup(playerAnimation, $"+{amount} SHIELD", new Color32(135, 217, 255, 255));

        UpdateUI();

        // Tạo VFX sau khi đã cộng chỉ số Shield.
        // CardSkillVFX sẽ tránh tạo VFX trùng.
        if (cardSkillVFX != null)
        {
            cardSkillVFX.PlayCardVFX(card);
        }
    }

    // =====================================
    // PLAYER HEAL
    // =====================================

    public void ApplyHeal(CardData card)
    {
        if (card == null || playerDefeated)
            return;

        int amount = Mathf.Max(0, card.healValue);
        if (card.healPercentage > 0f)
            amount = Mathf.Max(amount, Mathf.CeilToInt(maxPlayerHP * card.healPercentage));

        if (amount > 0)
        {
            int trialHealingUses = DailyEventsService.RegisterHealingEffect();
            if (trialHealingUses == 1)
                ShowCombatPopup(playerAnimation,
                    LunaLocalization.IsVietnamese ? "THỬ THÁCH · HỒI MÁU 1/1" : "TRIAL · HEAL USED 1/1",
                    new Color32(135, 217, 255, 255));
            else if (trialHealingUses > 1)
                ShowCombatPopup(playerAnimation,
                    LunaLocalization.IsVietnamese ? "VI PHẠM LUẬT HỒI MÁU" : "TRIAL FAILED · HEAL LIMIT",
                    new Color32(255, 126, 105, 255));
        }

        if (amount > 0 && playerHP >= maxPlayerHP)
            ShowCombatPopup(playerAnimation, "HP FULL", new Color32(180, 232, 196, 255));
        else
            HealPlayer(amount);
    }

    public void HealPlayer(int amount)
    {
        if (amount <= 0 || playerDefeated)
            return;

        int healed = Mathf.Min(amount, maxPlayerHP - playerHP);
        playerHP += healed;
        if (healed > 0)
        {
            ShowCombatPopup(playerAnimation, $"+{healed}", new Color32(117, 255, 160, 255));
            BattlePauseView.PlayGameplayCue("Audio/Gameplay/HealCue", 0.58f);
        }

        UpdateUI();
    }

    public void HealPlayerPercent(float percent)
    {
        HealPlayer(Mathf.CeilToInt(maxPlayerHP * Mathf.Clamp01(percent)));
    }

    // =====================================
    // ENEMY SHIELD
    // =====================================

    public void ApplyEnemyShield(int amount)
    {
        if (!CanDamageEnemy() || amount <= 0)
            return;

        enemyShield += amount;

        UpdateUI();
    }

    // =====================================
    // PLAYER TURN START
    // =====================================

    public void OnPlayerTurnStarted()
    {
        // Shield không bị reset khi sang lượt mới.
        // Giữ hàm để tương thích Battle System cũ.

        UpdateUI();
    }

    // =====================================
    // FOCUS - LEGACY COMPATIBILITY
    // =====================================

    private void ApplyFocus(CardData card)
    {
        focusBonus = Mathf.Max(0, card.extraValue);

        OnFocusPrepared?.Invoke(focusBonus);
    }

    public int PeekFocusBonusPercent()
    {
        return focusBonus;
    }

    // =====================================
    // CHAOS DRAW
    // =====================================

    private void ApplyChaosDraw(CardData card)
    {
        pendingDrawCards += Mathf.Max(
            0,
            card.extraValue
        );

        float chance = UnityEngine.Random.Range(
            0f,
            100f
        );

        if (chance < negativeEffectChance)
        {
            TakeStatusDamage(
                Mathf.Max(0, negativeEffectDamage)
            );
        }
    }

    public void FlushPendingCardDraws()
    {
        if (pendingDrawCards <= 0)
            return;

        int amount = pendingDrawCards;

        pendingDrawCards = 0;

        if (OnDrawCardsRequested != null)
        {
            OnDrawCardsRequested.Invoke(amount);
        }
        else
        {
            Debug.LogWarning(
                "Chưa kết nối DeckManager để rút Card!"
            );
        }
    }

    // =====================================
    // DAMAGE ENEMY
    // =====================================

    private void DealEnemyDamage(int damage)
    {
        if (!CanDamageEnemy() || damage <= 0)
            return;

        // Break exposes the enemy to stronger direct card hits for its remaining turns.
        if (enemyBreakTurns > 0)
            damage = Mathf.Max(1, Mathf.CeilToInt(damage * 1.25f));

        // Shield nhận Damage trước.
        int blocked = Mathf.Min(damage, enemyShield);

        enemyShield -= blocked;
        if (blocked > 0)
            BattlePauseView.PlayShieldBlockCue();

        int hpDamage = damage - blocked;

        if (hpDamage > 0)
            DamageEnemyHP(hpDamage);
        else if (blocked > 0)
            ShowCombatPopup(currentEnemyHealth, $"BLOCK {blocked}", new Color32(135, 217, 255, 255));

        UpdateUI();
    }

    // Dùng chung cho Damage và Poison.
    private void DamageEnemyHP(int damage)
    {
        if (!CanDamageEnemy() || damage <= 0)
            return;

        // Thống kê lượng HP thực tế bị trừ.
        int actualDamage = Mathf.Min(
            damage,
            Mathf.Max(0, currentEnemyHealth.CurrentHP)
        );

        // Ghi trước TakeDamage vì Enemy có thể chết.
        if (battleStats != null)
        {
            battleStats.AddDamageDealt(actualDamage);
        }

        ShowCombatPopup(currentEnemyHealth, $"-{actualDamage}", new Color32(255, 155, 100, 255));
        currentEnemyHealth.TakeDamage(damage);
        BattlePauseView.Impact(0.075f);

        UpdateUI();
    }

    // =====================================
    // DAMAGE PLAYER
    // =====================================

    public void TakeDamage(int damage)
    {
        TakeAttackDamage(damage, true);
    }

    public void TakeAttackDamage(int damage, bool physical, bool critical = false)
    {
        if (damage <= 0 ||
            playerDefeated ||
            enemyDefeated)
        {
            return;
        }

        int scaledDamage = CalculateEnemyAttackDamage(damage);
        ApplyIncomingHit(scaledDamage, physical, critical);
    }

    /// <summary>Returns enemy attack damage after difficulty and Weak adjustments.</summary>
    public int CalculateEnemyAttackDamage(int damage)
    {
        if (damage <= 0) return 0;
        float difficultyMultiplier = StageData.EnemyAttackMultiplier(roundManager != null
            ? roundManager.ActiveDifficulty : Difficulty.Normal);
        float weaknessMultiplier = enemyWeakTurns > 0
            ? 1f - Mathf.Clamp(enemyWeakDamageReduction, 0f, 0.9f)
            : 1f;
        float rawDamage = damage * difficultyMultiplier * weaknessMultiplier;
        return rawDamage >= int.MaxValue
            ? int.MaxValue : Mathf.Max(1, Mathf.RoundToInt(rawDamage));
    }

    private void ApplyIncomingHit(int damage, bool physical, bool critical = false)
    {
        if (damage <= 0 || playerDefeated)
            return;
        if (physical && playerStatusController != null && playerStatusController.TryBlockPhysicalHit())
        {
            BattlePauseView.PlayShieldBlockCue();
            ShowCombatPopup(playerAnimation, "GUARDED", new Color32(135, 217, 255, 255));
            return;
        }

        // =================================
        // SHIELD ABSORB DAMAGE
        // =================================

        int blocked = Mathf.Min(
            damage,
            playerShield
        );

        playerShield -= blocked;
        if (blocked > 0)
            BattlePauseView.PlayShieldBlockCue();

        // Khi Shield bị đánh hết thì hủy VFX.
        if (playerShield <= 0)
        {
            playerShield = 0;

            if (cardSkillVFX != null)
            {
                cardSkillVFX.RemoveShieldVFX();
            }
        }

        UpdateUI();

        // =================================
        // REMAINING DAMAGE TO HP
        // =================================

        int remainingDamage = damage - blocked;

        if (remainingDamage > 0)
        {
            DamagePlayerHP(remainingDamage, critical);
        }
        else if (blocked > 0)
            ShowCombatPopup(playerAnimation, $"BLOCK {blocked}", new Color32(135, 217, 255, 255));
    }

    // Poison / Burn bỏ qua Shield.
    public void TakeStatusDamage(int damage)
    {
        DamagePlayerHP(damage);
    }

    // Dùng chung cho Enemy Attack và Status.
    private void DamagePlayerHP(int damage, bool critical = false)
    {
        if (damage <= 0 || playerDefeated)
            return;

        int actualDamage = Mathf.Min(
            damage,
            playerHP
        );

        int nextHP = Mathf.Max(0, playerHP - damage);

        PlayerStatusController.FatalProtection fatalProtection = PlayerStatusController.FatalProtection.None;
        if (nextHP <= 0 && playerStatusController != null &&
            playerStatusController.TryPreventFatalDamage(out int protectedHP, out fatalProtection))
        {
            nextHP = Mathf.Clamp(protectedHP, 1, maxPlayerHP);
        }

        bool protectedFatalHit = fatalProtection != PlayerStatusController.FatalProtection.None;
        string hitText = fatalProtection == PlayerStatusController.FatalProtection.Revive
            ? $"REVIVE +{nextHP} HP"
            : fatalProtection == PlayerStatusController.FatalProtection.Immortality
                ? "IMMORTAL"
                : critical ? $"CRIT -{actualDamage}" : $"-{actualDamage}";
        Color32 hitColor = fatalProtection == PlayerStatusController.FatalProtection.Revive
            ? new Color32(255, 218, 105, 255)
            : fatalProtection == PlayerStatusController.FatalProtection.Immortality
                ? new Color32(130, 225, 255, 255)
                : critical ? new Color32(255, 214, 105, 255) : new Color32(255, 130, 150, 255);
        ArenaEffects.Burst(playerAnimation, protectedFatalHit ? hitColor
            : critical ? new Color32(255, 203, 100, 255) : new Color32(255, 110, 142, 255));
        ShowCombatPopup(playerAnimation, hitText, hitColor);
        playerHP = nextHP;
        BattlePauseView.Impact(critical ? 0.16f : 0.09f, critical);

        // Ghi Damage Received.
        if (battleStats != null)
        {
            battleStats.AddDamageReceived(actualDamage);
        }

        UpdateUI();

        if (playerHP <= 0)
        {
            CheckPlayerDead();
        }
        else if (actualDamage > 0)
        {
            playerAnimation?.PlayHurt();
        }
    }

    private void ShowCombatPopup(Component target, string message, Color color,
        float duration = -1f, float width = 5f)
    {
        if (!showCombatPopups || target == null || !isActiveAndEnabled) return;
        float lifetime = duration > 0f ? duration : popupDuration;
        var visual = new GameObject("Combat Popup");
        visual.transform.SetParent(transform, false);
        Vector3 origin = target.transform.position + Vector3.up * popupHeight;
        visual.transform.position = origin;
        var label = visual.AddComponent<TextMeshPro>();
        label.text = LunaLocalization.Translate(message);
        label.fontSize = 5f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = width > 5f;
        if (label.enableAutoSizing)
        {
            label.fontSizeMin = 2.5f;
            label.fontSizeMax = 5f;
            label.textWrappingMode = TextWrappingModes.NoWrap;
        }
        label.rectTransform.sizeDelta = new Vector2(width, width > 5f ? 1.35f : 1f);
        label.color = color;
        label.renderer.sortingOrder = 150;
        Destroy(visual, Mathf.Max(0.1f, lifetime));
        StartCoroutine(AnimateCombatPopup(label, origin, color, lifetime));
    }

    public void ShowStatusRestriction(string message, bool frozen)
    {
        ShowCombatPopup(playerAnimation, message, frozen
            ? new Color32(130, 225, 255, 255)
            : new Color32(255, 219, 126, 255), duration: 1.25f, width: 8.5f);
    }

    private IEnumerator AnimateCombatPopup(TextMeshPro label, Vector3 origin, Color color, float duration)
    {
        duration = Mathf.Max(0.1f, duration);
        for (float elapsed = 0f; elapsed < duration && label != null; elapsed += Time.deltaTime)
        {
            float progress = elapsed / duration;
            label.transform.position = origin + Vector3.up * (0.75f * progress);
            color.a = 1f - Mathf.InverseLerp(0.35f, 1f, progress);
            label.color = color;
            yield return null;
        }
    }

    // =====================================
    // PLAYER DEATH
    // =====================================

    private void CheckPlayerDead()
    {
        if (playerHP > 0 || playerDefeated)
            return;

        playerDefeated = true;

        // Xóa Shield khi Player chết.
        playerShield = 0;

        // Hủy Shield VFX.
        if (cardSkillVFX != null)
        {
            cardSkillVFX.RemoveShieldVFX();
        }

        UpdateUI();

        playerAnimation?.PlayDeath();

        if (battleStateMachine != null)
        {
            battleStateMachine.ChangeState(
                BattleStateMachine.BattleState.Defeat
            );
        }

        StartCoroutine(PlayerDeathCoroutine());
    }

    private IEnumerator PlayerDeathCoroutine()
    {
        yield return new WaitForSecondsRealtime(
            Mathf.Max(0f, deathAnimationDuration)
        );

        if (roundManager != null)
        {
            roundManager.PlayerDefeated();
        }
    }

    // =====================================
    // UI
    // =====================================

    private void UpdateUI()
    {
        if (playerHPBar != null)
        {
            playerHPBar.SetVitals(
                playerHP,
                maxPlayerHP,
                playerShield
            );
        }

        if (enemyHPBar != null)
        {
            if (currentEnemyHealth != null)
            {
                enemyHPBar.SetVitals(
                    currentEnemyHealth.CurrentHP,
                    currentEnemyHealth.MaxHP,
                    enemyShield
                );
            }
            else
            {
                enemyHPBar.SetVitals(0, 1, 0);
            }
        }
    }

    private void LateUpdate()
    {
        if (playerHPBar != null && playerStatusController != null)
        {
            var status = playerStatusController;
            var hash = new System.HashCode();
            hash.Add(status.PoisonTurns);
            hash.Add(status.BurnTurns);
            hash.Add(status.StunTurns);
            hash.Add(status.FreezeTurns);
            hash.Add(status.ImmunityTurns);
            hash.Add(status.RegenerationTurns);
            hash.Add(status.ImmortalityTurns);
            hash.Add(status.HasRevive);
            hash.Add(status.PhysicalBlocks);
            int signature = hash.ToHashCode();
            if (signature != playerStatusSignature)
            {
                playerStatusSignature = signature;
                var text = new System.Text.StringBuilder();
                AppendStatus(text, "Poison", status.PoisonTurns, "#9BEF7D");
                AppendStatus(text, "Burn", status.BurnTurns, "#FFAA72");
                AppendStatus(text, "Stun", status.StunTurns, "#FFDB7E");
                AppendStatus(text, "Freeze", status.FreezeTurns, "#A4DFFF");
                AppendStatus(text, "Immune", status.ImmunityTurns, "#A4DFFF");
                AppendStatus(text, "Regen", status.RegenerationTurns, "#9BEF7D");
                AppendStatus(text, "Immortal", status.ImmortalityTurns, "#FFDB7E");
                AppendStatus(text, "Guard", status.PhysicalBlocks, "#A4DFFF");
                if (status.HasRevive) AppendStatus(text, "Revive", 1, "#FFDB7E");
                playerHPBar.SetStatusReadout(text.ToString());
            }
        }

        if (enemyHPBar == null) return;
        int enemySignature = System.HashCode.Combine(enemyPoisonTurns, enemyBurnTurns, enemyRootTurns,
            enemyTimeStopTurns, enemySkillLockTurns, enemyBreakTurns, enemyWeakTurns);
        if (enemySignature == enemyStatusSignature) return;
        enemyStatusSignature = enemySignature;
        var enemyText = new System.Text.StringBuilder();
        AppendStatus(enemyText, "Poison", enemyPoisonTurns, "#9BEF7D");
        AppendStatus(enemyText, "Burn", enemyBurnTurns, "#FFAA72");
        AppendStatus(enemyText, "Root", enemyRootTurns, "#FFDB7E");
        AppendStatus(enemyText, "Stopped", enemyTimeStopTurns, "#A4DFFF");
        AppendStatus(enemyText, "Skill Lock", enemySkillLockTurns, "#FFDB7E");
        AppendStatus(enemyText, "Break", enemyBreakTurns, "#FF8C5A");
        AppendStatus(enemyText, "Weak", enemyWeakTurns, "#B7B8FF");
        enemyHPBar.SetStatusReadout(enemyText.ToString());
    }

    private static void AppendStatus(System.Text.StringBuilder line, string name, int turns, string color)
    {
        if (turns <= 0) return;
        if (line.Length > 0) line.Append("  ");
        line.Append("<color=").Append(color).Append('>').Append(name).Append(' ')
            .Append(turns).Append("</color>");
    }

    // =====================================
    // GETTERS / COMPATIBILITY
    // =====================================

    public int GetPlayerHP() => playerHP;

    public int GetMaxPlayerHP() => maxPlayerHP;

    public int GetPlayerShield() => playerShield;

    public int GetEnemyHP()
    {
        return currentEnemyHealth != null
            ? currentEnemyHealth.CurrentHP
            : 0;
    }

    public int GetEnemyShield() => enemyShield;

    // Giữ để script cũ không bị lỗi.
    public void NextRoundEnemyHP() { }

    // =====================================
    // CLEANUP
    // =====================================

    private void OnDestroy()
    {
        StopAllCoroutines();
        isResolvingCardEffect = false;
        RestoreBoundEnemy();
        UnsubscribeEnemy();
    }
}
