
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerHPBar : MonoBehaviour
{
    [Header("Player HP")]
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int currentHP = 100;

    [Header("HP Image")]
    [SerializeField] private Image hpImage;
    [SerializeField] private TMP_Text healthReadout;
    private int shield;
    private TMP_Text statusReadout;

    public void SetStatusReadout(string value)
    {
        if (hpImage != null)
            BattleHealthReadout.UpdateStatus(hpImage, ref statusReadout, value, 88f);
    }

    [Header("HP Sprites")]
    [SerializeField] private Sprite fullHP;
    [SerializeField] private Sprite highHP;
    [SerializeField] private Sprite midHP;
    [SerializeField] private Sprite lowHP;
    [SerializeField] private Sprite emptyHP;

    private void Start()
    {
        UpdateHPBar();
    }

    public void SetHP(int hp)
    {
        currentHP = Mathf.Clamp(hp, 0, maxHP);
        UpdateHPBar();
    }

    public void SetHP(int hp, int max)
    {
        maxHP = Mathf.Max(1, max);
        SetHP(hp);
    }

    public void SetVitals(int hp, int max, int shieldValue)
    {
        shield = Mathf.Max(0, shieldValue);
        SetHP(hp, max);
    }

    private void UpdateHPBar()
    {
        if (hpImage == null)
        {
            Debug.LogWarning(
                "PlayerHPBar: Chưa gán HP Image!"
            );
            return;
        }

        float hpPercent =
            (float)currentHP / maxHP;
        BattleHealthReadout.Update(hpImage, ref healthReadout, currentHP, maxHP, shield);

        // Chỉ đổi Sprite, không cắt Image.
        hpImage.type = Image.Type.Simple;
        hpImage.fillAmount = 1f;

        Sprite selectedSprite;

        if (hpPercent > 0.8f)
        {
            selectedSprite = fullHP;
        }
        else if (hpPercent > 0.6f)
        {
            selectedSprite = highHP;
        }
        else if (hpPercent > 0.4f)
        {
            selectedSprite = midHP;
        }
        else if (currentHP > 0)
        {
            selectedSprite = lowHP;
        }
        else
        {
            selectedSprite = emptyHP;
        }

        if (selectedSprite != null)
        {
            hpImage.sprite = selectedSprite;
        }
    }

    public int GetCurrentHP()
    {
        return currentHP;
    }

    public int GetMaxHP()
    {
        return maxHP;
    }

    public float GetHPPercent()
    {
        return (float)currentHP / maxHP;
    }
}

internal static class BattleHealthReadout
{
    public static void UpdateStatus(Image bar, ref TMP_Text label, string value, float verticalOffset)
    {
        if (label == null)
        {
            if (string.IsNullOrEmpty(value)) return;
            var item = new GameObject("Status Readout", typeof(RectTransform), typeof(Image));
            var rect = (RectTransform)item.transform;
            rect.SetParent(bar.rectTransform, false);
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.right;
            rect.pivot = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -verticalOffset);
            rect.sizeDelta = new Vector2(14f, 49f);
            Image background = item.GetComponent<Image>();
            background.color = new Color32(25, 18, 43, 230);
            background.raycastTarget = false;
            var text = new GameObject("Text", typeof(RectTransform));
            var textRect = (RectTransform)text.transform;
            textRect.SetParent(rect, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(4f, 0f);
            textRect.offsetMax = new Vector2(-4f, 0f);
            label = text.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.enableAutoSizing = true;
            label.fontSizeMin = 12f;
            label.fontSizeMax = 21f;
            label.raycastTarget = false;
        }
        label.transform.parent.gameObject.SetActive(!string.IsNullOrEmpty(value));
        label.text = value;
    }

    public static void Update(Image bar, ref TMP_Text label, int current, int max, int shield)
    {
        if (label == null)
        {
            var readout = new GameObject("Health Readout", typeof(RectTransform), typeof(Image));
            RectTransform rect = (RectTransform)readout.transform;
            rect.SetParent(bar.rectTransform, false);
            rect.anchorMin = new Vector2(0.08f, 1f);
            rect.anchorMax = new Vector2(0.92f, 1f);
            rect.pivot = new Vector2(0.5f, 0f);
            rect.sizeDelta = new Vector2(0f, 32f);
            rect.anchoredPosition = new Vector2(0f, 2f);
            Image plate = readout.GetComponent<Image>();
            plate.color = new Color32(22, 17, 37, 225);
            plate.raycastTarget = false;
            var border = readout.AddComponent<Outline>();
            border.effectColor = new Color32(170, 118, 50, 240);
            border.effectDistance = new Vector2(1.2f, -1.2f);
            var content = new GameObject("Text", typeof(RectTransform));
            var textRect = (RectTransform)content.transform;
            textRect.SetParent(rect, false);
            textRect.anchorMin = Vector2.zero;
            textRect.anchorMax = Vector2.one;
            textRect.offsetMin = new Vector2(5f, 0f);
            textRect.offsetMax = new Vector2(-5f, 0f);
            label = content.AddComponent<TextMeshProUGUI>();
            label.alignment = TextAlignmentOptions.Center;
            label.fontStyle = FontStyles.Bold;
            label.fontSize = 24f;
            label.enableAutoSizing = true;
            label.fontSizeMin = 14f;
            label.fontSizeMax = 24f;
            label.raycastTarget = false;
        }
        int percent = Mathf.RoundToInt(100f * current / Mathf.Max(1, max));
        string shieldText = shield > 0 ? $"  <color=#9CDFFF>+{shield} Shield</color>" : "";
        label.text = $"{current}/{max}  ({percent}%)" + shieldText;
    }
}
