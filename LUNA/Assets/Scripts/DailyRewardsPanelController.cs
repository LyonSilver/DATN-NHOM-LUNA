using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[Serializable]
public sealed class DailyRewardCardVisual
{
    public TMP_Text dayLabel;
    public TMP_Text amountLabel;
    public TMP_Text stateLabel;
    public Image cardBackground;
    public Image coinIcon;
    public Image gemIcon;
}

/// <summary>
/// Drives only the already-serialized DailyRewardsPanel children in ChaosCardLobbyScene.
/// It never creates or destroys UI during Play mode.
/// </summary>
public sealed class DailyRewardsPanelController : MonoBehaviour
{
    [Header("Serialized Lobby Objects")]
    public Button openButton;
    public GameObject panelRoot;
    public Button closeButton;
    public Button claimButton;
    public TMP_Text titleLabel;
    public TMP_Text subtitleLabel;
    public TMP_Text progressLabel;
    public TMP_Text gemBalanceLabel;
    public TMP_Text statusLabel;
    public TMP_Text timerLabel;
    public TMP_Text claimButtonLabel;
    public DailyRewardCardVisual[] dayCards = new DailyRewardCardVisual[7];

    [Header("Recovery Confirmation")]
    public GameObject recoveryConfirmRoot;
    public TMP_Text recoveryConfirmTitle;
    public TMP_Text recoveryConfirmMessage;
    public TMP_Text recoveryConfirmButtonLabel;
    public Button recoveryConfirmButton;
    public Button recoveryCancelButton;

    private string feedback;
    private float feedbackExpiresAt;
    private float nextRefreshAt;

    private void Awake()
    {
        if (panelRoot) panelRoot.SetActive(false);
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(false);
    }

    private void OnEnable()
    {
        if (openButton) openButton.onClick.AddListener(OpenPanel);
        if (closeButton) closeButton.onClick.AddListener(ClosePanel);
        if (claimButton) claimButton.onClick.AddListener(ClaimButtonPressed);
        if (recoveryConfirmButton) recoveryConfirmButton.onClick.AddListener(ConfirmRecovery);
        if (recoveryCancelButton) recoveryCancelButton.onClick.AddListener(CancelRecovery);

        _SaveSystem.ProfileChanged += Refresh;
        LunaLocalization.LanguageChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        _SaveSystem.ProfileChanged -= Refresh;
        LunaLocalization.LanguageChanged -= Refresh;

        if (openButton) openButton.onClick.RemoveListener(OpenPanel);
        if (closeButton) closeButton.onClick.RemoveListener(ClosePanel);
        if (claimButton) claimButton.onClick.RemoveListener(ClaimButtonPressed);
        if (recoveryConfirmButton) recoveryConfirmButton.onClick.RemoveListener(ConfirmRecovery);
        if (recoveryCancelButton) recoveryCancelButton.onClick.RemoveListener(CancelRecovery);
    }

    private void Update()
    {
        if (!panelRoot || !panelRoot.activeSelf || Time.unscaledTime < nextRefreshAt) return;
        nextRefreshAt = Time.unscaledTime + 1f;
        Refresh();
    }

    private void OpenPanel()
    {
        feedback = "";
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(false);
        if (panelRoot) panelRoot.SetActive(true);
        Refresh();
    }

    private void ClosePanel()
    {
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(false);
        if (panelRoot) panelRoot.SetActive(false);
    }

    private void ClaimButtonPressed()
    {
        DailyRewardState state = DailyRewardsService.GetState();
        if (!state.SignedIn || !state.CanClaim) return;

        if (state.NeedsRecovery)
        {
            ShowRecoveryConfirmation(state);
            return;
        }

        CompleteClaim();
    }

