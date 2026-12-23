using UnityEngine;

public abstract class EnemySkillBase : MonoBehaviour
{
    [Header("Intent UI")]
    [SerializeField] private Sprite intentIcon;

    [Header("Skill Animation")]
    [SerializeField] protected string skillTrigger = "Skill";

    [Header("Skill Audio")]
    [SerializeField] private AudioClip skillSound;
    [SerializeField, Range(0f, 1f)] private float skillSoundVolume = 0.56f;

    [Header("Skill Movement")]
    [SerializeField] private bool dashToPlayer = true;

    [Header("Skill Duration")]
    [Min(0f)]
    [SerializeField] private float animationDuration = 1f;

    // =========================================
    // PROPERTIES
    // =========================================

    public Sprite IntentIcon => intentIcon;

    public bool DashToPlayer => dashToPlayer;

    public float AnimationDuration => animationDuration;

    // =========================================
    // EXECUTE SKILL
    // =========================================

    public void Execute(
        CardEffectManager effectManager,
        Animator animator)
    {
        if (effectManager == null)
        {
            Debug.LogWarning(
                $"{gameObject.name}: Thiếu CardEffectManager!"
            );

            return;
        }

        BattlePauseView.PlayEnemyAttackCue(skillSound, skillSoundVolume);

        // Phát Animation Skill.
        if (animator != null &&
            !string.IsNullOrEmpty(skillTrigger))
        {
            animator.SetTrigger(skillTrigger);
        }

        // Áp dụng hiệu ứng Skill.
        ApplyEffect(effectManager);
    }

    // =========================================
    // PLAYER STATUS
    // =========================================

    protected PlayerStatusController GetPlayerStatus(
        CardEffectManager effectManager)
    {
        PlayerStatusController status =
            effectManager.GetComponent<PlayerStatusController>();

        if (status == null)
        {
            Debug.LogError(
                "Chưa gắn PlayerStatusController " +
                "vào EffectManager!"
            );
        }

        return status;
    }

    // =========================================
    // SKILL EFFECT
    // =========================================

    protected abstract void ApplyEffect(
        CardEffectManager effectManager
    );
}
