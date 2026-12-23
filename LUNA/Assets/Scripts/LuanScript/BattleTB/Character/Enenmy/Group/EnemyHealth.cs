
using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour
{
    [Header("Enemy HP")]
    [SerializeField] private int maxHP = 50;

    private int currentHP;
    private float healthMultiplier = 1f;

    [Header("Animation")]
    [SerializeField] private Animator animator;

    [SerializeField] private string hurtTrigger = "Hurt";
    [SerializeField] private string deathTrigger = "Death";

    [Header("Death Animation")]
    [SerializeField] private AnimationClip deathAnimationClip;
    [SerializeField] private float defaultDeathDuration = 1f;

    [SerializeField, Range(0f, 1f)]
    private float deathHitMultiplier;

    [SerializeField] private GameObject deathBurstVfx;
    public GameObject DeathBurstVfx => deathBurstVfx;

    public float DeathHitMultiplier => deathHitMultiplier;

    [Header("Boss Phase System")]
    [SerializeField] private ElsaBossHealth elsaBossHealth;

    [Header("Skill Target")]
    [SerializeField] private EnemyTargetPoint targetPoint;
    [SerializeField] private EnemyTargetPoint awakenedTargetPoint;

    public EnemyTargetPoint ActiveTargetPoint =>
        awakenedTargetPoint != null && elsaBossHealth != null && elsaBossHealth.IsAwakened
            ? awakenedTargetPoint : targetPoint;

    public Vector3 TargetPosition
    {
        get
        {
            EnemyTargetPoint point = ActiveTargetPoint;
            return point != null ? point.Position : ArenaEffects.ActorCenter(this);
        }
    }

    private bool deathTriggered = false;

    // =========================================
    // PROPERTIES
    // =========================================

    public int CurrentHP => currentHP;
    public int MaxHP => maxHP;

    public bool IsDead => currentHP <= 0;

    public float DeathAnimationDuration
    {
        get
        {
            if (deathAnimationClip != null)
            {
                return deathAnimationClip.length;
            }

            return Mathf.Max(0f, defaultDeathDuration);
        }
    }

    // =========================================
    // EVENTS
    // =========================================

    public event Action<EnemyHealth> OnHealthChanged;
    public event Action<EnemyHealth> OnDied;

    // =========================================
    // AWAKE
    // =========================================

    private void Awake()
    {
        // Tự tìm Boss Health nếu có.
        if (elsaBossHealth == null)
        {
            elsaBossHealth = GetComponent<ElsaBossHealth>();
        }

        // Chỉ Elsa sử dụng HP Phase 1.
        // Các Enemy khác vẫn dùng Max HP cũ.
        if (elsaBossHealth != null)
        {
            maxHP = elsaBossHealth.BaseMaxHP;
        }

        maxHP = Mathf.Max(1, maxHP);
        currentHP = maxHP;

        deathTriggered = false;

        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }
    }

    // =========================================
    // TAKE DAMAGE
    // =========================================

    public void TakeDamage(int damage)
    {
        if (damage <= 0 || IsDead)
            return;

        ArenaEffects.Burst(this, new Color32(255, 202, 121, 255));
        currentHP = Mathf.Max(
            0,
            currentHP - damage
        );

        Debug.Log(
            $"{gameObject.name} nhận {damage} Damage. " +
            $"HP: {currentHP}/{maxHP}"
        );

        // =====================================
        // BOSS AWAKENING
        // =====================================

        if (currentHP <= 0)
        {
            // Kiểm tra Elsa có thể thức tỉnh không.
            if (elsaBossHealth != null &&
                elsaBossHealth.TryAwaken())
            {
                Debug.Log(
                    "[EnemyHealth] Elsa chuyển sang Phase 2!"
                );

                // Không gọi Die().
                // Không gọi OnDied.
                // Không chuyển Round.
                return;
            }
        }

        // Cập nhật Enemy HP UI.
        OnHealthChanged?.Invoke(this);

        // Kiểm tra HP sau khi nhận Damage.
        if (currentHP <= 0)
        {
            Die();
        }
        else
        {
            PlayHurtAnimation();
        }
    }

    // =========================================
    // RESET HEALTH FOR NEW PHASE
    // =========================================

    public void ResetHealthForPhase(
        int newMaxHP,
        Animator newAnimator)
    {
        // Cập nhật Max HP.
        maxHP = ScaleHealth(newMaxHP);

        // Hồi đầy HP cho Phase mới.
        currentHP = maxHP;

        // Reset trạng thái Death.
        deathTriggered = false;

        // Cập nhật Animator của dạng mới.
        if (newAnimator != null)
        {
            animator = newAnimator;
        }

        // Cập nhật thanh máu Enemy.
        OnHealthChanged?.Invoke(this);

        Debug.Log(
            $"[EnemyHealth] {gameObject.name}" +
            $" | New Phase HP: {currentHP}/{maxHP}"
        );
    }

    public void ConfigureEncounter(Difficulty difficulty)
    {
        healthMultiplier = StageData.EnemyHealthMultiplier(difficulty);
        maxHP = ScaleHealth(maxHP);
        currentHP = maxHP;
    }

    private int ScaleHealth(int health)
    {
        float scaled = health * healthMultiplier;
        return scaled >= int.MaxValue ? int.MaxValue : Mathf.Max(1, Mathf.RoundToInt(scaled));
    }

    // =========================================
    // HEAL
    // =========================================

    public void Heal(int amount)
    {
        if (amount <= 0 || IsDead)
            return;

        currentHP = Mathf.Min(
            maxHP,
            currentHP + amount
        );

        OnHealthChanged?.Invoke(this);

        Debug.Log(
            $"{gameObject.name} hồi {amount} HP. " +
            $"HP: {currentHP}/{maxHP}"
        );
    }

    // =========================================
    // HURT ANIMATION
    // =========================================

    private void PlayHurtAnimation()
    {
        if (animator == null ||
            string.IsNullOrEmpty(hurtTrigger))
        {
            return;
        }

        animator.SetTrigger(hurtTrigger);

        Debug.Log(
            $"{gameObject.name} phát Hurt Animation!"
        );
    }

    // =========================================
    // DIE
    // =========================================

    private void Die()
    {
        if (deathTriggered)
            return;

        deathTriggered = true;

        Debug.Log(
            $"{gameObject.name} đã chết!"
        );

        // Phát Death Animation.
        PlayDeathAnimation();

        // Thông báo Enemy đã chết.
        OnDied?.Invoke(this);
    }

    // =========================================
    // DEATH ANIMATION
    // =========================================

    private void PlayDeathAnimation()
    {
        if (animator == null ||
            string.IsNullOrEmpty(deathTrigger))
        {
            return;
        }

        animator.SetTrigger(deathTrigger);

        Debug.Log(
            $"{gameObject.name} phát Death Animation!"
        );
    }
}
