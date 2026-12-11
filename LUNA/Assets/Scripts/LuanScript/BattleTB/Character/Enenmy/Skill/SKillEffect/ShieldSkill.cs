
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
            SpriteRenderer shieldSprite = effect.GetComponent<SpriteRenderer>();
            SpriteRenderer enemySprite = GetComponent<SpriteRenderer>();
            shieldSprite.sortingLayerID = enemySprite.sortingLayerID;
            shieldSprite.sortingOrder = enemySprite.sortingOrder + 1;
            Destroy(effect, 1.05f);
        }

        Debug.Log(
            $"{gameObject.name} sử dụng Shield Skill! " +
            $"+{shieldAmount} Shield."
        );
    }
}
