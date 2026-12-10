using System.Collections.Generic;
using UnityEngine;

public class DeckManager : MonoBehaviour
{
    private const string DrawAudioResourcePath = "Audio/KenneyRpgAudio/";
    private static AudioClip[] drawAudioClips;

    private AudioSource drawAudioSource;
    private int previousDrawAudioIndex = -1;

    [Header("Master Card Pool")]
    [Tooltip("Bộ bài mặc định dùng khi test trực tiếp Scene Battle")]
    public List<CardData> masterDeck = new List<CardData>();

    [Header("Equipped Deck Settings")]
    [SerializeField] private bool useEquippedDeck = true;
    [SerializeField] private CardLevelWeights levelWeights;
    [SerializeField, Range(0f, 1f)] private float metalDrawChance = 0.2f;
    private int battleStageOrder = 3;

    [Header("Cấu hình Hand")]
    public int handLimit = 4;

    [Header("Runtime State (Chỉ để xem)")]
    public List<CardData> drawPile = new List<CardData>();
    public List<CardData> hand = new List<CardData>();
    public List<CardData> discardPile = new List<CardData>();
    public List<CardData> exhaustedCards = new List<CardData>();

    public event System.Action OnHandChanged;

    private void Awake()
    {
        if (drawAudioClips == null)
        {
            drawAudioClips = new AudioClip[]
            {
                Resources.Load<AudioClip>(DrawAudioResourcePath + "bookFlip1"),
                Resources.Load<AudioClip>(DrawAudioResourcePath + "bookFlip2"),
                Resources.Load<AudioClip>(DrawAudioResourcePath + "bookFlip3")
            };
        }

        drawAudioSource = gameObject.AddComponent<AudioSource>();
        drawAudioSource.playOnAwake = false;
        drawAudioSource.spatialBlend = 0f;
        FantasyAudioChannelSource.Attach(drawAudioSource, FantasyAudioChannelSource.Channel.SFX, 0.28f);
    }

    // =====================================
    // INITIALIZE DECK
    // =====================================

    public void InitializeDeck()
    {
        drawPile.Clear();
        hand.Clear();
        discardPile.Clear();
        exhaustedCards.Clear();

        // Giới hạn tối đa 4 Card trên tay.
        handLimit = 4;

        // Lấy nguồn Card để sử dụng trong trận.
        List<CardData> battleDeck = GetBattleDeck();
        if (levelWeights == null)
            levelWeights = Resources.Load<CardLevelWeights>("CardLevelWeights");
        RoundManager roundManager = FindFirstObjectByType<RoundManager>();
        StageData stage = roundManager != null ? roundManager.ActiveStage : GameSession.CurrentStage;
        battleStageOrder = stage != null ? stage.order : 3;
        int levelCap = levelWeights != null
            ? levelWeights.GetMaximumLevelForStage(battleStageOrder)
            : Mathf.Clamp(battleStageOrder + 1, 2, 4);

        // Đưa Card vào Draw Pile.
        for (int i = 0; i < battleDeck.Count; i++)
        {
            CardData card = battleDeck[i];

            if (card == null)
            {
                Debug.LogWarning(
                    $"DeckManager: Card [{i}] đang NULL!",
                    this
                );

                continue;
            }

            if (card.level <= levelCap && !drawPile.Contains(card))
                drawPile.Add(card);
        }

        // Xáo bài ngẫu nhiên.
        ShuffleDeck();

        // Rút tối đa 4 Card đầu trận.
        int drawCount = Mathf.Min(
            handLimit,
            drawPile.Count
        );

        for (int i = 0; i < drawCount; i++)
        {
            CardData card = PickNextCard();

            drawPile.Remove(card);

            hand.Add(card);
        }

        // Cập nhật Hand UI một lần.
        OnHandChanged?.Invoke();

        Debug.Log(
            $"DeckManager: Khởi tạo thành công! | " +
            $"Tổng Deck: {battleDeck.Count} | " +
            $"Hand: {hand.Count}/{handLimit} | " +
            $"Draw Pile: {drawPile.Count}"
        );

        LogState();
    }

    // =====================================
    // GET BATTLE DECK
    // =====================================