    private void ShowRecoveryConfirmation(DailyRewardState state)
    {
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(true);
        bool vietnamese = LunaLocalization.IsVietnamese;
        DailyReward reward = DailyRewardsService.GetReward(state.DayToClaim);
        if (recoveryConfirmTitle)
            recoveryConfirmTitle.text = vietnamese ? "KHÔI PHỤC CHUỖI ĐIỂM DANH?" : "RESTORE YOUR STREAK?";
        if (recoveryConfirmMessage)
        {
            string value = FormatReward(reward, vietnamese);
            recoveryConfirmMessage.text = vietnamese
                ? $"Dùng {DailyRewardsService.RecoveryGemCost} Gem để giữ chuỗi và nhận Ngày {state.DayToClaim}: {value}.\nCòn {FormatRemaining(state.RecoveryExpiresUtc - DateTime.UtcNow)} để khôi phục."
                : $"Spend {DailyRewardsService.RecoveryGemCost} Gems to keep your streak and claim Day {state.DayToClaim}: {value}.\n{FormatRemaining(state.RecoveryExpiresUtc - DateTime.UtcNow)} left to recover.";
        }
        if (recoveryConfirmButtonLabel)
            recoveryConfirmButtonLabel.text = vietnamese ? "DÙNG 10 GEM" : "SPEND 10 GEMS";
    }

    private void ConfirmRecovery()
    {
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(false);
        CompleteClaim();
    }

    private void CancelRecovery()
    {
        if (recoveryConfirmRoot) recoveryConfirmRoot.SetActive(false);
    }

    private void CompleteClaim()
    {
        bool claimed = DailyRewardsService.TryClaimToday(out DailyReward reward, out bool usedRecovery,
            out string message);
        bool vietnamese = LunaLocalization.IsVietnamese;
        if (claimed)
        {
            string value = FormatReward(reward, vietnamese);
            feedback = usedRecovery
                ? vietnamese
                    ? $"Đã khôi phục chuỗi. Nhận Ngày {reward.Day}: {value} · Đã dùng 10 Gem."
                    : $"Streak restored. Day {reward.Day}: {value} · 10 Gems used."
                : vietnamese
                    ? $"Đã nhận thưởng Ngày {reward.Day}: {value}."
                    : $"Day {reward.Day} claimed: {value}.";
        }
        else
        {
            feedback = LocalizeServiceMessage(message);
        }

        feedbackExpiresAt = Time.unscaledTime + 6f;
        Refresh();
    }

    private void Refresh()
    {
        if (!this || !isActiveAndEnabled) return;
        DailyRewardState state = DailyRewardsService.GetState();
        bool vietnamese = LunaLocalization.IsVietnamese;

        Set(titleLabel, vietnamese ? "ĐIỂM DANH 7 NGÀY" : "7-DAY DAILY REWARDS");
        Set(subtitleLabel, vietnamese
            ? "Đăng nhập mỗi ngày để giữ chuỗi và nhận quà Fantasy"
            : "Log in each day to keep your streak and claim Fantasy rewards");
        Set(progressLabel, vietnamese
            ? $"CHUỖI  {state.ProgressDay}/7"
            : $"STREAK  {state.ProgressDay}/7");
        Set(gemBalanceLabel, vietnamese ? $"GEM  {state.Gems:N0}" : $"GEMS  {state.Gems:N0}");

        string status = BuildStatus(state, vietnamese);
        if (!string.IsNullOrEmpty(feedback) && Time.unscaledTime <= feedbackExpiresAt)
            status = feedback;
        else if (!string.IsNullOrEmpty(feedback))
            feedback = "";
        Set(statusLabel, status);

        string timer;
        if (state.NeedsRecovery)
        {
            TimeSpan remaining = state.RecoveryExpiresUtc - DateTime.UtcNow;
            timer = vietnamese
                ? $"THỜI GIAN KHÔI PHỤC  {FormatRemaining(remaining)}  ·  Hết hạn sẽ về Ngày 1"
                : $"RECOVERY WINDOW  {FormatRemaining(remaining)}  ·  Expiry resets to Day 1";
        }
        else
        {
            TimeSpan untilReset = DateTime.UtcNow.Date.AddDays(1) - DateTime.UtcNow;
            timer = vietnamese
                ? $"LÀM MỚI SAU  {FormatRemaining(untilReset)}  ·  00:00 UTC / 07:00 VN"
                : $"NEXT RESET  {FormatRemaining(untilReset)}  ·  00:00 UTC";
        }
        Set(timerLabel, timer);

        if (claimButton)
        {
            claimButton.interactable = state.SignedIn && state.CanClaim &&
                (!state.NeedsRecovery || state.Gems >= DailyRewardsService.RecoveryGemCost);
        }
        Set(claimButtonLabel, BuildClaimButtonLabel(state, vietnamese));
        RefreshCards(state, vietnamese);
    }

