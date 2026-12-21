using System.Collections.Generic;
using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

/// <summary>Compact, hoverable status badges attached to a battle health bar.</summary>
internal sealed class BattleStatusReadoutRow : MonoBehaviour
{
    private static StatusBadgeIconCatalog iconCatalog;
    private static readonly Regex StatusToken =
        new Regex("<color=(#[0-9a-fA-F]{6,8})>([^<]+)</color>", RegexOptions.Compiled);

    private static readonly Dictionary<string, string> Abbreviations = new Dictionary<string, string>
    {
        { "Poison", "POI" }, { "Burn", "BRN" }, { "Stun", "STN" },
        { "Freeze", "FRZ" }, { "Immune", "IMM" }, { "Regen", "REG" },
        { "Immortal", "IMT" }, { "Guard", "GRD" }, { "Revive", "REV" },
        { "Root", "ROT" }, { "Stopped", "STP" }, { "Skill Lock", "LOCK" },
        { "Break", "BRK" }, { "Weak", "WEAK" }
    };

    private readonly List<GameObject> badges = new List<GameObject>();
    private RectTransform rowRect;
    private RectTransform tooltipRect;
    private Image tooltipBackground;
    private TMP_Text tooltipText;
    private string lastValue;
    private bool lastVietnamese;
    private GridLayoutGroup grid;
    private bool compactEnemy;
    private const int EnemyColumns = 5;
    private const float EnemyBadgeWidth = 48f;
    private const float EnemyBadgeHeight = 22f;

    public static void Set(Image healthBar, string value, float verticalOffset, bool compactEnemy = false)
    {
        if (healthBar == null)
            return;

        BattleStatusReadoutRow row = healthBar.GetComponent<BattleStatusReadoutRow>();
        if (row == null)
        {
            if (string.IsNullOrEmpty(value))
                return;

            row = healthBar.gameObject.AddComponent<BattleStatusReadoutRow>();
            row.compactEnemy = compactEnemy;
            row.Build(healthBar.rectTransform, verticalOffset);
        }

        row.Apply(value);
    }

    private void Build(RectTransform healthBar, float verticalOffset)
    {
        GameObject root = new GameObject("Status Badge Row", typeof(RectTransform), typeof(Image),
            typeof(Outline), typeof(GridLayoutGroup));
        rowRect = root.GetComponent<RectTransform>();
        rowRect.SetParent(healthBar, false);
        rowRect.anchorMin = new Vector2(0f, 0f);
        rowRect.anchorMax = new Vector2(1f, 0f);
        rowRect.pivot = new Vector2(0.5f, 1f);
        rowRect.anchoredPosition = new Vector2(0f, -verticalOffset);
        rowRect.sizeDelta = new Vector2(0f, 74f);
        if (compactEnemy)
        {
            // Leave the left side beneath the health bar free for IconSkill.
            rowRect.anchorMin = new Vector2(1f, 0f);
            rowRect.anchorMax = rowRect.anchorMin;
            rowRect.pivot = new Vector2(1f, 1f);
            rowRect.anchoredPosition = new Vector2(-4f, -verticalOffset);
            rowRect.sizeDelta = new Vector2(264f, 28f);
        }

        Image panel = root.GetComponent<Image>();
        panel.color = new Color32(20, 15, 31, 224);
        panel.raycastTarget = false;

        Outline outline = root.GetComponent<Outline>();
        outline.effectColor = new Color32(192, 145, 69, 220);
        outline.effectDistance = new Vector2(1.2f, -1.2f);
        outline.useGraphicAlpha = false;

        grid = root.GetComponent<GridLayoutGroup>();
        grid.padding = new RectOffset(8, 8, 5, 5);
        grid.spacing = new Vector2(4f, 3f);
        grid.cellSize = new Vector2(56f, 28f);
        grid.startCorner = GridLayoutGroup.Corner.UpperLeft;
        grid.startAxis = GridLayoutGroup.Axis.Horizontal;
        grid.childAlignment = TextAnchor.UpperLeft;
        grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
        grid.constraintCount = 5;
        if (compactEnemy)
        {
            grid.padding = new RectOffset(4, 4, 3, 3);
            grid.spacing = new Vector2(4f, 3f);
            grid.cellSize = new Vector2(EnemyBadgeWidth, EnemyBadgeHeight);
            grid.constraintCount = EnemyColumns;
        }

        BuildTooltip(root.transform);
        root.SetActive(false);
    }

