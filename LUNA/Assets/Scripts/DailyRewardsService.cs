using System;
using System.Globalization;

public readonly struct DailyReward
{
    public readonly int Day;
    public readonly int Coins;
    public readonly int Gems;

    public DailyReward(int day, int coins, int gems)
    {
        Day = day;
        Coins = coins;
        Gems = gems;
    }
}

public sealed class DailyRewardState
{
    public bool SignedIn;
    public bool CanClaim;
    public bool ClaimedToday;
    public bool NeedsRecovery;
    public bool StreakReset;
    public bool PersistenceError;
    public bool ClockMovedBackwards;
    public int ProgressDay;
    public int DayToClaim = 1;
    public int Gems;
    public DateTime RecoveryExpiresUtc;
}

/// <summary>
/// Seven-day UTC attendance schedule. All persistent fields live in _SaveData,
/// which _SaveSystem already scopes to the signed-in local player account.
/// </summary>
public static class DailyRewardsService
{
    public const int RecoveryGemCost = 10;
    private const string DateFormat = "yyyy-MM-dd";
    private const string TimestampFormat = "O";

    private static readonly DailyReward[] Schedule =
    {
        new DailyReward(1, 100, 0),
        new DailyReward(2, 150, 0),
        new DailyReward(3, 0, 2),
        new DailyReward(4, 200, 0),
        new DailyReward(5, 0, 3),
        new DailyReward(6, 250, 0),
        new DailyReward(7, 400, 5)
    };

    public static DailyReward GetReward(int day) => Schedule[Math.Clamp(day, 1, Schedule.Length) - 1];

    public static DailyRewardState GetState() => GetState(DateTime.UtcNow);

    internal static DailyRewardState GetState(DateTime utcNow)
    {
        DateTime now = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        var state = new DailyRewardState
        {
            SignedIn = !string.IsNullOrEmpty(LocalPlayerAccount.ActiveId)
        };

        _SaveData save = _SaveSystem.Load();
        state.Gems = Math.Max(0, save.gem);
        if (!state.SignedIn)
            return state;

        if (!TryParseDate(save.dailyRewardLastClaimUtcDate, out DateTime lastClaim))
        {
            state.CanClaim = true;
            state.DayToClaim = 1;
            return state;
        }

        int elapsedUtcDays = (now.Date - lastClaim.Date).Days;
        int streakDay = Math.Clamp(save.dailyRewardStreakDay, 1, Schedule.Length);
        if (elapsedUtcDays < 0)
        {
            state.ClockMovedBackwards = true;
            state.ProgressDay = streakDay;
            return state;
        }

        if (elapsedUtcDays == 0)
        {
            state.ClaimedToday = true;
            state.ProgressDay = streakDay;
            state.DayToClaim = NextDay(streakDay);
            return state;
        }

        state.ProgressDay = streakDay == Schedule.Length ? 0 : streakDay;
        state.DayToClaim = NextDay(streakDay);
        if (elapsedUtcDays == 1)
        {
            state.CanClaim = true;
            return state;
        }

        if (elapsedUtcDays >= 2)
        {
            bool hasSavedRecovery = !string.IsNullOrWhiteSpace(save.dailyRewardRecoveryExpiresUtc);
            if (elapsedUtcDays == 2 && !hasSavedRecovery)
            {
                string accountId = LocalPlayerAccount.ActiveId;
                DateTime expiry = now.AddHours(24);
                string expiryText = expiry.ToString(TimestampFormat, CultureInfo.InvariantCulture);
                bool saved = _SaveSystem.TryCommitTransaction(current =>
                {
                    if (LocalPlayerAccount.ActiveId != accountId ||
                        !string.Equals(current.dailyRewardLastClaimUtcDate, save.dailyRewardLastClaimUtcDate,
                            StringComparison.Ordinal))
                        return false;

                    current.dailyRewardRecoveryExpiresUtc = expiryText;
                    return true;
                });

                if (!saved)
                {
                    _SaveData latest = _SaveSystem.Load();
                    if (!TryParseTimestamp(latest.dailyRewardRecoveryExpiresUtc, out expiry))
                    {
                        state.PersistenceError = true;
                        return state;
                    }
                }
                state.RecoveryExpiresUtc = expiry;
            }
            else if (!hasSavedRecovery || !TryParseTimestamp(save.dailyRewardRecoveryExpiresUtc, out state.RecoveryExpiresUtc))
            {
                state.StreakReset = true;
                state.ProgressDay = 0;
                state.DayToClaim = 1;
                state.CanClaim = true;
                return state;
            }

            if (now < state.RecoveryExpiresUtc)
            {
                state.NeedsRecovery = true;
                state.CanClaim = true;
                return state;
            }

            state.StreakReset = true;
            state.ProgressDay = 0;
            state.DayToClaim = 1;
            state.CanClaim = true;
            return state;
        }

        // If the player already entered the one-day recovery window, it stays
        // open for the full 24 hours even when the UTC date changes meanwhile.
        // More than one missed day without an active saved window resets to Day 1.
        state.StreakReset = true;
        state.ProgressDay = 0;
        state.DayToClaim = 1;
        state.CanClaim = true;
        return state;
    }

