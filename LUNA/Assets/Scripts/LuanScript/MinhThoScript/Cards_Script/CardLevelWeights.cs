using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CardLevelWeights", menuName = "Chaos Card/Card Level Weights")]
public class CardLevelWeights : ScriptableObject
{
    [Min(0f)] public float level1Weight = 50f;
    [Min(0f)] public float level2Weight = 40f;
    [Min(0f)] public float level3Weight = 25f;
    [Min(0f)] public float level4Weight = 15f;

    public int GetMaximumLevelForStage(int stageOrder)
    {
        if (stageOrder <= 1) return 2;
        if (stageOrder == 2) return 3;
        return 4;
    }

    public float GetWeight(int level)
    {
        switch (level)
        {
            case 1: return level1Weight;
            case 2: return level2Weight;
            case 3: return level3Weight;
            case 4: return level4Weight;
            default: return 0f;
        }
    }

    // The caller supplies owned/equipped candidates. This method never invents cards.
    public CardData PickWeighted(
        IReadOnlyList<CardData> candidates,
        int stageOrder,
        bool includeMetal = false)
    {
        if (candidates == null || candidates.Count == 0)
            return null;

        int maxLevel = GetMaximumLevelForStage(stageOrder);
        List<CardData> eligible = new List<CardData>();
        float totalWeight = 0f;

        for (int i = 0; i < candidates.Count; i++)
        {
            CardData card = candidates[i];
            if (card == null || !card.IsOfficialCard || card.level > maxLevel)
                continue;
            if (!includeMetal && card.element == CardElement.Metal)
                continue;

            float weight = GetWeight(card.level);
            if (weight <= 0f)
                continue;

            eligible.Add(card);
            totalWeight += weight;
        }

        if (eligible.Count == 0 || totalWeight <= 0f)
            return null;

        float roll = Random.value * totalWeight;
        for (int i = 0; i < eligible.Count; i++)
        {
            roll -= GetWeight(eligible[i].level);
            if (roll <= 0f)
                return eligible[i];
        }

        return eligible[eligible.Count - 1];
    }
}
