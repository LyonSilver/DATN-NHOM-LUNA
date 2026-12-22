using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using UnityEngine.InputSystem;
using TMPro;

public class IslandStagePanel : MonoBehaviour
{
    [Header("Tham chiếu")]
    [SerializeField] IslandSelector selector;
    [SerializeField] IslandStageManager islandManager;
    [SerializeField] CanvasGroup group;
    [SerializeField] RectTransform panelRect;

    [Header("Chữ")]
    [SerializeField] TMP_Text titleText;
    [SerializeField] TMP_Text descriptionText;
    [SerializeField] TMP_Text bestText;
    [SerializeField] TMP_Text rewardText;

    [Header("Nút")]
    [SerializeField] Button easyButton;
    [SerializeField] Button normalButton;
    [SerializeField] Button hardButton;
    [SerializeField] Button startButton;
    [SerializeField] Button closeButton;

    [Header("Chuyển động")]
    [SerializeField] float slideTime = 0.25f;

    StageData current;
    Difficulty difficulty = Difficulty.Normal;
    float shownX, hiddenX;
    bool isOpen;
    bool lockedPreview;
    bool startingStage;
    int openFrame;
    Coroutine slide;
    bool bestAutoSizing;
    float bestFontSize;
    float bestFontSizeMin;
    float bestFontSizeMax;

    static Color Hex(string h)
    {
        ColorUtility.TryParseHtmlString("#" + h, out Color c);
        return c;
    }

    void Awake()
    {
        if (islandManager == null) islandManager = FindFirstObjectByType<IslandStageManager>();
        if (bestText != null)
        {
            bestAutoSizing = bestText.enableAutoSizing;
            bestFontSize = bestText.fontSize;
            bestFontSizeMin = bestText.fontSizeMin;
            bestFontSizeMax = bestText.fontSizeMax;
        }
        shownX = panelRect.anchoredPosition.x;
        hiddenX = shownX + panelRect.rect.width + 80f;
        SetPosX(hiddenX);
        group.alpha = 0f;
        group.interactable = false;
        group.blocksRaycasts = false;

        if (easyButton != null) easyButton.onClick.AddListener(() => SetDifficulty(Difficulty.Easy));
        if (normalButton != null) normalButton.onClick.AddListener(() => SetDifficulty(Difficulty.Normal));
        if (hardButton != null) hardButton.onClick.AddListener(() => SetDifficulty(Difficulty.Hard));
        if (startButton != null) startButton.onClick.AddListener(StartStage);
        if (closeButton != null) closeButton.onClick.AddListener(Close);
    }

    void OnEnable()
    {
        if (selector != null) selector.StageChosen += Open;
        if (selector != null) selector.LockedStageChosen += OpenLocked;
        LunaLocalization.LanguageChanged += Refresh;
    }

    void OnDisable()
    {
        if (selector != null) selector.StageChosen -= Open;
        if (selector != null) selector.LockedStageChosen -= OpenLocked;
        LunaLocalization.LanguageChanged -= Refresh;
    }

    void SetPosX(float x)
    {
        Vector2 p = panelRect.anchoredPosition;
        p.x = x;
        panelRect.anchoredPosition = p;
    }

    public void Open(StageData data)
    {
        Show(data, false);
    }

    void OpenLocked(StageData data)
    {
        Show(data, true);
    }

    void Show(StageData data, bool showLockedPreview)
    {
        if (data == null) return;
        current = data;
        lockedPreview = showLockedPreview;
        isOpen = true;
        openFrame = Time.frameCount;
        difficulty = GameSession.SavedDifficulty;
        if (!_SaveSystem.Load().Get(data.stageId).CanPlay(difficulty))
            difficulty = Difficulty.Normal;

        if (selector != null) selector.InputLocked = true;

        titleText.text = LunaLocalization.Translate(data.displayName) +
            (data.isBossStage ? (LunaLocalization.IsVietnamese ? "  [TRÙM]" : "  [BOSS]") : "") +
            (lockedPreview ? (LunaLocalization.IsVietnamese ? "  ·  ĐANG KHÓA" : "  ·  LOCKED") : "");

        Refresh();
        StartSlide(true);
    }

    public void Close()
    {
        if (!isOpen) return;
        isOpen = false;
        if (selector != null) selector.InputLocked = false;
        StartSlide(false);
    }

    void SetDifficulty(Difficulty d)
    {
        if (current == null || !_SaveSystem.Load().Get(current.stageId).CanPlay(d)) return;
        difficulty = d;
        GameSession.RememberDifficulty(d);
        Refresh();
    }

    void Paint(Button b, bool on)
    {
        if (b == null) return;
        b.image.color = on ? Hex("F5C242") : Hex("4A4A55");
        TMP_Text t = b.GetComponentInChildren<TMP_Text>();
        if (t != null) t.color = on ? Hex("1B0F3A") : Hex("F4EEDC");
    }

