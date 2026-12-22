using System;
using System.Collections.Generic;
using System.Globalization;

public sealed class EventsHubState
{
    public bool SignedIn;
    public bool PersistenceError;
    public string ChallengeDayKey = "";
    public StageData FeaturedStage;
    public bool ChallengeCompleted;
    public bool WinterEventActive;
    public string WinterCycleId = "";
    public int WinterSnowflakes;
    public bool WinterChestClaimed;
    public bool CanClaimWinterChest;
    public DateTime WinterEndsUtc;
    public DateTime NextWinterStartsUtc;
}

public readonly struct DailyChallengePayout
{
    public readonly bool Completed;
    public readonly int BonusCoins;
    public readonly bool EarnedWinterStar;

    public DailyChallengePayout(bool completed, int bonusCoins, bool earnedWinterStar)
    {
        Completed = completed;
        BonusCoins = bonusCoins;
        EarnedWinterStar = earnedWinterStar;
    }
}

/// <summary>
/// Account-scoped daily challenge and Winter Star Festival progression.
/// Event day rolls at 13:00 ICT (06:00 UTC), matching the game's daily schedule.
/// </summary>
public static class DailyEventsService
{
    public const int ResetHourUtc = 6;
    public const int ChallengeBonusCoins = 75;
    public const int WinterStarGoal = 7;
    public const int WinterChestCoins = 250;
    public const int WinterChestGems = 3;

    private const string DateFormat = "yyyy-MM-dd";
    private static bool hasActiveChallengeRun;
    private static string activeChallengeAccountId;
    private static string activeChallengeDayKey;
    private static string activeChallengeStageId;
    private static int activeChallengeHealingUses;

    public static EventsHubState GetState(StageData[] stages) => GetState(stages, DateTime.UtcNow);

    internal static EventsHubState GetState(StageData[] stages, DateTime utcNow)
    {
        DateTime now = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        var state = new EventsHubState
        {
            SignedIn = !string.IsNullOrEmpty(LocalPlayerAccount.ActiveId),
            ChallengeDayKey = GetChallengeDayKey(now)
        };

        bool winterActive = TryGetWinterCycle(now, out string cycleId, out DateTime winterEndUtc);
        state.WinterEventActive = winterActive;
        state.WinterCycleId = cycleId;
        state.WinterEndsUtc = winterEndUtc;
        state.NextWinterStartsUtc = GetNextWinterStartUtc(now);

        // Guests may preview the same event page and featured stage, but the
        // account-only save and all rewards remain untouched until sign-in.
        if (!state.SignedIn)
        {
            state.FeaturedStage = FindPreviewStage(stages);
            return state;
        }

        _SaveData save = _SaveSystem.Load();
        bool stageIdIsKnown = ContainsStage(stages, save.dailyChallengeStageId);
        bool rotateChallenge = save.dailyChallengeDayKey != state.ChallengeDayKey || !stageIdIsKnown;
        bool initializeWinter = winterActive && save.winterEventCycleId != cycleId;

        if (rotateChallenge || initializeWinter)
        {
            string selectedStageId = rotateChallenge ? SelectFeaturedStageId(save, stages, state.ChallengeDayKey) : save.dailyChallengeStageId;
            if (string.IsNullOrEmpty(selectedStageId))
            {
                state.PersistenceError = true;
                return state;
            }

            string accountId = LocalPlayerAccount.ActiveId;
            bool saved = _SaveSystem.TryCommitTransaction(current =>
            {
                if (LocalPlayerAccount.ActiveId != accountId) return false;
                if (rotateChallenge)
                {
                    current.dailyChallengeDayKey = state.ChallengeDayKey;
                    current.dailyChallengeStageId = selectedStageId;
                }
                if (initializeWinter)
                {
                    current.winterEventCycleId = cycleId;
                    current.winterEventSnowflakes = 0;
                    current.winterEventChestClaimed = false;
                }
                return true;
            });

            if (!saved)
            {
                state.PersistenceError = true;
                save = _SaveSystem.Load();
            }
            else
            {
                save = _SaveSystem.Load();
            }
        }

        state.FeaturedStage = FindStage(stages, save.dailyChallengeStageId);
        state.ChallengeCompleted = string.Equals(save.dailyChallengeCompletedDayKey,
            state.ChallengeDayKey, StringComparison.Ordinal);
        state.WinterSnowflakes = winterActive && save.winterEventCycleId == cycleId
            ? Math.Clamp(save.winterEventSnowflakes, 0, WinterStarGoal)
            : 0;
        state.WinterChestClaimed = winterActive && save.winterEventCycleId == cycleId && save.winterEventChestClaimed;
        state.CanClaimWinterChest = winterActive && state.WinterSnowflakes >= WinterStarGoal && !state.WinterChestClaimed;
        return state;
    }

