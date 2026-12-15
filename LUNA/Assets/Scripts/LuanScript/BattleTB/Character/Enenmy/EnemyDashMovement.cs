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
    [SerializeField] private float stoppingDistance = 0.35f;
    [Tooltip("Additional clearance from the target, in world units.")]
    [SerializeField] private float attackOffset;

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

        float distance = Mathf.Max(0f, stoppingDistance + attackOffset);
        Vector3 targetPosition = originalPosition;
        targetPosition.x = ApproachX(transform, player, distance,
            distanceMode == DistanceMode.SpriteBounds, enemySprite);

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

    internal static float ApproachX(Transform mover, Transform target, float gap,
        bool useBodyBounds = true, SpriteRenderer preferredSprite = null)
    {
        float start = mover.position.x;
        float targetX = target.position.x;
        float direction = targetX >= start ? 1f : -1f;
        float gapAlongAxis = Mathf.Max(0f, gap);
        if (useBodyBounds)
        {
            Bounds moverBody = BodyBounds(mover, preferredSprite);
            Bounds targetBody = BodyBounds(target);
            direction = targetBody.center.x >= moverBody.center.x ? 1f : -1f;
            float leading = direction > 0f ? moverBody.max.x : moverBody.min.x;
            float nearEdge = direction > 0f ? targetBody.min.x : targetBody.max.x;
            float travel = (nearEdge - leading) * direction - gapAlongAxis;
            return start + direction * Mathf.Max(0f, travel);
        }

        return start + direction * Mathf.Max(0f, Mathf.Abs(targetX - start) - gapAlongAxis);
    }

    private static Bounds BodyBounds(Transform actor, SpriteRenderer preferred = null)
    {
        var collider = actor.GetComponent<Collider2D>();
        if (collider != null && collider.enabled && !collider.isTrigger && collider.bounds.size.x > 0f)
            return collider.bounds;

        var sprite = preferred != null && preferred.enabled && preferred.gameObject.activeInHierarchy && preferred.sprite != null
            ? preferred : ArenaEffects.ActorSprite(actor);
        return sprite != null ? sprite.bounds : new Bounds(actor.position, Vector3.zero);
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