    public static bool TryClaimToday(out DailyReward reward, out bool usedRecovery, out string message)
    {
        reward = default;
        usedRecovery = false;
        message = "";

        string accountId = LocalPlayerAccount.ActiveId;
        if (string.IsNullOrEmpty(accountId))
        {
            message = "Sign in to claim account-bound daily rewards.";
            return false;
        }

        DateTime now = DateTime.UtcNow;
        string today = now.ToString(DateFormat, CultureInfo.InvariantCulture);
        string failure = "";
        int claimedDay = 1;
        bool recovered = false;
        DailyReward claimedReward = default;
        bool committed = _SaveSystem.TryCommitTransaction(save =>
        {
            if (!string.Equals(LocalPlayerAccount.ActiveId, accountId, StringComparison.Ordinal))
            {
                failure = "Your account changed. Open Daily Rewards again.";
                return false;
            }

            int elapsedUtcDays = 99;
            if (TryParseDate(save.dailyRewardLastClaimUtcDate, out DateTime lastClaim))
                elapsedUtcDays = (now.Date - lastClaim.Date).Days;

            if (elapsedUtcDays == 0)
            {
                failure = "Today's reward has already been claimed.";
                return false;
            }
            if (elapsedUtcDays < 0)
            {
                failure = "The daily reset has not arrived yet. Check your device clock.";
                return false;
            }

            int previousStreak = Math.Clamp(save.dailyRewardStreakDay, 0, Schedule.Length);
            if (elapsedUtcDays == 1)
            {
                claimedDay = NextDay(previousStreak);
            }
            else if (elapsedUtcDays >= 2 && previousStreak > 0)
            {
                bool hasSavedRecovery = !string.IsNullOrWhiteSpace(save.dailyRewardRecoveryExpiresUtc);
                if (elapsedUtcDays == 2 && !hasSavedRecovery)
                {
                    DateTime expiry = now.AddHours(24);
                    save.dailyRewardRecoveryExpiresUtc = expiry.ToString(TimestampFormat, CultureInfo.InvariantCulture);
                    recovered = true;
                    claimedDay = NextDay(previousStreak);
                }
                else if (hasSavedRecovery && TryParseTimestamp(save.dailyRewardRecoveryExpiresUtc, out DateTime expiry) && now < expiry)
                {
                    recovered = true;
                    claimedDay = NextDay(previousStreak);
                }
                else
                {
                    claimedDay = 1;
                }
            }
            else
            {
                claimedDay = 1;
            }

            DailyReward selected = GetReward(claimedDay);
            if (recovered && save.gem < RecoveryGemCost)
            {
                failure = $"You need {RecoveryGemCost} Gems to restore the streak.";
                return false;
            }

            long newCoins = (long)Math.Max(0, save.coin) + selected.Coins;
            long newGems = (long)Math.Max(0, save.gem) - (recovered ? RecoveryGemCost : 0) + selected.Gems;
            if (newCoins > int.MaxValue || newGems > int.MaxValue)
            {
                failure = "Your currency balance is full.";
                return false;
            }

            save.coin = (int)newCoins;
            save.gem = (int)newGems;
            save.dailyRewardStreakDay = claimedDay;
            save.dailyRewardLastClaimUtcDate = today;
            save.dailyRewardRecoveryExpiresUtc = "";
            claimedReward = selected;
            return true;
        });

        usedRecovery = recovered;
        if (!committed)
        {
            message = string.IsNullOrEmpty(failure) ? "Could not save your reward. Please try again." : failure;
            return false;
        }

        reward = claimedReward;
        message = recovered
            ? $"Streak restored. Day {claimedDay} reward claimed; {RecoveryGemCost} Gems used."
            : $"Day {claimedDay} reward claimed.";
        return true;
    }

    private static int NextDay(int day) => day >= Schedule.Length ? 1 : Math.Max(1, day + 1);

    private static bool TryParseDate(string value, out DateTime date) =>
        DateTime.TryParseExact(value, DateFormat, CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal | DateTimeStyles.AdjustToUniversal, out date);

    private static bool TryParseTimestamp(string value, out DateTime timestamp)
    {
        if (DateTime.TryParse(value, CultureInfo.InvariantCulture,
                DateTimeStyles.RoundtripKind | DateTimeStyles.AdjustToUniversal, out timestamp))
        {
            if (timestamp.Kind != DateTimeKind.Utc) timestamp = timestamp.ToUniversalTime();
            return true;
        }
        return false;
    }
}
