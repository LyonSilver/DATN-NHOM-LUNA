using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Drives the already-serialized Events scene. It updates text and sprites only;
/// no panels, buttons, cards, or other UI objects are created at runtime.
/// </summary>
public sealed class EventsSceneController : MonoBehaviour
{
    [Header("Daily Trial")]
    [SerializeField] private StageData[] challengeStages;
    [SerializeField] private TMP_Text challengeHeader;
    [SerializeField] private TMP_Text featuredStageLabel;
    [SerializeField] private TMP_Text challengeRulesLabel;
    [SerializeField] private TMP_Text challengeRewardLabel;
    [SerializeField] private TMP_Text challengeStatusLabel;
    [SerializeField] private TMP_Text challengeCountdownLabel;
    [SerializeField] private Button startChallengeButton;
    [SerializeField] private TMP_Text startChallengeButtonLabel;

    [Header("Winter Star Festival")]
    [SerializeField] private TMP_Text winterHeader;
    [SerializeField] private TMP_Text winterDescriptionLabel;
    [SerializeField] private TMP_Text winterProgressLabel;
    [SerializeField] private TMP_Text winterStatusLabel;
    [SerializeField] private Image[] winterStarIcons;
    [SerializeField] private Sprite winterStarLitSprite;
    [SerializeField] private Sprite winterStarDimSprite;
    [SerializeField] private Button claimWinterChestButton;
    [SerializeField] private TMP_Text claimWinterChestButtonLabel;
    [SerializeField] private UIWinterBorderSnow winterBorderSnow;

    [Header("Page")]
    [SerializeField] private TMP_Text pageTitleLabel;
    [SerializeField] private TMP_Text pageSubtitleLabel;
    [SerializeField] private TMP_Text accountLabel;
    [SerializeField] private TMP_Text pageFeedbackLabel;
    [SerializeField] private Button backButton;

    private EventsHubState state;
    private string feedback;
    private float feedbackExpiresAt;
    private float nextRefreshAt;

    private void OnEnable()
    {
        if (startChallengeButton) startChallengeButton.onClick.AddListener(StartChallenge);
        if (claimWinterChestButton) claimWinterChestButton.onClick.AddListener(ClaimWinterChest);
        if (backButton) backButton.onClick.AddListener(BackToLobby);
        _SaveSystem.ProfileChanged += Refresh;
        LunaLocalization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        if (startChallengeButton) startChallengeButton.onClick.RemoveListener(StartChallenge);
        if (claimWinterChestButton) claimWinterChestButton.onClick.RemoveListener(ClaimWinterChest);
        if (backButton) backButton.onClick.RemoveListener(BackToLobby);
        _SaveSystem.ProfileChanged -= Refresh;
        LunaLocalization.LanguageChanged -= Refresh;
    }

    private void Update()
    {
        if (Time.unscaledTime < nextRefreshAt) return;
        nextRefreshAt = Time.unscaledTime + 1f;
        Refresh();
    }

