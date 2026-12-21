using System.Collections;
using UnityEngine;

public class ArrowRainSkill : EnemySkillBase
{
    [Header("Arrow Rain Damage")]
    [Min(1)]
    [SerializeField] private int hitCount = 5;

    [Min(0)]
    [SerializeField] private int damagePerHit = 3;

    [Header("Arrow Rain Timing")]
    [Min(0f)]
    [SerializeField] private float rainDelay = 0.8f;

    [Min(0f)]
    [SerializeField] private float hitInterval = 0.2f;

    [Header("Arrow Rain VFX")]
    [SerializeField] private GameObject arrowRainVFX;

    [SerializeField] private Vector3 vfxOffset =
        new Vector3(0f, 2f, 0f);

    [Min(0f)]
    [SerializeField] private float vfxDuration = 2f;

    private Transform playerTarget;
    private bool isAttacking;

    public bool IsAttacking => isAttacking;
    public int HitCount => Mathf.Max(1, hitCount);
    public int TotalDamage => HitCount * Mathf.Max(0, damagePerHit);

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
        if (isAttacking || effectManager == null)
            return;

        StartCoroutine(
            ArrowRainRoutine(effectManager)
        );
    }

    // =====================================
    // ARROW RAIN ROUTINE
    // =====================================

    private IEnumerator ArrowRainRoutine(
        CardEffectManager effectManager)
    {
        isAttacking = true;

        // Chờ Skeleton bắn tên lên trời.
        yield return new WaitForSeconds(rainDelay);

        if (effectManager == null ||
            effectManager.IsPlayerDefeated ||
            effectManager.IsEnemyDefeated)
        {
            isAttacking = false;
            yield break;
        }

        // Tạo VFX mưa tên tại Player.
        SpawnArrowRainVFX();

        // Gây sát thương nhiều lần.
        float iceTravelTime = ArenaEffects.IsIceArenaActive ? 0.14f : 0f;
        for (int i = 0; i < hitCount; i++)
        {
            if (effectManager == null ||
                effectManager.IsPlayerDefeated ||
                effectManager.IsEnemyDefeated)
                break;

            if (iceTravelTime > 0f)
            {
                ArenaEffects.IceStrike(this, playerTarget, iceTravelTime, IceAttackVisual.Bolt);
                yield return new WaitForSeconds(iceTravelTime);
                if (effectManager == null || effectManager.IsPlayerDefeated || effectManager.IsEnemyDefeated)
                    break;
            }

            effectManager.TakeDamage(damagePerHit);

            Debug.Log(
                "[SKELETON ARROW RAIN] Hit " +
                (i + 1) + "/" + hitCount +
                " | Damage: " + damagePerHit
            );

            if (i < hitCount - 1)
            {
                yield return new WaitForSeconds(Mathf.Max(0f, hitInterval - iceTravelTime));
            }
        }

        isAttacking = false;
    }

    // =====================================
    // SPAWN VFX
    // =====================================

    private void SpawnArrowRainVFX()
    {
        if (arrowRainVFX == null ||
            playerTarget == null)
            return;

        Vector3 spawnPosition =
            ArenaEffects.ActorCenter(playerTarget) + vfxOffset;

        GameObject vfx = Instantiate(
            arrowRainVFX,
            spawnPosition,
            arrowRainVFX.transform.rotation
        );

        ArenaEffects.SortAboveActor(vfx, ArenaEffects.ActorSprite(playerTarget));
        Destroy(vfx, vfxDuration);
    }

    private void OnDisable()
    {
        StopAllCoroutines();
        isAttacking = false;
    }
}
