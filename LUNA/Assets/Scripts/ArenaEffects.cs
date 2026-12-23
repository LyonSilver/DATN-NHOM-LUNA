using System.Collections;
using TMPro;
using UnityEngine;

public enum IceAttackVisual { Blade, Bolt, Breath, Cannon }

public sealed class ArenaEffects : MonoBehaviour
{
    private const int AmbientCount = 28;
    private const int SparkCount = 60;
    private static readonly Color[] StageColors =
    {
        new Color32(220, 254, 131, 255), new Color32(182, 140, 255, 255),
        new Color32(255, 205, 132, 255), new Color32(222, 247, 255, 255),
        new Color32(113, 231, 255, 255), new Color32(172, 153, 255, 255)
    };
    private readonly System.Random random = new System.Random();
    private readonly Spark[] sparks = new Spark[SparkCount];
    private readonly SpriteRenderer[] motes = new SpriteRenderer[AmbientCount];
    private readonly Vector4[] paths = new Vector4[AmbientCount];
    private Sprite softLight;
    private Sprite intentPanelSprite;
    private Texture2D texture;
    private Texture2D intentPanelTexture;
    private Camera arenaCamera;
    private Transform effectsRoot;
    private Vector3 cameraCenter;
    private float arenaHeight;
    private float age;
    private Vector2 driftOffset;
    private int theme;
    private int nextSpark;
    private float intensity = 1f;
    private float targetIntensity = 1f;
    private bool awakened;
    private SpriteRenderer intentActor;
    private TextMeshPro intentLabel;
    private SpriteRenderer intentBackdrop;
    private Color intentColor;
    private GameObject intentCue;

    private struct Spark
    {
        public SpriteRenderer Renderer;
        public Vector3 Origin;
        public Vector2 Velocity;
        public Color Tint;
        public float Age;
        public float Life;
        public float Size;
        public float Stretch;
    }

    public static void Attach(RoundManager battle, int stageOrder)
    {
        Camera camera = Camera.main;
        if (camera == null || !camera.orthographic || stageOrder < 1 || stageOrder > StageColors.Length) return;
        var effects = battle.gameObject.AddComponent<ArenaEffects>();
        effects.Build(camera, stageOrder - 1);
    }

    public static Color ElementColor(CardElement element) => element switch
    {
        CardElement.Fire => new Color32(255, 153, 75, 255),
        CardElement.Water => new Color32(112, 218, 255, 255),
        CardElement.Wood => new Color32(145, 251, 159, 255),
        CardElement.Earth => new Color32(240, 183, 109, 255),
        _ => new Color32(255, 223, 142, 255)
    };

    public static bool IsIceArenaActive
    {
        get
        {
            var arena = FindFirstObjectByType<ArenaEffects>();
            return arena != null && arena.theme >= 3;
        }
    }

    public static bool HasEnemyIntentPreview
    {
        get
        {
            var arena = FindFirstObjectByType<ArenaEffects>();
            return arena != null && arena.intentLabel != null &&
                   arena.intentLabel.gameObject.activeInHierarchy &&
                   !string.IsNullOrWhiteSpace(arena.intentLabel.text);
        }
    }

    public static string EnemyIntentPreviewText
    {
        get
        {
            var arena = FindFirstObjectByType<ArenaEffects>();
            return arena != null && arena.intentLabel != null &&
                   arena.intentLabel.gameObject.activeInHierarchy
                ? arena.intentLabel.text
                : string.Empty;
        }
    }

    public static void Burst(Component actor, Color color, bool charge = false)
    {
        if (actor == null) return;
        var effects = FindFirstObjectByType<ArenaEffects>();
        if (effects == null) return;
        var enemy = actor as EnemyHealth;
        var targetPoint = enemy != null ? enemy.ActiveTargetPoint : null;
        var sprite = targetPoint != null ? targetPoint.BodySprite : ActorSprite(actor);
        if (sprite == null) return;
        effects.Emit(sprite, color, charge, targetPoint != null ? targetPoint.Position : (Vector3?)null);
    }

