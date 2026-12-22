using System;
using System.Collections.Generic;

[Serializable]
public class StageProgress
{
    public string stageId;
    public bool cleared;
    public int bestStars;   // 0 đến 3
    public int highScore;
    public int easyStars;
    public int normalStars;
    public int hardStars;

    public int Stars(Difficulty difficulty) => difficulty switch
    {
        Difficulty.Easy => easyStars,
        Difficulty.Hard => hardStars,
        _ => normalStars
    };

    public bool CanPlay(Difficulty difficulty) => difficulty != Difficulty.Hard || normalStars >= 3;

    public void RecordStars(Difficulty difficulty, int stars)
    {
        switch (difficulty)
        {
            case Difficulty.Easy: easyStars = Math.Max(easyStars, stars); break;
            case Difficulty.Hard: hardStars = Math.Max(hardStars, stars); break;
            default: normalStars = Math.Max(normalStars, stars); break;
        }
    }
}

[Serializable]
public class SavedCardStack
{
    public string cardId;
    public int quantity;
}

// Persistent bit values. Keep them stable when adding new campaign videos.
[Flags]
public enum CampaignCutscene
{
    None = 0,
    IceIntro = 1,
    ChaosIntro = 2,
    ChaosEnding = 4
}

[Serializable]
public class _SaveData
{
    // Bump when the serialized save layout changes. Version 0 represents existing saves.
    public int schemaVersion;
    public CampaignCutscene seenCutscenes;

    public bool HasSeen(CampaignCutscene clip) =>
        clip != CampaignCutscene.None && (seenCutscenes & clip) == clip;

    public bool hasCardInventory;
    public bool hasEquippedDeck;
    public List<SavedCardStack> cardInventory = new List<SavedCardStack>();
    public List<string> equippedCardIds = new List<string>();
    public int playerLevel = 1;
    public int exp = 0;
    public int coin = 0;
    public int gem;
    public bool hasWallet;
    public string playerName;
    public int avatarIndex;
    public int avatarFrameIndex;
    public int battlesPlayed;
    public int battlesWon;
    public Difficulty preferredDifficulty = Difficulty.Normal;
    public bool hasPreferredDifficulty;
    // Legacy profile fields are retained so older local saves still deserialize. Gameplay always uses MainCharacter.
    public int selectedHeroIndex = -1;
    public string selectedHeroName;
    public string equippedSkinId;
    public List<string> ownedSkinIds = new List<string>();
    public int gachaPulls;
    public List<string> claimedQuestIds = new List<string>();
    public List<WalletReceipt> walletReceipts = new List<WalletReceipt>();
    public string pendingReveal = "";
    public List<StageProgress> stages = new List<StageProgress>();

    // Daily attendance belongs to this local account save, so profiles never share streaks.
    public int dailyRewardStreakDay;
    public string dailyRewardLastClaimUtcDate = "";
    public string dailyRewardRecoveryExpiresUtc = "";

    // Events hub progress is scoped to the signed-in local account save.
    public string dailyChallengeDayKey = "";
    public string dailyChallengeStageId = "";
    public string dailyChallengeCompletedDayKey = "";
    public string winterEventCycleId = "";
    public int winterEventSnowflakes;
    public bool winterEventChestClaimed;

    // Đọc tiến trình của một Stage. Chưa có thì trả về bản trống (Chưa lưu vào danh sách).
    public StageProgress Get(string stageId)
    {
        foreach (StageProgress p in stages)
            if (p.stageId == stageId) return p;
        return new StageProgress { stageId = stageId };
    }

    // Lấy tiến trình, chưa có thì tạo mới và thêm vào danh sách.
    public StageProgress GetOrCreate(string stageId)
    {
        foreach (StageProgress p in stages)
            if (p.stageId == stageId) return p;
        StageProgress created = new StageProgress { stageId = stageId };
        stages.Add(created);
        return created;
    }
}
