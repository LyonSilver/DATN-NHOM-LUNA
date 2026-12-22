using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Animates editor-authored snowflake Images along a UI frame perimeter.
/// All flakes are serialized in the scene; this component only moves and tints them.
/// </summary>
public sealed class UIWinterBorderSnow : MonoBehaviour
{
    [SerializeField] private RectTransform frameBounds;
    [SerializeField] private Image[] flakes;
    [SerializeField] private float[] perimeterPositions;
    [SerializeField, Min(0f)] private float driftPerSecond = 0.0032f;
    [SerializeField, Min(0f)] private float horizontalInset = 30f;
    [SerializeField, Min(0f)] private float topInset = 68f;
    [SerializeField, Min(0f)] private float bottomInset = 30f;
    [SerializeField, Range(0f, 1f)] private float activeOpacity = 0.95f;
    [SerializeField, Range(0f, 1f)] private float restingOpacity = 0.42f;

    private float festivalBlend;

    private void Awake()
    {
        if (!frameBounds) frameBounds = transform.parent as RectTransform;
    }

    public void SetFestivalActive(bool active)
    {
        festivalBlend = active ? 1f : 0f;
    }

    private void Update()
    {
        if (!frameBounds || flakes == null || perimeterPositions == null) return;
        int count = Mathf.Min(flakes.Length, perimeterPositions.Length);
        float halfWidth = Mathf.Max(0f, frameBounds.rect.width * 0.5f - horizontalInset);
        float halfTop = Mathf.Max(0f, frameBounds.rect.height * 0.5f - topInset);
        float halfBottom = Mathf.Max(0f, frameBounds.rect.height * 0.5f - bottomInset);
        float verticalLength = halfTop + halfBottom;
        float perimeter = 2f * (halfWidth * 2f + verticalLength);
        if (perimeter <= 0f) return;

        float time = Time.unscaledTime;
        float opacity = Mathf.Lerp(restingOpacity, activeOpacity, festivalBlend);
        for (int i = 0; i < count; i++)
        {
            Image flake = flakes[i];
            if (!flake) continue;

            float phase = Mathf.Repeat(perimeterPositions[i] + time * driftPerSecond, 1f);
            Vector2 point = GetPerimeterPoint(phase * perimeter, halfWidth, halfTop, halfBottom);
            float seed = i * 1.731f;
            float flutter = Mathf.Sin(time * 1.7f + seed);
            float twinkle = 0.78f + 0.22f * Mathf.Sin(time * 2.1f + seed * 1.9f);
            RectTransform rect = flake.rectTransform;
            rect.anchoredPosition = point + new Vector2(flutter * 2.5f, Mathf.Cos(time * 1.2f + seed) * 1.5f);
            rect.localRotation = Quaternion.Euler(0f, 0f, time * (8f + (i % 4) * 3f) + seed * 38f);
            float scale = 0.88f + 0.12f * twinkle;
            rect.localScale = new Vector3(scale, scale, 1f);
            Color color = flake.color;
            color.a = opacity * twinkle;
            flake.color = color;
        }
    }

    private static Vector2 GetPerimeterPoint(float distance, float halfWidth, float halfTop, float halfBottom)
    {
        float width = halfWidth * 2f;
        float height = halfTop + halfBottom;
        if (distance < width)
            return new Vector2(-halfWidth + distance, -halfBottom);
        distance -= width;
        if (distance < height)
            return new Vector2(halfWidth, -halfBottom + distance);
        distance -= height;
        if (distance < width)
            return new Vector2(halfWidth - distance, halfTop);
        distance -= width;
        return new Vector2(-halfWidth, halfTop - distance);
    }
}