    internal static SpriteRenderer ActorSprite(Component actor)
    {
        if (actor == null) return null;
        foreach (var sprite in actor.GetComponentsInChildren<SpriteRenderer>())
            if (sprite.enabled && sprite.sprite != null) return sprite;
        return actor.GetComponentInParent<SpriteRenderer>();
    }

    internal static Vector3 ActorCenter(Component actor)
    {
        var sprite = ActorSprite(actor);
        return sprite != null ? sprite.bounds.center : actor != null ? actor.transform.position : Vector3.zero;
    }

    internal static void SortAboveActor(GameObject effect, SpriteRenderer actor, int offset = 6)
    {
        if (effect == null || actor == null) return;
        int actorLayer = SortingLayer.GetLayerValueFromID(actor.sortingLayerID);
        foreach (var renderer in effect.GetComponentsInChildren<Renderer>(true))
        {
            int layer = SortingLayer.GetLayerValueFromID(renderer.sortingLayerID);
            if (layer < actorLayer)
            {
                renderer.sortingLayerID = actor.sortingLayerID;
                renderer.sortingOrder = actor.sortingOrder + offset;
            }
            else if (renderer.sortingLayerID == actor.sortingLayerID)
                renderer.sortingOrder = Mathf.Max(renderer.sortingOrder, actor.sortingOrder + offset);
        }
    }

    internal enum HitAnchor { Center, Ground, Contact }

    internal static void PlayAttackPrefab(GameObject prefab, MonoBehaviour attacker, float scale,
        float travelTime = 0f, Component recipient = null, bool allowInIce = false,
        float duration = 0f, HitAnchor anchor = HitAnchor.Center)
    {
        if (prefab == null || attacker == null || (!allowInIce && IsIceArenaActive)) return;
        var target = ActorSprite(recipient != null ? recipient : FindFirstObjectByType<PlayerAnimationController>());
        var source = ActorSprite(attacker);
        if (target == null || source == null) return;
        attacker.StartCoroutine(PlayAttackPrefab(prefab, source, target, scale, travelTime, duration, anchor));
    }

    private static IEnumerator PlayAttackPrefab(GameObject prefab, SpriteRenderer source, SpriteRenderer target,
        float scale, float travelTime, float duration, HitAnchor anchor)
    {
        Vector3 impact = target.bounds.center;
        Vector3 origin = source.bounds.center;
        if (anchor == HitAnchor.Ground)
        {
            // The wind and icicle clips both use a bottom pivot.
            impact.y -= target.bounds.extents.y * 0.85f;
            impact.x += Mathf.Sign(origin.x - impact.x) * target.bounds.extents.x * 0.22f;
        }
        else if (anchor == HitAnchor.Contact)
        {
            impact.x = (origin.x + impact.x) * 0.5f;
            impact.y = Mathf.Min(origin.y, impact.y);
        }
        Vector3 direction = impact - origin;
        Quaternion rotation = travelTime > 0f
            ? Quaternion.Euler(0f, 0f, Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg) * prefab.transform.rotation
            : prefab.transform.rotation;
        GameObject visual = Instantiate(prefab, travelTime > 0f ? origin : impact, rotation);
        visual.transform.localScale *= scale;
        SortAboveActor(visual, target);
        foreach (var sprite in visual.GetComponentsInChildren<SpriteRenderer>())
        {
            if (travelTime <= 0f && direction.x < 0f) sprite.flipX = !sprite.flipX;
        }

        var animator = visual.GetComponent<Animator>();
        var clips = animator != null ? animator.runtimeAnimatorController?.animationClips : null;
        float length = clips != null && clips.Length > 0 ? Mathf.Max(0.1f, clips[0].length) : 1f;
        if (duration > 0f && animator != null)
            animator.speed = length / duration;
        Destroy(visual, travelTime > 0f ? travelTime : duration > 0f ? duration : length);

        for (float elapsed = 0f; elapsed < travelTime && visual != null && target != null; elapsed += Time.deltaTime)
        {
            visual.transform.position = Vector3.Lerp(origin, target.bounds.center, elapsed / travelTime);
            yield return null;
        }
    }

