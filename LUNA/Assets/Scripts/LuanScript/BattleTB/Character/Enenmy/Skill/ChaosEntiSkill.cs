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
                Vector3 origin = transform.position + Vector3.up * (0.25f + i * 0.24f);
                Vector3 destination = playerTarget.position + Vector3.up * 0.25f;
                GameObject projectile = Instantiate(projectilePrefab, origin, Quaternion.identity, transform);
                SpriteRenderer sprite = projectile.GetComponent<SpriteRenderer>();
                sprite.sortingLayerID = GetComponent<SpriteRenderer>().sortingLayerID;
                Vector3 direction = destination - origin;
                projectile.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg);
                for (float time = 0f; time < 0.24f && CanHit(manager); time += Time.deltaTime)
                {
                    projectile.transform.position = Vector3.Lerp(origin, destination, time / 0.24f);
                    yield return null;
                }
                Destroy(projectile);
            }

            if (!CanHit(manager)) yield break;
            manager.TakeAttackDamage(3, false);
        }

        if (CanHit(manager))
            GetPlayerStatus(manager)?.ApplyBurn(7, 2);
    }

    private static bool CanHit(CardEffectManager manager) =>
        manager != null && !manager.IsPlayerDefeated && !manager.IsEnemyDefeated;
}
