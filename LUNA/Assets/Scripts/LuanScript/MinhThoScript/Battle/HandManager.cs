using System.Collections.Generic;
using UnityEngine;

public class HandManager : MonoBehaviour
{
    [Header("Tham chiếu")]
    public DeckManager deckManager;
    public TurnManager turnManager;
    public CardManager cardManager;
    public RectTransform handContainer;
    public GameObject cardPrefab;

    [Header("Bố cục Hand - Fan")]
    public float cardSpacing = 70f;      // Khoảng cách giữa tâm các lá (thử 60~90)
    public float maxAngle = 18f;         // Góc xoay tối đa của 2 lá ngoài cùng
    public float arcHeight = 30f;        // Độ cong của hàng bài (0 = thẳng)
    public float cardPositionY = 0f;     // Offset Y chung của cả hàng bài

    private List<CardUI> spawnedCards = new List<CardUI>();

    private void OnEnable()
    {
        if (deckManager != null)
            deckManager.OnHandChanged += RefreshHand;

        if (turnManager != null)
            turnManager.OnEnergyChanged += UpdateCardAffordability;
    }

    private void OnDisable()
    {
        if (deckManager != null)
            deckManager.OnHandChanged -= RefreshHand;

        if (turnManager != null)
            turnManager.OnEnergyChanged -= UpdateCardAffordability;
    }

    private void Start()
    {
        if (deckManager != null)
            deckManager.InitializeDeck();
    }

    public void RefreshHand()
    {
        if (deckManager == null ||
            cardPrefab == null ||
            handContainer == null)
        {
            Debug.LogError(
                "HandManager: Thiếu DeckManager, CardPrefab hoặc HandContainer!",
                this
            );
            return;
        }

        List<CardUI> previousCards = spawnedCards;
        spawnedCards = new List<CardUI>();

        // Lọc các CardData hợp lệ
        List<CardData> validCards = new List<CardData>();

        for (int i = 0; i < deckManager.hand.Count; i++)
        {
            CardData data = deckManager.hand[i];

            if (data == null)
            {
                Debug.LogError(
                    $"HandManager: Hand[{i}] đang NULL!",
                    this
                );
                continue;
            }

            validCards.Add(data);
        }

        int count = validCards.Count;
        bool removingCards = count < previousCards.Count;

        for (int i = 0; i < count; i++)
        {
            // Preserve existing card views when the hand changes.
            int previousIndex = previousCards.FindIndex(view =>
                view != null && view.cardData == validCards[i] &&
                (!removingCards || view.GetComponent<CardDissolveUI>()?.LastPlaySucceeded != true));
            if (previousIndex >= 0)
            {
                CardUI existing = previousCards[previousIndex];
                previousCards.RemoveAt(previousIndex);
                LayoutCard(existing.GetComponent<RectTransform>(), i, count, false);
                existing.transform.SetSiblingIndex(i);
                CardDissolveUI dissolve = existing.GetComponent<CardDissolveUI>();
                if (dissolve == null || (!dissolve.IsPlaying && !dissolve.LastPlaySucceeded))
                {
                    existing.GetComponent<CardInputHandler>()?.SetSelectedVisual(false);
                    existing.SetDimmed(false);
                }
                spawnedCards.Add(existing);
                continue;
            }

            GameObject cardGO = Instantiate(
                cardPrefab,
                handContainer
            );

            CardUI cardUI = cardGO.GetComponent<CardUI>();

            if (cardUI == null)
            {
                Debug.LogError(
                    "HandManager: CardPrefab thiếu CardUI!",
                    cardGO
                );

                Destroy(cardGO);
                continue;
            }

            // Truyền dữ liệu Card
            cardUI.Setup(validCards[i]);

            CardInputHandler inputHandler =
                cardGO.GetComponent<CardInputHandler>();

            if (inputHandler != null)
            {
                inputHandler.Init(cardManager);
            }
            else
            {
                Debug.LogWarning(
                    "HandManager: CardPrefab thiếu CardInputHandler!",
                    cardGO
                );
            }

            RectTransform rt =
                cardGO.GetComponent<RectTransform>();

            LayoutCard(rt, i, count, true);

            rt.SetSiblingIndex(i);

            spawnedCards.Add(cardUI);
        }

        foreach (CardUI previous in previousCards)
        {
            if (previous == null) continue;
            previous.gameObject.SetActive(false);
            Destroy(previous.gameObject);
        }

        UpdateCardAffordability();
    }

