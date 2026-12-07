using System;
using UnityEngine;

public class MissionManager : MonoBehaviour
{
    [Serializable]
    public class MissionData
    {
        [Header("Stage Information")]
        public string stageId;
        public string missionName;

        [Header("Mission Requirements")]
        [Min(1)]
        public int requiredRounds = 2;

        [Range(0f, 100f)]
        public float requiredHPPercent = 80f;
    }

    [Header("References")]
    [SerializeField] private RoundManager roundManager;
    [SerializeField] private CardEffectManager cardEffectManager;

    [Header("Mission List")]
    [SerializeField] private MissionData[] missions;

    [Header("Mission Result - Runtime")]
    [SerializeField] private string currentMission;
    [SerializeField] private int completedRounds;
    [SerializeField] private float playerHPPercent;
    [SerializeField] private bool roundMissionCompleted;
    [SerializeField] private bool healthMissionCompleted;
    [SerializeField] private int earnedStars;

    public int EarnedStars => earnedStars;

    // =====================================
    // INITIALIZE
    // =====================================

    private void Awake()
    {
        if (roundManager == null)
            roundManager = FindFirstObjectByType<RoundManager>();

        if (cardEffectManager == null)
            cardEffectManager =
                FindFirstObjectByType<CardEffectManager>();
    }

    // =====================================
    // FIND CURRENT MISSION
    // =====================================

    private MissionData GetCurrentMission()
    {
        if (roundManager == null ||
            roundManager.ActiveStage == null ||
            missions == null)
        {
            return null;
        }

        string stageId =
            roundManager.ActiveStage.stageId;

        foreach (MissionData mission in missions)
        {
            if (mission != null &&
                mission.stageId == stageId)
            {
                return mission;
            }
        }

        return null;
    }

    // =====================================
    // CALCULATE MISSION STARS
    // Chỉ gọi khi Player chiến thắng.
    // =====================================

    public int CalculateMissionStars(int defaultStars)
    {
        MissionData mission = GetCurrentMission();

        // Màn chưa có nhiệm vụ riêng:
        // sử dụng hệ thống tính sao cũ.
        if (mission == null ||
            cardEffectManager == null)
        {
            return defaultStars;
        }

        currentMission = mission.missionName;

        // Hàm này được gọi khi Round cuối
        // đã hoàn thành và Player chiến thắng.
        completedRounds = roundManager.CurrentRound;

        int currentHP =
            cardEffectManager.GetPlayerHP();

        int maxHP =
            cardEffectManager.GetMaxPlayerHP();

        playerHPPercent = Mathf.Clamp(
            (float)currentHP / Mathf.Max(1, maxHP) * 100f,
            0f,
            100f
        );

        // Nhiệm vụ 1: Hoàn thành đủ Round.
        roundMissionCompleted =
            completedRounds >= mission.requiredRounds;

        // Nhiệm vụ 2: Máu trên mức yêu cầu.
        healthMissionCompleted =
            playerHPPercent > mission.requiredHPPercent;

        // Tính sao.
        if (roundMissionCompleted &&
            healthMissionCompleted)
        {
            earnedStars = 3;
        }
        else if (roundMissionCompleted)
        {
            earnedStars = 2;
        }
        else
        {
            earnedStars = 1;
        }

        Debug.Log(
            $"[MissionManager] {currentMission}" +
            $" | Round: {completedRounds}" +
            $" | HP: {playerHPPercent:F1}%" +
            $" | Stars: {earnedStars}"
        );

        return earnedStars;
    }
}
