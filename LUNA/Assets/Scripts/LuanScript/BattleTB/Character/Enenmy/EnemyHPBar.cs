
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class EnemyHPBar : MonoBehaviour
{
    [Header("HP")]
    [SerializeField] private int maxHP = 100;
    [SerializeField] private int currentHP = 100;

    [Header("UI")]
    [SerializeField] private Image hpImage;
    [SerializeField] private TMP_Text healthReadout;
    private int shield;
    private TMP_Text statusReadout;

    public void SetStatusReadout(string value)
    {
        if (hpImage != null)
            BattleHealthReadout.UpdateStatus(hpImage, ref statusReadout, value, 48f);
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
            return;

        float hpPercent = (float)currentHP / maxHP;
        BattleHealthReadout.Update(hpImage, ref healthReadout, currentHP, maxHP, shield);

        if (hpPercent > 0.8f)
        {
            hpImage.sprite = fullHP;
        }
        else if (hpPercent > 0.6f)
        {
            hpImage.sprite = highHP;
        }
        else if (hpPercent > 0.4f)
        {
            hpImage.sprite = midHP;
        }
        else if (currentHP > 0)
        {
            hpImage.sprite = lowHP;
        }
        else
        {
            hpImage.sprite = emptyHP;
        }
    }
}
