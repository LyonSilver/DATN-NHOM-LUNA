
using TMPro;
using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(TMP_Text))]
public class CurvedTMPText : MonoBehaviour
{
    [Header("ĐƯỜNG CONG - START / MIDDLE / END")]

    [Tooltip("Đường cong có thể chỉnh trực tiếp trong Inspector.")]
    public AnimationCurve curve = new AnimationCurve(
        new Keyframe(0f, 0f, 0f, 0f),
        new Keyframe(0.5f, 0.5f, 1.5f, 1.5f),
        new Keyframe(1f, 1f, 0f, 0f)
    );

    [Header("ĐỘ CONG")]
    [Tooltip("Biên độ dịch chuyển theo chiều dọc, tính bằng pixel.")]
    [Range(-120f, 120f)]
    public float amount = 30f;

    [Tooltip("Dịch toàn bộ dòng chữ lên hoặc xuống.")]
    public float verticalOffset = 0f;

    [Header("XOAY KÝ TỰ")]
    public bool rotateWithCurve = true;

    [Range(0f, 1f)]
    public float rotationStrength = 1f;

    [Header("CẬP NHẬT")]
    public bool forceEveryFrame = false;

    private TMP_Text tmp;
    private int lastSignature;
    private bool hasSignature;

    private void OnEnable()
    {
        Cache();
        hasSignature = false;
    }

    private void OnDisable()
    {
        if (tmp != null)
            tmp.SetVerticesDirty();
    }

    private void OnValidate()
    {
        hasSignature = false;
    }

    private void Cache()
    {
        if (tmp == null)
            tmp = GetComponent<TMP_Text>();
    }

    private void LateUpdate()
    {
        if (tmp == null)
            Cache();

        if (tmp == null || !tmp.isActiveAndEnabled)
            return;

        int signature = ComputeSignature();

        if (!forceEveryFrame &&
            hasSignature &&
            signature == lastSignature)
            return;

        ApplyCurve();

        // ApplyCurve changes TMP's mesh vertices, not the inputs used by this
        // signature, so reuse the value already computed above.
        lastSignature = signature;
        hasSignature = true;
    }

    private int ComputeSignature()
    {
        unchecked
        {
            int h = 17;

            h = h * 31 + (tmp.text != null
                ? tmp.text.GetHashCode() : 0);

            h = h * 31 + tmp.fontSize.GetHashCode();
            h = h * 31 + tmp.color.GetHashCode();
            h = h * 31 + tmp.rectTransform.rect.size.GetHashCode();

            h = h * 31 + amount.GetHashCode();
            h = h * 31 + verticalOffset.GetHashCode();
            h = h * 31 + rotationStrength.GetHashCode();
            h = h * 31 + (rotateWithCurve ? 1 : 0);

            if (curve != null)
            {
                // AnimationCurve.keys returns a new Keyframe[] each time.
                // Read keys by index so idle curved labels stay allocation-free.
                for (int i = 0; i < curve.length; i++)
                {
                    Keyframe key = curve[i];
                    h = h * 31 + key.time.GetHashCode();
                    h = h * 31 + key.value.GetHashCode();
                    h = h * 31 + key.inTangent.GetHashCode();
                    h = h * 31 + key.outTangent.GetHashCode();
                    h = h * 31 + key.inWeight.GetHashCode();
                    h = h * 31 + key.outWeight.GetHashCode();
                    h = h * 31 + (int)key.weightedMode;
                }
            }

            return h;
        }
    }

    private void ApplyCurve()
    {
        if (curve == null || curve.length < 2)
            return;

        tmp.ForceMeshUpdate();

        TMP_TextInfo info = tmp.textInfo;

        if (info == null ||
            info.characterInfo == null ||
            info.characterCount == 0)
            return;

        float minX = float.MaxValue;
        float maxX = float.MinValue;

        // Tìm chiều rộng dòng chữ
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];

            if (!c.isVisible)
                continue;

            if (c.bottomLeft.x < minX)
                minX = c.bottomLeft.x;

            if (c.topRight.x > maxX)
                maxX = c.topRight.x;
        }

        float width = maxX - minX;

        if (width < 0.01f)
            return;

        // Đưa từng ký tự lên đường cong
        for (int i = 0; i < info.characterCount; i++)
        {
            TMP_CharacterInfo c = info.characterInfo[i];

            if (!c.isVisible)
                continue;

            int materialIndex = c.materialReferenceIndex;
            int vertexIndex = c.vertexIndex;

            Vector3[] vertices =
                info.meshInfo[materialIndex].vertices;

            Vector3 mid = new Vector3(
                (vertices[vertexIndex].x +
                 vertices[vertexIndex + 2].x) * 0.5f,
                c.baseLine,
                0f
            );

            float t = Mathf.Clamp01(
                (mid.x - minX) / width
            );

            float y = amount * curve.Evaluate(t)
                      + verticalOffset;

            float angle = 0f;

            if (rotateWithCurve && rotationStrength > 0f)
            {
                const float e = 0.002f;

                float t0 = Mathf.Clamp01(t - e);
                float t1 = Mathf.Clamp01(t + e);

                float dy = amount *
                    (curve.Evaluate(t1) - curve.Evaluate(t0));

                float dx = (t1 - t0) * width;

                if (dx > 0.0001f)
                {
                    angle = Mathf.Atan2(dy, dx)
                            * Mathf.Rad2Deg
                            * rotationStrength;
                }
            }

            Matrix4x4 matrix = Matrix4x4.TRS(
                new Vector3(0f, y, 0f),
                Quaternion.Euler(0f, 0f, angle),
                Vector3.one
            );

            for (int v = 0; v < 4; v++)
            {
                Vector3 p = vertices[vertexIndex + v] - mid;

                p = matrix.MultiplyPoint3x4(p);

                vertices[vertexIndex + v] = p + mid;
            }
        }

        tmp.UpdateVertexData();
    }
}