    public static bool TelegraphIceAttack(EnemyAttack enemy, EnemySkillBase skill, bool normal)
    {
        var arena = FindFirstObjectByType<ArenaEffects>();
        if (arena == null || arena.theme < 3) return false;
        var sprite = ActorSprite(enemy);
        if (sprite == null) return false;
        Color tint = normal ? new Color32(177, 229, 255, 255) : new Color32(128, 248, 238, 255);
        // Reuse the camera-clamped intent banner for the action wind-up.
        // A free-floating label above large enemies can leave the Game View
        // during their dash, hiding the only cue that the enemy is attacking.
        ShowEnemyIntent(enemy, skill, normal);
        arena.Emit(sprite, tint, true);
        return true;
    }

    public static void ShowEnemyIntent(EnemyAttack enemy, EnemySkillBase skill, bool normal)
    {
        var arena = FindFirstObjectByType<ArenaEffects>();
        if (arena == null)
        {
            Debug.LogWarning("[ArenaEffects] Intent preview skipped: arena effects have not been attached yet.");
            return;
        }
        if (arena.theme < 3)
            return;
        var sprite = ActorSprite(enemy);
        if (sprite == null)
        {
            Debug.LogWarning($"[ArenaEffects] Intent preview skipped: {enemy.name} has no visible sprite renderer.");
            return;
        }

        arena.ClearIntentCue();
        arena.intentActor = sprite;

        string title;
        string detail;
        Color tint;
        if (normal)
        {
            title = enemy.IsRanged ? "FROST SHOT" : "ICE STRIKE";
            detail = $"{enemy.GetDamage()} DMG" + (enemy.HitCount > 1 ? $"  •  {enemy.HitCount} HITS" : "");
            tint = new Color32(177, 229, 255, 255);
        }
        else if (skill is FreezeBreathSkill breath)
        {
            title = "FREEZE BREATH";
            detail = $"{breath.Damage} DMG  •  FREEZE {breath.FreezeDuration}T";
            tint = new Color32(114, 247, 255, 255);
        }
        else if (skill is ArrowRainSkill arrows)
        {
            title = "FROST ARROW RAIN";
            detail = $"{arrows.HitCount} HITS  •  {arrows.TotalDamage} DMG";
            tint = new Color32(137, 218, 255, 255);
        }
        else if (skill is CriticalStrikeSkill critical)
        {
            title = "FROST CRITICAL";
            detail = $"{critical.HitCount} HITS  •  UP TO {critical.TotalDamage} DMG";
            tint = new Color32(177, 178, 255, 255);
        }
        else if (skill == null && enemy.HasAlternateSkill)
        {
            title = enemy.AlternateActionName;
            detail = $"{enemy.AlternateTotalDamage} DMG" +
                (enemy.AlternateHits > 1 ? $"  •  {enemy.AlternateHits} HITS" : "") +
                (enemy.AlternateFreezeChance > 0f ? $"  •  {enemy.AlternateFreezeChance:0}% FREEZE" : "");
            tint = enemy.IsRanged
                ? new Color32(82, 224, 255, 255)
                : new Color32(168, 218, 255, 255);
        }
        else
        {
            title = skill != null ? skill.name.Replace("Skill", "").ToUpperInvariant() : "ICE SPECIAL";
            detail = "ENEMY ACTION";
            tint = new Color32(128, 248, 238, 255);
        }

        var banner = new GameObject("Ice Enemy Intent Preview");
        banner.transform.SetParent(arena.effectsRoot, false);
        arena.intentCue = banner;
        arena.intentBackdrop = banner.AddComponent<SpriteRenderer>();
        arena.intentBackdrop.sprite = arena.intentPanelSprite;
        arena.intentBackdrop.color = Color.white;
        arena.intentBackdrop.sortingLayerID = sprite.sortingLayerID;
        arena.intentBackdrop.sortingOrder = sprite.sortingOrder + 18;
        banner.transform.localScale = new Vector3(1.4f, 1.04f, 1f);

        var textObject = new GameObject("Intent Text");
        textObject.transform.SetParent(banner.transform, false);
        textObject.transform.localScale = new Vector3(
            1f / banner.transform.localScale.x,
            1f / banner.transform.localScale.y,
            1f);
        arena.intentLabel = textObject.AddComponent<TextMeshPro>();
        string[] detailParts = detail.Split('•');
        for (int i = 0; i < detailParts.Length; i++)
            detailParts[i] = LunaLocalization.Translate(detailParts[i].Trim());
        arena.intentLabel.text = $"{LunaLocalization.Translate(title)}\n{string.Join("  •  ", detailParts)}";
        arena.intentLabel.fontSize = 4.2f;
        arena.intentLabel.enableAutoSizing = true;
        arena.intentLabel.fontSizeMin = 2.4f;
        arena.intentLabel.fontSizeMax = 4.2f;
        arena.intentLabel.fontStyle = FontStyles.Bold;
        arena.intentLabel.alignment = TextAlignmentOptions.Center;
        arena.intentLabel.color = tint;
        arena.intentColor = tint;
        arena.intentLabel.outlineColor = new Color32(5, 14, 31, 255);
        arena.intentLabel.outlineWidth = 0.28f;
        arena.intentLabel.textWrappingMode = TextWrappingModes.NoWrap;
        arena.intentLabel.rectTransform.sizeDelta = new Vector2(5.3f, 0.9f);
        arena.intentLabel.renderer.sortingLayerID = sprite.sortingLayerID;
        arena.intentLabel.renderer.sortingOrder = sprite.sortingOrder + 19;
        arena.UpdateIntentPosition(sprite);
    }

