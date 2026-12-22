using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.UI;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public sealed class GachaSceneController : MonoBehaviour
{
    [SerializeField] private Sprite background;
    [SerializeField] private Sprite portal;
    [SerializeField] private Sprite summonButton;
    [SerializeField] private Sprite summonPrimaryButton;
    [SerializeField] private Sprite summonGem;
    [SerializeField] private AudioClip summonSfx;
    [SerializeField] private AudioClip revealSfx;
    [SerializeField] private CardDatabase cardDatabase;
    [SerializeField, Min(1)] private int singlePullGem = 10;
    [SerializeField, Min(1)] private int tenPullGem = 90;
    [SerializeField, Range(0f, 100f)] private float summonPercent = 5f;
    [SerializeField] private Vector4 standardLevelWeights = new Vector4(50f, 40f, 25f, 15f);
    [SerializeField] private TMP_Text gachaResult;
    [SerializeField] private TMP_Text gachaBalance;
    [SerializeField] private Button closeButton;
    [SerializeField] private Button singlePullButton;
    [SerializeField] private Button tenPullButton;
    private bool pulling;
    private static readonly List<GachaReward> lastGachaRewards = new List<GachaReward>(10);
    private CardInventory cardInventory;
    private CurrencyManager currencyManager;
    private AudioSource gachaAudio;
    private static string rewardProfile;
    private static int selectedIndex;
    private static int rewardPullCount;
    private static readonly Vector2 SummonSize = new Vector2(1740, 1010);
    private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);
    private static readonly Color Ink = new Color32(30, 21, 44, 255);
    private static readonly Color Gold = new Color32(255, 222, 149, 255);
    private static readonly Color Cream = new Color32(249, 235, 218, 255);

    private readonly List<CanvasGroup> rewardTiles = new List<CanvasGroup>(10);
    [SerializeField] private RectTransform rewardsGrid;
    [SerializeField] private Image detailImage;
    [SerializeField] private TMP_Text detailName;
    [SerializeField] private TMP_Text detailLevel;
    [SerializeField] private TMP_Text detailDescription;
    [SerializeField] private TMP_Text gachaFeedback;
    private Outline selectedReward;

    private readonly struct GachaReward
    {
        public readonly CardData Card;
        public readonly bool Converted;

        public GachaReward(CardData card, bool converted)
        {
            Card = card;
            Converted = converted;
        }
    }

    private void Start()
    {
        if (Application.isPlaying)
        {
            gachaAudio = GetComponent<AudioSource>();
            if (gachaAudio == null) gachaAudio = gameObject.AddComponent<AudioSource>();
            gachaAudio.playOnAwake = false;
            gachaAudio.loop = false;
            gachaAudio.spatialBlend = 0f;
            FantasyAudioChannelSource.Attach(gachaAudio, FantasyAudioChannelSource.Channel.SFX, 0.65f);

            currencyManager = CurrencyManager.Instance;
            cardInventory = CardInventory.Instance;
            string profile = LocalPlayerAccount.DataRoot + "/" + LocalPlayerAccount.ActiveId;
            int pullCount = _SaveSystem.Load().gachaPulls;
            if (rewardProfile != profile || rewardPullCount != pullCount)
            {
                lastGachaRewards.Clear();
                selectedIndex = 0;
            }
            rewardProfile = profile;
        }

        EnsureInputSystem();

        BindBoardActions();
        RefreshGachaBalance();
        RefreshGachaTiles();
    }

