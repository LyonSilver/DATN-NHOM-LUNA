using System.Text;
using UnityEngine;

[System.Serializable]
public class CardArtSet
{
    // Keep legacy field names so existing Inspector references remain intact.
    public Sprite normal;
    public Sprite high;
    public Sprite extreme;
    public Sprite level4;

    public Sprite Get(int level)
    {
        switch (Mathf.Clamp(level, 1, 4))
        {
            case 1: return normal;
            case 2: return high;
            case 3: return extreme;
            case 4: return level4 != null ? level4 : extreme;
            default: return null;
        }
    }
}

[System.Serializable]
public class CardGroupArt
{
    [Header("Art chung theo cấp độ")]
    public Sprite normal;
    public Sprite high;
    public Sprite extreme;
    public Sprite level4;

    [Header("Art riêng từng hệ (không bắt buộc)")]
    public CardArtSet earth;
    public CardArtSet fire;
    public CardArtSet metal;
    public CardArtSet water;
    public CardArtSet wood;

    public Sprite GetShared(int level)
    {
        switch (Mathf.Clamp(level, 1, 4))
        {
            case 1: return normal;
            case 2: return high;
            case 3: return extreme;
            case 4: return level4 != null ? level4 : extreme;
            default: return null;
        }
    }

    public Sprite GetOwn(CardElement element, int level)
    {
        CardArtSet set = GetElementSet(element);
        return set != null ? set.Get(level) : null;
    }

    public Sprite Get(CardElement element, int level)
    {
        Sprite own = GetOwn(element, level);
        return own != null ? own : GetShared(level);
    }

    private CardArtSet GetElementSet(CardElement element)
    {
        switch (element)
        {
            case CardElement.Earth: return earth;
            case CardElement.Fire: return fire;
            case CardElement.Metal: return metal;
            case CardElement.Water: return water;
            case CardElement.Wood: return wood;
            default: return null;
        }
    }
}

[CreateAssetMenu(fileName = "CardVisualLibrary_Main", menuName = "Chaos Card/Card Visual Library")]
public class CardVisualLibrary : ScriptableObject
{
    [Header("Nhóm artwork")]
    public CardGroupArt attackArt;
    public CardGroupArt defenseArt;
    public CardGroupArt healArt;
    public CardGroupArt poisonArt;
    public CardGroupArt focusArt;
    public CardGroupArt chaosArt;

    [Header("Icon loại thẻ")]
    public Sprite attackIcon;
    public Sprite defenseIcon;
    public Sprite healIcon;
    public Sprite poisonIcon;
    public Sprite focusIcon;
    public Sprite chaosIcon;

    [Header("Material ngũ hành")]
    public Material fireMaterial;
    public Material waterMaterial;
    public Material metalMaterial;
    public Material woodMaterial;
    public Material earthMaterial;

    private static readonly CardType[] Groups =
    {
        CardType.Attack, CardType.Defense, CardType.Heal,
        CardType.Poison, CardType.Focus, CardType.Chaos
    };

    private CardGroupArt GetGroup(CardType type)
    {
        switch (type)
        {
            case CardType.Attack: return attackArt;
            case CardType.Defense: return defenseArt;
            case CardType.Heal: return healArt;
            case CardType.Poison: return poisonArt;
            case CardType.Focus: return focusArt;
            case CardType.Chaos: return chaosArt;
            default: return null;
        }
    }

    public Sprite GetArt(CardType type, CardElement element, int level)
    {
        CardGroupArt group = GetGroup(type);
        return group != null ? group.Get(element, level) : null;
    }

    public Sprite GetArt(CardType type, int level)
    {
        return GetArt(type, CardElement.None, level);
    }

    public Sprite GetTypeIcon(CardType type)
    {
        switch (type)
        {
            case CardType.Attack: return attackIcon;
            case CardType.Defense: return defenseIcon;
            case CardType.Heal: return healIcon;
            case CardType.Poison: return poisonIcon;
            case CardType.Focus: return focusIcon;
            case CardType.Chaos: return chaosIcon;
            default: return null;
        }
    }

    public Material GetElementMaterial(CardElement element)
    {
        switch (element)
        {
            case CardElement.Fire: return fireMaterial;
            case CardElement.Water: return waterMaterial;
            case CardElement.Metal: return metalMaterial;
            case CardElement.Wood: return woodMaterial;
            case CardElement.Earth: return earthMaterial;
            default: return null;
        }
    }

    [ContextMenu("TEST - Báo cáo thư viện 5 hệ x 4 cấp")]
    private void TestReport()
    {
        StringBuilder sb = new StringBuilder("CardVisualLibrary report\n");
        int missing = 0;
        foreach (CardType type in Groups)
        foreach (CardElement element in ElementRules.AllElements)
        for (int level = 1; level <= 4; level++)
        {
            if (GetArt(type, element, level) == null)
            {
                missing++;
                sb.AppendLine($"Missing: {type}/{element}/L{level}");
            }
        }

        sb.Insert(0, $"Missing artwork slots: {missing}\n");
        Debug.Log(sb.ToString(), this);
    }
}