    private void LayoutCard(RectTransform rt, int index, int count, bool initial)
    {
        if (count <= 0) return;

        // Chỉ có 1 lá
        if (count == 1)
        {
            ApplySlot(rt, new Vector2(0f, cardPositionY), Quaternion.identity, initial);
            return;
        }

        float mid = (count - 1) * 0.5f;
        float offset = index - mid;

        // X đều
        float x = offset * cardSpacing;

        // Y: giữa CAO hơn hai đầu (đổi dấu nếu muốn ngược lại)
        float y = (1f - Mathf.Abs(offset) / mid) * arcHeight;

        // Góc xoay
        float angle = offset * (maxAngle / mid);

        ApplySlot(rt, new Vector2(x, y + cardPositionY), Quaternion.Euler(0f, 0f, -angle), initial);
    }

    private void ApplySlot(RectTransform rt, Vector2 position, Quaternion rotation, bool initial)
    {
        CardInputHandler input = rt.GetComponent<CardInputHandler>();
        if (input != null)
            input.AnimateSlot(position, rotation, initial);
        else
        {
            rt.anchoredPosition = position;
            rt.localRotation = rotation;
        }
    }

    private Sprite lockIcon;
    private int firstLock = -1, secondLock = -1;

    // Slots follow hand layout order, independent of hover and duplicate card data.
    public void SealRandomSlots(Sprite icon)
    {
        lockIcon = icon;
        firstLock = secondLock = -1;
        int count = spawnedCards.Count;
        if (icon != null && count > 1)
        {
            firstLock = Random.Range(0, count);
            if (count > 2)
            {
                secondLock = Random.Range(0, count - 1);
                if (secondLock >= firstLock) secondLock++;
            }
        }
        UpdateCardAffordability();
    }

    public void UpdateCardAffordability()
    {
        if (turnManager == null) return;

        for (int i = 0; i < spawnedCards.Count; i++)
        {
            CardUI card = spawnedCards[i];
            if (card == null || card.cardData == null) continue;

            bool locked = (i == firstLock && spawnedCards.Count > 1) ||
                          (i == secondLock && spawnedCards.Count > 2);
            card.SetSlotLock(locked ? lockIcon : null);
            bool affordable = !card.IsSlotLocked && turnManager.CanAfford(card.cardData);
            card.SetDisabled(!affordable);
            card.SetInteractable(affordable);
        }
    }

    public void SetSelectedCard(CardUI selected)
    {
        foreach (CardUI card in spawnedCards)
        {
            if (card == null) continue;

            CardInputHandler inputHandler = card.GetComponent<CardInputHandler>();
            bool isSelected = card == selected;

            if (inputHandler != null)
                inputHandler.SetSelectedVisual(isSelected);

            card.SetDimmed(selected != null && !isSelected);
        }
    }

    [ContextMenu("TEST - Play First Affordable Card In Hand")]
    private void TestPlayFirstAffordableCard()
    {
        if (deckManager == null || turnManager == null)
        {
            Debug.LogWarning("HandManager TEST: Thiếu tham chiếu DeckManager hoặc TurnManager.");
            return;
        }

        CardData cardToPlay = null;

        foreach (CardData card in deckManager.hand)
        {
            if (turnManager.CanAfford(card))
            {
                cardToPlay = card;
                break;
            }
        }

        if (cardToPlay == null)
        {
            Debug.Log("HandManager TEST: Không có Card nào đủ Energy để chơi lúc này.");
            return;
        }

        turnManager.SpendEnergy(cardToPlay.cost);
        deckManager.PlayCard(cardToPlay);
        deckManager.DiscardCard(cardToPlay);

        Debug.Log("HandManager TEST: Đã chơi và discard Card '" + cardToPlay.cardName +
                   "' (Cost " + cardToPlay.cost + "). Energy còn lại: " + turnManager.currentEnergy + "/" + turnManager.maxEnergy);
    }
}