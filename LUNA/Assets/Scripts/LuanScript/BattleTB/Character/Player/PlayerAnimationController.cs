
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [Header("Animator")]
    [SerializeField] private Animator animator;
    [SerializeField] private SpriteRenderer[] skinRenderers;

    [Header("Animation Triggers")]
    [SerializeField] private string attackTrigger = "Attack";
    [SerializeField] private string hurtTrigger = "Hurt";
    [SerializeField] private string deathTrigger = "Death";

    private bool isDead = false;

    public bool IsDead => isDead;

    private void Awake()
    {
        if (animator == null)
        {
            animator = GetComponentInChildren<Animator>(true);
        }
        ApplyEquippedSkin();
    }

    private void ApplyEquippedSkin()
    {
        _SaveData save = _SaveSystem.Load();
        PlayerSkinOption skin = PlayerSkinCatalog.Get(save.equippedSkinId);
        if (skin.Id == PlayerSkinCatalog.DefaultId || !PlayerSkinCatalog.Owns(save, skin)) return;
        if (skin.ControllerResource != null && animator != null)
        {
            var controller = Resources.Load<AnimatorOverrideController>(skin.ControllerResource);
            if (controller != null && controller.runtimeAnimatorController == animator.runtimeAnimatorController)
                animator.runtimeAnimatorController = controller;
        }
        if (skinRenderers == null || skinRenderers.Length == 0)
            skinRenderers = animator != null ? animator.GetComponentsInChildren<SpriteRenderer>(true)
                : GetComponentsInChildren<SpriteRenderer>(true);
        foreach (SpriteRenderer sprite in skinRenderers)
            if (sprite != null) sprite.color *= skin.Tint;
    }

    // =====================================
    // ATTACK ANIMATION
    // =====================================

    public void PlayAttack()
    {
        if (animator == null || isDead)
            return;

        animator.SetTrigger(attackTrigger);

        Debug.Log("Player: Attack Animation");
    }

    // =====================================
    // HURT ANIMATION
    // =====================================

    public void PlayHurt()
    {
        if (animator == null || isDead)
            return;

        animator.SetTrigger(hurtTrigger);

        Debug.Log("Player: Hurt Animation");
    }

    // =====================================
    // DEATH ANIMATION
    // =====================================

    public void PlayDeath()
    {
        if (animator == null || isDead)
            return;

        isDead = true;

        animator.ResetTrigger(attackTrigger);
        animator.ResetTrigger(hurtTrigger);

        animator.SetTrigger(deathTrigger);

        Debug.Log("Player: Death Animation");
    }
}

public readonly struct PlayerSkinOption
{
    public readonly string Id;
    public readonly string Name;
    public readonly Color Tint;
    public readonly int MinimumLevel;
    public readonly int Price;
    public readonly string ControllerResource;

    public PlayerSkinOption(string id, string name, Color tint, int minimumLevel, int price, string controllerResource = null)
    {
        Id = id;
        Name = name;
        Tint = tint;
        MinimumLevel = minimumLevel;
        Price = price;
        ControllerResource = controllerResource;
    }
}

public static class PlayerSkinCatalog
{
    public const string DefaultId = "origin";
    public static readonly System.Collections.Generic.IReadOnlyList<PlayerSkinOption> Skins =
        System.Array.AsReadOnly(new[]
        {
            new PlayerSkinOption(DefaultId, "Origin", Color.white, 1, 0),
            new PlayerSkinOption("glacier", "Glacier", new Color32(133, 210, 255, 255), 2, 150),
            new PlayerSkinOption("ember", "Ember", new Color32(255, 151, 116, 255), 3, 250),
            new PlayerSkinOption("astral", "Astral", new Color32(210, 148, 255, 255), 5, 650),
            new PlayerSkinOption("warrior", "Warrior", Color.white, 3, 350, "Warrior"),
            new PlayerSkinOption("pyromancer", "Pyromancer", Color.white, 2, 300, "Pyromancer"),
            new PlayerSkinOption("dragon", "Frost Dragon", Color.white, 5, 750, "Dragon")
        });

    public static PlayerSkinOption Get(string id)
    {
        foreach (PlayerSkinOption skin in Skins)
            if (skin.Id == id) return skin;
        return Skins[0];
    }

    public static bool Owns(_SaveData save, PlayerSkinOption skin) =>
        skin.Id == DefaultId || (save.ownedSkinIds != null && save.ownedSkinIds.Contains(skin.Id));

    public static bool TryPurchaseOrEquip(PlayerSkinOption skin, out string message)
    {
        if (skin.ControllerResource != null &&
            Resources.Load<AnimatorOverrideController>(skin.ControllerResource) == null)
        {
            message = "This appearance is unavailable.";
            return false;
        }
        _SaveData save = _SaveSystem.Load();
        if (!Owns(save, skin))
        {
            if (save.playerLevel < skin.MinimumLevel)
            {
                message = $"Requires level {skin.MinimumLevel}.";
                return false;
            }
            if (save.coin < skin.Price)
            {
                message = $"Requires {skin.Price} Coin.";
                return false;
            }
            save.coin -= skin.Price;
            if (save.ownedSkinIds == null)
                save.ownedSkinIds = new System.Collections.Generic.List<string>();
            save.ownedSkinIds.Add(skin.Id);
        }
        save.equippedSkinId = skin.Id;
        _SaveSystem.Save();
        message = $"{skin.Name} equipped.";
        return true;
    }
}
