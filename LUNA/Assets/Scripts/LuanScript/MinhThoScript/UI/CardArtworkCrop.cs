using UnityEngine;
using UnityEngine.UI;

// Keep the whole artwork window covered while the hand changes card height.
// Only the sampled texture region changes. No new sprites or masks per frame.
[DisallowMultipleComponent, RequireComponent(typeof(Image))]
public sealed class CardArtworkCrop : BaseMeshEffect
{
    public override void ModifyMesh(VertexHelper mesh)
    {
        if (!IsActive() || mesh.currentVertCount != 4) return;
        var image = (Image)graphic;
        Sprite sprite = image.overrideSprite;
        Rect window = image.rectTransform.rect;
        if (sprite == null || window.width <= 0 || window.height <= 0) return;

        float ratio = window.width * sprite.rect.height / (window.height * sprite.rect.width);
        float sampleX = Mathf.Min(1f, ratio);
        float sampleY = Mathf.Min(1f, 1f / ratio);
        Vector4 uv = UnityEngine.Sprites.DataUtility.GetOuterUV(sprite);
        float cx = (uv.x + uv.z) * 0.5f;
        // Keep faces near the top visible below the type banner when collapsed.
        float shiftY = (uv.w - uv.y) * (1f - sampleY) * 0.46f;
        float cy = (uv.y + uv.w) * 0.5f;
        UIVertex vertex = default;
        for (int i = 0; i < 4; i++)
        {
            mesh.PopulateUIVertex(ref vertex, i);
            vertex.uv0.x = cx + (vertex.uv0.x - cx) * sampleX;
            vertex.uv0.y = cy + (vertex.uv0.y - cy) * sampleY + shiftY;
            mesh.SetUIVertex(vertex, i);
        }
    }
}