    private void Refresh()
    {
        if (!this || !isActiveAndEnabled) return;
        state = DailyEventsService.GetState(challengeStages);
        bool vi = LunaLocalization.IsVietnamese;
        if (winterBorderSnow) winterBorderSnow.SetFestivalActive(state.WinterEventActive);

        Set(pageTitleLabel, vi ? "SỰ KIỆN" : "EVENTS");
        Set(pageSubtitleLabel, vi
            ? "Thử thách, phần thưởng và Lễ hội Sao Đông"
            : "Trials, rewards and the Winter Star Festival");

        Set(accountLabel, state.SignedIn
            ? vi ? $"TÀI KHOẢN · {LocalPlayerAccount.ActiveName}" : $"ACCOUNT · {LocalPlayerAccount.ActiveName}"
            : vi ? "ĐĂNG NHẬP ĐỂ LƯU TIẾN TRÌNH" : "SIGN IN TO SAVE PROGRESS");

        Set(challengeHeader, vi ? "THỬ THÁCH HÔM NAY" : "TODAY'S TRIAL");
        Set(featuredStageLabel, state.FeaturedStage != null
            ? LunaLocalization.Translate(state.FeaturedStage.displayName)
            : vi ? "Chưa có màn chơi khả dụng" : "No playable stage is available");
        Set(challengeRulesLabel, vi
            ? "Thắng màn được chọn ở Normal và đạt 3 sao.\nLuật ngày: dùng tối đa 1 hiệu ứng hồi máu."
            : "Win the featured island on Normal with 3 stars.\nDaily rule: use at most one healing effect.");
        Set(challengeRewardLabel, vi
            ? $"THƯỞNG · +{DailyEventsService.ChallengeBonusCoins} Coin" +
              (state.WinterEventActive ? " · +1 Sao Đông" : "")
            : $"REWARD · +{DailyEventsService.ChallengeBonusCoins} Coins" +
              (state.WinterEventActive ? " · +1 Winter Star" : ""));

        string challengeStatus;
        if (!state.SignedIn)
            challengeStatus = vi ? "Đăng nhập tài khoản để bắt đầu." : "Sign in to start this account-bound trial.";
        else if (state.PersistenceError)
            challengeStatus = vi ? "Không thể lưu thử thách. Hãy thử lại." : "Could not save today's trial. Please try again.";
        else if (state.FeaturedStage == null)
            challengeStatus = vi ? "Chưa gán màn chơi thử thách." : "No featured stage is assigned.";
        else if (state.ChallengeCompleted)
            challengeStatus = vi ? "ĐÃ HOÀN THÀNH · Thử thách ngày mai sẽ đổi lúc 13:00." : "COMPLETED · The next trial arrives at 13:00 ICT.";
        else
            challengeStatus = vi ? "Mỗi tài khoản nhận thưởng một lần mỗi ngày." : "One reward per account each event day.";
        Set(challengeStatusLabel, challengeStatus);

        if (startChallengeButton)
            startChallengeButton.interactable = state.SignedIn && !state.PersistenceError &&
                !state.ChallengeCompleted && state.FeaturedStage != null;
        Set(startChallengeButtonLabel, state.ChallengeCompleted
            ? vi ? "ĐÃ HOÀN THÀNH" : "COMPLETED"
            : !state.SignedIn
                ? vi ? "ĐĂNG NHẬP ĐỂ THỬ" : "SIGN IN TO PLAY"
            : vi ? "VÀO THỬ THÁCH" : "ENTER TRIAL");

        Set(winterHeader, vi ? "LỄ HỘI SAO ĐÔNG" : "WINTER STAR FESTIVAL");
        string winterDescription = state.WinterEventActive
            ? vi ? "Giành 7 Sao Đông bằng cách hoàn thành thử thách ngày.\nMỗi thử thách chỉ tặng 1 Sao Đông."
                 : "Earn 7 Winter Stars by completing daily trials.\nEach completed trial grants one star."
            : vi ? "Lễ hội mùa đông sẽ quay lại vào tháng 12."
                 : "The Winter Star Festival returns each December.";
        Set(winterDescriptionLabel, winterDescription);
        Set(winterProgressLabel, state.WinterEventActive
            ? vi ? $"Sao Đông  {state.WinterSnowflakes}/{DailyEventsService.WinterStarGoal}"
                 : $"WINTER STARS  {state.WinterSnowflakes}/{DailyEventsService.WinterStarGoal}"
            : vi ? "LỄ HỘI ĐANG TẠM NGHỈ" : "FESTIVAL IS RESTING");

        if (winterStarIcons != null)
        {
            for (int i = 0; i < winterStarIcons.Length; i++)
            {
                Image icon = winterStarIcons[i];
                if (!icon) continue;
                bool lit = state.WinterEventActive && i < state.WinterSnowflakes;
                if (winterStarLitSprite) icon.sprite = lit ? winterStarLitSprite : winterStarDimSprite;
                icon.color = lit ? Color.white : new Color(0.62f, 0.7f, 0.88f, 0.72f);
            }
        }

        string winterStatus = state.WinterEventActive
            ? !state.SignedIn
                ? vi ? "Đăng nhập để lưu Sao Đông và nhận rương." : "Sign in to save Winter Stars and claim the chest."
                : state.CanClaimWinterChest
                ? vi ? "Rương đã sẵn sàng. Nhận trước khi lễ hội kết thúc!" : "Your chest is ready. Claim it before the festival ends!"
                : state.WinterChestClaimed
                    ? vi ? "ĐÃ NHẬN RƯƠNG MÙA ĐÔNG" : "WINTER CHEST CLAIMED"
                    : vi ? $"Rương mở ở mốc {DailyEventsService.WinterStarGoal} Sao Đông."
                         : $"Chest unlocks at {DailyEventsService.WinterStarGoal} Winter Stars."
            : vi ? "Thử thách ngày vẫn tiếp tục sau mùa lễ." : "Daily trials continue after the holiday season.";
        Set(winterStatusLabel, winterStatus);
        if (claimWinterChestButton)
            claimWinterChestButton.interactable = state.CanClaimWinterChest;
        Set(claimWinterChestButtonLabel, state.WinterChestClaimed
            ? vi ? "ĐÃ NHẬN" : "CLAIMED"
            : !state.SignedIn
                ? vi ? "ĐĂNG NHẬP ĐỂ LƯU" : "SIGN IN TO SAVE"
            : vi ? "NHẬN RƯƠNG · 250 COIN + 3 GEM" : "CLAIM CHEST · 250 COINS + 3 GEMS");

        DateTime eventDayEndUtc = DateTime.ParseExact(state.ChallengeDayKey, "yyyy-MM-dd",
            System.Globalization.CultureInfo.InvariantCulture).AddDays(1).AddHours(DailyEventsService.ResetHourUtc);
        TimeSpan challengeRemaining = eventDayEndUtc - DateTime.UtcNow;
        Set(challengeCountdownLabel, vi
            ? $"ĐỔI THỬ THÁCH SAU  {FormatRemaining(challengeRemaining)}  ·  13:00 ICT"
            : $"NEXT TRIAL IN  {FormatRemaining(challengeRemaining)}  ·  13:00 ICT");

        if (!string.IsNullOrEmpty(feedback) && Time.unscaledTime <= feedbackExpiresAt)
            Set(pageFeedbackLabel, feedback);
        else
        {
            if (!string.IsNullOrEmpty(feedback)) feedback = "";
            Set(pageFeedbackLabel, "");
        }
    }