    public static void ClearEnemyIntent()
    {
        FindFirstObjectByType<ArenaEffects>()?.ClearIntentCue();
    }

    private void ClearIntentCue()
    {
        intentActor = null;
        intentLabel = null;
        intentBackdrop = null;
        if (intentCue != null)
        {
            Destroy(intentCue);
            intentCue = null;
        }
    }

    private void UpdateIntentPosition(SpriteRenderer actor)
    {
        if (actor == null || intentBackdrop == null || arenaCamera == null) return;

        Vector3 position = actor.bounds.center + Vector3.up * (actor.bounds.extents.y + 0.92f);
        Vector3 viewport = arenaCamera.WorldToViewportPoint(position);
        // Place the intent in the upper corner opposite the round HUD. Keeping
        // the banner away from the center prevents it colliding with ROUND/PHASE
        // labels while the enemy can still be tracked directly below it.
        viewport.x = viewport.x >= 0.5f ? 0.73f : 0.27f;
        // Keep action text in the upper playfield so large bosses cannot hide
        // behind it; this band stays below the round/phase HUD.
        viewport.y = Mathf.Clamp(viewport.y, 0.72f, 0.79f);
        float depth = Mathf.Max(0.01f, position.z - arenaCamera.transform.position.z);
        intentBackdrop.transform.position = arenaCamera.ViewportToWorldPoint(
            new Vector3(viewport.x, viewport.y, depth));
    }

    public static bool IceStrike(Component attacker, Transform target, float travelTime,
        IceAttackVisual style, bool freezeImpact = false)
    {
        var arena = FindFirstObjectByType<ArenaEffects>();
        if (arena == null || arena.theme < 3) return false;
        var source = ActorSprite(attacker);
        var player = ActorSprite(target != null ? target : FindFirstObjectByType<PlayerAnimationController>()?.transform);
        if (source == null || player == null) return false;
        arena.StartCoroutine(arena.FrostTrail(source, player, Mathf.Max(0.08f, travelTime), style, freezeImpact));
        return true;
    }

    internal static void IceImpactAtTarget(IceAttackVisual style)
    {
        var arena = FindFirstObjectByType<ArenaEffects>();
        if (arena == null || arena.theme < 3) return;
        var target = ActorSprite(FindFirstObjectByType<PlayerAnimationController>());
        if (target == null) return;
        Color tint = style == IceAttackVisual.Cannon ? new Color32(82, 224, 255, 255)
            : arena.awakened ? new Color32(172, 178, 255, 255) : new Color32(164, 239, 255, 255);
        arena.StartCoroutine(arena.IceImpactBurst(target, tint, style, false));
    }