    private void BuildTooltip(Transform canvasParent)
    {
        Canvas canvas = GetComponentInParent<Canvas>();
        Transform parent = canvas != null ? canvas.rootCanvas.transform : canvasParent;

        GameObject tooltip = new GameObject("Status Tooltip", typeof(RectTransform), typeof(Image), typeof(Outline));
        tooltipRect = tooltip.GetComponent<RectTransform>();
        tooltipRect.SetParent(parent, false);
        tooltipRect.anchorMin = Vector2.zero;
        tooltipRect.anchorMax = Vector2.zero;
        tooltipRect.pivot = new Vector2(0.5f, 0f);
        tooltipRect.sizeDelta = new Vector2(232f, 66f);
        if (compactEnemy && parent is RectTransform parentRect)
        {
            tooltipRect.anchorMin = parentRect.pivot;
            tooltipRect.anchorMax = parentRect.pivot;
            tooltipRect.pivot = new Vector2(0.5f, 1f);
        }

        tooltipBackground = tooltip.GetComponent<Image>();
        tooltipBackground.color = new Color32(17, 13, 29, 248);
        tooltipBackground.raycastTarget = false;
        Outline outline = tooltip.GetComponent<Outline>();
        outline.effectColor = new Color32(221, 176, 91, 255);
        outline.effectDistance = new Vector2(1.5f, -1.5f);
        outline.useGraphicAlpha = false;

        GameObject textObject = new GameObject("Tooltip Text", typeof(RectTransform));
        RectTransform textRect = textObject.GetComponent<RectTransform>();
        textRect.SetParent(tooltipRect, false);
        textRect.anchorMin = Vector2.zero;
        textRect.anchorMax = Vector2.one;
        textRect.offsetMin = new Vector2(9f, 5f);
        textRect.offsetMax = new Vector2(-9f, -5f);
        tooltipText = textObject.AddComponent<TextMeshProUGUI>();
        tooltipText.fontSize = 13f;
        tooltipText.enableAutoSizing = true;
        tooltipText.fontSizeMin = 10f;
        tooltipText.fontSizeMax = 13f;
        tooltipText.color = new Color32(246, 234, 211, 255);
        tooltipText.alignment = TextAlignmentOptions.MidlineLeft;
        tooltipText.raycastTarget = false;
        tooltip.SetActive(false);
    }

