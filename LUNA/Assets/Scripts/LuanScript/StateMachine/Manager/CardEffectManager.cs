
using System;
using System.Collections;
using UnityEngine;

public class CardEffectManager : MonoBehaviour
{
    // =====================================
    // CARD EFFECT TYPES
    // =====================================

    private const int DAMAGE = 0;
    private const int SHIELD = 1;
    private const int HEAL = 2;
    private const int POISON = 3;
    private const int FOCUS = 4;
    private const int MULTI_HIT = 5;
    private const int DRAW = 6;
    private const int APPLY_STATUS = 7;
    private const int CLEANSE = 9;
    private const int TIME_STOP = 11;
    private const int REGENERATION = 12;
    private const int IMMORTALITY = 13;
    private const int EARTH_BINDING = 14;
    private const int HEALTH_REDUCTION = 15;
    private const int SUMMON_NALA = 16;
    private const int SUMMON_MEPHILES = 17;
    private const int SUMMON_LISA = 18;
    private const int SUMMON_KURIANA = 19;
    private const int IMMUNITY = 20;
    private const int PROJECTILE_DAMAGE = 21;

    private const int POISON_STATUS = 1;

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
    private int enemyTimeStopTurns;
    private int enemyRootTurns;
    private int enemySkillLockTurns;

    private int focusBonus;
    private int pendingDrawCards;
    private bool isResolvingCardEffect;

    // =====================================
    // EVENTS / PROPERTIES
    // =====================================

    public event Action<int> OnDrawCardsRequested;
    public event Action<int> OnFocusPrepared;

    public bool IsEnemyDefeated => enemyDefeated;
    public bool IsPlayerDefeated => playerDefeated;

    public int EnemyPoisonTurns => enemyPoisonTurns;
    public int EnemyBreakTurns => enemyBreakTurns;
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

    // =====================================
    // ENEMY MANAGEMENT
    // =====================================

    public void SetCurrentEnemy(EnemyHealth enemy)
    {
        UnsubscribeEnemy();

        currentEnemyHealth = enemy;

        enemyShield = 0;
        enemyPoisonTurns = 0;
        enemyPoisonDamage = 0;
        enemyBurnTurns = 0;
        enemyBurnDamage = 0;
        enemyBreakTurns = 0;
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
        if (enemy == currentEnemyHealth)
            UpdateUI();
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

        int effect = (int)card.effectType;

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
        if (cardSkillVFX != null && effect != SHIELD)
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

        if ((int)card.statusEffect == POISON_STATUS)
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
        if (enemyRootTurns > 0) enemyRootTurns--;
        if (enemySkillLockTurns > 0) enemySkillLockTurns--;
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
        }
    }

    private void ApplyCleanse(CardData card)
    {
        if (playerStatusController == null)
            return;

        if (card.cardID == "water_stun_cleanse" || card.statusEffect == StatusEffectType.Stun)
            playerStatusController.RemoveStun();
        else if (card.cardID == "water_purification")
        {
            playerStatusController.RemovePoison();
            playerStatusController.RemoveBurn();
        }
    }

    private void ApplyEarthBinding(CardData card)
    {
        if (!CanDamageEnemy())
            return;

        EnemyAttack attack = currentEnemyHealth.GetComponentInParent<EnemyAttack>();
        if (attack == null)
            attack = currentEnemyHealth.GetComponentInChildren<EnemyAttack>(true);

        if (attack != null && attack.IsRanged)
        {
            Debug.Log("Earth Binding không tác dụng lên Enemy đánh xa.", attack);
            return;
        }

        enemyRootTurns = Mathf.Max(enemyRootTurns, Mathf.Max(1, card.statusDuration));
    }

    private void ApplyHealthReduction(CardData card)
    {
        if (!CanDamageEnemy())
            return;

        int bossSafeCap = Mathf.Max(1, Mathf.CeilToInt(currentEnemyHealth.MaxHP * 0.2f));
        DamageEnemyHP(Mathf.Min(Mathf.Max(0, card.healthReduction), bossSafeCap));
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

    public bool TryConsumeEnemyBreak()
    {
        if (enemyDefeated || enemyBreakTurns <= 0)
            return false;

        enemyBreakTurns--;

        return true;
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

        HealPlayer(amount);

        UpdateUI();
    }

    public void HealPlayer(int amount)
    {
        if (amount <= 0 || playerDefeated)
            return;

        playerHP = Mathf.Min(maxPlayerHP, playerHP + amount);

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

        // Shield nhận Damage trước.
        int blocked = Mathf.Min(damage, enemyShield);

        enemyShield -= blocked;

        int hpDamage = damage - blocked;

        if (hpDamage > 0)
            DamageEnemyHP(hpDamage);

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

        currentEnemyHealth.TakeDamage(damage);

        UpdateUI();
    }

    // =====================================
    // DAMAGE PLAYER
    // =====================================

    public void TakeDamage(int damage)
    {
        if (damage <= 0 ||
            playerDefeated ||
            enemyDefeated)
        {
            return;
        }

        if (playerStatusController != null && playerStatusController.TryBlockPhysicalHit())
            return;

        // =================================
        // SHIELD ABSORB DAMAGE
        // =================================

        int blocked = Mathf.Min(
            damage,
            playerShield
        );

        playerShield -= blocked;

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
            DamagePlayerHP(remainingDamage);
        }
    }

    // Poison / Burn bỏ qua Shield.
    public void TakeStatusDamage(int damage)
    {
        DamagePlayerHP(damage);
    }

    // Dùng chung cho Enemy Attack và Status.
    private void DamagePlayerHP(int damage)
    {
        if (damage <= 0 || playerDefeated)
            return;

        int actualDamage = Mathf.Min(
            damage,
            playerHP
        );

        int nextHP = Mathf.Max(0, playerHP - damage);

        if (nextHP <= 0 && playerStatusController != null &&
            playerStatusController.TryPreventFatalDamage(out int protectedHP))
        {
            nextHP = Mathf.Clamp(protectedHP, 1, maxPlayerHP);
        }

        playerHP = nextHP;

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
            playerHPBar.SetHP(
                playerHP,
                maxPlayerHP
            );
        }

        if (enemyHPBar != null)
        {
            if (currentEnemyHealth != null)
            {
                enemyHPBar.SetHP(
                    currentEnemyHealth.CurrentHP,
                    currentEnemyHealth.MaxHP
                );
            }
            else
            {
                enemyHPBar.SetHP(0, 1);
            }
        }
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
        UnsubscribeEnemy();
    }
}