    private IEnumerator FrostTrail(SpriteRenderer source, SpriteRenderer target, float travelTime,
        IceAttackVisual style, bool freezeImpact)
    {
        bool blade = style == IceAttackVisual.Blade;
        bool breath = style == IceAttackVisual.Breath;
        bool cannon = style == IceAttackVisual.Cannon;
        int count = blade ? 8 : breath ? 16 : cannon ? 12 : 7;
        Color tint = cannon ? new Color32(82, 224, 255, 255)
            : awakened ? new Color32(172, 178, 255, 255) : new Color32(164, 239, 255, 255);
        var streaks = new SpriteRenderer[count];
        for (int i = 0; i < count; i++)
        {
            streaks[i] = MakeSprite("Ice Attack Trail");
            streaks[i].sortingLayerID = target.sortingLayerID;
            streaks[i].sortingOrder = target.sortingOrder + 4;
        }
        Vector3 origin = source.bounds.center + Vector3.up * source.bounds.extents.y * 0.18f;
        Vector3 impact = target.bounds.center;
        Vector3 axis = (impact - origin).normalized;
        Vector3 across = new Vector3(-axis.y, axis.x, 0);
        float heading = Mathf.Atan2(axis.y, axis.x) * Mathf.Rad2Deg;
        if (blade) origin = impact - axis * 1.5f + across * 0.85f;

        for (float elapsed = 0f; elapsed < travelTime && target != null && source != null; elapsed += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(elapsed / travelTime);
            for (int i = 0; i < count; i++)
            {
                float fraction = i / (float)(count - 1);
                float head = Mathf.Clamp01(progress - fraction * (breath ? 0.40f : 0.30f));
                float spread = breath ? Mathf.Sin(i * 4.2f) * head * 1.5f : 0f;
                Vector3 location = Vector3.Lerp(origin, impact, head) + across *
                    (spread + (blade ? Mathf.Sin(head * Mathf.PI) * 0.7f : 0f));
                float width = breath ? Mathf.Lerp(0.45f, 1.05f, head) : cannon ? 0.62f : 0.35f;
                streaks[i].transform.SetPositionAndRotation(location, Quaternion.Euler(0, 0, heading + (blade ? 35f : 0f)));
                streaks[i].transform.localScale = new Vector3(width * (breath ? 2.4f : 3.8f), width, 1);
                Color color = Color.Lerp(Color.white, tint, fraction);
                color.a = (1f - fraction * 0.67f) * Mathf.Clamp01(progress * 7f);
                streaks[i].color = color;
            }
            yield return null;
        }

        foreach (var streak in streaks)
            if (streak != null) Destroy(streak.gameObject);
        if (source != null && target != null)
            StartCoroutine(IceImpactBurst(target, tint, style, freezeImpact));
    }

