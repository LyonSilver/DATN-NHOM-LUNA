using System.Collections.Generic;
using UnityEngine;

[DefaultExecutionOrder(100)]
public class PlayerStatusVisual : MonoBehaviour
{
    [Header("Player Sprite")]
    [SerializeField] private SpriteRenderer[] playerSprites;

    [Header("Status Colors")]
    [SerializeField] private Color poisonColor =
        new Color(0.3f, 1f, 0.2f, 1f);

    [SerializeField] private Color burnColor =
        new Color(1f, 0.15f, 0.1f, 1f);

    [SerializeField] private Color stunColor =
        new Color(1f, 0.85f, 0.15f, 1f);

    [SerializeField] private Color freezeColor =
        new Color(0.25f, 0.8f, 1f, 1f);

    [Header("Color Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float colorIntensity = 0.75f;

    [SerializeField] private bool pulseEffect = true;

    [Min(0f)]
    [SerializeField] private float pulseSpeed = 3f;

    [Range(0f, 1f)]
    [SerializeField] private float minimumIntensity = 0.35f;

    [Header("Multiple Status Settings")]
    [Min(0.1f)]
    [SerializeField] private float colorSwitchInterval = 0.8f;

    private Color[] originalColors;

    private readonly List<Color> activeColors =
        new List<Color>();

    private bool hasPoison;
    private bool hasBurn;
    private bool hasStun;
    private bool hasFreeze;

    private bool isShowingStatus;

    private float statusStartTime;

    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        // Tự động tìm SpriteRenderer nếu chưa gán.
        if (playerSprites == null ||
            playerSprites.Length == 0)
        {
            playerSprites =
                GetComponentsInChildren<SpriteRenderer>(
                    true
                );
        }

        originalColors =
            new Color[playerSprites.Length];

        SaveOriginalColors();
    }

    // =========================================
    // SAVE ORIGINAL COLORS
    // =========================================

    private void SaveOriginalColors()
    {
        for (int i = 0; i < playerSprites.Length; i++)
        {
            if (playerSprites[i] == null)
                continue;

            originalColors[i] =
                playerSprites[i].color;
        }
    }

    // =========================================
    // SET STATUSES
    // =========================================

    public void SetStatuses(
        bool poison,
        bool burn,
        bool stun,
        bool freeze)
    {
        bool changed =
            hasPoison != poison ||
            hasBurn != burn ||
            hasStun != stun ||
            hasFreeze != freeze;

        hasPoison = poison;
        hasBurn = burn;
        hasStun = stun;
        hasFreeze = freeze;

        if (!changed)
            return;

        RefreshActiveColors();
    }

    // =========================================
    // REFRESH ACTIVE COLORS
    // =========================================

    private void RefreshActiveColors()
    {
        activeColors.Clear();

        if (hasPoison)
            activeColors.Add(poisonColor);

        if (hasBurn)
            activeColors.Add(burnColor);

        if (hasStun)
            activeColors.Add(stunColor);

        if (hasFreeze)
            activeColors.Add(freezeColor);

        if (activeColors.Count == 0)
        {
            RestoreOriginalColors();

            isShowingStatus = false;

            return;
        }

        if (!isShowingStatus)
        {
            SaveOriginalColors();
        }

        isShowingStatus = true;

        statusStartTime = Time.time;

        ApplyStatusColor(
            activeColors[0],
            colorIntensity
        );
    }

    // =========================================
    // UPDATE VISUAL
    // =========================================

    private void LateUpdate()
    {
        if (!isShowingStatus ||
            activeColors.Count == 0)
            return;

        float elapsed =
            Time.time - statusStartTime;

        int colorIndex = 0;

        // Luân phiên màu khi có nhiều Status.
        if (activeColors.Count > 1)
        {
            colorIndex =
                Mathf.FloorToInt(
                    elapsed /
                    Mathf.Max(0.1f, colorSwitchInterval)
                ) % activeColors.Count;
        }

        Color targetColor =
            activeColors[colorIndex];

        float intensity = colorIntensity;

        // Hiệu ứng màu đậm nhạt.
        if (pulseEffect)
        {
            float pulse =
                (Mathf.Sin(elapsed * pulseSpeed) + 1f)
                * 0.5f;

            intensity = Mathf.Lerp(
                minimumIntensity * colorIntensity,
                colorIntensity,
                pulse
            );
        }

        ApplyStatusColor(
            targetColor,
            intensity
        );
    }

    // =========================================
    // APPLY COLOR
    // =========================================

    private void ApplyStatusColor(
        Color statusColor,
        float intensity)
    {
        for (int i = 0; i < playerSprites.Length; i++)
        {
            SpriteRenderer sprite =
                playerSprites[i];

            if (sprite == null)
                continue;

            Color original =
                originalColors[i];

            Color result = Color.Lerp(
                original,
                statusColor,
                Mathf.Clamp01(intensity)
            );

            // Không thay đổi độ trong suốt.
            result.a = original.a;

            sprite.color = result;
        }
    }

    // =========================================
    // RESTORE ORIGINAL COLORS
    // =========================================

    private void RestoreOriginalColors()
    {
        if (originalColors == null)
            return;

        for (int i = 0; i < playerSprites.Length; i++)
        {
            if (playerSprites[i] == null)
                continue;

            playerSprites[i].color =
                originalColors[i];
        }
    }

    private void OnDisable()
    {
        RestoreOriginalColors();
    }
}