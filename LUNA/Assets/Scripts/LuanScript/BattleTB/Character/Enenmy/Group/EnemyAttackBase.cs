
using System;
using System.Collections;
using UnityEngine;

public abstract class EnemyAttackBase : MonoBehaviour
{
    [Header("Attack Settings")]
    [Min(0)]
    [SerializeField] protected int damage = 10;

    [Header("Multi Hit Settings")]
    [Min(1)]
    [SerializeField] private int hitCount = 1;

    [Min(0f)]
    [SerializeField] private float firstHitDelay = 0f;

    [Min(0f)]
    [SerializeField] private float hitInterval = 0.5f;

    [SerializeField, Range(0f, 100f)]
    private float poisonChance;

    [SerializeField, Min(1)]
    private int poisonDamage = 3;

    [SerializeField, Min(1)]
    private int poisonDuration = 2;

    [Header("Animation")]
    [SerializeField] protected Animator animator;

    [SerializeField] protected string attackTrigger = "Attack";
    [SerializeField] protected string shieldTrigger = "Shield";

    [Header("Attack Audio")]
    [SerializeField] protected AudioClip normalSound;
    [SerializeField] protected AudioClip alternateSound;
    [SerializeField, Range(0f, 1f)] private float attackSoundVolume = 0.52f;

    [Header("Card Effect Manager")]
    [SerializeField] protected CardEffectManager cardEffectManager;

    private bool isAttacking;

    public bool IsAttacking => isAttacking;

    public int HitCount => Mathf.Max(1, hitCount);

    public int TotalDamage => damage * HitCount;

    public event Action<int> OnDamageCalculated;
    [SerializeField] private GameObject normalImpactVfx;
    [SerializeField] private GameObject normalProjectileVfx;
    [SerializeField, Min(0.1f)] private float normalVfxScale = 1f;

    // =====================================
    // AWAKE
    // =====================================