    private IEnumerator IceImpactBurst(SpriteRenderer target, Color tint, IceAttackVisual style, bool freeze)
    {
        if (target == null) yield break;

        float unit = Mathf.Clamp(target.bounds.size.y, 0.8f, 5.5f);
        int shardCount = freeze ? 10 : style == IceAttackVisual.Cannon ? 7 : 5;
        var flash = MakeSprite(freeze ? "Freeze Impact Flash" : "Ice Impact Flash");
        flash.sortingLayerID = target.sortingLayerID;
        flash.sortingOrder = target.sortingOrder + 7;
        flash.transform.position = target.bounds.center;
        flash.color = freeze ? new Color32(190, 252, 255, 225) : new Color(tint.r, tint.g, tint.b, 0.82f);

        var shards = new SpriteRenderer[shardCount];
        var origins = new Vector3[shardCount];
        var directions = new Vector2[shardCount];
        for (int i = 0; i < shardCount; i++)
        {
            shards[i] = MakeSprite(freeze ? "Freeze Crystal Shard" : "Ice Impact Shard");
            shards[i].sortingLayerID = target.sortingLayerID;
            shards[i].sortingOrder = target.sortingOrder + 8;
            float angle = Mathf.PI * 2f * i / shardCount + (float)random.NextDouble() * 0.22f;
            directions[i] = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            origins[i] = target.bounds.center + (Vector3)(directions[i] * unit * 0.13f);
            shards[i].transform.position = origins[i];
            shards[i].transform.rotation = Quaternion.Euler(0, 0, angle * Mathf.Rad2Deg);
            shards[i].transform.localScale = new Vector3(unit * 0.28f, unit * 0.055f, 1f);
            shards[i].color = Color.Lerp(Color.white, tint, 0.35f);
        }

        Emit(target, freeze ? new Color32(151, 245, 255, 255) : tint, true);
        const float duration = 0.34f;
        for (float elapsed = 0f; elapsed < duration && target != null; elapsed += Time.deltaTime)
        {
            float progress = Mathf.Clamp01(elapsed / duration);
            flash.transform.position = target.bounds.center;
            float pulse = Mathf.Sin(progress * Mathf.PI);
            flash.transform.localScale = Vector3.one * unit * (0.34f + pulse * (freeze ? 1.05f : 0.72f));
            Color flashColor = freeze ? new Color32(176, 248, 255, 255) : tint;
            flashColor.a = (1f - progress) * 0.72f;
            flash.color = flashColor;
            for (int i = 0; i < shardCount; i++)
            {
                if (shards[i] == null) continue;
                shards[i].transform.position = origins[i] + (Vector3)(directions[i] * unit * progress * (freeze ? 0.92f : 0.68f))
                    + Vector3.up * (Mathf.Sin(progress * Mathf.PI) * unit * 0.28f);
                Vector3 scale = shards[i].transform.localScale;
                scale.y = unit * Mathf.Lerp(0.055f, 0.012f, progress);
                shards[i].transform.localScale = scale;
                Color shardColor = Color.Lerp(Color.white, tint, progress * 0.7f);
                shardColor.a = 1f - progress;
                shards[i].color = shardColor;
            }
            yield return null;
        }

        if (flash != null) Destroy(flash.gameObject);
        foreach (var shard in shards)
            if (shard != null) Destroy(shard.gameObject);
    }

    public void AdvanceRound()
    {
        targetIntensity = 1.25f;
    }

    public static void Awaken(Component boss)
    {
        var effects = FindFirstObjectByType<ArenaEffects>();
        if (effects == null || effects.theme != 5) return;
        effects.awakened = true;
        effects.targetIntensity = 1.85f;
        Burst(boss, new Color32(119, 236, 255, 255), charge: true);
    }

    private void Build(Camera camera, int stageTheme)
    {
        arenaCamera = camera;
        cameraCenter = camera.transform.position;
        cameraCenter.z = 0;
        arenaHeight = camera.orthographicSize * 2f;
        theme = stageTheme;
        var root = new GameObject("Arena Effects Root");
        effectsRoot = root.transform;
        effectsRoot.SetPositionAndRotation(Vector3.zero, Quaternion.identity);
        const int size = 32;
        texture = new Texture2D(size, size, TextureFormat.RGBA32, false);
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.filterMode = FilterMode.Bilinear;
        var pixels = new Color32[size * size];
        for (int y = 0; y < size; y++)
        for (int x = 0; x < size; x++)
        {
            float radius = new Vector2((x + 0.5f) / size - 0.5f, (y + 0.5f) / size - 0.5f).magnitude * 2;
            float falloff = Mathf.Clamp01(1f - radius);
            pixels[y * size + x] = new Color32(255, 255, 255, (byte)(255 * falloff * falloff));
        }
        texture.SetPixels32(pixels);
        texture.Apply(false, true);
        softLight = Sprite.Create(texture, new Rect(0, 0, size, size), Vector2.one * 0.5f, size);

        const int panelWidth = 128;
        const int panelHeight = 32;
        const int cornerRadius = 8;
        intentPanelTexture = new Texture2D(panelWidth, panelHeight, TextureFormat.RGBA32, false);
        intentPanelTexture.wrapMode = TextureWrapMode.Clamp;
        intentPanelTexture.filterMode = FilterMode.Bilinear;
        var panelPixels = new Color32[panelWidth * panelHeight];
        for (int y = 0; y < panelHeight; y++)
        for (int x = 0; x < panelWidth; x++)
        {
            int dx = x < cornerRadius ? cornerRadius - x
                : x >= panelWidth - cornerRadius ? x - (panelWidth - cornerRadius - 1) : 0;
            int dy = y < cornerRadius ? cornerRadius - y
                : y >= panelHeight - cornerRadius ? y - (panelHeight - cornerRadius - 1) : 0;
            float cornerDistance = Mathf.Sqrt(dx * dx + dy * dy);
            if (cornerDistance > cornerRadius)
            {
                panelPixels[y * panelWidth + x] = new Color32(0, 0, 0, 0);
                continue;
            }

            bool rim = x < 2 || x >= panelWidth - 2 || y < 2 || y >= panelHeight - 2 ||
                       cornerRadius - cornerDistance < 1.2f;
            panelPixels[y * panelWidth + x] = rim
                ? new Color32(98, 224, 255, 255)
                : new Color32(7, 20, 48, 248);
        }
        intentPanelTexture.SetPixels32(panelPixels);
        intentPanelTexture.Apply(false, true);
        intentPanelSprite = Sprite.Create(intentPanelTexture,
            new Rect(0, 0, panelWidth, panelHeight), Vector2.one * 0.5f, 32f);

        for (int i = 0; i < motes.Length; i++)
        {
            motes[i] = MakeSprite("Arena Mote");
            motes[i].sortingOrder = 1;
            paths[i] = new Vector4(Sample(), Sample(), Sample(), Sample());
        }

        for (int i = 0; i < sparks.Length; i++)
        {
            sparks[i].Renderer = MakeSprite("Battle Spark");
            sparks[i].Renderer.enabled = false;
        }
    }