    private void StartChallenge()
    {
        Refresh();
        if (state == null || state.FeaturedStage == null || state.ChallengeCompleted) return;
        if (!Application.CanStreamedLevelBeLoaded(state.FeaturedStage.sceneToLoad))
        {
            ShowFeedback(LunaLocalization.IsVietnamese
                ? "Màn chơi chưa có trong Build Settings." : "The featured stage is missing from Build Settings.");
            return;
        }
        if (!DailyEventsService.BeginChallenge(state))
        {
            ShowFeedback(LunaLocalization.IsVietnamese
                ? "Không thể bắt đầu thử thách cho tài khoản này." : "Could not start the trial for this account.");
            return;
        }

        GameSession.CurrentStage = state.FeaturedStage;
        GameSession.CurrentDifficulty = Difficulty.Normal;
        SceneManager.LoadScene(SkipCutscene.RouteStage(state.FeaturedStage.sceneToLoad, GameSession.CurrentDifficulty));
    }

    private void ClaimWinterChest()
    {
        bool claimed = DailyEventsService.TryClaimWinterChest(out string message);
        ShowFeedback(LocalizeFeedback(message, claimed));
        Refresh();
    }

    private static string LocalizeFeedback(string message, bool claimed)
    {
        if (!LunaLocalization.IsVietnamese) return message;
        if (claimed) return "Đã nhận Rương Mùa Đông: +250 Coin và +3 Gem.";
        if (message.Contains("Sign in")) return "Đăng nhập tài khoản để nhận thưởng.";
        if (message.Contains("seven Winter Stars")) return "Cần đủ 7 Sao Đông để mở rương.";
        if (message.Contains("not active")) return "Lễ hội Sao Đông hiện không hoạt động.";
        return "Không thể lưu phần thưởng. Hãy thử lại.";
    }

    private void BackToLobby() => SceneManager.LoadScene("ChaosCardLobbyScene");

    private void ShowFeedback(string value)
    {
        feedback = value;
        feedbackExpiresAt = Time.unscaledTime + 6f;
        Set(pageFeedbackLabel, value);
    }

    private static void Set(TMP_Text target, string value)
    {
        if (target && target.text != value) target.text = value;
    }

    private static string FormatRemaining(TimeSpan remaining)
    {
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
        int hours = (int)Math.Floor(remaining.TotalHours);
        return $"{hours:00}:{remaining.Minutes:00}:{remaining.Seconds:00}";
    }
}
