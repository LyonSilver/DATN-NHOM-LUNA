
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ResultRewardUI : MonoBehaviour
{
    [Header("Systems")]
    [SerializeField] private RewardSystem rewardSystem;
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private BattleResultTracker battleStats;

    [Header("Result Text")]
    [SerializeField] private TMP_Text damageDealtText;
    [SerializeField] private TMP_Text damageReceivedText;
    [SerializeField] private TMP_Text killCountText;
    [SerializeField] private TMP_Text goldEarnedText;
    [SerializeField] private TMP_Text scoreText;
    [SerializeField] private Image resultTitleArtwork;

    [Header("Stars")]
    [SerializeField] private Image[] successStars;
    [SerializeField] private Image[] failStars;

    [Header("Reward Objects")]
    [SerializeField] private GameObject expRewardObject;
    [SerializeField] private GameObject goldRewardObject;
    [SerializeField] private GameObject cardRewardObject;

    [Header("Reward Amount Text")]
    [SerializeField] private TMP_Text expRewardText;
    [SerializeField] private TMP_Text goldRewardText;
    [SerializeField] private TMP_Text cardRewardText;
    [SerializeField] private TMP_Text gemRewardText;

    [Header("Buttons")]
    [SerializeField] private GameObject nextButton;
    [SerializeField] private GameObject againButton;
    [SerializeField] private GameObject homeButton;
    private TextMeshProUGUI outcomeLabel;

    // =========================================
    // DIRECT INTEGRATION WITH ROUND MANAGER
    // =========================================

    public void SetBattleOutcome(bool isVictory)
    {
        if (roundManager == null)
        {
            Debug.LogError(
                "ResultRewardUI: Chưa gán RoundManager!"
            );
            return;
        }

        if (battleStats == null)
        {
            Debug.LogError(
                "ResultRewardUI: Chưa gán BattleResultTracker!"
            );
            return;
        }

        ShowOutcomeLabel(isVictory);

        if (damageDealtText != null)
        {
            damageDealtText.text =
                battleStats.DamageDealt.ToString("N0");
        }

        if (damageReceivedText != null)
        {
            damageReceivedText.text =
                battleStats.DamageReceived.ToString("N0");
        }

        if (killCountText != null)
        {
            killCountText.text =
                battleStats.KillCount.ToString("N0");
        }

        int goldCollected = roundManager.GetCurrentCoin();
        int expCollected = roundManager.GetCurrentExp();

        if (goldEarnedText != null)
        {
            goldEarnedText.text =
                goldCollected.ToString("N0");
        }

        // Chưa có công thức Score của BattleResultData.
        if (scoreText != null)
        {
            scoreText.text = $"{roundManager.BattleScore} / 600";
        }

        // =====================================
        // 2. TEMPORARY STAR DISPLAY
        // =====================================

        int stars = isVictory ? roundManager.EarnedStars : 0;

        UpdateStars(stars);

        // =====================================
        // 3. TEMPORARY REWARD DISPLAY
        // =====================================

        bool gemUsesCardSlot = gemRewardText != null && cardRewardObject != null &&
            gemRewardText.transform.IsChildOf(cardRewardObject.transform);

        UpdateRewardObjects(
            true,
            true,
            gemUsesCardSlot
        );

        if (expRewardText != null)
        {
            SetRewardAmount(expRewardText,
                (isVictory ? expCollected : 0).ToString("N0"));
        }

        if (goldRewardText != null)
        {
            string amount = (isVictory ? goldCollected : 0).ToString("N0");
            if (gemRewardText == null && isVictory && roundManager.EarnedGems > 0)
                amount += $"  +{roundManager.EarnedGems} Gem";
            SetRewardAmount(goldRewardText, amount);
        }

        if (gemRewardText != null)
        {
            SetRewardAmount(gemRewardText,
                (isVictory ? roundManager.EarnedGems : 0).ToString("N0"));
        }

        if (cardRewardText != null && cardRewardText != gemRewardText)
        {
            cardRewardText.text = "x0";
        }

        // =====================================
        // 4. RESULT BUTTONS
        // =====================================

        UpdateButtons(isVictory);
        if (isVictory && roundManager.EarnedCard != null)
            ShowCardDrop(roundManager.EarnedCard);

        Debug.Log(
            $"Result: {(isVictory ? "WIN" : "LOSE")} | " +
            $"Damage Dealt: {battleStats.DamageDealt} | " +
            $"Damage Received: {battleStats.DamageReceived} | " +
            $"Kills: {battleStats.KillCount} | " +
            $"Gold: {goldCollected} | " +
            $"EXP: {expCollected}"
        );
    }

    private void ShowCardDrop(CardData card)
    {
        RectTransform parent = (RectTransform)GetComponentInParent<Canvas>().rootCanvas.transform;
        RectTransform popup = DropRect(parent, "Card Drop Notification", new Vector2(0.5f, 0.5f),
            new Vector2(570, 86), new Vector2(347, 209));
        var edge = popup.gameObject.AddComponent<Image>();
        edge.color = new Color32(201, 153, 79, 255);
        edge.raycastTarget = false;
        RectTransform body = DropRect(popup, "Inset", new Vector2(0.5f, 0.5f), Vector2.zero, new Vector2(339, 201));
        var background = body.gameObject.AddComponent<Image>();
        background.color = new Color32(33, 22, 49, 252);
        background.raycastTarget = false;

        RectTransform art = DropRect(body, "Card Artwork", new Vector2(0.5f, 0.5f),
            new Vector2(-99, -2), new Vector2(114, 146));
        var artwork = art.gameObject.AddComponent<Image>();
        artwork.sprite = card.cardSprite != null ? card.cardSprite : card.artwork;
        artwork.preserveAspect = true;
        artwork.raycastTarget = false;
        DropLabel(body, "CARD RECEIVED", 20, 63, new Color32(255, 218, 139, 255));
        DropLabel(body, card.cardName, 29, 12, Color.white);
        DropLabel(body, "Added to Collection", 18, -62, new Color32(179, 233, 205, 255));
        StartCoroutine(AnimateDrop(popup));
    }

    private static void SetRewardAmount(TMP_Text label, string value)
    {
        if (label == null) return;
        label.gameObject.SetActive(true);
        label.text = value;
        label.enableAutoSizing = false;
        label.fontSize = value != null && value.Length > 4 ? 24f : 34f;
        label.fontStyle = FontStyles.Bold;
        label.alignment = TextAlignmentOptions.Center;
        label.margin = Vector4.zero;
        label.raycastTarget = false;
    }

    private void DropLabel(Transform parent, string value, int size, float y, Color color)
    {
        RectTransform rect = DropRect(parent, value, new Vector2(0.5f, 0.5f), new Vector2(62, y), new Vector2(180, 54));
        var label = rect.gameObject.AddComponent<TextMeshProUGUI>();
        if (scoreText != null) label.font = scoreText.font;
        label.text = value;
        label.color = color;
        label.alignment = TextAlignmentOptions.Center;
        label.enableAutoSizing = true;
        label.fontSizeMin = 13;
        label.fontSizeMax = size;
        label.raycastTarget = false;
    }

    private static RectTransform DropRect(Transform parent, string name, Vector2 anchor, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = anchor;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static System.Collections.IEnumerator AnimateDrop(RectTransform popup)
    {
        Vector2 target = popup.anchoredPosition;
        Vector2 start = target + Vector2.down * 45f;
        const float duration = 0.3f;
        for (float elapsed = 0; elapsed < duration; elapsed += Time.unscaledDeltaTime)
        {
            popup.anchoredPosition = Vector2.Lerp(start, target, Mathf.SmoothStep(0f, 1f, elapsed / duration));
            yield return null;
        }
        popup.anchoredPosition = target;
    }

    private void ShowOutcomeLabel(bool isVictory)
    {
        if (resultTitleArtwork != null)
            resultTitleArtwork.enabled = false;

        if (outcomeLabel == null)
        {
            var label = new GameObject("Battle Outcome", typeof(RectTransform));
            label.transform.SetParent(transform, false);
            outcomeLabel = label.AddComponent<TextMeshProUGUI>();
            if (scoreText != null)
                outcomeLabel.font = scoreText.font;
            outcomeLabel.fontSize = 44;
            outcomeLabel.fontStyle = FontStyles.Bold;
            outcomeLabel.alignment = TextAlignmentOptions.Center;
            outcomeLabel.raycastTarget = false;
            RectTransform rect = outcomeLabel.rectTransform;
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 1f);
            rect.anchoredPosition = new Vector2(0f, -63f);
            rect.sizeDelta = new Vector2(440f, 58f);
        }

        outcomeLabel.text = isVictory ? "VICTORY" : "DEFEAT";
        outcomeLabel.color = isVictory
            ? new Color32(255, 219, 135, 255)
            : new Color32(255, 166, 171, 255);
    }

    // =========================================
    // ORIGINAL RESULT DATA / REWARD SYSTEM
    // =========================================

    public void ShowResultAndReward(BattleResultData result)
    {
        if (result == null)
        {
            Debug.LogWarning(
                "Không có dữ liệu kết quả trận đấu!"
            );
            return;
        }

        if (rewardSystem == null)
        {
            Debug.LogError(
                "ResultRewardUI: Chưa gán RewardSystem!"
            );
            return;
        }

        // =====================================
        // 1. DISPLAY STATISTICS
        // =====================================

        if (damageDealtText != null)
        {
            damageDealtText.text =
                result.damageDealt.ToString("N0");
        }

        if (damageReceivedText != null)
        {
            damageReceivedText.text =
                result.damageReceived.ToString("N0");
        }

        if (killCountText != null)
        {
            killCountText.text =
                result.killCount.ToString("N0");
        }

        if (goldEarnedText != null)
        {
            goldEarnedText.text =
                result.goldEarned.ToString("N0");
        }

        if (scoreText != null)
        {
            scoreText.text = result.score + " / 600";
        }

        // =====================================
        // 2. STARS
        // =====================================

        UpdateStars(result.star);

        // =====================================
        // 3. CALCULATE REWARD
        // =====================================

        rewardSystem.CalculateReward(result);

        int exp = rewardSystem.RewardExp;
        int gold = rewardSystem.RewardGold;
        int cards = rewardSystem.RewardCardCount;

        bool hasExp = result.star > 0;
        bool hasGold = result.star >= 2;
        bool hasCard = result.star >= 2;

        UpdateRewardObjects(
            hasExp,
            hasGold,
            hasCard
        );

        if (expRewardText != null)
        {
            expRewardText.text = "x" + exp;
        }

        if (goldRewardText != null)
        {
            goldRewardText.text = "x" + gold;
        }

        if (cardRewardText != null)
        {
            cardRewardText.text = "x" + cards;
        }

        // =====================================
        // 4. BUTTONS
        // =====================================

        UpdateButtons(result.star >= 2);
    }

    // =========================================
    // UPDATE STARS
    // =========================================

    private void UpdateStars(int earnedStars)
    {
        earnedStars = Mathf.Clamp(
            earnedStars,
            0,
            3
        );

        for (int i = 0; i < 3; i++)
        {
            bool isEarned = i < earnedStars;

            if (successStars != null &&
                i < successStars.Length &&
                successStars[i] != null)
            {
                successStars[i].gameObject.SetActive(
                    isEarned
                );
            }

            if (failStars != null &&
                i < failStars.Length &&
                failStars[i] != null)
            {
                failStars[i].gameObject.SetActive(
                    !isEarned
                );
            }
        }
    }

    // =========================================
    // UPDATE REWARD OBJECTS
    // =========================================

    private void UpdateRewardObjects(
        bool showExp,
        bool showGold,
        bool showCard)
    {
        if (expRewardObject != null)
            expRewardObject.SetActive(showExp);

        if (goldRewardObject != null)
            goldRewardObject.SetActive(showGold);

        if (cardRewardObject != null)
            cardRewardObject.SetActive(showCard);

        if (expRewardText != null)
            expRewardText.gameObject.SetActive(showExp);

        if (goldRewardText != null)
            goldRewardText.gameObject.SetActive(showGold);

        if (cardRewardText != null)
            cardRewardText.gameObject.SetActive(showCard);
    }

    // =========================================
    // UPDATE BUTTONS
    // =========================================

    private void UpdateButtons(bool canContinue)
    {
        if (nextButton != null)
            nextButton.SetActive(canContinue);

        if (againButton != null)
            againButton.SetActive(!canContinue);

        if (homeButton != null)
            homeButton.SetActive(true);
    }
}
