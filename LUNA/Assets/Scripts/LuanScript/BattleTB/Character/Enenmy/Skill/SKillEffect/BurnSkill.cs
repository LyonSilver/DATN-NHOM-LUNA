using UnityEngine;

public class BurnSkill : EnemySkillBase
{
    [Header("Burn Settings")]
    [Min(1)]
    [SerializeField] private int burnDamage = 8;

    [Min(1)]
    [SerializeField] private int burnDuration = 2;

    protected override void ApplyEffect(
        CardEffectManager effectManager)
    {
        PlayerStatusController status =
            GetPlayerStatus(effectManager);

        if (status == null ||
            status.IsPlayerDefeated)
            return;

        status.ApplyBurn(
            burnDamage,
            burnDuration
        );

        Debug.Log(
            $"{gameObject.name} sử dụng Burn Skill!"
        );
    }
}