    private SpriteRenderer MakeSprite(string name)
    {
        var item = new GameObject(name);
        item.transform.SetParent(effectsRoot, false);
        var renderer = item.AddComponent<SpriteRenderer>();
        renderer.sprite = softLight;
        return renderer;
    }

    private float Sample() => (float)random.NextDouble();

    private void Emit(SpriteRenderer actor, Color color, bool charge, Vector3? targetPosition = null)
    {
        Bounds bounds = actor.bounds;
        float unit = Mathf.Clamp(bounds.size.y, 0.3f, 7f);
        int count = charge ? 9 : 14;
        for (int i = 0; i <= count; i++)
        {
            ref Spark spark = ref sparks[nextSpark++ % sparks.Length];
            float angle = Sample() * Mathf.PI * 2f;
            Vector2 direction = new Vector2(Mathf.Cos(angle), Mathf.Sin(angle));
            bool flash = i == count;
            Vector3 center = (targetPosition ?? bounds.center) + (charge ? Vector3.down * unit * 0.34f : Vector3.zero);
            spark.Origin = center + (charge && !flash ? (Vector3)direction * unit * 0.18f : Vector3.zero);
            spark.Velocity = flash ? Vector2.zero : direction * unit * (0.55f + Sample()) + Vector2.up * (charge ? unit : 0f);
            spark.Tint = Color.Lerp(color, Color.white, flash ? 0f : Sample() * 0.55f);
            spark.Age = 0;
            spark.Life = flash ? 0.23f : 0.24f + Sample() * 0.28f;
            spark.Size = flash ? unit * 0.68f : unit * (0.07f + Sample() * 0.09f);
            spark.Stretch = flash ? 1f : charge ? 1.45f : 2.6f;
            spark.Renderer.sortingLayerID = actor.sortingLayerID;
            spark.Renderer.sortingOrder = actor.sortingOrder + 1;
            spark.Renderer.transform.position = spark.Origin;
            spark.Renderer.transform.rotation = Quaternion.Euler(0, 0, flash ? 0 : angle * Mathf.Rad2Deg);
            spark.Renderer.transform.localScale = new Vector3(spark.Size * spark.Stretch, spark.Size, 1);
            spark.Renderer.color = spark.Tint;
            spark.Renderer.enabled = true;
        }
    }