    private string BuildStatus(DailyRewardState state, bool vietnamese)
    {
        if (!state.SignedIn)
            return vietnamese
                ? "Đăng nhập tài khoản ở sảnh để lưu tiến trình điểm danh riêng."
                : "Sign in at the lobby to save attendance to your account.";
        if (state.PersistenceError)
            return vietnamese
                ? "Không thể lưu thời hạn khôi phục. Kiểm tra dung lượng và thử lại."
                : "Could not save the recovery timer. Check storage and try again.";
        if (state.ClockMovedBackwards)
            return vietnamese
                ? "Chưa tới ngày điểm danh tiếp theo. Kiểm tra giờ hệ thống."
                : "The next attendance day has not started. Check your device clock.";
        if (state.ClaimedToday)
            return vietnamese
                ? "Bạn đã nhận thưởng hôm nay. Hẹn gặp lại sau giờ làm mới."
                : "Today's reward is claimed. Come back after the daily reset.";
        if (state.NeedsRecovery)
        {
            if (state.Gems < DailyRewardsService.RecoveryGemCost)
                return vietnamese
                    ? $"Bạn đã lỡ một ngày. Cần thêm {DailyRewardsService.RecoveryGemCost - state.Gems} Gem để khôi phục trong 24 giờ."
                    : $"You missed one day. You need {DailyRewardsService.RecoveryGemCost - state.Gems} more Gems to restore within 24 hours.";
            return vietnamese
                ? "Bạn đã lỡ một ngày. Dùng 10 Gem trong cửa sổ 24 giờ để giữ chuỗi."
                : "You missed one day. Spend 10 Gems within this 24-hour window to keep your streak.";
        }
        if (state.StreakReset)
            return vietnamese
                ? "Thời hạn khôi phục đã hết. Chuỗi mới bắt đầu lại từ Ngày 1."
                : "The recovery window expired. Your new streak starts at Day 1.";
        return vietnamese
            ? $"Phần thưởng Ngày {state.DayToClaim} đã sẵn sàng. Nhận trước khi ngày UTC đổi."
            : $"Day {state.DayToClaim} is ready. Claim before the next UTC day.";
    }

    private string BuildClaimButtonLabel(DailyRewardState state, bool vietnamese)
    {
        if (!state.SignedIn) return vietnamese ? "ĐĂNG NHẬP ĐỂ NHẬN" : "SIGN IN TO CLAIM";
        if (state.PersistenceError) return vietnamese ? "KHÔNG THỂ LƯU" : "SAVE UNAVAILABLE";
        if (state.ClockMovedBackwards) return vietnamese ? "CHƯA ĐẾN GIỜ" : "WAIT FOR RESET";
        if (state.ClaimedToday) return vietnamese ? "ĐÃ NHẬN HÔM NAY" : "CLAIMED TODAY";
        if (state.NeedsRecovery)
        {
            if (state.Gems < DailyRewardsService.RecoveryGemCost)
                return vietnamese ? "CẦN 10 GEM" : "10 GEMS NEEDED";
            return vietnamese ? "KHÔI PHỤC · 10 GEM" : "RESTORE & CLAIM · 10 GEMS";
        }
        return vietnamese ? $"NHẬN THƯỞNG NGÀY {state.DayToClaim}" : $"CLAIM DAY {state.DayToClaim}";
    }

