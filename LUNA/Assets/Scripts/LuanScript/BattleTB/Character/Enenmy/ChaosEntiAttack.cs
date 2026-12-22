using System.Collections;
using UnityEngine;

public sealed class ChaosEntiAttack : EnemyAttack
{
    [SerializeField] private Animator florence;
    [SerializeField] private GameObject supportShieldVfx;
    [SerializeField] private int supportShield = 10;
    [SerializeField] private int supportDamage = 2;
    [SerializeField] private Animator aloisa;
    [SerializeField] private Sprite slotLockIcon;
    [SerializeField, Range(0, 100)] private int sealChancePercent = 30;
    private BattleStateMachine battle;
    private HandManager hand;
    private EnemyHealth health;

    private void OnEnable()
    {
        if (aloisa == null) return;
        hand = FindFirstObjectByType<HandManager>(FindObjectsInactive.Include);
        if (hand == null || hand.cardManager == null) return;
        battle = hand.cardManager.battleStateMachine;
        if (battle == null) return;
        battle.PlayerTurnChanged += OnPlayerTurnChanged;
        if (battle.IsPlayerTurn()) OnPlayerTurnChanged(true);
    }

    private void OnPlayerTurnChanged(bool started)
    {
        if (hand == null) return;
        if (!started)
        {
            hand.SealRandomSlots(null);
            return;
        }

        if (aloisa == null || !aloisa.isActiveAndEnabled || health.IsDead ||
            Random.Range(0, 100) >= sealChancePercent) return;

        aloisa.SetTrigger("Support");
        hand.SealRandomSlots(slotLockIcon);
    }

    private void ReleaseSlots()
    {
        if (battle != null) battle.PlayerTurnChanged -= OnPlayerTurnChanged;
        if (hand != null) hand.SealRandomSlots(null);
        battle = null;
        hand = null;
    }

    protected override void OnDisable()
    {
        ReleaseSlots();
        base.OnDisable();
    }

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
        ReleaseSlots();
        if (HasSupport) StartCoroutine(DismissSpirit(florence));
        if (aloisa != null && aloisa.isActiveAndEnabled) StartCoroutine(DismissSpirit(aloisa));
    }

    private IEnumerator DismissSpirit(Animator spirit)
    {
        spirit.SetTrigger("Death");
        SpriteRenderer sprite = spirit.GetComponent<SpriteRenderer>();
        Color tint = sprite.color;
        Vector3 start = spirit.transform.localPosition;
        const float duration = 0.65f;
        for (float time = 0f; time < duration; time += Time.deltaTime)
        {
            float progress = time / duration;
            spirit.transform.localPosition = start + Vector3.down * (0.46f * progress * progress);
            tint.a = 1f - progress;
            sprite.color = tint;
            yield return null;
        }
        spirit.gameObject.SetActive(false);
    }
}
