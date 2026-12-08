using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerManaBar : MonoBehaviour
{
    [SerializeField] private Image manaImage;
    [SerializeField] private TurnManager turnManager;
    [SerializeField] private Sprite[] manaSprites;

    // The blue channel starts after the droplet and ends before the right ornament.
    private const float ChannelStart = 0.145f;
    private const float ChannelEnd = 0.95f;

    private Image manaFill;
    private TMP_Text manaLabel;
    private int currentMana;
    private int maxMana = 1;

    private void Awake()
    {
        if (manaImage == null)
            manaImage = GetComponent<Image>();

        if (turnManager == null)
            turnManager = FindFirstObjectByType<TurnManager>();

        if (manaImage == null || manaSprites == null || manaSprites.Length < 2)
            return;

        manaImage.sprite = manaSprites[0];
        manaImage.raycastTarget = false;

        var fillObject = new GameObject("Mana Fill", typeof(RectTransform), typeof(Image));
        manaFill = fillObject.GetComponent<Image>();
        Stretch(manaFill.rectTransform);
        manaFill.sprite = manaSprites[manaSprites.Length - 1];
        manaFill.color = manaImage.color;
        manaFill.type = Image.Type.Filled;
        manaFill.fillMethod = Image.FillMethod.Horizontal;
        manaFill.fillOrigin = (int)Image.OriginHorizontal.Left;
        manaFill.raycastTarget = false;

        var labelObject = new GameObject("Mana Value", typeof(RectTransform), typeof(TextMeshProUGUI));
        manaLabel = labelObject.GetComponent<TextMeshProUGUI>();
        Stretch(manaLabel.rectTransform);
        manaLabel.alignment = TextAlignmentOptions.Center;
        manaLabel.fontSize = 24f;
        manaLabel.fontStyle = FontStyles.Bold;
        manaLabel.raycastTarget = false;
    }

    private void Stretch(RectTransform rect)
    {
        rect.SetParent(manaImage.rectTransform, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private void OnEnable()
    {
        if (turnManager == null) return;
        turnManager.OnEnergyChanged += RefreshMana;
        RefreshMana();
    }

    private void OnDisable()
    {
        if (turnManager != null)
            turnManager.OnEnergyChanged -= RefreshMana;
    }

    private void RefreshMana()
    {
        SetMana(turnManager.CurrentEnergy, turnManager.MaxEnergy);
    }

    public void SetMana(int mana, int max)
    {
        maxMana = Mathf.Max(1, max);
        currentMana = Mathf.Clamp(mana, 0, maxMana);

        if (manaFill == null) return;

        manaFill.enabled = currentMana > 0;
        manaFill.fillAmount = currentMana == maxMana ? 1f :
            Mathf.Lerp(ChannelStart, ChannelEnd, (float)currentMana / maxMana);
        manaLabel.text = $"{currentMana}/{maxMana}";
    }

    public int GetCurrentMana() => currentMana;
    public int GetMaxMana() => maxMana;
}
