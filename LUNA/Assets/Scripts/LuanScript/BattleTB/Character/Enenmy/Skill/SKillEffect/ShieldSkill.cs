
using UnityEngine;

public class ShieldSkill : EnemySkillBase
{
    [Header("Shield Settings")]
    [SerializeField] private int shieldAmount = 20;
    [SerializeField] private GameObject shieldVfx;

    protected override void ApplyEffect(
        CardEffectManager effectManager)
    {
        effectManager.ApplyEnemyShield(shieldAmount);

        if (shieldVfx != null)
        {
            GameObject effect = Instantiate(shieldVfx, transform, false);
            SpriteRenderer enemySprite = ArenaEffects.ActorSprite(this);
            effect.transform.position = ArenaEffects.ActorCenter(this);
            ArenaEffects.SortAboveActor(effect, enemySprite);
            Destroy(effect, 1.05f);
        }

        Debug.Log(
            $"{gameObject.name} sử dụng Shield Skill! " +
            $"+{shieldAmount} Shield."
        );
    }
}
