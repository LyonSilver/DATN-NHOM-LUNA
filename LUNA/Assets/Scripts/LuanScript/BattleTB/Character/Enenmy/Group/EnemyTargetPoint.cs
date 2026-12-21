using UnityEngine;

/// <summary>Targets the centre of the current body sprite, independently of its pivot.</summary>
public sealed class EnemyTargetPoint : MonoBehaviour
{
    [SerializeField] private SpriteRenderer bodySprite;
    [Tooltip("Measured centre of the visible pixels, normalized to the sprite rectangle.")]
    [SerializeField] private Vector2 visibleCenter = new Vector2(0.5f, 0.5f);
    [Tooltip("Optional adjustment in the body sprite's local space.")]
    [SerializeField] private Vector3 centerOffset;

    public SpriteRenderer BodySprite => bodySprite;

    public Vector3 Position
    {
        get
        {
            Refresh();
            return transform.position;
        }
    }

    private void LateUpdate()
    {
        Refresh();
    }

    [ContextMenu("Align To Sprite Center")]
    public void Refresh()
    {
        if (bodySprite == null || bodySprite.sprite == null)
            return;

        Sprite sprite = bodySprite.sprite;
        Vector2 rectCenter = (Vector2.Scale(sprite.rect.size, visibleCenter) - sprite.pivot) / sprite.pixelsPerUnit;
        Vector3 center = new Vector3(rectCenter.x, rectCenter.y, 0f) + centerOffset;
        if (bodySprite.flipX) center.x = -center.x;
        if (bodySprite.flipY) center.y = -center.y;

        Vector3 worldCenter = bodySprite.transform.TransformPoint(center);
        if ((transform.position - worldCenter).sqrMagnitude > 0.00000001f)
            transform.position = worldCenter;
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, 0.12f);
    }
}