    void Refresh()
    {
        Paint(easyButton, !lockedPreview && difficulty == Difficulty.Easy);
        Paint(normalButton, !lockedPreview && difficulty == Difficulty.Normal);
        Paint(hardButton, !lockedPreview && difficulty == Difficulty.Hard);

        if (current == null) return;
        StageProgress progress = _SaveSystem.Load().Get(current.stageId);
        bool hardUnlocked = progress.CanPlay(Difficulty.Hard);
        hardButton.interactable = !lockedPreview && hardUnlocked;
        if (easyButton != null) easyButton.interactable = !lockedPreview;
        if (normalButton != null) normalButton.interactable = !lockedPreview;
        if (startButton != null) startButton.interactable = !lockedPreview;
        TMP_Text hardLabel = hardButton.GetComponentInChildren<TMP_Text>();
        if (hardLabel != null) hardLabel.text = "Hard";
        bestText.text = lockedPreview ? BuildUnlockRequirement(current) :
            $"Easy {progress.easyStars}/3   •   Normal {progress.normalStars}/3   •   Hard {progress.hardStars}/3";
        bestText.text = LunaLocalization.Translate(bestText.text);
        bestText.enableAutoSizing = lockedPreview || bestAutoSizing;
        bestText.fontSizeMin = lockedPreview ? Mathf.Min(20f, bestFontSize) : bestFontSizeMin;
        bestText.fontSizeMax = lockedPreview ? bestFontSize : bestFontSizeMax;
        descriptionText.text = LunaLocalization.Translate(current.GetEncounterPreview(difficulty));
        rewardText.text = LunaLocalization.Translate(current.GetRewardPreview(difficulty, progress.cleared,
            progress.hardStars > 0, progress.Stars(difficulty) == 0) +
            (hardUnlocked ? "" : "\nHard locked: earn 3 stars on Normal"));
    }

    string BuildUnlockRequirement(StageData data)
    {
        _SaveData save = _SaveSystem.Load();
        IslandStage previousIsland = null;
        if (islandManager != null && islandManager.Islands != null)
        {
            IslandStage[] islands = islandManager.Islands;
            for (int i = 0; i < islands.Length; i++)
            {
                if (islands[i] == null || islands[i].Data != data) continue;
                if (i > 0) previousIsland = islands[i - 1];
                break;
            }
        }

        if (previousIsland != null && previousIsland.Data != null &&
            !save.Get(previousIsland.Data.stageId).cleared)
        {
            string previousName = LunaLocalization.Translate(previousIsland.Data.displayName);
            return LunaLocalization.IsVietnamese
                ? $"Hoàn thành đảo trước: {previousName}."
                : $"Clear previous island: {previousName}.";
        }

        if (save.playerLevel < data.requiredPlayerLevel)
        {
            return LunaLocalization.IsVietnamese
                ? $"Cần đạt cấp {data.requiredPlayerLevel} (hiện tại: {save.playerLevel})."
                : $"Reach level {data.requiredPlayerLevel} (current level {save.playerLevel}).";
        }

        return LunaLocalization.IsVietnamese
            ? "Hoàn thành đảo phía trước."
            : "Clear the previous island.";
    }

    void StartStage()
    {
        if (startingStage || lockedPreview || current == null || !_SaveSystem.Load().Get(current.stageId).CanPlay(difficulty)) return;
        GameSession.CurrentStage = current;
        GameSession.RememberDifficulty(difficulty);

        string scene = current.sceneToLoad;
        if (Application.CanStreamedLevelBeLoaded(scene))
        {
            startingStage = true;
            SceneManager.LoadScene(SkipCutscene.RouteStage(scene, difficulty));
        }
        else
            Debug.LogWarning("Scene \"" + scene + "\" chưa có trong Build Settings (xem Bước 9).");
    }

    void StartSlide(bool show)
    {
        if (slide != null) StopCoroutine(slide);
        slide = StartCoroutine(Slide(show));
    }

    IEnumerator Slide(bool show)
    {
        group.blocksRaycasts = show;
        group.interactable = show;

        float fromX = panelRect.anchoredPosition.x;
        float toX = show ? shownX : hiddenX;
        float fromA = group.alpha;
        float toA = show ? 1f : 0f;

        float e = 0f;
        while (e < slideTime)
        {
            e += Time.deltaTime;
            float k = Mathf.SmoothStep(0f, 1f, e / slideTime);
            SetPosX(Mathf.Lerp(fromX, toX, k));
            group.alpha = Mathf.Lerp(fromA, toA, k);
            yield return null;
        }
        SetPosX(toX);
        group.alpha = toA;
    }

    void Update()
    {
        if (!isOpen || Time.frameCount == openFrame) return;
        Keyboard k = Keyboard.current;
        if (k == null) return;

        if (k.escapeKey.wasPressedThisFrame) Close();
        else if (k.enterKey.wasPressedThisFrame || k.numpadEnterKey.wasPressedThisFrame) StartStage();
        else if (k.digit1Key.wasPressedThisFrame) SetDifficulty(Difficulty.Easy);
        else if (k.digit2Key.wasPressedThisFrame) SetDifficulty(Difficulty.Normal);
        else if (k.digit3Key.wasPressedThisFrame) SetDifficulty(Difficulty.Hard);
    }
}