    private List<CardData> GetBattleDeck()
    {
        EquippedDeckManager equippedDeck =
            EquippedDeckManager.Instance;

        // Lấy Card đã trang bị từ Inventory.
        if (useEquippedDeck)
        {
            List<CardData> equippedCards =
                equippedDeck != null
                    ? equippedDeck.GetEquippedCards()
                    : EquippedDeckManager.ReadSavedDeck(_SaveSystem.Load());

            List<CardData> validCards =
                new List<CardData>();

            foreach (CardData card in equippedCards)
            {
                if (card == null)
                    continue;

                if (validCards.Contains(card) || !card.IsOfficialCard)
                    continue;

                validCards.Add(card);

                // Không vượt quá 10 Card.
                if (validCards.Count >=
                    EquippedDeckManager.MaxEquippedCards)
                {
                    break;
                }
            }

            if (validCards.Count == 0)
            {
                Debug.LogWarning(
                    "DeckManager: Người chơi chưa Equip Card!"
                );
            }

            Debug.Log(
                $"DeckManager: Sử dụng Equipped Deck " +
                $"({validCards.Count}/10 Card)"
            );

            if (validCards.Count > 0)
                return validCards;
        }

        // Dùng Master Deck khi test trực tiếp Battle.
        Debug.Log(
            "DeckManager: Sử dụng Master Deck mặc định."
        );

        List<CardData> officialMaster = masterDeck != null
            ? masterDeck.FindAll(card => card != null && card.IsOfficialCard)
            : new List<CardData>();

        if (officialMaster.Count > 0)
            return officialMaster;

        CardDatabase officialDatabase =
            Resources.Load<CardDatabase>("OfficialCardDatabase");

        if (officialDatabase != null)
        {
            List<CardData> starter = officialDatabase.GetStoreCards()
                .FindAll(card => card != null && card.element != CardElement.Metal);

            if (starter.Count > 0)
            {
                Debug.LogWarning("DeckManager: Dùng bộ bài chính thức dự phòng vì Deck trang bị đang rỗng.");
                return starter;
            }
        }

        return new List<CardData>();
    }

    // =====================================
    // SHUFFLE DECK
    // =====================================

    public void ShuffleDeck()
    {
        // Fisher-Yates Shuffle.
        for (int i = drawPile.Count - 1; i > 0; i--)
        {
            int randomIndex = Random.Range(0, i + 1);

            CardData temp = drawPile[i];

            drawPile[i] = drawPile[randomIndex];

            drawPile[randomIndex] = temp;
        }
    }

    // =====================================
    // DRAW CARD
    // =====================================

    public void DrawCard()
    {
        // Không được vượt quá 4 Card.
        if (hand.Count >= handLimit)
        {
            Debug.Log(
                $"DeckManager: Hand đã đầy " +
                $"({handLimit} Card)!"
            );

            return;
        }

        // Nếu hết bài thì xáo lại bài đã bỏ.
        if (drawPile.Count == 0)
        {
            ReshuffleDiscardIntoDeck();
        }

        // Nếu vẫn không có Card.
        if (drawPile.Count == 0)
        {
            Debug.Log(
                "DeckManager: Không còn Card để rút!"
            );

            return;
        }

        CardData drawnCard = PickNextCard();

        drawPile.Remove(drawnCard);

        hand.Add(drawnCard);

        OnHandChanged?.Invoke();
        PlayDrawFeedback();

        Debug.Log(
            $"DRAW CARD: {drawnCard.cardName} | " +
            $"Hand: {hand.Count}/{handLimit}"
        );
    }

    private void PlayDrawFeedback()
    {
        if (drawAudioSource == null || drawAudioClips == null || drawAudioClips.Length == 0)
            return;

        int firstAvailable = -1;
        int availableCount = 0;
        for (int i = 0; i < drawAudioClips.Length; i++)
        {
            if (drawAudioClips[i] == null) continue;
            if (firstAvailable < 0) firstAvailable = i;
            availableCount++;
        }

        if (availableCount == 0) return;

        bool canAvoidPrevious = availableCount > 1 &&
            previousDrawAudioIndex >= 0 && previousDrawAudioIndex < drawAudioClips.Length &&
            drawAudioClips[previousDrawAudioIndex] != null;
        int pick = Random.Range(0, availableCount - (canAvoidPrevious ? 1 : 0));
        for (int i = 0; i < drawAudioClips.Length; i++)
        {
            if (drawAudioClips[i] == null) continue;
            if (canAvoidPrevious && i == previousDrawAudioIndex) continue;
            if (pick-- == 0)
            {
                previousDrawAudioIndex = i;
                drawAudioSource.pitch = Random.Range(0.96f, 1.05f);
                drawAudioSource.PlayOneShot(drawAudioClips[i]);
                return;
            }
        }

        previousDrawAudioIndex = firstAvailable;
        drawAudioSource.pitch = 1f;
        drawAudioSource.PlayOneShot(drawAudioClips[firstAvailable]);
    }

