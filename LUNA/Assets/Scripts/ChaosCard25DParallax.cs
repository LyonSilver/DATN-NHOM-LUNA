using UnityEngine;

/// <summary>Subtle pointer-driven depth motion for the hero selection artwork.</summary>
public sealed class ChaosCard25DParallax : MonoBehaviour
{
    public float strength = 12f;
    public float smooth = 4f;

    RectTransform rect;
    Vector2 startPos;

    void Awake()
    {
        rect = GetComponent<RectTransform>();
        if (rect) startPos = rect.anchoredPosition;
    }

    void Update()
    {
        if (!rect) return;
        Vector2 pointer = new Vector2(
            Input.mousePosition.x / Mathf.Max(1, Screen.width),
            Input.mousePosition.y / Mathf.Max(1, Screen.height));
        Vector2 target = startPos + new Vector2((pointer.x - 0.5f) * strength, (pointer.y - 0.5f) * strength);
        rect.anchoredPosition = Vector2.Lerp(rect.anchoredPosition, target, Time.unscaledDeltaTime * smooth);
    }
}