    private void LateUpdate()
    {
        if (arenaCamera == null) return;
        if (intentActor != null && intentBackdrop != null)
        {
            UpdateIntentPosition(intentActor);
            float pulse = 1f + Mathf.Sin(Time.unscaledTime * 4f) * 0.025f;
            intentBackdrop.transform.localScale = new Vector3(1.4f * pulse, 1.04f * pulse, 1f);
            if (intentLabel != null)
                intentLabel.color = Color.Lerp(intentColor, Color.white, 0.08f + Mathf.PingPong(Time.unscaledTime * 0.8f, 0.12f));
        }
        else if (intentBackdrop != null) ClearIntentCue();
        float delta = Mathf.Min(Time.deltaTime, 0.05f);
        intensity = Mathf.MoveTowards(intensity, targetIntensity, delta * 0.8f);
        age += delta;
        float width = arenaHeight * arenaCamera.aspect;
        Vector2 flow = theme switch
        {
            0 => new Vector2(0.015f, 0.003f),   // pollen
            1 => new Vector2(-0.019f, 0.024f),  // wisps
            2 => new Vector2(0.066f, 0.035f),   // embers
            3 => new Vector2(0.031f, -0.059f),  // snow
            4 => new Vector2(-0.068f, 0.014f),  // ice dust
            _ => awakened ? new Vector2(0.106f, -0.091f) : new Vector2(0.024f, -0.037f)
        };
        driftOffset += flow * (delta * intensity);
        bool streak = theme == 2 || theme == 4 || awakened;
        Quaternion direction = streak ? Quaternion.Euler(0, 0, Mathf.Atan2(flow.y, flow.x) * Mathf.Rad2Deg)
            : Quaternion.identity;
        for (int i = 0; i < motes.Length; i++)
        {
            Vector4 path = paths[i];
            var mote = motes[i];
            if (mote == null)
            {
                if (effectsRoot == null) continue;
                mote = MakeSprite("Arena Mote");
                mote.sortingOrder = 1;
                motes[i] = mote;
                if (path == Vector4.zero)
                {
                    path = new Vector4(Sample(), Sample(), Sample(), Sample());
                    paths[i] = path;
                }
            }

            float speed = 0.45f + path.z;
            float u = Mathf.Repeat(path.x + driftOffset.x * speed, 1f);
            float drift = Mathf.Sin(age * 0.6f + path.w * 8f) * (theme == 0 ? 0.044f : 0.015f);
            float v = Mathf.Repeat(path.y + driftOffset.y * speed + drift, 1f);
            mote.transform.position = cameraCenter + new Vector3((u - 0.5f) * width, (v - 0.42f) * arenaHeight * 0.76f);
            float size = arenaHeight * (0.012f + path.z * 0.028f);
            mote.transform.localScale = new Vector3(size * (streak ? 2.3f : 1f), size, 1f);
            mote.transform.rotation = direction;
            Color tint = awakened ? Color.Lerp(StageColors[5], new Color32(134, 244, 255, 255), path.z) : StageColors[theme];
            float edgeFade = Mathf.Clamp01(Mathf.Min(u, 1f - u, v, 1f - v) * 12f);
            float glimmer = Mathf.Sin(age * 1.4f + path.w * 20);
            tint.a = Mathf.Clamp01(edgeFade * (0.35f + 0.4f * glimmer * glimmer) * intensity);
            mote.color = tint;
        }

        for (int i = 0; i < sparks.Length; i++)
        {
            ref Spark spark = ref sparks[i];
            if (spark.Renderer == null)
            {
                if (effectsRoot == null) continue;
                spark.Renderer = MakeSprite("Battle Spark");
                spark.Renderer.enabled = false;
            }
            if (!spark.Renderer.enabled) continue;
            spark.Age += delta;
            float progress = spark.Age / spark.Life;
            if (progress >= 1f)
            {
                spark.Renderer.enabled = false;
                continue;
            }

            spark.Renderer.transform.position = spark.Origin + (Vector3)(spark.Velocity * spark.Age);
            Color tint = spark.Tint;
            tint.a = 1f - progress;
            spark.Renderer.color = tint;
            float size = spark.Size * Mathf.Lerp(1f, 0.45f, progress);
            spark.Renderer.transform.localScale = new Vector3(size * spark.Stretch, size, 1f);
        }
    }

    private void OnDestroy()
    {
        if (softLight != null) Destroy(softLight);
        if (texture != null) Destroy(texture);
        if (intentPanelSprite != null) Destroy(intentPanelSprite);
        if (intentPanelTexture != null) Destroy(intentPanelTexture);
        if (effectsRoot != null) Destroy(effectsRoot.gameObject);
    }
}
