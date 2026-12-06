using System.Collections.Generic;
using System.Text;
using UnityEngine;
#if UNITY_EDITOR
using UnityEditor;
#endif

[CreateAssetMenu(fileName = "CardDatabase", menuName = "Card System/Card Database")]
public class CardDatabase : ScriptableObject
{
    [Header("20 thẻ bài chính thức")]
    [SerializeField] private List<CardData> storeCards = new List<CardData>();

    public List<CardData> GetStoreCards()
    {
        return storeCards;
    }

    public CardData GetById(string cardId)
    {
        return storeCards.Find(card => card != null &&
            string.Equals(card.cardID, cardId, System.StringComparison.OrdinalIgnoreCase));
    }

    private static int ExpectedLimit(int level)
    {
        switch (Mathf.Clamp(level, 1, 4))
        {
            case 1: return 5;
            case 2: return 4;
            case 3: return 3;
            case 4: return 1;
            default: return 1;
        }
    }

    [ContextMenu("TEST - Báo cáo đúng 20 thẻ chính thức")]
    private void ReportData()
    {
        StringBuilder sb = new StringBuilder();
        HashSet<string> ids = new HashSet<string>(System.StringComparer.OrdinalIgnoreCase);
        Dictionary<CardElement, int> elementCounts = new Dictionary<CardElement, int>();
        int valid = 0;

        foreach (CardData card in storeCards)
        {
            if (card == null)
            {
                sb.AppendLine("Có ô null trong CardDatabase.");
                continue;
            }

            if (!OfficialCardCatalog.Contains(card.cardID))
                sb.AppendLine($"Không thuộc danh sách chính thức: {card.name} ({card.cardID})");
            else
                valid++;

            if (!ids.Add(card.cardID ?? string.Empty))
                sb.AppendLine($"Trùng Card ID: {card.cardID}");

            if (!elementCounts.ContainsKey(card.element))
                elementCounts[card.element] = 0;
            elementCounts[card.element]++;

            if (card.level < 1 || card.level > 4)
                sb.AppendLine($"Level không hợp lệ: {card.cardName} = {card.level}");
            if (card.element == CardElement.Metal && (!card.oneTimeUse || card.level != 4))
                sb.AppendLine($"Thẻ Kim phải Level 4 và one-time: {card.cardName}");
            if (card.maxQuantity != ExpectedLimit(card.level))
                sb.AppendLine($"Giới hạn sở hữu chưa cân bằng: {card.cardName}");
        }

        foreach (CardElement element in ElementRules.AllElements)
        {
            int count = elementCounts.TryGetValue(element, out int value) ? value : 0;
            if (count != 4)
                sb.AppendLine($"{element}: có {count}/4 thẻ.");
        }

        sb.Insert(0, $"CardDatabase: {storeCards.Count} entries, {valid}/{OfficialCardCatalog.CardCount} official.\n");
        Debug.Log(sb.ToString(), this);
    }

#if UNITY_EDITOR
    [ContextMenu("TOOL - Nạp 20 thẻ chính thức từ project")]
    public void FillOfficialCardsFromProject()
    {
        string[] guids = AssetDatabase.FindAssets("t:CardData");
        List<CardData> found = new List<CardData>();

        foreach (string guid in guids)
        {
            CardData card = AssetDatabase.LoadAssetAtPath<CardData>(AssetDatabase.GUIDToAssetPath(guid));
            if (card != null && OfficialCardCatalog.Contains(card.cardID))
                found.Add(card);
        }

        found.Sort((a, b) =>
        {
            int element = ((int)a.element).CompareTo((int)b.element);
            return element != 0 ? element : a.level.CompareTo(b.level);
        });

        storeCards = found;
        EditorUtility.SetDirty(this);
        AssetDatabase.SaveAssets();
        Debug.Log($"CardDatabase: Đã nạp {found.Count}/20 thẻ chính thức.", this);
    }

    [ContextMenu("TOOL - Áp dụng giới hạn sở hữu theo Level")]
    private void ApplyLevelLimits()
    {
        foreach (CardData card in storeCards)
        {
            if (card == null) continue;
            card.quantityLimit = (Quantity)ExpectedLimit(card.level);
            EditorUtility.SetDirty(card);
        }
        AssetDatabase.SaveAssets();
    }
#endif
}