    public static bool BeginChallenge(EventsHubState state)
    {
        if (state == null || !state.SignedIn || state.PersistenceError || state.FeaturedStage == null || state.ChallengeCompleted)
            return false;

        activeChallengeAccountId = LocalPlayerAccount.ActiveId;
        activeChallengeDayKey = state.ChallengeDayKey;
        activeChallengeStageId = state.FeaturedStage.stageId;
        activeChallengeHealingUses = 0;
        hasActiveChallengeRun = !string.IsNullOrEmpty(activeChallengeAccountId);
        return hasActiveChallengeRun;
    }

    /// <summary>Tracks the daily trial rule: no more than one healing card per run.</summary>
    public static int RegisterHealingEffect()
    {
        if (!hasActiveChallengeRun) return -1;
        activeChallengeHealingUses = Math.Min(2, activeChallengeHealingUses + 1);
        return activeChallengeHealingUses;
    }

    /// <summary>
    /// Called only by RoundManager after a battle victory. Completion requires
    /// three stars on Normal, the exact stage/day started in Events, and no more
    /// than one healing effect. The caller adds BonusCoins before saving.
    /// </summary>
    public static DailyChallengePayout ApplyChallengeVictory(_SaveData save, string stageId,
        int stars, Difficulty difficulty, DateTime utcNow)
    {
        if (!hasActiveChallengeRun) return default;

        string accountId = activeChallengeAccountId;
        string dayKey = activeChallengeDayKey;
        string expectedStageId = activeChallengeStageId;
        int healingUses = activeChallengeHealingUses;
        ClearActiveChallengeRun();

        DateTime now = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        if (save == null || LocalPlayerAccount.ActiveId != accountId ||
            dayKey != GetChallengeDayKey(now) || save.dailyChallengeDayKey != dayKey ||
            save.dailyChallengeStageId != expectedStageId || stageId != expectedStageId ||
            save.dailyChallengeCompletedDayKey == dayKey || stars < 3 || difficulty != Difficulty.Normal ||
            healingUses > 1)
            return default;

        save.dailyChallengeCompletedDayKey = dayKey;
        bool earnedWinterStar = false;
        if (TryGetWinterCycle(now, out string cycleId, out _))
        {
            if (save.winterEventCycleId != cycleId)
            {
                save.winterEventCycleId = cycleId;
                save.winterEventSnowflakes = 0;
                save.winterEventChestClaimed = false;
            }
            if (save.winterEventSnowflakes < WinterStarGoal)
            {
                save.winterEventSnowflakes++;
                earnedWinterStar = true;
            }
        }

        return new DailyChallengePayout(true, ChallengeBonusCoins, earnedWinterStar);
    }

    public static void ClearActiveChallengeRun()
    {
        hasActiveChallengeRun = false;
        activeChallengeAccountId = "";
        activeChallengeDayKey = "";
        activeChallengeStageId = "";
        activeChallengeHealingUses = 0;
    }

    public static bool TryClaimWinterChest(out string message)
    {
        message = "";
        string accountId = LocalPlayerAccount.ActiveId;
        if (string.IsNullOrEmpty(accountId))
        {
            message = "Sign in to save Winter Festival rewards to your account.";
            return false;
        }

        DateTime now = DateTime.UtcNow;
        if (!TryGetWinterCycle(now, out string cycleId, out _))
        {
            message = "The Winter Star Festival is not active.";
            return false;
        }

        string failure = "";
        bool committed = _SaveSystem.TryCommitTransaction(save =>
        {
            if (LocalPlayerAccount.ActiveId != accountId || save.winterEventCycleId != cycleId ||
                save.winterEventSnowflakes < WinterStarGoal || save.winterEventChestClaimed)
            {
                failure = "Collect all seven Winter Stars before claiming the chest.";
                return false;
            }
            if ((long)Math.Max(0, save.coin) + WinterChestCoins > int.MaxValue ||
                (long)Math.Max(0, save.gem) + WinterChestGems > int.MaxValue)
            {
                failure = "Your currency balance is full.";
                return false;
            }

            save.coin = Math.Max(0, save.coin) + WinterChestCoins;
            save.gem = Math.Max(0, save.gem) + WinterChestGems;
            save.winterEventChestClaimed = true;
            return true;
        });

        if (committed)
        {
            message = $"Winter Chest claimed: +{WinterChestCoins} Coins and +{WinterChestGems} Gems.";
            return true;
        }

        message = string.IsNullOrEmpty(failure) ? "Could not save the Winter Chest. Please try again." : failure;
        return false;
    }