    private void Apply(string value)
    {
        bool vietnamese = LunaLocalization.IsVietnamese;
        if (rowRect == null || (value == lastValue && vietnamese == lastVietnamese))
            return;

        lastValue = value;
        lastVietnamese = vietnamese;
        HideTooltip();
        MatchCollection matches = StatusToken.Matches(value ?? string.Empty);
        if (matches.Count > 0) rowRect.gameObject.SetActive(true);
        int badgeCount = 0;

        for (int i = 0; i < matches.Count; i++)
        {
            Match match = matches[i];
            string token = match.Groups[2].Value.Trim();
            int split = token.LastIndexOf(' ');
            if (split <= 0 || !int.TryParse(token.Substring(split + 1), out int count) || count <= 0)
                continue;

            string fullName = token.Substring(0, split);
            Color tint = Color.white;
            ColorUtility.TryParseHtmlString(match.Groups[1].Value, out tint);
            EnsureBadge(badgeCount++, fullName, count, tint);
        }

        for (int i = badgeCount; i < badges.Count; i++)
            badges[i].SetActive(false);

        if (compactEnemy && badgeCount > 0)
        {
            int rows = Mathf.CeilToInt(badgeCount / (float)EnemyColumns);
            float height = grid.padding.vertical + rows * EnemyBadgeHeight + (rows - 1) * grid.spacing.y;
            rowRect.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, height);
        }
        rowRect.gameObject.SetActive(badgeCount > 0);
    }

    private void EnsureBadge(int index, string fullName, int count, Color tint)
    {
        GameObject badge;
        if (index < badges.Count)
        {
            badge = badges[index];
            badge.SetActive(true);
        }
        else
        {
            badge = CreateBadge();
            badges.Add(badge);
        }

        Image image = badge.GetComponent<Image>();
        Color background = tint;
        background.a = 0.22f;
        image.color = background;
        Outline outline = badge.GetComponent<Outline>();
        tint.a = 0.95f;
        outline.effectColor = tint;

        if (iconCatalog == null)
            iconCatalog = Resources.Load<StatusBadgeIconCatalog>("StatusBadgeIconCatalog");
        Image icon = badge.transform.Find("Icon")?.GetComponent<Image>();
        Sprite iconSprite = iconCatalog != null ? iconCatalog.GetIcon(fullName) : null;
        if (icon != null)
        {
            icon.sprite = iconSprite;
            icon.gameObject.SetActive(iconSprite != null);
        }

        TMP_Text text = badge.GetComponentInChildren<TMP_Text>(true);
        string shortName = Abbreviations.TryGetValue(fullName, out string abbreviation)
            ? abbreviation
            : fullName.Substring(0, Mathf.Min(4, fullName.Length)).ToUpperInvariant();
        if (LunaLocalization.IsVietnamese)
        {
            string translated = LunaLocalization.Translate(fullName);
            shortName = translated.Substring(0, Mathf.Min(4, translated.Length)).ToUpperInvariant();
        }
        text.text = compactEnemy ? $"{shortName} {count}" : $"{shortName}  {count}";
        RectTransform textRect = text.rectTransform;
        textRect.offsetMin = new Vector2(iconSprite != null ? (compactEnemy ? 15f : 19f) : 2f, 0f);
        textRect.offsetMax = new Vector2(-2f, 0f);

        EventTrigger trigger = badge.GetComponent<EventTrigger>();
        trigger.triggers.Clear();
        var enter = new EventTrigger.Entry { eventID = EventTriggerType.PointerEnter };
        enter.callback.AddListener(data => ShowTooltip((PointerEventData)data, fullName, count, badge.GetComponent<RectTransform>()));
        trigger.triggers.Add(enter);
        var exit = new EventTrigger.Entry { eventID = EventTriggerType.PointerExit };
        exit.callback.AddListener(_ => HideTooltip());
        trigger.triggers.Add(exit);
    }

    private GameObject CreateBadge()
    {
        GameObject badge = new GameObject("Status Badge", typeof(RectTransform), typeof(Image),
            typeof(Outline), typeof(EventTrigger));
        badge.transform.SetParent(rowRect, false);
        Image image = badge.GetComponent<Image>();
        image.raycastTarget = true;
        Outline outline = badge.GetComponent<Outline>();
        outline.effectDistance = new Vector2(1f, -1f);
        outline.useGraphicAlpha = false;

        GameObject iconObject = new GameObject("Icon", typeof(RectTransform), typeof(Image));
        RectTransform iconRect = iconObject.GetComponent<RectTransform>();
        iconRect.SetParent(badge.transform, false);
        iconRect.anchorMin = new Vector2(0f, 0.5f);
        iconRect.anchorMax = new Vector2(0f, 0.5f);
        iconRect.pivot = new Vector2(0f, 0.5f);
        iconRect.anchoredPosition = new Vector2(2f, 0f);
        iconRect.sizeDelta = compactEnemy ? new Vector2(12f, 12f) : new Vector2(16f, 16f);
        Image icon = iconObject.GetComponent<Image>();
        icon.preserveAspect = true;
        icon.raycastTarget = false;

        GameObject textObject = new GameObject("Label", typeof(RectTransform));
        RectTransform rect = textObject.GetComponent<RectTransform>();
        rect.SetParent(badge.transform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = new Vector2(2f, 0f);
        rect.offsetMax = new Vector2(-2f, 0f);
        TMP_Text text = textObject.AddComponent<TextMeshProUGUI>();
        text.fontSize = compactEnemy ? 10f : 12f;
        text.enableAutoSizing = true;
        text.fontSizeMin = compactEnemy ? 8f : 9f;
        text.fontSizeMax = compactEnemy ? 10f : 12f;
        if (compactEnemy) text.textWrappingMode = TextWrappingModes.NoWrap;
        text.fontStyle = FontStyles.Bold;
        text.color = new Color32(250, 241, 225, 255);
        text.alignment = TextAlignmentOptions.Center;
        text.raycastTarget = false;
        return badge;
    }

    private void ShowTooltip(PointerEventData eventData, string fullName, int count, RectTransform badge)
    {
        if (tooltipRect == null)
            return;

        RectTransform tooltipSpace = tooltipRect.parent as RectTransform;
        if (tooltipSpace == null)
            return;

        bool vietnamese = LunaLocalization.IsVietnamese;
        string unit = vietnamese
            ? (IsHitCount(fullName) || fullName == "Revive" ? "lần" : "lượt")
            : (IsHitCount(fullName) ? "hit(s)" : fullName == "Revive" ? "trigger" : "turn(s)");
        string remaining = vietnamese ? $"Còn {count} {unit}" : $"{count} {unit} remaining";
        string description = GetDescription(fullName);
        int separator = description.IndexOf(" / ", System.StringComparison.Ordinal);
        if (separator >= 0)
            description = vietnamese ? description.Substring(separator + 3) : description.Substring(0, separator);
        tooltipText.text = $"<b>{LunaLocalization.Translate(fullName).ToUpperInvariant()}</b>  <color=#EBC46E>{remaining}</color>\n{description}";

        Vector2 local;
        Canvas rootCanvas = tooltipSpace.GetComponentInParent<Canvas>()?.rootCanvas;
        Camera eventCamera = rootCanvas == null || rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay
            ? null
            : eventData.pressEventCamera != null ? eventData.pressEventCamera : rootCanvas.worldCamera;
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(
                tooltipSpace, eventData.position, eventCamera, out local))
            return;
        if (compactEnemy)
        {
            // Position the tooltip under the badge rather than covering the health bar.
            Vector3 badgeBottom = badge.TransformPoint(new Vector3(badge.rect.center.x, badge.rect.yMin, 0f));
            local = tooltipSpace.InverseTransformPoint(badgeBottom);
            local.y -= 6f;
        }
        else
            local += new Vector2(0f, 20f);
        Rect bounds = tooltipSpace.rect;
        float horizontalMargin = Mathf.Min(120f, bounds.width * 0.5f);
        float verticalMargin = Mathf.Min(38f, bounds.height * 0.5f);
        local.x = Mathf.Clamp(local.x, bounds.xMin + horizontalMargin, bounds.xMax - horizontalMargin);
        if (compactEnemy)
            local.y = Mathf.Clamp(local.y, bounds.yMin + Mathf.Min(tooltipRect.rect.height, bounds.height), bounds.yMax);
        else
            local.y = Mathf.Clamp(local.y, bounds.yMin + verticalMargin, bounds.yMax - verticalMargin);
        tooltipRect.anchoredPosition = local;
        tooltipRect.SetAsLastSibling();
        tooltipRect.gameObject.SetActive(true);
    }

    private static bool IsHitCount(string status)
    {
        return status == "Guard";
    }

    private static string GetDescription(string status)
    {
        switch (status)
        {
            case "Poison": return "Deals damage over the remaining turns. / Gây sát thương vào cuối lượt.";
            case "Burn": return "Deals damage over the remaining turns. / Gây sát thương vào cuối lượt.";
            case "Stun": return "Skips the player's next turn. / Bỏ qua lượt kế tiếp của người chơi.";
            case "Freeze": return "Freezes the affected unit and skips its next turn. / Đóng băng và bỏ qua lượt kế tiếp.";
            case "Immune": return "Blocks new negative status effects while active. / Chặn hiệu ứng bất lợi mới khi còn hiệu lực.";
            case "Regen": return "Restores health at the end of enemy actions. / Hồi máu sau hành động của địch.";
            case "Immortal": return "Prevents fatal damage while this protection lasts. / Không thể bị hạ gục khi còn hiệu lực.";
            case "Guard": return "Blocks incoming physical hit(s). / Chặn đòn đánh vật lý.";
            case "Revive": return "Triggers once when the player would be defeated. / Hồi sinh một lần khi người chơi bị hạ.";
            case "Root": return "Prevents movement while the enemy is rooted. / Trói chân, không cho địch lao tới.";
            case "Stopped": return "The enemy loses its next action. / Địch mất hành động kế tiếp.";
            case "Skill Lock": return "The enemy cannot use its special skill. / Địch không thể dùng kỹ năng đặc biệt.";
            case "Break": return "Shield shattered; direct card damage +25%. / Phá khiên; sát thương thẻ trực tiếp +25%.";
            case "Weak": return "Enemy attacks deal 25% less damage. / Đòn đánh của địch giảm 25% sát thương.";
            default: return "Active combat status. / Trạng thái đang có hiệu lực.";
        }
    }

    private void HideTooltip()
    {
        if (tooltipRect != null)
            tooltipRect.gameObject.SetActive(false);
    }

    private void OnDestroy()
    {
        if (tooltipRect != null)
            Destroy(tooltipRect.gameObject);
    }

    private void OnDisable()
    {
        HideTooltip();
    }
}