    private CardData PickNextCard()
    {
        List<CardData> metal = drawPile.FindAll(card => card.element == CardElement.Metal);
        List<CardData> regular = drawPile.FindAll(card => card.element != CardElement.Metal);
        if (metal.Count > 0 && (regular.Count == 0 || Random.value < metalDrawChance))
            return metal[Random.Range(0, metal.Count)];

        CardData weighted = levelWeights != null ? levelWeights.PickWeighted(regular, battleStageOrder) : null;
        return weighted != null ? weighted : regular[0];
    }

    // =====================================
    // PLAY CARD
    // =====================================

    public void PlayCard(CardData card)
    {
        if (card == null)
            return;

        if (!hand.Contains(card))
        {
            Debug.LogWarning(
                "DeckManager: Card không nằm trong Hand!"
            );

            return;
        }

        hand.Remove(card);

        OnHandChanged?.Invoke();
    }

    // =====================================
    // DISCARD CARD
    // =====================================

    public void DiscardCard(CardData card)
    {
        if (card == null)
            return;

        if (card.IsOneTimeBattleCard)
        {
            if (!exhaustedCards.Contains(card))
                exhaustedCards.Add(card);
            return;
        }

        if (!discardPile.Contains(card))
            discardPile.Add(card);
    }

    // =====================================
    // RESHUFFLE DISCARD
    // =====================================

    public void ReshuffleDiscardIntoDeck()
    {
        if (discardPile.Count == 0)
            return;

        for (int i = 0; i < discardPile.Count; i++)
        {
            CardData card = discardPile[i];
            if (card != null && !card.IsOneTimeBattleCard && !exhaustedCards.Contains(card))
                drawPile.Add(card);
        }

        discardPile.Clear();

        ShuffleDeck();

        Debug.Log(
            "DeckManager: Đã xáo Discard Pile " +
            "vào Draw Pile."
        );
    }

    // =====================================
    // TEST INITIALIZE
    // =====================================

    [ContextMenu("TEST - Initialize Deck")]
    public void TestInitializeDeck()
    {
        InitializeDeck();

        LogState();
    }

    // =====================================
    // TEST DRAW CARD
    // =====================================

    [ContextMenu("TEST - Draw 1 Card")]
    public void TestDrawCard()
    {
        DrawCard();

        LogState();
    }

    // =====================================
    // TEST PLAY AND DISCARD
    // =====================================

    [ContextMenu("TEST - Play & Discard First Card In Hand")]
    public void TestPlayAndDiscardFirstCard()
    {
        if (hand.Count == 0)
        {
            Debug.Log(
                "DeckManager TEST: Hand đang rỗng!"
            );

            return;
        }

        CardData card = hand[0];

        PlayCard(card);

        DiscardCard(card);

        LogState();
    }

    // =====================================
    // TEST EMPTY DRAW PILE
    // =====================================

    [ContextMenu("TEST - Force Empty Draw Pile")]
    public void TestForceEmptyDrawPile()
    {
        drawPile.Clear();

        Debug.Log(
            "DeckManager TEST: Đã làm rỗng Draw Pile."
        );
    }

    // =====================================
    // LOG STATE
    // =====================================

    private void LogState()
    {
        string handNames = "";

        foreach (CardData card in hand)
        {
            if (card == null)
                continue;

            handNames += card.cardName + ", ";
        }

        Debug.Log(
            $"Hand ({hand.Count}/{handLimit}): " +
            $"{handNames} | " +
            $"Draw Pile: {drawPile.Count} | " +
            $"Discard Pile: {discardPile.Count}"
        );
    }
}
