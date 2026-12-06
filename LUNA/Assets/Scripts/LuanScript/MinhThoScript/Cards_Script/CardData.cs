using UnityEngine;
using UnityEngine.Serialization;
using System;
using System.Collections.Generic;

public static class OfficialCardCatalog
{
    public const int CardCount = 20;

    public static readonly string[] CardIds =
    {
        "fire_flame_slash", "fire_fireball", "fire_burning_magic", "fire_duo_slash",
        "water_stun_cleanse", "water_time_stop", "water_purification", "water_immunity",
        "wood_minor_heal", "wood_greater_heal", "wood_regeneration", "wood_immortality",
        "earth_binding", "earth_curse", "earth_rock_throw", "earth_stone_shield",
        "metal_summon_nala", "metal_summon_mephiles", "metal_summon_lisa", "metal_summon_kuriana"
    };

    private static readonly HashSet<string> IdSet =
        new HashSet<string>(CardIds, StringComparer.OrdinalIgnoreCase);

    public static bool Contains(string cardId)
    {
        return !string.IsNullOrWhiteSpace(cardId) && IdSet.Contains(cardId);
    }
}

// Append-only enums preserve serialized values from the original project.
public enum CardEffectType
{
    Damage = 0,
    Shield = 1,
    Heal = 2,
    Poison = 3,
    FocusTiming = 4,
    DoubleHit = 5,
    ChaosDraw = 6,
    ApplyStatus = 7,
    DrawCard = 8,
    Cleanse = 9,
    LegacyChaos = 10,
    TimeStop = 11,
    Regeneration = 12,
    Immortality = 13,
    EarthBinding = 14,
    HealthReduction = 15,
    SummonNala = 16,
    SummonMephiles = 17,
    SummonLisa = 18,
    SummonKuriana = 19,
    Immunity = 20,
    ProjectileDamage = 21
}

public enum StatusEffectType
{
    None = 0,
    Poison = 1,
    Break = 2,
    Burn = 3,
    Weak = 4,
    Stun = 5,
    Freeze = 6,
    Root = 7,
    SkillLock = 8,
    TimeStop = 9,
    Immunity = 10,
    Regeneration = 11,
    Immortality = 12,
    Revive = 13,
    Shield = 14
}

public enum StatusStackRule
{
    RefreshDuration,
    AddDuration,
    ReplaceIfStronger,
    StackIntensity
}

public enum CardTargetType
{
    Self,
    SingleEnemy,
    AllEnemies,
    Ally,
    Battlefield
}

public enum ImmunityScope
{
    NegativeStatuses,
    Damage,
    AllHostileEffects
}

public enum CardRarity
{
    Common,
    Rare,
    Epic,
    Legendary
}

public enum Quantity
{
    NotSet = 0,
    Max1 = 1,
    Max2 = 2,
    Max3 = 3,
    Max4 = 4,
    Max5 = 5
}

public enum PurchaseType
{
    Money,
    Gem,
    MoneyAndGem
}

[CreateAssetMenu(fileName = "CardData_New", menuName = "Chaos Card/Card Data")]
public class CardData : ScriptableObject
{
    public enum VFXTarget
    {
        Player,
        Enemy
    }

    public enum VFXDurationType
    {
        Timed,
        UntilShieldBroken
    }

    [Header("Thông tin cơ bản")]
    public string cardID;
    public string cardName;
    public CardType cardType;
    public CardRarity rarity;
    public int cost;

    [Header("Ngũ hành & cấp độ")]
    [Tooltip("None = thẻ không thuộc hệ nào.")]
    public CardElement element = CardElement.None;

    [FormerlySerializedAs("tier")]
    [Range(1, 4)]
    [Tooltip("Cấp độ thẻ từ 1 đến 4.")]
    public int level = 1;

    [Header("Hiển thị")]
    [TextArea(2, 5)]
    public string description;
    public Sprite artwork;
    public Sprite typeIcon;

