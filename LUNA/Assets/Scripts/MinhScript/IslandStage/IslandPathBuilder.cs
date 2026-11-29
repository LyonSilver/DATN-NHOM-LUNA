
using System.Collections.Generic;
using UnityEngine;

public class IslandPathBuilder : MonoBehaviour
{
    [Header("References")]
    [SerializeField] IslandStageManager manager;
    [SerializeField] Transform[] anchors;
    [SerializeField] DotView dotPrefab;
    [SerializeField] Transform dotsParent;

    [Header("Path Shape")]
    [SerializeField, Range(0.1f, 0.6f)]
    float handleRatio = 0.37f;

    [SerializeField] float wobble = 0.6f;

    [Header("Dot Settings")]
    [SerializeField, Min(0.1f)]
    float dotSpacing = 0.45f;

    [SerializeField, Min(0f)]
    float islandMargin = 0.35f;

    [Header("Preview")]
    [SerializeField, Min(0)]
    int currentIslandIndex = 0;

    readonly List<DotView> dots =
        new List<DotView>();

    readonly List<int> dotSegments =
        new List<int>();

    public int DotCount => dots.Count;

    // =====================================
    // EVENTS
    // =====================================

    private void OnEnable()
    {
        if (manager != null)
            manager.Refreshed += Refresh;
    }

    private void OnDisable()
    {
        if (manager != null)
            manager.Refreshed -= Refresh;
    }

    public void Refresh()
    {
        if (manager == null)
            return;

        int index = manager.CurrentIndex;

        if (index < 0)
        {
            index = Mathf.Max(
                0,
                manager.ClearedChain - 1
            );
        }

        BuildWithCurrent(index);
    }

    // =====================================
    // VALIDATE
    // =====================================

    private bool HasValidAnchors()
    {
        if (anchors == null || anchors.Length < 2)
            return false;

        foreach (Transform anchor in anchors)
        {
            if (anchor == null)
                return false;
        }

        return true;
    }

    // =====================================
    // BEZIER CURVE
    // =====================================

    private Vector3 GetPoint(int segment, float t)
    {
        Vector3 a = anchors[segment].position;
        Vector3 b = anchors[segment + 1].position;

        float h = (b.x - a.x) * handleRatio;

        Vector3 c1 = a + new Vector3(h, 0f, 0f);
        Vector3 c2 = b - new Vector3(h, 0f, 0f);

        float u = 1f - t;

        Vector3 p =
            u * u * u * a +
            3f * u * u * t * c1 +
            3f * u * t * t * c2 +
            t * t * t * b;

        float s = Mathf.Sin(Mathf.PI * t);

        float sign =
            segment % 2 == 0 ? 1f : -1f;

        p.y += s * s * wobble * sign;

        p.z = 0f;

        return p;
    }

    // =====================================
    // AVOID ISLANDS
    // =====================================

    private bool NearAnyIsland(Vector3 position)
    {
        foreach (Transform anchor in anchors)
        {
            if (Vector2.Distance(
                position,
                anchor.position) < islandMargin)
            {
                return true;
            }
        }

        if (manager == null || manager.Islands == null)
            return false;

        foreach (IslandStage island in manager.Islands)
        {
            if (island == null ||
                island.ClickCollider == null)
                continue;

            Collider2D col = island.ClickCollider;

            if (!col.enabled ||
                !col.gameObject.activeInHierarchy)
                continue;

            Vector2 closestPoint =
                col.ClosestPoint(position);

            if (Vector2.Distance(
                position,
                closestPoint) <= islandMargin)
            {
                return true;
            }
        }

        return false;
    }

    // =====================================
    // CLEAR DOTS
    // =====================================

    private void ClearDots()
    {
        if (dotsParent == null)
            return;

        for (int i = dotsParent.childCount - 1;
             i >= 0;
             i--)
        {
            GameObject dot =
                dotsParent.GetChild(i).gameObject;

            if (Application.isPlaying)
            {
                dot.SetActive(false);
                Destroy(dot);
            }
            else
            {
                DestroyImmediate(dot);
            }
        }

        dots.Clear();
        dotSegments.Clear();
    }

    // =====================================
    // CREATE DOT
    // =====================================

    private void PlaceDot(Vector3 position, int segment)
    {
        if (NearAnyIsland(position))
            return;

        DotView dot = Instantiate(
            dotPrefab,
            position,
            Quaternion.identity,
            dotsParent
        );

        dot.name = "IslandDot_" + dots.Count;

        dots.Add(dot);
        dotSegments.Add(segment);
    }

    // =====================================
    // BUILD PATH
    // =====================================

    [ContextMenu("Build Island Path")]
    public void Build()
    {
        if (!HasValidAnchors() ||
            dotPrefab == null ||
            dotsParent == null)
        {
            Debug.LogWarning(
                "IslandPathBuilder: Thieu references!"
            );

            return;
        }

        ClearDots();

        const int samplesPerSegment = 200;

        float spacing = Mathf.Max(0.1f, dotSpacing);

        for (int seg = 0;
             seg < anchors.Length - 1;
             seg++)
        {
            Vector3 previous = GetPoint(seg, 0f);

            float accumulated = 0f;

            for (int i = 1;
                 i <= samplesPerSegment;
                 i++)
            {
                float t = i / (float)samplesPerSegment;

                Vector3 point = GetPoint(seg, t);

                accumulated += Vector3.Distance(
                    previous,
                    point
                );

                if (accumulated >= spacing)
                {
                    PlaceDot(point, seg);

                    accumulated = 0f;
                }

                previous = point;
            }
        }

        RefreshLit();

        Debug.Log(
            "IslandPathBuilder: Da tao " +
            dots.Count + " cham."
        );
    }

    public void BuildWithCurrent(int index)
    {
        currentIslandIndex = index;

        Build();
    }

    // =====================================
    // UPDATE DOT LIGHT
    // =====================================

    public void RefreshLit()
    {
        for (int i = 0; i < dots.Count; i++)
        {
            if (dots[i] == null)
                continue;

            bool lit =
                dotSegments[i] < currentIslandIndex;

            dots[i].SetLit(lit);
        }
    }

    public void SetCurrentIsland(int index)
    {
        currentIslandIndex = index;

        RefreshLit();
    }

    public void ShowUntil(int index)
    {
        SetCurrentIsland(index);
    }

    // =====================================
    // UNLOCK SEQUENCE SUPPORT
    // =====================================

    public int DotSegmentAt(int index)
    {
        if (index < 0 || index >= dotSegments.Count)
            return -1;

        return dotSegments[index];
    }

    public void SetDotLit(int index, bool lit)
    {
        if (index < 0 || index >= dots.Count)
            return;

        if (dots[index] != null)
            dots[index].SetLit(lit);
    }

    // =====================================
    // SCENE PREVIEW
    // =====================================

    private void OnDrawGizmos()
    {
        if (!HasValidAnchors())
            return;

        Gizmos.color =
            new Color(1f, 0.8f, 0.2f, 0.9f);

        for (int seg = 0;
             seg < anchors.Length - 1;
             seg++)
        {
            Vector3 previous = GetPoint(seg, 0f);

            for (int i = 1; i <= 40; i++)
            {
                Vector3 point =
                    GetPoint(seg, i / 40f);

                Gizmos.DrawLine(previous, point);

                previous = point;
            }
        }
    }
}