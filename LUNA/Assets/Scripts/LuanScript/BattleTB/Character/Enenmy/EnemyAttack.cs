
using UnityEngine;
using System.Collections;

public class EnemyAttack : EnemyAttackBase
{
    [SerializeField] private GameObject alternateImpactVfx;
    [SerializeField] private GameObject alternateAreaVfx;
    [SerializeField] private GameObject alternateProjectileVfx;
    [SerializeField] private GameObject shadowBiteVfx;

    [Header("Enemy Skills")]
    [SerializeField] private EnemySkillBase[] skills;

    [Range(0f, 100f)]
    [SerializeField] private float skillChance = 50f;

    private EnemySkillBase selectedSkill;
    private EnemySkillBase lastSelectedSkill;
    private EnemyHealth phaseHealth;

    private bool secondPhase;
    private bool phaseBurnRolled;

    [SerializeField] private bool ranged;

    [SerializeField, Min(0)]
    private int alternateDamage;

    [SerializeField, Min(1)]
    private int alternateHits = 1;

    [SerializeField, Min(0f)]
    private float alternateHitDelay = 0.35f;

    [SerializeField, Min(0f)]
    private float alternateHitInterval = 0.15f;

    [SerializeField] private bool alternateDash = true;

    [SerializeField] private string alternateActionName;

    [SerializeField, Range(0f, 100f)]
    private float freezeChance;

    // =========================================
    // ELSA BOSS SETTINGS
    // =========================================

    [Header("Elsa Boss Phase Settings")]

    [SerializeField]
    private ElsaBossHealth elsaBossHealth;

    [SerializeField, Range(0f, 100f)] private float baseCriticalChance = 30f;
    [SerializeField, Min(1f)] private float baseCriticalMultiplier = 1.25f;

    [Header("Awakened Attack")]

    [SerializeField, Min(0)]
    private int awakenedDamage = 18;

    [SerializeField]
    private EnemySkillBase[] awakenedSkills;

    [SerializeField, Range(0f, 100f)]
    private float awakenedSkillChance = 70f;

    [SerializeField, Range(0f, 100f)]
    private float awakenedFreezeChance = 30f;

    [SerializeField, Min(0)]
    private int awakenedAlternateDamage = 0;

    [Header("Boss Runtime")]

    [SerializeField]
    private bool awakenedAttackApplied;
    private bool awakenedSkillUsedOnLastAction;

    // =========================================
    // PROPERTIES
    // =========================================

    public bool IsRanged => ranged;

    public bool HasAlternateSkill => alternateDamage > 0;

    public int AlternateDamage => Mathf.Max(0, alternateDamage);

    public int AlternateHits => Mathf.Max(1, alternateHits);

    public int AlternateTotalDamage => AlternateDamage * AlternateHits;

    public float AlternateFreezeChance => Mathf.Clamp(freezeChance, 0f, 100f);