    [Header("Hiệu ứng chính")]
    public CardEffectType effectType;
    public CardTargetType targetType = CardTargetType.SingleEnemy;
    [Min(0)] public int baseDamage;
    [Min(1)] public int hitCount = 1;
    [Min(0)] public int shieldValue;
    [Min(0)] public int healValue;
    [Range(0f, 1f)] public float healPercentage;
    [Min(0)] public int healthReduction;

    [Header("Trạng thái")]
    public StatusEffectType statusEffect;
    [Min(0)] public int statusDuration;
    [Min(0)] public int statusDamagePerTurn;
    [Range(0f, 100f)] public float effectChance = 100f;
    public StatusStackRule stackRule = StatusStackRule.RefreshDuration;
    public ImmunityScope immunityScope = ImmunityScope.NegativeStatuses;
    public Sprite statusIcon;

    [Header("Tương thích dữ liệu cũ")]
    public int baseValue;
    [Tooltip("ChaosDraw/DrawCard: số bài rút. Dữ liệu DoubleHit cũ: số hit.")]
    public int extraValue;

    [Header("Animation / Projectile / Audio")]
    public AnimationClip animationClip;
    public string animationTrigger;
    public GameObject projectilePrefab;
    public AudioClip audioClip;
    public Vector3 spawnOffset;

    [Header("Luật sử dụng")]
    [Tooltip("Thẻ bị loại khỏi trận sau khi dùng, không vào discard/draw pile.")]
    public bool oneTimeUse;

    [Header("Skill VFX")]
    public GameObject vfxPrefab;
    public VFXTarget vfxTarget = VFXTarget.Enemy;
    public VFXDurationType vfxDurationType = VFXDurationType.Timed;
    public Vector3 vfxOffset = new Vector3(0f, 1f, 0f);
    public Vector3 vfxScale = Vector3.one;
    [Min(0.1f)] public float vfxLifetime = 1.5f;
    [Min(1)] public int vfxRepeatCount = 1;
    [Min(0f)] public float vfxRepeatDelay = 0.2f;

    [Header("Purchase")]
    public PurchaseType purchaseType;
    [Min(0)] public int moneyCost;
    [Min(0)] public int gemCost;

    [Header("Inventory - Giới hạn sở hữu")]
    [FormerlySerializedAs("maxQuantity")]
    public Quantity quantityLimit = Quantity.Max3;
    public int maxQuantity => (int)quantityLimit;

    [Header("Visual")]
    public Sprite cardSprite;

    public bool IsOfficialCard => OfficialCardCatalog.Contains(cardID);
    public bool IsOneTimeBattleCard => oneTimeUse || element == CardElement.Metal;
    public int EffectiveHitCount => Mathf.Max(1, hitCount > 1 ? hitCount : extraValue);

    private void OnValidate()
    {
        level = Mathf.Clamp(level, 1, 4);
        cost = Mathf.Clamp(cost <= 0 ? level : cost, 0, 99);
        hitCount = Mathf.Max(1, hitCount);
        statusDuration = Mathf.Max(0, statusDuration);
        statusDamagePerTurn = Mathf.Max(0, statusDamagePerTurn);
        effectChance = Mathf.Clamp(effectChance, 0f, 100f);
        healPercentage = Mathf.Clamp01(healPercentage);
        vfxLifetime = Mathf.Max(0.1f, vfxLifetime);
        vfxRepeatCount = Mathf.Max(1, vfxRepeatCount);
        vfxRepeatDelay = Mathf.Max(0f, vfxRepeatDelay);

        if (element == CardElement.Metal)
        {
            level = 4;
            oneTimeUse = true;
        }

        if (vfxDurationType == VFXDurationType.UntilShieldBroken)
            vfxTarget = VFXTarget.Player;
    }

    [ContextMenu("TEST - Log Card Info")]
    private void TestLogCardInfo()
    {
        Debug.Log($"{cardName} | ID: {cardID} | {element} L{level} | {effectType} | " +
                  $"Damage {baseDamage} x{EffectiveHitCount} | Status {statusEffect} ({statusDuration}) | " +
                  $"One-time: {IsOneTimeBattleCard}", this);
    }
}