#if UNITY_EDITOR
    public void CreateEditableLayout()
    {
        if (transform.Find("Summoning Canvas") != null) return;
        EnsureInputSystem();
        var canvasObject = new GameObject("Summoning Canvas", typeof(RectTransform), typeof(Canvas),
            typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvasObject.transform.SetParent(transform, false);
        canvasObject.GetComponent<Canvas>().renderMode = RenderMode.ScreenSpaceOverlay;
        CanvasScaler scaler = canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.Expand;

        RectTransform backdrop = GachaRect(canvasObject.transform, "Summoning Hall", Vector2.zero, Vector2.zero);
        Stretch(backdrop);
        GachaImage(backdrop, null, new Color32(13, 9, 22, 255));
        RectTransform scenery = GachaRect(backdrop, "Hall Art", Vector2.zero, Vector2.zero);
        Stretch(scenery);
        GachaImage(scenery, background, new Color32(122, 103, 139, 255));
        if (background != null)
        {
            var aspect = scenery.gameObject.AddComponent<AspectRatioFitter>();
            aspect.aspectMode = AspectRatioFitter.AspectMode.EnvelopeParent;
            aspect.aspectRatio = background.rect.width / background.rect.height;
        }
        RectTransform shade = GachaRect(backdrop, "Hall Shade", Vector2.zero, Vector2.zero);
        Stretch(shade);
        GachaImage(shade, null, new Color32(13, 8, 24, 121));

        RectTransform summonWindow = GachaRect(canvasObject.transform, "Summon Layout", Vector2.zero, SummonSize);
        closeButton = GachaButton(GachaRect(summonWindow, "Close Event", new Vector2(-739, 445), new Vector2(242, 68)),
            summonButton, "BACK TO SHOP", CloseGacha);
        GachaText(summonWindow, LunaLocalization.Translate("Metal Summon"), new Vector2(0, 448), new Vector2(720, 88), 72, Gold).fontStyle = FontStyles.Bold;
        gachaFeedback = GachaText(summonWindow, LunaLocalization.Translate("Choose a card to see its skill. Use Gems to summon."), new Vector2(0, 384),
            new Vector2(840, 37), 28, Cream);
        RectTransform wallet = Plate(summonWindow, "Gem Wallet", new Vector2(744, 445), new Vector2(234, 61));
        GachaImage(GachaRect(wallet, "Gem Icon", new Vector2(-80, 0), new Vector2(36, 36)), summonGem, Color.white);
        gachaBalance = GachaText(wallet, "", new Vector2(19, 0), new Vector2(142, 43), 30, Gold);
        gachaBalance.alignment = TextAlignmentOptions.MidlineRight;

        RectTransform gallery = Plate(summonWindow, "Rewards", new Vector2(-278, 24), new Vector2(1164, 634));
        Image atmosphere = GachaImage(GachaRect(gallery, "Summon Portal", new Vector2(0, -25), new Vector2(877, 550)),
            portal, new Color32(153, 123, 201, 92));
        atmosphere.preserveAspect = true;
        gachaResult = GachaText(gallery, LunaLocalization.Translate("Featured cards"), new Vector2(-4, 275), new Vector2(1070, 52), 39, Gold);
        gachaResult.alignment = TextAlignmentOptions.MidlineLeft;
        rewardsGrid = GachaRect(gallery, "Reward Grid", new Vector2(0, -29), new Vector2(1110, 516));
        CreateTemplates();

        RectTransform spotlight = Plate(summonWindow, "Card Preview", new Vector2(596, 24), new Vector2(532, 634));
        RectTransform artMat = Plate(spotlight, "Art Frame", new Vector2(0, 123), new Vector2(408, 342));
        detailImage = GachaImage(GachaRect(artMat, "Preview Art", Vector2.zero, new Vector2(390, 326)), null, Color.white);
        detailImage.preserveAspect = true;
        detailName = GachaText(spotlight, "", new Vector2(0, -83), new Vector2(438, 57), 44, Gold);
        detailName.fontStyle = FontStyles.Bold;
        detailLevel = GachaText(spotlight, "", new Vector2(0, -139), new Vector2(437, 37), 26, Cream);
        detailDescription = GachaText(spotlight, "", new Vector2(0, -227), new Vector2(434, 119), 27, Cream);
        detailDescription.alignment = TextAlignmentOptions.TopLeft;
        detailDescription.textWrappingMode = TextWrappingModes.Normal;
        detailDescription.fontSizeMin = 18;

        RectTransform footer = Plate(summonWindow, "Summon Controls", new Vector2(0, -406), new Vector2(1718, 176));
        RectTransform odds = GachaRect(footer, "Drop Rates", new Vector2(-378, 1), new Vector2(876, 123));
        GachaText(odds, LunaLocalization.Translate("Drop rates"), new Vector2(0, 39), new Vector2(860, 32), 28, Gold).alignment =
            TextAlignmentOptions.MidlineLeft;
        TMP_Text oddsText = GachaText(odds, GetGachaOdds(), new Vector2(0, -2), new Vector2(860, 52), 24, Cream);
        oddsText.alignment = TextAlignmentOptions.MidlineLeft;
        oddsText.textWrappingMode = TextWrappingModes.Normal;
        oddsText.fontSizeMin = 21;
        TMP_Text duplicateText = GachaText(odds,
            LunaLocalization.Translate($"Duplicate cards convert to {GameEconomy.DuplicateCardCoins} Coin each."),
            new Vector2(0, -45), new Vector2(860, 24), 20, new Color32(224, 205, 234, 255));
        duplicateText.alignment = TextAlignmentOptions.MidlineLeft;

        singlePullButton = PullButton(footer, "Pull One", summonButton, 1, singlePullGem, new Vector2(267, 0), Cream);
        tenPullButton = PullButton(footer, "Pull Ten", summonPrimaryButton, 10, tenPullGem,
            new Vector2(635, 0), new Color32(49, 27, 26, 255));

        RefreshGachaBalance();
    }
#endif

    private void BindBoardActions()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(CloseGacha);
        }
        if (singlePullButton != null)
        {
            singlePullButton.onClick.AddListener(() => StartGachaPull(1));
        }
        if (tenPullButton != null)
        {
            tenPullButton.onClick.AddListener(() => StartGachaPull(10));
        }
    }

    private void EnsureInputSystem()
    {
        EventSystem eventSystem = EventSystem.current;
        if (eventSystem == null)
            eventSystem = FindFirstObjectByType<EventSystem>();
        if (eventSystem == null)
        {
            var events = new GameObject("Summoning Event System", typeof(EventSystem));
            events.transform.SetParent(transform, false);
            eventSystem = events.GetComponent<EventSystem>();
        }
        if (!Application.isPlaying ||
            eventSystem.GetComponent<StandaloneInputModule>() != null ||
            eventSystem.GetComponent<InputSystemUIInputModule>() != null) return;
        eventSystem.gameObject.AddComponent<StandaloneInputModule>();
    }

    private void RefreshGachaTiles()
    {
        if (lastGachaRewards.Count > 0)
        {
            BuildGachaTiles(lastGachaRewards, false, true);
            FinishGachaReveal();
            return;
        }
        if (cardDatabase == null) return;
        var featured = new List<GachaReward>();
        foreach (CardData card in cardDatabase.GetStoreCards())
            if (card != null && card.IsOfficialCard && card.element == CardElement.Metal)
                featured.Add(new GachaReward(card, false));
        BuildGachaTiles(featured, false, false);
    }

    private Button PullButton(Transform parent, string name, Sprite sprite, int count, int price, Vector2 position, Color color)
    {
        RectTransform rect = GachaRect(parent, name, position, new Vector2(334, 97));
        Button button = GachaButton(rect, sprite, "", () => StartGachaPull(count));
        TMP_Text action = GachaText(rect, LunaLocalization.Translate($"Summon ×{count}"), new Vector2(0, 15), new Vector2(271, 43), 34, color);
        action.fontStyle = FontStyles.Bold;
        GachaText(rect, $"{price} Gems", new Vector2(0, -22), new Vector2(230, 29), 23, color);
        return button;
    }

    private void CloseGacha()
    {
        SceneManager.LoadScene("shop");
    }

    private void LateUpdate()
    {
        if (Keyboard.current?.escapeKey.wasPressedThisFrame == true) CloseGacha();
    }

    private static void Stretch(RectTransform rect)
    {
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = rect.offsetMax = Vector2.zero;
    }

    private static RectTransform Plate(Transform parent, string name, Vector2 position, Vector2 size)
    {
        RectTransform rect = GachaRect(parent, name, position, size);
        GachaImage(rect, null, new Color32(126, 88, 132, 255));
        GachaImage(GachaRect(rect, "Inset", Vector2.zero, size - new Vector2(4, 4)), null, Ink);
        return rect;
    }

    private void RefreshGachaBalance()
    {
        if (gachaBalance != null)
            gachaBalance.text = currencyManager == null ? "—" : currencyManager.GetGem().ToString("N0");
    }

    [SerializeField] private Button singleTemplate, featuredTemplate, compactTemplate;
    [SerializeField] private Vector2 compactSpacing = new Vector2(218, 256);
    [SerializeField] private float featuredSpacing = 263;

    private void CreateTemplates()
    {
        singleTemplate = CreateTile("Single Reward Template", new Vector2(322, 475), false);
        featuredTemplate = CreateTile("Featured Reward Template", new Vector2(243, 402), false);
        compactTemplate = CreateTile("Compact Reward Template", new Vector2(202, 242), true);
    }

    private Button CreateTile(string title, Vector2 size, bool compact)
    {
        RectTransform tile = GachaRect(rewardsGrid, title, Vector2.zero, size);
        var button = GachaButton(tile, null, "", null);
        Outline outline = tile.gameObject.AddComponent<Outline>();
        outline.effectColor = Gold;
        outline.effectDistance = new Vector2(3, -3);
        outline.enabled = false;
        GachaImage(GachaRect(tile, "Card Surface", Vector2.zero, size - new Vector2(6, 6)),
            null, new Color32(38, 25, 54, 255));
        float footerHeight = compact ? 64 : 88;
        Vector2 artSize = new Vector2(size.x - 20, size.y - footerHeight - 14);
        GachaImage(GachaRect(tile, "Card Art", new Vector2(0, footerHeight * 0.5f - 1), artSize),
            null, Color.white).preserveAspect = true;
        GachaImage(GachaRect(tile, "Card Divider", new Vector2(0, -size.y * 0.5f + footerHeight),
            new Vector2(size.x - 20, 2)), null, Gold);
        GachaText(tile, "Card", new Vector2(0, -size.y * 0.5f + footerHeight * 0.66f),
            new Vector2(size.x - 20, compact ? 29 : 42), compact ? 22 : 27, Cream).name = "Title";
        GachaText(tile, "Lv. 1", new Vector2(0, -size.y * 0.5f + footerHeight * 0.24f),
            new Vector2(size.x - 20, 24), 20, Gold).name = "Level";
        tile.gameObject.AddComponent<CanvasGroup>();
        tile.gameObject.SetActive(false);
        return button;
    }

    private void BuildGachaTiles(IReadOnlyList<GachaReward> rewards, bool hidden, bool restored)
    {
        foreach (CanvasGroup tile in rewardTiles)
        {
            tile.gameObject.SetActive(false);
            Destroy(tile.gameObject);
        }
        rewardTiles.Clear();
        singleTemplate.gameObject.SetActive(false);
        featuredTemplate.gameObject.SetActive(false);
        compactTemplate.gameObject.SetActive(false);
        selectedReward = null;

        for (int index = 0; index < rewards.Count; index++)
        {
            GachaReward reward = rewards[index];
            CardData card = reward.Card;
            bool single = rewards.Count == 1;
            bool compact = rewards.Count > 5;
            int columns = compact ? 5 : rewards.Count;
            int column = index % columns;
            int row = index / columns;
            float pitch = compact ? compactSpacing.x : featuredSpacing;
            Button button = Instantiate(single ? singleTemplate : compact ? compactTemplate : featuredTemplate, rewardsGrid);
            var tile = (RectTransform)button.transform;
            tile.name = "Reward " + (index + 1);
            tile.anchoredPosition += new Vector2((column - (columns - 1) * .5f) * pitch,
                compact ? (.5f - row) * compactSpacing.y : 0);
            bool metal = card.element == CardElement.Metal;
            var surface = (Image)button.targetGraphic;
            surface.color = ElementAccent(card.element);
            Outline outline = tile.GetComponent<Outline>();
            outline.enabled = false;
            int slot = index;
            button.onClick.AddListener(() =>
            {
                selectedIndex = slot;
                ShowGachaDetail(reward, outline);
            });

            tile.Find("Card Art").GetComponent<Image>().sprite = card.cardSprite != null ? card.cardSprite : card.artwork;
            tile.Find("Card Divider").GetComponent<Image>().color = surface.color;
            tile.Find("Title").GetComponent<TMP_Text>().text = LunaLocalization.CardName(card);
            string levelLabel = LunaLocalization.IsVietnamese ? "Cấp" : "Lv.";
            string cardLevel = reward.Converted ? $"+{GameEconomy.DuplicateCardCoins} Coin"
                : $"{LunaLocalization.Translate(card.element.ToString())} · {levelLabel} {(metal ? 4 : card.level)}";
            var level = tile.Find("Level").GetComponent<TMP_Text>();
            level.text = cardLevel;
            level.color = reward.Converted ? Gold : surface.color;
            CanvasGroup group = tile.GetComponent<CanvasGroup>();
            tile.gameObject.SetActive(true);
            group.alpha = hidden ? 0f : 1f;
            group.interactable = group.blocksRaycasts = !hidden;
            rewardTiles.Add(group);
        }

        if (!hidden && rewards.Count > 0)
        {
            int selected = restored ? Mathf.Clamp(selectedIndex, 0, rewards.Count - 1) : 0;
            ShowGachaDetail(rewards[selected], rewardTiles[selected].GetComponent<Outline>());
        }
    }

    private static Color ElementAccent(CardElement element)
    {
        return element switch
        {
            CardElement.Fire => new Color32(237, 136, 129, 255),
            CardElement.Water => new Color32(135, 188, 246, 255),
            CardElement.Wood => new Color32(143, 210, 166, 255),
            CardElement.Earth => new Color32(223, 170, 125, 255),
            _ => Gold
        };
    }

    private void ShowGachaDetail(GachaReward reward, Outline outline)
    {
        if (selectedReward != null) selectedReward.enabled = false;
        selectedReward = outline;
        selectedReward.enabled = true;
        CardData card = reward.Card;
        detailImage.sprite = card.cardSprite != null ? card.cardSprite : card.artwork;
        detailImage.enabled = detailImage.sprite != null;
        detailName.text = LunaLocalization.CardName(card);
        string levelLabel = LunaLocalization.IsVietnamese ? "Cấp" : "Lv.";
        string rarity = LunaLocalization.Translate(card.rarity.ToString());
        string mana = LunaLocalization.IsVietnamese ? "Năng lượng" : "Mana";
        detailLevel.text = $"{LunaLocalization.Translate(card.element.ToString())}  •  {rarity}  •  {levelLabel} {card.level}  •  {card.cost} {mana}";
        detailDescription.text = reward.Converted ? LunaLocalization.Translate($"Ownership limit reached. Converted to {GameEconomy.DuplicateCardCoins} Coin.")
            : LunaLocalization.CardDescription(card);
    }

    private IEnumerator RevealGacha()
    {
        gachaResult.text = "SUMMONING…";
        BuildGachaTiles(lastGachaRewards, true, false);
        yield return new WaitForSecondsRealtime(0.18f);
        for (int index = 0; index < rewardTiles.Count; index++)
        {
            CanvasGroup tile = rewardTiles[index];
            Vector3 fullSize = tile.transform.localScale;
            const float flipTime = 0.09f;
            for (float elapsed = 0f; elapsed < flipTime; elapsed += Time.unscaledDeltaTime)
            {
                float progress = Mathf.SmoothStep(0f, 1f, elapsed / flipTime);
                tile.alpha = progress;
                tile.transform.localScale = new Vector3(fullSize.x * Mathf.Lerp(0.35f, 1f, progress),
                    fullSize.y, fullSize.z);
                yield return null;
            }
            tile.alpha = 1f;
            tile.transform.localScale = fullSize;
            PlayGachaSfx(revealSfx, 0.38f, Random.Range(0.96f, 1.04f));
            yield return new WaitForSecondsRealtime(0.09f);
        }
        int featured = lastGachaRewards.FindIndex(reward => reward.Card.element == CardElement.Metal);
        selectedIndex = Mathf.Max(0, featured);
        FinishGachaReveal();
    }

    private void FinishGachaReveal()
    {
        for (int index = 0; index < rewardTiles.Count; index++)
        {
            rewardTiles[index].alpha = 1f;
            rewardTiles[index].transform.localScale = Vector3.one;
            rewardTiles[index].interactable = rewardTiles[index].blocksRaycasts = true;
        }
        selectedIndex = Mathf.Clamp(selectedIndex, 0, lastGachaRewards.Count - 1);
        ShowGachaDetail(lastGachaRewards[selectedIndex], rewardTiles[selectedIndex].GetComponent<Outline>());
        int coins = lastGachaRewards.FindAll(reward => reward.Converted).Count * GameEconomy.DuplicateCardCoins;
        string result = coins > 0 ? $"{lastGachaRewards.Count} rewards   ·   +{coins} Coin"
            : lastGachaRewards.Count == 1 ? "1 card revealed" : $"{lastGachaRewards.Count} cards revealed";
        gachaResult.text = LunaLocalization.Translate(result);
        pulling = false;
        singlePullButton.interactable = tenPullButton.interactable = true;
    }

    private static RectTransform GachaRect(Transform parent, string name, Vector2 position, Vector2 size)
    {
        var rect = (RectTransform)new GameObject(name, typeof(RectTransform)).transform;
        rect.SetParent(parent, false);
        rect.anchorMin = rect.anchorMax = Center;
        rect.anchoredPosition = position;
        rect.sizeDelta = size;
        return rect;
    }

    private static Image GachaImage(RectTransform rect, Sprite sprite, Color color)
    {
        Image image = rect.gameObject.AddComponent<Image>();
        image.sprite = sprite;
        image.color = color;
        image.raycastTarget = false;
        if (sprite != null && sprite.border != Vector4.zero)
            image.type = Image.Type.Sliced;
        return image;
    }

    private static TMP_Text GachaText(Transform parent, string text, Vector2 position, Vector2 size, int fontSize, Color color)
    {
        TMP_Text label = GachaRect(parent, "Label", position, size).gameObject.AddComponent<TextMeshProUGUI>();
        label.text = text;
        label.alignment = TextAlignmentOptions.Center;
        label.color = color;
        label.fontSize = fontSize;
        label.enableAutoSizing = true;
        label.textWrappingMode = TextWrappingModes.NoWrap;
        label.fontSizeMin = fontSize * 0.7f;
        label.fontSizeMax = fontSize;
        label.raycastTarget = false;
        return label;
    }

    private static Button GachaButton(RectTransform rect, Sprite sprite, string text, UnityAction click)
    {
        Image image = GachaImage(rect, sprite, sprite == null ? new Color32(102, 61, 107, 255) : Color.white);
        image.raycastTarget = true;
        var button = rect.gameObject.AddComponent<Button>();
        button.targetGraphic = image;
        if (click != null) button.onClick.AddListener(click);
        ColorBlock colors = button.colors;
        colors.highlightedColor = new Color32(255, 231, 192, 255);
        colors.selectedColor = colors.highlightedColor;
        colors.pressedColor = new Color32(195, 165, 132, 255);
        colors.disabledColor = new Color32(120, 108, 118, 255);
        button.colors = colors;
        if (!string.IsNullOrEmpty(text))
        {
            TMP_Text label = GachaText(rect, text, Vector2.zero, rect.sizeDelta * 0.86f, 23, Color.white);
            label.fontStyle = FontStyles.Bold;
            label.textWrappingMode = TextWrappingModes.NoWrap;
        }
        return button;
    }

    private void PlayGachaSfx(AudioClip clip, float volume = 0.65f, float pitch = 1f)
    {
        if (clip == null || gachaAudio == null || !gachaAudio.isActiveAndEnabled) return;
        gachaAudio.pitch = pitch;
        gachaAudio.PlayOneShot(clip, volume);
        gachaAudio.pitch = 1f;
    }

    private string GetGachaOdds()
    {
        float total = 0f;
        for (int level = 0; level < 4; level++) total += Mathf.Max(0f, standardLevelWeights[level]);
        float GetLevelPercent(int level) => total > 0f
            ? (100f - summonPercent) * Mathf.Max(0f, standardLevelWeights[level]) / total
            : (100f - summonPercent) / 4f;

        string metalLabel = LunaLocalization.IsVietnamese ? "Kim" : "Metal";
        string levelLabel = LunaLocalization.IsVietnamese ? "Cấp" : "Lv.";
        string firstLine = $"{metalLabel} {summonPercent:0.##}%   •   {levelLabel} 1 {GetLevelPercent(0):0.##}%   •   {levelLabel} 2 {GetLevelPercent(1):0.##}%";
        string secondLine = $"{levelLabel} 3 {GetLevelPercent(2):0.##}%   •   {levelLabel} 4 {GetLevelPercent(3):0.##}%";
        return firstLine + "\n" + secondLine;
    }

    private void StartGachaPull(int count)
    {
        if (pulling) return;
        int cost = Mathf.Max(1, count == 1 ? singlePullGem : tenPullGem);
        if (cardInventory == null || currencyManager == null || cardDatabase == null)
        {
            ShowGachaError("Summoning is unavailable.");
            return;
        }

        if (!currencyManager.HasEnoughGem(cost))
        {
            ShowGachaError($"Not enough Gems · {cost} required, {currencyManager.GetGem()} available.");
            return;
        }

        var pool = new List<CardData>[5];
        for (int i = 0; i < pool.Length; i++) pool[i] = new List<CardData>();
        foreach (CardData card in cardDatabase.GetStoreCards())
            if (card != null && card.IsOfficialCard)
                pool[card.element == CardElement.Metal ? 4 : Mathf.Clamp(card.level - 1, 0, 3)].Add(card);
        foreach (List<CardData> group in pool)
            if (group.Count == 0)
            {
                ShowGachaError("The summon catalog is unavailable.");
                return;
            }

        PlayGachaSfx(summonSfx);
        pulling = true;
        gachaFeedback.text = "Select any revealed card to inspect it.";
        gachaFeedback.color = Cream;
        singlePullButton.interactable = tenPullButton.interactable = false;
        lastGachaRewards.Clear();
        selectedIndex = 0;
        var prizes = new List<CardData>(count);
        for (int i = 0; i < count; i++)
        {
            bool summon = summonPercent >= 100f || Random.value * 100f < summonPercent;
            int group = summon ? 4 : RollStandardLevel();
            prizes.Add(pool[group][Random.Range(0, pool[group].Count)]);
        }

        int duplicateCoins = 0;
        bool committed = _SaveSystem.TryCommitTransaction(save =>
        {
            if (!currencyManager.TrySpend(save, 0, cost)) return false;
            for (int i = 0; i < prizes.Count; i++)
            {
                CardData prize = prizes[i];
                bool converted = !cardInventory.CanAddCard(prize) || !cardInventory.AddCard(prize, persist: false);
                if (converted) duplicateCoins = (int)System.Math.Min(int.MaxValue,
                    (long)duplicateCoins + GameEconomy.DuplicateCardCoins);
                lastGachaRewards.Add(new GachaReward(prize, converted));
            }
            save.coin = (int)System.Math.Min(int.MaxValue, (long)Mathf.Max(0, save.coin) + duplicateCoins);
            save.gachaPulls = (int)System.Math.Min(int.MaxValue, (long)save.gachaPulls + count);
            return true;
        });
        if (!committed)
        {
            lastGachaRewards.Clear();
            pulling = false;
            singlePullButton.interactable = tenPullButton.interactable = true;
            RefreshGachaBalance();
            ShowGachaError("Could not save the summon. No Gems were spent; try again.");
            return;
        }

        rewardPullCount = _SaveSystem.Load().gachaPulls;
        RefreshGachaBalance();
        StartCoroutine(RevealGacha());
    }

    private void ShowGachaError(string message)
    {
        gachaFeedback.text = LunaLocalization.Translate(message);
        gachaFeedback.color = new Color32(255, 178, 171, 255);
    }

    private int RollStandardLevel()
    {
        float total = 0f;
        for (int i = 0; i < 4; i++) total += Mathf.Max(0f, standardLevelWeights[i]);
        if (total <= 0f) return Random.Range(0, 4);
        float roll = Random.value * total;
        int fallback = 0;
        for (int i = 0; i < 4; i++)
        {
            float weight = Mathf.Max(0f, standardLevelWeights[i]);
            if (weight <= 0f) continue;
            fallback = i;
            roll -= weight;
            if (roll < 0f) return i;
        }
        return fallback;
    }

}