    protected virtual void Awake()
    {
        if (animator == null)
        {
            animator =
                GetComponentInChildren<Animator>(true);
        }

        if (animator == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Không tìm thấy Animator!"
            );
        }
    }

    // =====================================
    // SET MANAGER
    // =====================================

    public void SetCardEffectManager(
        CardEffectManager manager)
    {
        cardEffectManager = manager;
    }

    // =====================================
    // SET ANIMATOR - BOSS PHASE SYSTEM
    // =====================================

    public void SetAnimator(Animator newAnimator)
    {
        if (newAnimator == null)
        {
            Debug.LogWarning(
                $"[{gameObject.name}] Animator mới không hợp lệ!"
            );

            return;
        }

        animator = newAnimator;

        Debug.Log(
            $"[{gameObject.name}] Đã chuyển Animator sang: " +
            $"{animator.gameObject.name}"
        );
    }

    // =====================================
    // ATTACK ANIMATION
    // =====================================

    public virtual void PlayAttackAnimation()
    {
        PlayAttackAnimation(normalSound, attackTrigger);
    }

    protected void PlayAttackAnimation(AudioClip cue, string trigger)
    {
        BattlePauseView.PlayEnemyAttackCue(cue, attackSoundVolume);
        if (animator == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Chưa gán Animator!"
            );

            return;
        }

        if (string.IsNullOrEmpty(trigger))
            return;

        animator.SetTrigger(trigger);
    }

    // =====================================
    // SHIELD ANIMATION
    // =====================================

    public virtual void PlayShieldAnimation()
    {
        if (animator != null &&
            !string.IsNullOrEmpty(shieldTrigger))
        {
            animator.SetTrigger(shieldTrigger);
        }
    }

    // =====================================
    // NORMAL ATTACK
    // =====================================

    public virtual void AttackWithoutTiming()
    {
        if (isAttacking || !CanAttack())
            return;

        // Phát Animation Attack một lần.
        PlayAttackAnimation();

        // Bắt đầu gây sát thương theo từng Hit.
        StartCoroutine(NormalAttackRoutine());
    }

    // =====================================
    // MULTI HIT ROUTINE
    // =====================================

    private IEnumerator NormalAttackRoutine()
    {
        isAttacking = true;
        float hitDelay = firstHitDelay;
        if (this is EnemyAttack attack && ArenaEffects.IceStrike(attack, null,
            Mathf.Max(firstHitDelay, 0.26f), attack.IsRanged ? IceAttackVisual.Bolt : IceAttackVisual.Blade))
            hitDelay = Mathf.Max(firstHitDelay, 0.26f);
        if (hitDelay > 0f)
            ArenaEffects.PlayAttackPrefab(normalProjectileVfx, this, normalVfxScale, hitDelay);

        // Chờ Animation tới đòn đánh đầu tiên.
        if (hitDelay > 0f)
        {
            yield return new WaitForSeconds(
                hitDelay
            );
        }

        int totalHits = HitCount;
        float iceTravelTime = this is EnemyAttack && ArenaEffects.IsIceArenaActive
            ? Mathf.Min(0.18f, Mathf.Max(0.08f, hitInterval))
            : 0f;

        for (int i = 0; i < totalHits; i++)
        {
            // Dừng đánh nếu trận chiến kết thúc.
            if (!CanAttack())
                break;

            if (i > 0 && iceTravelTime > 0f && this is EnemyAttack followUp)
            {
                ArenaEffects.IceStrike(followUp, null, iceTravelTime,
                    followUp.IsRanged ? IceAttackVisual.Bolt : IceAttackVisual.Blade);
                yield return new WaitForSeconds(iceTravelTime);
                if (!CanAttack()) break;
            }

            // Gây sát thương cho từng Hit.
            ArenaEffects.PlayAttackPrefab(normalImpactVfx, this, normalVfxScale);
            DealDamage(damage);

            // Xử lý hiệu ứng của Hit đầu tiên.
            if (i == 0 && CanAttack())
            {
                OnNormalAttackFirstHit();
            }

            // Áp dụng Poison ở Hit đầu tiên.
            if (i == 0 && CanAttack() &&
                (poisonChance >= 100f ||
                UnityEngine.Random.value * 100f < poisonChance))
            {
                cardEffectManager
                    .GetComponent<PlayerStatusController>()
                    ?.ApplyPoison(
                        poisonDamage,
                        poisonDuration
                    );
            }

            Debug.Log(
                $"[{gameObject.name}] Normal Attack | " +
                $"Hit: {i + 1}/{totalHits} | " +
                $"Damage: {damage}"
            );

            // Dừng nếu Player hoặc Enemy đã chết.
            if (!CanAttack())
                break;

            // Chờ tới đòn đánh tiếp theo.
            if (i < totalHits - 1)
            {
                if (hitInterval > 0f)
                    ArenaEffects.PlayAttackPrefab(normalProjectileVfx, this, normalVfxScale, hitInterval);
                yield return new WaitForSeconds(
                    Mathf.Max(0f, hitInterval - iceTravelTime)
                );
            }
        }

        isAttacking = false;
    }

    // =====================================
    // CHECK CAN ATTACK
    // =====================================

    protected virtual void OnNormalAttackFirstHit() { }

    private bool CanAttack()
    {
        if (cardEffectManager == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Chưa gán CardEffectManager!"
            );

            return false;
        }

        return !cardEffectManager.IsPlayerDefeated &&
               !cardEffectManager.IsEnemyDefeated;
    }

    // =====================================
    // ATTACK WITH TIMING
    // =====================================

    public virtual void ApplyTimingDamage(float multiplier)
    {
        int finalDamage = Mathf.Max(
            0,
            Mathf.RoundToInt(damage * multiplier)
        );

        DealDamage(finalDamage);

        Debug.Log(
            $"{gameObject.name} Timing Attack | " +
            $"Multiplier: {multiplier} | " +
            $"Damage: {finalDamage}"
        );
    }

    // =====================================
    // DEAL DAMAGE
    // =====================================

    protected virtual void DealDamage(int finalDamage, bool critical = false)
    {
        if (cardEffectManager == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Chưa gán CardEffectManager!"
            );

            return;
        }

        if (finalDamage <= 0)
            return;

        bool physical =
            !(this is EnemyAttack attack && attack.IsRanged);

        cardEffectManager.TakeAttackDamage(
            finalDamage,
            physical,
            critical
        );

        OnDamageCalculated?.Invoke(finalDamage);
    }

    // =====================================
    // GET DAMAGE
    // =====================================

    public int GetDamage()
    {
        return damage;
    }

    // =====================================
    // RESET
    // =====================================

    protected virtual void OnDisable()
    {
        StopAllCoroutines();

        isAttacking = false;
    }
}
