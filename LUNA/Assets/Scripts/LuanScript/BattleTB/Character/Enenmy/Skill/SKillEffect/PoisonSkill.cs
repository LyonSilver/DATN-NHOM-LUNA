using UnityEngine;

public class PoisonSkill : EnemySkillBase
{
    [Header("Poison Settings")]
    [Min(1)]
    [SerializeField] private int poisonDamage = 5;

    [Min(1)]
    [SerializeField] private int poisonDuration = 3;

    protected override void ApplyEffect(
        CardEffectManager effectManager)
    {
        PlayerStatusController status =
            GetPlayerStatus(effectManager);

        if (status == null ||
            status.IsPlayerDefeated)
            return;

        status.ApplyPoison(
            poisonDamage,
            poisonDuration
        );

        Debug.Log(
            $"{gameObject.name} sử dụng Poison Skill!"
        );
    }
}