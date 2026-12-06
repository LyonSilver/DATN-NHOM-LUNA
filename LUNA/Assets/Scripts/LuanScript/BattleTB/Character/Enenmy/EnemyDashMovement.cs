using UnityEngine;
using System.Collections;

public class EnemyDashMovement : MonoBehaviour
{
    public enum DistanceMode
    {
        Pivot,
        SpriteBounds
    }

    [Header("Dash Settings")]
    [Min(0f)]
    [SerializeField] private float dashDuration = 0.25f;

    [Min(0f)]
    [SerializeField] private float returnDuration = 0.3f;

    [Header("Distance Settings")]
    [SerializeField] private DistanceMode distanceMode =
        DistanceMode.SpriteBounds;

    [Min(0f)]
    [SerializeField] private float stoppingDistance = 1.5f;

    [Header("Sprite Reference")]
    [SerializeField] private SpriteRenderer enemySprite;

    [Header("Debug")]
    [SerializeField] private bool showDebug = true;

    private Vector3 originalPosition;
    private bool hasOriginalPosition;

    // =========================================
    // INITIALIZATION
    // =========================================

    private void Awake()
    {
        if (enemySprite == null)
        {
            enemySprite =
                GetComponentInChildren<SpriteRenderer>();
        }
    }

    // =========================================
    // DASH TO PLAYER
    // =========================================

    public IEnumerator DashTo(Transform player)
    {
        if (player == null)
        {
            Debug.LogWarning(
                "EnemyDashMovement: Thiếu Player Target!"
            );

            yield break;
        }

        // Lưu vị trí ban đầu.
        originalPosition = transform.position;
        hasOriginalPosition = true;

        // Xác định Enemy đứng bên trái hay phải.
        float direction =
            originalPosition.x >= player.position.x
            ? 1f
            : -1f;

        float distance =
            Mathf.Max(0f, stoppingDistance);

        Vector3 targetPosition = originalPosition;

        // =====================================
        // CALCULATE TARGET POSITION
        // =====================================

        targetPosition.x =
            player.position.x + direction * distance;

        if (distanceMode == DistanceMode.SpriteBounds)
        {
            SpriteRenderer playerSprite =
                player.GetComponentInChildren<SpriteRenderer>();

            if (enemySprite != null &&
                playerSprite != null)
            {
                Bounds enemyBounds = enemySprite.bounds;
                Bounds playerBounds = playerSprite.bounds;

                if (direction > 0f)
                {
                    // Enemy nằm bên phải Player.
                    float enemyLeftOffset =
                        enemyBounds.min.x -
                        transform.position.x;

                    targetPosition.x =
                        playerBounds.max.x +
                        distance -
                        enemyLeftOffset;
                }
                else
                {
                    // Enemy nằm bên trái Player.
                    float enemyRightOffset =
                        enemyBounds.max.x -
                        transform.position.x;

                    targetPosition.x =
                        playerBounds.min.x -
                        distance -
                        enemyRightOffset;
                }
            }
            else
            {
                Debug.LogWarning(
                    "Thiếu SpriteRenderer. " +
                    "Sử dụng khoảng cách Pivot."
                );
            }
        }

        // Giữ nguyên Y và Z.
        targetPosition.y = originalPosition.y;
        targetPosition.z = originalPosition.z;

        // =====================================
        // DEBUG
        // =====================================

        if (showDebug)
        {
            Debug.Log(
                $"[ENEMY DASH] {gameObject.name}\n" +
                $"Distance Mode: {distanceMode}\n" +
                $"Stopping Distance: {distance}\n" +
                $"Start X: {originalPosition.x}\n" +
                $"Player X: {player.position.x}\n" +
                $"Target X: {targetPosition.x}\n" +
                $"Move Distance: " +
                $"{Mathf.Abs(targetPosition.x - originalPosition.x)}"
            );
        }

        // Di chuyển đến vị trí đã tính.
        yield return MoveTo(
            targetPosition,
            dashDuration
        );
    }

    // =========================================
    // RETURN TO ORIGINAL POSITION
    // =========================================

    public IEnumerator ReturnToStart()
    {
        if (!hasOriginalPosition)
            yield break;

        if (showDebug)
        {
            Debug.Log(
                $"[ENEMY DASH] {gameObject.name} " +
                "quay về vị trí ban đầu!"
            );
        }

        yield return MoveTo(
            originalPosition,
            returnDuration
        );

        hasOriginalPosition = false;
    }

    // =========================================
    // SMOOTH MOVEMENT
    // =========================================

    private IEnumerator MoveTo(
        Vector3 targetPosition,
        float duration)
    {
        Vector3 startPosition = transform.position;

        duration = Mathf.Max(0f, duration);

        if (duration <= 0f)
        {
            transform.position = targetPosition;
            yield break;
        }

        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            t = Mathf.SmoothStep(0f, 1f, t);

            transform.position = Vector3.Lerp(
                startPosition,
                targetPosition,
                t
            );

            yield return null;
        }

        transform.position = targetPosition;
    }

    // =========================================
    // RESET POSITION
    // =========================================

    public void ResetPosition()
    {
        if (!hasOriginalPosition)
            return;

        transform.position = originalPosition;

        hasOriginalPosition = false;
    }
}