    public static string GetChallengeDayKey(DateTime utcNow)
    {
        DateTime utc = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        return utc.AddHours(-ResetHourUtc).ToString(DateFormat, CultureInfo.InvariantCulture);
    }

    private static string SelectFeaturedStageId(_SaveData save, StageData[] stages, string dayKey)
    {
        if (stages == null || stages.Length == 0) return "";
        var ordered = new List<StageData>();
        foreach (StageData stage in stages)
            if (stage != null && !string.IsNullOrEmpty(stage.stageId)) ordered.Add(stage);
        ordered.Sort((left, right) => left.order.CompareTo(right.order));
        if (ordered.Count == 0) return "";

        var accessible = new List<StageData>();
        bool previousCleared = true;
        foreach (StageData stage in ordered)
        {
            if (previousCleared && save.playerLevel >= stage.requiredPlayerLevel)
                accessible.Add(stage);
            previousCleared = save.Get(stage.stageId).cleared;
        }
        if (accessible.Count == 0) accessible.Add(ordered[0]);

        DateTime day = DateTime.ParseExact(dayKey, DateFormat, CultureInfo.InvariantCulture);
        long dayNumber = day.Ticks / TimeSpan.TicksPerDay;
        return accessible[(int)(dayNumber % accessible.Count)].stageId;
    }

    private static bool ContainsStage(StageData[] stages, string stageId) => FindStage(stages, stageId) != null;

    private static StageData FindPreviewStage(StageData[] stages)
    {
        if (stages == null || stages.Length == 0) return null;
        StageData first = null;
        foreach (StageData stage in stages)
        {
            if (stage == null || string.IsNullOrEmpty(stage.stageId)) continue;
            if (first == null || stage.order < first.order) first = stage;
        }
        return first;
    }

    private static StageData FindStage(StageData[] stages, string stageId)
    {
        if (stages == null || string.IsNullOrEmpty(stageId)) return null;
        foreach (StageData stage in stages)
            if (stage != null && string.Equals(stage.stageId, stageId, StringComparison.Ordinal)) return stage;
        return null;
    }

    private static bool TryGetWinterCycle(DateTime utcNow, out string cycleId, out DateTime endUtc)
    {
        DateTime utc = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        int year = utc.Year;
        DateTime currentStart = new DateTime(year, 12, 20, ResetHourUtc, 0, 0, DateTimeKind.Utc);
        DateTime previousStart = new DateTime(year - 1, 12, 20, ResetHourUtc, 0, 0, DateTimeKind.Utc);
        DateTime previousEnd = new DateTime(year, 1, 7, ResetHourUtc, 0, 0, DateTimeKind.Utc);
        DateTime currentEnd = new DateTime(year + 1, 1, 7, ResetHourUtc, 0, 0, DateTimeKind.Utc);

        if (utc >= currentStart && utc < currentEnd)
        {
            cycleId = "winter-" + year.ToString(CultureInfo.InvariantCulture);
            endUtc = currentEnd;
            return true;
        }
        if (utc >= previousStart && utc < previousEnd)
        {
            cycleId = "winter-" + (year - 1).ToString(CultureInfo.InvariantCulture);
            endUtc = previousEnd;
            return true;
        }

        int nextYear = utc < currentStart ? year : year + 1;
        cycleId = "winter-" + nextYear.ToString(CultureInfo.InvariantCulture);
        endUtc = new DateTime(nextYear, 12, 20, ResetHourUtc, 0, 0, DateTimeKind.Utc);
        return false;
    }

    private static DateTime GetNextWinterStartUtc(DateTime utcNow)
    {
        DateTime utc = utcNow.Kind == DateTimeKind.Utc ? utcNow : utcNow.ToUniversalTime();
        DateTime start = new DateTime(utc.Year, 12, 20, ResetHourUtc, 0, 0, DateTimeKind.Utc);
        return utc < start ? start : new DateTime(utc.Year + 1, 12, 20, ResetHourUtc, 0, 0, DateTimeKind.Utc);
    }
}
