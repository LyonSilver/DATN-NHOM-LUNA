using System.Collections;
using UnityEngine;

public sealed class ChaosEntiSkill : EnemySkillBase
{
    [SerializeField] private GameObject hitVfx;
    [SerializeField] private bool fireballs;
    [SerializeField] private GameObject projectilePrefab;
    private Transform playerTarget;

    public void SetPlayerTarget(Transform target) => playerTarget = target;

    protected override void ApplyEffect(CardEffectManager effectManager) =>
        StartCoroutine(Perform(effectManager));

    private IEnumerator Perform(CardEffectManager manager)
    {
        yield return new WaitForSeconds(fireballs ? 0.44f : 0.23f);

        if (!fireballs)
        {
            for (int i = 0; i < 5 && CanHit(manager); i++)
            {
                ArenaEffects.PlayAttackPrefab(hitVfx, this, 1.15f);
                manager.TakeAttackDamage(5, true);
                if (i < 4) yield return new WaitForSeconds(0.12f);
            }
            yield break;
        }

        for (int i = 0; i < 3 && CanHit(manager); i++)
        {
            if (playerTarget != null && projectilePrefab != null)
            {
                SpriteRenderer source = ArenaEffects.ActorSprite(this);
                SpriteRenderer target = ArenaEffects.ActorSprite(playerTarget);
                Vector3 destination = ArenaEffects.ActorCenter(playerTarget);
                Vector3 origin = ArenaEffects.ActorCenter(this);
                if (source != null)
                {
                    origin.x += Mathf.Sign(destination.x - origin.x) * source.bounds.extents.x * 0.45f;
                    origin.y += source.bounds.extents.y * (0.15f + i * 0.12f);
                }

                // The boss is scaled up; keep the authored projectile world scale.
                GameObject projectile = Instantiate(projectilePrefab, origin, projectilePrefab.transform.rotation);
                projectile.transform.SetParent(transform, true);
                Destroy(projectile, 0.5f);
                ArenaEffects.SortAboveActor(projectile, target != null ? target : source);
                Vector3 direction = destination - origin;
                projectile.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) * projectilePrefab.transform.rotation;
                for (float time = 0f; time < 0.24f && CanHit(manager); time += Time.deltaTime)
                {
                    if (projectile == null) break;
                    if (target != null) destination = target.bounds.center;
                    projectile.transform.position = Vector3.Lerp(origin, destination, time / 0.24f);
                    yield return null;
                }
                if (projectile != null)
                {
                    projectile.transform.position = destination;
                    Destroy(projectile);
                }
            }

            if (!CanHit(manager)) yield break;
            ArenaEffects.PlayAttackPrefab(hitVfx, this, 1f);
            manager.TakeAttackDamage(3, false);
        }

        if (CanHit(manager))
            GetPlayerStatus(manager)?.ApplyBurn(7, 2);
    }

    private static bool CanHit(CardEffectManager manager) =>
        manager != null && !manager.IsPlayerDefeated && !manager.IsEnemyDefeated;
}
