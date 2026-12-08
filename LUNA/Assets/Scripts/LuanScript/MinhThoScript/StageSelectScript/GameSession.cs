public enum Difficulty { Easy, Normal, Hard }

public static class GameSession
{
    public static StageData CurrentStage;
    public static Difficulty CurrentDifficulty = Difficulty.Normal;

    public static Difficulty SavedDifficulty
    {
        get
        {
            _SaveData save = _SaveSystem.Load();
            if (!save.hasPreferredDifficulty) return Difficulty.Normal;
            Difficulty difficulty = save.preferredDifficulty;
            return difficulty == Difficulty.Easy || difficulty == Difficulty.Hard ? difficulty : Difficulty.Normal;
        }
    }

    public static void RememberDifficulty(Difficulty difficulty)
    {
        CurrentDifficulty = difficulty;
        _SaveData save = _SaveSystem.Load();
        if (save.hasPreferredDifficulty && save.preferredDifficulty == difficulty) return;
        save.hasPreferredDifficulty = true;
        save.preferredDifficulty = difficulty;
        _SaveSystem.Save();
    }
}