    public string AlternateActionName
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(alternateActionName))
                return alternateActionName.Trim().ToUpperInvariant();
            if (name.IndexOf("wolf", System.StringComparison.OrdinalIgnoreCase) >= 0)
                return "GLACIER POUNCE";
            return ranged ? "FROST CANNON" : "ICE SPECIAL";
        }
    }

    public bool AlternateDash => alternateDash;

    public bool IsUsingAlternateSkill
    {
        get;
        private set;
    }

    public EnemySkillBase SelectedSkill => selectedSkill;

    // =========================================
    // AWAKE
    // =========================================

    protected override void Awake()
    {
        base.Awake();

        if (elsaBossHealth == null)
        {
            elsaBossHealth =
                GetComponent<ElsaBossHealth>();
        }

        awakenedAttackApplied = false;
    }

    // =========================================
    // ELSA AWAKENED ATTACK
    // =========================================

    private void UpdateBossPhase()
    {
        if (elsaBossHealth == null)
            return;

        if (!elsaBossHealth.IsAwakened)
            return;

        if (awakenedAttackApplied)
            return;

        awakenedAttackApplied = true;

        // Thay đổi sát thương.
        damage = awakenedDamage;

        // Thay đổi danh sách Skill.
        skills = awakenedSkills;

        // Thay đổi tỷ lệ sử dụng Skill.
        skillChance = awakenedSkillChance;

        // Thay đổi tỷ lệ đóng băng.
        freezeChance = awakenedFreezeChance;

        // Thay đổi Alternate Skill.
        alternateDamage = awakenedAlternateDamage;

        // Xóa Skill đã chọn ở Phase trước.
        selectedSkill = null;

        Debug.Log(
            $"[Elsa] Awakened Attack Activated!" +
            $" | Damage: {damage}" +
            $" | Skill Chance: {skillChance}%" +
            $" | Freeze Chance: {freezeChance}%"
        );
    }

    // =========================================
    // OLD ENEMY SECOND PHASE
    // =========================================

    public void EnableSecondPhase(EnemyHealth health)
    {
        // Elsa sử dụng hệ thống Phase riêng.
        if (elsaBossHealth != null)
            return;

        if (health == null || phaseHealth == health)
            return;

        if (phaseHealth != null)
        {
            phaseHealth.OnHealthChanged -=
                CheckSecondPhase;
        }

        phaseHealth = health;

        phaseHealth.OnHealthChanged +=
            CheckSecondPhase;

        CheckSecondPhase(health);
    }

    private void CheckSecondPhase(EnemyHealth health)
    {
        if (elsaBossHealth != null)
            return;

        if (secondPhase ||
            health.IsDead ||
            (long)health.CurrentHP * 2 > health.MaxHP)
        {
            return;
        }

        secondPhase = true;

        foreach (SpriteRenderer sprite in
            health.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sprite.color *=
                new Color(1f, 0.64f, 0.45f, 1f);
        }
    }

    // =========================================
    // RANDOM ACTION
    // =========================================

    public virtual bool RandomAction()
    {
        // Cập nhật chỉ số nếu Elsa đã thức tỉnh.
        UpdateBossPhase();

        selectedSkill = null;

        if (awakenedSkillUsedOnLastAction)
        {
            lastSelectedSkill = null;
            return true;
        }

        // Không có Skill thì kiểm tra Alternate.
        if (skills == null || skills.Length == 0)
        {
            bool useNormalAttack = alternateDamage <= 0 ||
                                   Random.value * 100f >= skillChance;
            if (useNormalAttack)
                lastSelectedSkill = null;
            return useNormalAttack;
        }

        float randomValue =
            Random.Range(0f, 100f);

        // True = Normal Attack.
        if (randomValue >= skillChance)
        {
            lastSelectedSkill = null;
            Debug.Log(
                $"{gameObject.name} chọn Normal Attack."
            );

            return true;
        }

        // Avoid repeating the same special when another authored skill is
        // available. A one-skill enemy keeps its original behavior.
        int validSkills = 0;
        int alternatives = 0;
        for (int i = 0; i < skills.Length; i++)
        {
            if (skills[i] == null)
                continue;

            validSkills++;
            if (skills[i] != lastSelectedSkill)
                alternatives++;
        }

        bool canAvoidRepeat = alternatives > 0;
        int eligibleCount = canAvoidRepeat ? alternatives : validSkills;
        int selectedOrdinal = Random.Range(0, eligibleCount);

        for (int i = 0; i < skills.Length; i++)
        {
            EnemySkillBase candidate = skills[i];
            if (candidate == null || (canAvoidRepeat && candidate == lastSelectedSkill))
                continue;

            if (selectedOrdinal-- == 0)
            {
                selectedSkill = candidate;
                break;
            }
        }

        if (selectedSkill == null)
            return true;

        Debug.Log(
            $"{gameObject.name} chọn Skill: " +
            selectedSkill.GetType().Name
        );

        lastSelectedSkill = selectedSkill;

        return false;
    }

    // =========================================
    // NORMAL ATTACK
    // =========================================

    public override void AttackWithoutTiming()
    {
        if (IsAttacking)
            return;

        UpdateBossPhase();

        phaseBurnRolled = false;
        awakenedSkillUsedOnLastAction = false;

        base.AttackWithoutTiming();
    }

    // =========================================
    // USE SELECTED SKILL
    // =========================================

    public virtual void UseSkill()
    {
        UpdateBossPhase();

        if (selectedSkill == null)
        {
            if (alternateDamage > 0 &&
                !IsUsingAlternateSkill)
            {
                StartCoroutine(AlternateSkill());
                awakenedSkillUsedOnLastAction = awakenedAttackApplied;

                return;
            }

            Debug.LogWarning(
                "EnemyAttack: Chưa chọn Skill!"
            );

            return;
        }

        EnemySkillBase skill = selectedSkill;

        selectedSkill = null;

        // Animator đã được cập nhật khi thức tỉnh.
        skill.Execute(
            cardEffectManager,
            animator
        );
        awakenedSkillUsedOnLastAction = awakenedAttackApplied;
    }

    // =========================================
    // ALTERNATE SKILL
    // =========================================

    // Copy only the animated wolf sprite, never an actor or its combat scripts.
    private IEnumerator ShadowBite()
    {
        var source = ArenaEffects.ActorSprite(this);
        var target = ArenaEffects.ActorSprite(FindFirstObjectByType<PlayerAnimationController>());
        if (source == null || target == null) yield break;
        var echo = new GameObject("Shadow Bite").AddComponent<SpriteRenderer>();
        float travel = Mathf.Max(0.05f, alternateHitDelay);
        Destroy(echo.gameObject, travel + 0.17f);
        echo.sortingLayerID = target.sortingLayerID;
        echo.sortingOrder = target.sortingOrder + 5;
        echo.transform.localScale = source.transform.lossyScale;
        echo.flipX = source.flipX;
        Vector3 origin = source.bounds.center + Vector3.up * source.bounds.extents.y;
        for (float t = 0; t < travel + 0.16f && echo && target && source; t += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(t / travel);
            echo.sprite = source.sprite;
            echo.color = new Color(0.26f, 0.08f, 0.48f, 0.85f * (1f - Mathf.Clamp01((t - travel) / 0.16f)));
            // Aim the muzzle at the torso instead of pushing the whole wolf through it.
            Vector3 bite = target.bounds.center;
            bite.x += Mathf.Sign(origin.x - bite.x) * echo.bounds.extents.x * 0.75f;
            echo.transform.position += Vector3.Lerp(origin, bite, progress * progress) - echo.bounds.center;
            yield return null;
        }
    }

    private IEnumerator AlternateSkill()
    {
        IsUsingAlternateSkill = true;

        phaseBurnRolled = false;

        bool useSkillTrigger = shadowBiteVfx == null && animator != null &&
            System.Array.Exists(animator.parameters,
                parameter => parameter.name == "Skill" && parameter.type == AnimatorControllerParameterType.Trigger);
        PlayAttackAnimation(alternateSound != null ? alternateSound : normalSound,
            useSkillTrigger ? "Skill" : attackTrigger);

        IceAttackVisual iceStyle = ranged ? IceAttackVisual.Cannon : IceAttackVisual.Blade;
        if (shadowBiteVfx != null)
        {
            ArenaEffects.PlayAttackPrefab(shadowBiteVfx, this, 1.25f, recipient: this);
            StartCoroutine(ShadowBite());
        }
        if (alternateProjectileVfx != null)
            ArenaEffects.PlayAttackPrefab(alternateProjectileVfx, this, 1.25f, alternateHitDelay, allowInIce: true);
        else if (alternateAreaVfx == null && alternateHitDelay >= 0.08f)
            ArenaEffects.IceStrike(this, null, alternateHitDelay, iceStyle);

        yield return new WaitForSeconds(
            alternateHitDelay
        );

        for (int hit = 0;
             hit < Mathf.Max(1, alternateHits);
             hit++)
        {
            if (cardEffectManager == null ||
                cardEffectManager.IsEnemyDefeated ||
                cardEffectManager.IsPlayerDefeated)
            {
                break;
            }

            if (alternateAreaVfx != null)
            {
                // One continuous effect, from the first strike to just after the last.
                if (hit == 0)
                    ArenaEffects.PlayAttackPrefab(alternateAreaVfx, this, 1.65f, allowInIce: true,
                        duration: (alternateHits - 1) * alternateHitInterval + 0.35f,
                        anchor: ArenaEffects.HitAnchor.Ground);
            }
            else
            {
                if (alternateProjectileVfx != null || hit > 0 || alternateHitDelay < 0.08f)
                    ArenaEffects.IceImpactAtTarget(iceStyle);
                ArenaEffects.PlayAttackPrefab(alternateImpactVfx, this, 1f);
            }
            DealDamage(alternateDamage);

            if (hit == 0)
            {
                TryApplyFreeze();
            }

            if (hit + 1 < alternateHits)
            {
                yield return new WaitForSeconds(
                    alternateHitInterval
                );
            }
        }

        IsUsingAlternateSkill = false;
    }

    // =========================================
    // NORMAL ATTACK FIRST HIT
    // =========================================

    protected override void OnNormalAttackFirstHit()
    {
        TryApplyFreeze();
    }

    // =========================================
    // DEAL DAMAGE
    // =========================================

    protected override void DealDamage(int finalDamage, bool critical = false)
    {
        if (elsaBossHealth != null)
        {
            DealElsaDamage(finalDamage, critical);
            return;
        }

        // Giữ Critical Damage của Enemy cũ.
        if (phaseHealth != null &&
            Random.value < 0.3f)
        {
            finalDamage = Mathf.RoundToInt(
                finalDamage * 1.25f
            );
        }

        base.DealDamage(finalDamage, critical);

        // Giữ Burn Phase 2 của Enemy cũ.
        if (!secondPhase ||
            phaseBurnRolled ||
            cardEffectManager == null ||
            cardEffectManager.IsPlayerDefeated)
        {
            return;
        }

        phaseBurnRolled = true;

        if (Random.value < 0.4f)
        {
            cardEffectManager
                .GetComponent<PlayerStatusController>()
                ?.ApplyBurn(4, 3);
        }
    }

    private void DealElsaDamage(int finalDamage, bool critical)
    {
        if (finalDamage <= 0 || cardEffectManager == null ||
            cardEffectManager.IsPlayerDefeated || cardEffectManager.IsEnemyDefeated)
        {
            return;
        }

        bool awakened = elsaBossHealth.IsAwakened;
        if (!awakened &&
            (baseCriticalChance >= 100f || Random.value * 100f < baseCriticalChance))
        {
            finalDamage = Mathf.RoundToInt(finalDamage * baseCriticalMultiplier);
            critical = true;
        }

        if (critical) GetComponent<CriticalStrikeSkill>()?.SpawnCriticalVFX();
        base.DealDamage(finalDamage, critical);

        if (!awakened || phaseBurnRolled || cardEffectManager.IsPlayerDefeated)
            return;

        phaseBurnRolled = true;
        if (Random.value < 0.3f)
        {
            int burnDamage = Mathf.CeilToInt(cardEffectManager.GetMaxPlayerHP() * 0.05f);
            cardEffectManager.GetComponent<PlayerStatusController>()?.ApplyBurn(burnDamage, 3);
        }
    }

    // =========================================
    // FREEZE EFFECT
    // =========================================

    private void TryApplyFreeze()
    {
        if (cardEffectManager == null ||
            cardEffectManager.IsPlayerDefeated)
        {
            return;
        }

        if (freezeChance <= 0)
            return;

        if (freezeChance >= 100f ||
            Random.value * 100f < freezeChance)
        {
            cardEffectManager
                .GetComponent<PlayerStatusController>()
                ?.ApplyFreeze(1);
        }
    }

    // =========================================
    // RESET
    // =========================================

    protected override void OnDisable()
    {
        base.OnDisable();

        IsUsingAlternateSkill = false;
        awakenedSkillUsedOnLastAction = false;
    }

    private void OnDestroy()
    {
        if (phaseHealth != null)
        {
            phaseHealth.OnHealthChanged -=
                CheckSecondPhase;
        }
    }
}
