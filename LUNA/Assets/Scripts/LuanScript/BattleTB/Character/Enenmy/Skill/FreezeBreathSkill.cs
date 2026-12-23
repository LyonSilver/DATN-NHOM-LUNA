using System.Collections;
using UnityEngine;

public class FreezeBreathSkill : EnemySkillBase
{
    [Header("Damage Settings")]
    [Min(0)]
    [SerializeField] private int damage = 5;

    [SerializeField, Range(0f, 100f)] private float criticalChance;
    [SerializeField, Min(1f)] private float criticalMultiplier = 1.25f;

    [Min(1)]
    [SerializeField] private int freezeDuration = 1;

    [Header("Skill Timing")]
    [Min(0f)]
    [SerializeField] private float hitDelay = 0.6f;

    [Header("Freeze VFX")]
    [SerializeField] private GameObject freezeVFX;

    [SerializeField] private Vector3 vfxOffset;

    [Min(0f)]
    [SerializeField] private float vfxDuration = 2f;

    private Transform playerTarget;
    private bool isAttacking;

    public bool IsAttacking => isAttacking;
    public int Damage => damage;
    public int FreezeDuration => freezeDuration;

    // =====================================
    // SET PLAYER TARGET
    // =====================================

    public void SetPlayerTarget(Transform target)
    {
        playerTarget = target;
    }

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
            FreezeBreathRoutine(effectManager)
        );
    }

    // =====================================
    // FREEZE BREATH ROUTINE
    // =====================================

    private IEnumerator FreezeBreathRoutine(
        CardEffectManager effectManager)
    {
        isAttacking = true;
        ArenaEffects.IceStrike(this, playerTarget, hitDelay, IceAttackVisual.Breath, freezeImpact: true);

        // Chờ Animation Skill.
        yield return new WaitForSeconds(hitDelay);

        if (effectManager == null ||
            effectManager.IsPlayerDefeated ||
            effectManager.IsEnemyDefeated)
        {
            isAttacking = false;
            yield break;
        }

        // Spawn VFX tại vị trí Player.
        SpawnFreezeVFX();

        // Gây sát thương.
        int hitDamage = damage;
        if (hitDamage > 0)
        {
            bool critical = criticalChance > 0f &&
                (criticalChance >= 100f || Random.value * 100f < criticalChance);
            if (critical)
                hitDamage = Mathf.RoundToInt(hitDamage * criticalMultiplier);

            if (critical) GetComponent<CriticalStrikeSkill>()?.SpawnCriticalVFX();
            effectManager.TakeAttackDamage(hitDamage, false, critical);
        }

        // Áp dụng hiệu ứng đóng băng.
        if (!effectManager.IsPlayerDefeated)
        {
            PlayerStatusController status =
                GetPlayerStatus(effectManager);

            if (status != null)
            {
                status.ApplyFreeze(freezeDuration);
            }
        }

        Debug.Log(
            $"[MEDUSA] Freeze Breath! " +
            $"Damage: {hitDamage} | " +
            $"Freeze: {freezeDuration} turn(s)"
        );

        isAttacking = false;
    }

    // =====================================
    // SPAWN FREEZE VFX
    // =====================================

    private void SpawnFreezeVFX()
    {
        if (freezeVFX == null)
            return;

        if (playerTarget == null)
        {
            Debug.LogWarning(
                "[MEDUSA] Chưa có Player Target!"
            );

            return;
        }

        Vector3 spawnPosition =
            ArenaEffects.ActorCenter(playerTarget) + vfxOffset;

        GameObject vfx = Instantiate(
            freezeVFX,
            spawnPosition,
            freezeVFX.transform.rotation
        );

        ArenaEffects.SortAboveActor(vfx, ArenaEffects.ActorSprite(playerTarget));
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