    private void RefreshCards(DailyRewardState state, bool vietnamese)
    {
        if (dayCards == null) return;
        for (int i = 0; i < dayCards.Length; i++)
        {
            DailyRewardCardVisual card = dayCards[i];
            if (card == null) continue;
            int day = i + 1;
            DailyReward reward = DailyRewardsService.GetReward(day);
            bool claimed = day <= state.ProgressDay;
            bool current = !state.ClaimedToday && state.CanClaim && day == state.DayToClaim;

            Set(card.dayLabel, vietnamese ? $"NGÀY {day}" : $"DAY {day}");
            Set(card.amountLabel, FormatReward(reward, vietnamese));
            bool combinedReward = reward.Coins > 0 && reward.Gems > 0;
            if (card.coinIcon)
            {
                card.coinIcon.enabled = reward.Coins > 0;
                card.coinIcon.rectTransform.anchoredPosition = new Vector2(combinedReward ? -18f : 0f, 30f);
            }
            if (card.gemIcon)
            {
                card.gemIcon.enabled = reward.Gems > 0;
                card.gemIcon.rectTransform.anchoredPosition = new Vector2(combinedReward ? 19f : 0f, 30f);
            }

            string cardState = claimed
                ? vietnamese ? "ĐÃ NHẬN" : "CLAIMED"
                : state.NeedsRecovery && current
                    ? vietnamese ? "KHÔI PHỤC" : "RESTORE"
                    : current
                        ? vietnamese ? "SẴN SÀNG" : "READY"
                        : vietnamese ? "ĐANG KHÓA" : "LOCKED";
            Set(card.stateLabel, cardState);

            if (card.cardBackground)
            {
                if (claimed) card.cardBackground.color = new Color(0.72f, 1f, 0.86f, 1f);
                else if (state.NeedsRecovery && current) card.cardBackground.color = new Color(1f, 0.78f, 0.38f, 1f);
                else if (current) card.cardBackground.color = Color.white;
                else card.cardBackground.color = new Color(0.72f, 0.78f, 0.9f, 0.78f);
            }
        }
    }

    private static string FormatReward(DailyReward reward, bool vietnamese)
    {
        var values = new List<string>(2);
        if (reward.Coins > 0)
            values.Add(vietnamese ? $"+{reward.Coins:N0} Xu" : $"+{reward.Coins:N0} Coin");
        if (reward.Gems > 0)
            values.Add(vietnamese ? $"+{reward.Gems:N0} Gem" : $"+{reward.Gems:N0} Gems");
        return string.Join("\n", values);
    }

    private static string FormatRemaining(TimeSpan remaining)
    {
        if (remaining < TimeSpan.Zero) remaining = TimeSpan.Zero;
        return $"{(int)remaining.TotalHours:00}:{remaining.Minutes:00}:{remaining.Seconds:00}";
    }

    private static string LocalizeServiceMessage(string value)
    {
        bool vietnamese = LunaLocalization.IsVietnamese;
        if (!vietnamese) return value;
        if (value.StartsWith("Sign in", StringComparison.Ordinal)) return "Đăng nhập để nhận thưởng điểm danh theo tài khoản.";
        if (value.StartsWith("Today's reward", StringComparison.Ordinal)) return "Bạn đã nhận thưởng hôm nay.";
        if (value.StartsWith("You need", StringComparison.Ordinal)) return "Không đủ Gem để khôi phục chuỗi.";
        if (value.StartsWith("Your account changed", StringComparison.Ordinal)) return "Tài khoản đã đổi. Hãy mở lại Điểm danh.";
        if (value.StartsWith("The daily reset", StringComparison.Ordinal)) return "Chưa đến ngày điểm danh tiếp theo. Kiểm tra giờ hệ thống.";
        if (value.StartsWith("Your currency", StringComparison.Ordinal)) return "Số dư tiền tệ đã đạt giới hạn.";
        return "Không thể lưu phần thưởng. Vui lòng thử lại.";
    }

    private static void Set(TMP_Text label, string value)
    {
        if (label) label.text = value;
    }
}
