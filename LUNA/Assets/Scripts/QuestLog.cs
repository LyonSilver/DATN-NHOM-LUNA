using System;
using System.Collections.Generic;
using System.Linq;

internal enum QuestState
{
    Locked,
    InProgress,
    Ready,
    Claimed
}

internal sealed class Quest
{
    public string Id { get; }
    public string Title { get; }
    public string Objective { get; }
    public string Destination { get; }
    public string TravelLabel { get; }
    public string Chapter { get; }
    public int Target { get; }
    public int Coins { get; }
    public int Gems { get; }
    private readonly Func<_SaveData, int> readProgress;
    private readonly Func<_SaveData, string> readLock;

    public Quest(string id, string title, string objective, int target, int coins, int gems,
        Func<_SaveData, int> readProgress, string destination, string travelLabel, Func<_SaveData, string> readLock = null,
        string chapter = null)
    {
        Id = id;
        Title = title;
        Objective = objective;
        Target = target;
        Coins = coins;
        Gems = gems;
        this.readProgress = readProgress;
        this.readLock = readLock;
        Destination = destination;
        TravelLabel = travelLabel;
        Chapter = chapter;
    }

    public int Progress(_SaveData save) => Math.Clamp(readProgress(save), 0, Target);
    public string LockReason(_SaveData save) => readLock?.Invoke(save);

    public QuestState State(_SaveData save)
    {
        if (save.claimedQuestIds?.Contains(Id) == true) return QuestState.Claimed;
        if (Progress(save) >= Target) return QuestState.Ready;
        return LockReason(save) == null ? QuestState.InProgress : QuestState.Locked;
    }
}

internal static class QuestLog
{
    internal const string MapScene = "SelectMap1(n)";
    internal const string ShopScene = "shop";
    internal const string WardrobeScene = "Wardrobe";
    internal const string GachaScene = "Gacha";

    public static List<Quest> Campaign(IReadOnlyList<StageData> stages)
    {
        var quests = new List<Quest>(stages.Count);
        StageData previous = null;
        foreach (StageData stage in stages)
        {
            if (stage == null) continue;
            StageData prerequisite = previous;
            quests.Add(new Quest("main_" + stage.stageId, stage.displayName,
                $"Win the battle on {stage.displayName} ({stage.sceneToLoad}). Any difficulty counts.",
                1, GameEconomy.MainQuestCoins(stage.order), GameEconomy.MainQuestGems(stage.order),
                save => save.Get(stage.stageId).cleared ? 1 : 0,
                MapScene, "Open map", save =>
                {
                    if (prerequisite != null && !save.Get(prerequisite.stageId).cleared)
                        return $"Clear {prerequisite.displayName} ({prerequisite.sceneToLoad}) first.";
                    return save.playerLevel < stage.requiredPlayerLevel
                        ? $"Reach player level {stage.requiredPlayerLevel}." : null;
                }, stage.sceneToLoad));
            previous = stage;
        }
        return quests;
    }

    public static IReadOnlyList<Quest> Side { get; } = new Quest[]
    {
        new Quest("side_first_summon", "First Summon", "Summon one card from the Metal Summon event.", 1, 40, 0,
            save => save.gachaPulls, GachaScene, "Open summons"),
        new Quest("side_summon_ten", "Summoner's Circle", "Summon ten cards in total. Both summon buttons count.", 10, 100, 0,
            save => save.gachaPulls, GachaScene, "Open summons"),
        new Quest("side_collect_eight", "Growing Collection", "Own eight different cards. Extra copies do not count.", 8, 120, 2,
            save => save.cardInventory.Where(stack => stack != null && stack.quantity > 0 && !string.IsNullOrEmpty(stack.cardId))
                .Select(stack => stack.cardId).Distinct().Count(), ShopScene, "Open shop"),
        new Quest("side_five_wins", "Proven in Battle", "Win five battles. Replaying cleared islands counts.", 5, 120, 2,
            save => save.battlesWon, MapScene, "Open map"),
        new Quest("side_twelve_stars", "Road of Stars", "Earn twelve stars across the islands. Only your best result per island counts.", 12, 160, 3,
            save => save.stages.Sum(stage => Math.Clamp(stage.bestStars, 0, 3)), MapScene, "Open map"),
        new Quest("side_wardrobe", "A New Look", "Unlock one additional skin in the Wardrobe.", 1, 60, 0,
            save => save.ownedSkinIds?.Count(id => !string.IsNullOrEmpty(id) && id != PlayerSkinCatalog.DefaultId) ?? 0,
            WardrobeScene, "Open wardrobe"),
        new Quest("side_level_five", "On the Rise", "Reach player level five by winning battles.", 5, 110, 2,
            save => save.playerLevel, MapScene, "Open map")
    };

    public static bool TryClaim(Quest quest, out string feedback)
    {
        _SaveData save = _SaveSystem.Load();
        QuestState state = quest.State(save);
        if (state != QuestState.Ready)
        {
            feedback = state == QuestState.Claimed ? "Reward already claimed." : "Complete the objective first.";
            return false;
        }

        int coinsBefore = save.coin;
        int gemsBefore = save.gem;
        bool hadWallet = save.hasWallet;
        CurrencyManager.InitializeWallet(save);
        save.coin = (int)Math.Min(int.MaxValue, (long)save.coin + quest.Coins);
        save.gem = (int)Math.Min(int.MaxValue, (long)save.gem + quest.Gems);
        save.claimedQuestIds.Add(quest.Id);
        if (!_SaveSystem.TrySave())
        {
            save.coin = coinsBefore;
            save.gem = gemsBefore;
            save.hasWallet = hadWallet;
            save.claimedQuestIds.Remove(quest.Id);
            feedback = "Could not save the reward. Try again.";
            return false;
        }

        feedback = "Reward added to your wallet.";
        return true;
    }
}
