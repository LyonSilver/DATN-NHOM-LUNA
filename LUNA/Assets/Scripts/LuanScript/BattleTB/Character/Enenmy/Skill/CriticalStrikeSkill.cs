using System.Collections;
using UnityEngine;

public class CriticalStrikeSkill : EnemySkillBase
{
    [SerializeField] private GameObject hitVfx;
    [Header("Critical Strike Settings")]

    [Min(1)]
    [SerializeField] private int baseDamage = 10;

    [Min(1f)]
    [SerializeField] private float criticalMultiplier = 2f;
    [SerializeField, Range(0f, 100f)] private float criticalChance = 100f;

    [Header("Multi Hit Settings")]

    [Min(1)]
    [SerializeField] private int hitCount = 2;

    [Min(0f)]
    [SerializeField] private float firstHitDelay = 0.3f;

    [Min(0f)]
    [SerializeField] private float hitInterval = 0.5f;

    [Header("Critical VFX")]

    [SerializeField] private GameObject criticalVFX;

    [SerializeField] private Vector3 vfxOffset;

    [Min(0f)]
    [SerializeField] private float vfxDuration = 1.5f;

    private bool isAttacking;

    // =====================================
    // PROPERTIES
    // =====================================

    public bool IsAttacking => isAttacking;

    public int CriticalDamage =>
        Mathf.RoundToInt(
            baseDamage * criticalMultiplier
        );

    public int HitCount => Mathf.Max(1, hitCount);

    public int TotalDamage =>
        CriticalDamage * hitCount;

    // =====================================
    // APPLY SKILL
    // =====================================

    protected override void ApplyEffect(
        CardEffectManager effectManager)
    {
        if (effectManager == null ||
            effectManager.IsPlayerDefeated ||
            isAttacking)
            return;

        StartCoroutine(
            CriticalStrikeRoutine(effectManager)
        );
    }

    // =====================================
    // MULTI HIT ROUTINE
    // =====================================

    private IEnumerator CriticalStrikeRoutine(
        CardEffectManager effectManager)
    {
        isAttacking = true;

        // Chờ Animation tới đòn đánh đầu tiên.
        yield return new WaitForSeconds(
            firstHitDelay
        );

        float iceTravelTime = ArenaEffects.IsIceArenaActive ? 0.16f : 0f;

        for (int i = 0; i < hitCount; i++)
        {
            // Dừng Skill nếu trận chiến kết thúc.
            if (effectManager == null ||
                effectManager.IsPlayerDefeated ||
                effectManager.IsEnemyDefeated)
            {
                break;
            }

            if (iceTravelTime > 0f)
            {
                ArenaEffects.IceStrike(this, null, iceTravelTime, IceAttackVisual.Blade);
                yield return new WaitForSeconds(iceTravelTime);
                if (effectManager == null || effectManager.IsPlayerDefeated || effectManager.IsEnemyDefeated)
                    break;
            }

            bool critical = criticalChance >= 100f || Random.value * 100f < criticalChance;
            int damage = critical ? CriticalDamage : baseDamage;

            // Gây sát thương chí mạng.
            if (!critical || criticalVFX == null)
                ArenaEffects.PlayAttackPrefab(hitVfx, this, 1f);
            effectManager.TakeAttackDamage(damage, true, critical);

            // Phát VFX cho từng Hit.
            if (critical) SpawnCriticalVFX();

            Debug.Log(
                $"[{gameObject.name}] CRITICAL! " +
                $"Hit {i + 1}/{hitCount} | " +
                $"Damage: {damage}"
            );

            // Dừng nếu Player đã chết.
            if (effectManager.IsPlayerDefeated)
                break;

            // Chờ đòn đánh tiếp theo.
            if (i < hitCount - 1)
            {
                yield return new WaitForSeconds(
                    Mathf.Max(0f, hitInterval - iceTravelTime)
                );
            }
        }

        isAttacking = false;
    }

    // =====================================
    // SPAWN CRITICAL VFX
    // =====================================

    internal void SpawnCriticalVFX()
    {
        if (criticalVFX == null)
            return;

        PlayerAnimationController player = FindFirstObjectByType<PlayerAnimationController>();
        if (player == null) return;
        Vector3 spawnPosition = ArenaEffects.ActorCenter(player) + vfxOffset;

        GameObject vfx = Instantiate(
            criticalVFX,
            spawnPosition,
            criticalVFX.transform.rotation
        );

        ArenaEffects.SortAboveActor(vfx, ArenaEffects.ActorSprite(player));
        Destroy(vfx, vfxDuration);
    }

    // =====================================
    // RESET
    // =====================================

    private void OnDisable()
    {
        StopAllCoroutines();

        isAttacking = false;
    }
}
