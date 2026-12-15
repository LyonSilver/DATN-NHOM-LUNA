using System.Collections;
using UnityEngine;

public sealed class ChaosEntiAttack : EnemyAttack
{
    [SerializeField] private Animator florence;
    [SerializeField] private GameObject supportShieldVfx;
    [SerializeField] private int supportShield = 10;
    [SerializeField] private int supportDamage = 2;
    private EnemyHealth health;

    protected override void Awake()
    {
        base.Awake();
        health = GetComponent<EnemyHealth>();
        health.OnDied += OnBossDied;
    }

    public override void AttackWithoutTiming()
    {
        if (!IsAttacking) ApplySupport();
        base.AttackWithoutTiming();
    }

    public override void UseSkill()
    {
        ApplySupport();
        base.UseSkill();
    }

    private bool HasSupport => florence != null && florence.isActiveAndEnabled;

    protected override void DealDamage(int finalDamage, bool critical = false) =>
        base.DealDamage(finalDamage > 0 && HasSupport ? finalDamage + supportDamage : finalDamage, critical);

    private void ApplySupport()
    {
        if (!HasSupport || cardEffectManager == null ||
            cardEffectManager.IsEnemyDefeated || cardEffectManager.IsPlayerDefeated)
            return;

        florence.SetTrigger("Support");
        int shieldGain = supportShield - cardEffectManager.GetEnemyShield();
        if (shieldGain > 0)
            ArenaEffects.PlayAttackPrefab(supportShieldVfx, this, 1.2f, recipient: this);
        cardEffectManager.ApplyEnemyShield(shieldGain);
    }

    private void OnBossDied(EnemyHealth _)
    {
        if (HasSupport) StartCoroutine(DismissFlorence());
    }

    private IEnumerator DismissFlorence()
    {
        florence.SetTrigger("Death");
        SpriteRenderer sprite = florence.GetComponent<SpriteRenderer>();
        Color tint = sprite.color;
        Vector3 start = florence.transform.localPosition;
        const float duration = 0.65f;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            florence.transform.localPosition = start + Vector3.down * (0.46f * progress * progress);
            tint.a = 1f - progress;
            sprite.color = tint;
            yield return null;
        }
        florence.gameObject.SetActive(false);
    }
}
