using UnityEngine;

[CreateAssetMenu(fileName = "StatusBadgeIconCatalog", menuName = "Chaos Card/Status Badge Icons")]
public sealed class StatusBadgeIconCatalog : ScriptableObject
{
    [SerializeField] private Sprite sword;
    [SerializeField] private Sprite potion;
    [SerializeField] private Sprite shield;
    [SerializeField] private Sprite lightning;
    [SerializeField] private Sprite fire;
    [SerializeField] private Sprite frost;

    public Sprite GetIcon(string status)
    {
        switch (status)
        {
            case "Poison":
            case "Regen": return potion;
            case "Burn": return fire;
            case "Stun":
            case "Stopped":
            case "Skill Lock": return lightning;
            case "Freeze": return frost;
            case "Immune":
            case "Immortal":
            case "Guard":
            case "Revive": return shield;
            case "Root":
            case "Break":
            case "Weak": return sword;
            default: return null;
        }
    }
}
