
using UnityEngine;

[RequireComponent(typeof(EnemyHealth))]
[RequireComponent(typeof(ElsaTransformation))]
public class ElsaBossHealth : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private EnemyHealth enemyHealth;
    [SerializeField] private ElsaTransformation transformation;
    [SerializeField] private EnemyAttack enemyAttack;

    [Header("Phase 1 - Base")]
    [SerializeField, Min(1)] private int baseMaxHP = 150;

    [Header("Phase 2 - Awakened")]
    [SerializeField, Min(1)] private int awakenedMaxHP = 250;

    [Header("Awakening VFX")]
    [SerializeField] private GameObject transformationVFX;

    [Header("Runtime")]
    [SerializeField] private int currentPhase = 1;

    public int CurrentPhase => currentPhase;

    public bool IsAwakened => currentPhase == 2;

    public int BaseMaxHP => baseMaxHP;

    public int CurrentHP =>
        enemyHealth != null ? enemyHealth.CurrentHP : 0;

    public int MaxHP =>
        enemyHealth != null ? enemyHealth.MaxHP : 0;

    // =====================================
    // INITIALIZE
    // =====================================

    private void Awake()
    {
        if (enemyHealth == null)
            enemyHealth = GetComponent<EnemyHealth>();

        if (transformation == null)
            transformation = GetComponent<ElsaTransformation>();

        if (enemyAttack == null)
            enemyAttack = GetComponent<EnemyAttack>();

        currentPhase = 1;

        if (transformationVFX != null)
            transformationVFX.SetActive(false);
    }

    // =====================================
    // CHECK AWAKENING
    // =====================================

    public bool TryAwaken()
    {
        if (currentPhase != 1)
            return false;

        if (enemyHealth == null ||
            transformation == null)
        {
            return false;
        }

        if (enemyHealth.CurrentHP > 0)
            return false;

        currentPhase = 2;

        // Chuyển ngoại hình.
        transformation.TransformToAwakened();

        Animator currentAnimator =
            transformation.CurrentAnimator;

        // Cập nhật HP và Animator của EnemyHealth.
        enemyHealth.ResetHealthForPhase(
            awakenedMaxHP,
            currentAnimator
        );

        // Cập nhật Animator cho hệ thống Attack.
        if (enemyAttack != null)
        {
            enemyAttack.SetAnimator(currentAnimator);
        }

        // Hiệu ứng thức tỉnh.
        if (transformationVFX != null)
        {
            transformationVFX.SetActive(true);
        }
        ArenaEffects.Awaken(enemyHealth);

        Debug.Log(
            $"[ElsaBossHealth] Awakening!" +
            $" | Phase: {currentPhase}" +
            $" | HP: {CurrentHP}/{MaxHP}"
        );

        return true;
    }
}
