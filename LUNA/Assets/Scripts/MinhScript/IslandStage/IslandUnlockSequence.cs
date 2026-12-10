
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IslandUnlockSequence : MonoBehaviour
{
    [Header("References")]
    [SerializeField] IslandStageManager manager;
    [SerializeField] IslandPathBuilder path;
    [SerializeField] IslandCameraController cameraController;
    [SerializeField] IslandSelector selector;

    [Header("Audio - Optional")]
    [SerializeField] IslandStageAudio sfx;

    [Header("Animation Settings")]
    [SerializeField] float cameraWait = 0.8f;
    [SerializeField] float starPopTime = 0.3f;
    [SerializeField] float starGap = 0.2f;
    [SerializeField] float pathLightTime = 1f;
    [SerializeField] float hopTime = 0.8f;
    [SerializeField] float hopHeight = 1.2f;

    public bool IsPlaying { get; private set; }

    private Coroutine sequence;

    private readonly Dictionary<Transform, Vector3>
        originalScales = new Dictionary<Transform, Vector3>();

    private Transform movingMarker;
    private Vector3 markerRestPosition;

    // =====================================
    // EVENTS
    // =====================================

    private void OnEnable()
    {
        if (manager != null)
            manager.Refreshed += OnRefreshed;
    }

    private void OnDisable()
    {
        if (manager != null)
            manager.Refreshed -= OnRefreshed;

        if (sequence != null)
            StopCoroutine(sequence);

        if (IsPlaying)
        {
            RestoreTransforms();

            IsPlaying = false;

            // Do not refresh from OnDisable: Unity can invoke it during scene
            // teardown while serialized stage references are already invalid.
            // The normal completion path refreshes in Finish().

            if (selector != null)
            {
                selector.InputLocked = false;
                selector.Reselect();
            }
        }

        sequence = null;
    }

    // =====================================
    // CHECK SAVE DATA
    // =====================================

    private void OnRefreshed()
    {
        if (!Application.isPlaying || IsPlaying)
            return;

        if (manager == null || selector == null)
            return;

        _SaveData save = _SaveSystem.Load();

        if (string.IsNullOrEmpty(save.pendingReveal))
            return;

        string stageId = save.pendingReveal;

        int index = FindIslandIndex(stageId);

        if (index < 0)
            return;

        StageProgress progress = save.Get(stageId);

        if (!progress.cleared)
            return;

        IsPlaying = true;
        selector.InputLocked = true;

        sequence = StartCoroutine(
            Run(index, stageId)
        );
    }

    private int FindIslandIndex(string stageId)
    {
        IslandStage[] islands = manager.Islands;

        if (islands == null)
            return -1;

        for (int i = 0; i < islands.Length; i++)
        {
            IslandStage island = islands[i];

            if (island == null || island.Data == null)
                continue;

            if (island.Data.stageId == stageId)
                return i;
        }

        return -1;
    }

    // =====================================
    // MAIN SEQUENCE
    // =====================================

    private IEnumerator Run(int index, string stageId)
    {
        // Doi cac script khac Refresh xong.
        yield return null;

        IslandStage completedIsland =
            manager.GetIsland(index);

        IslandStage nextIsland =
            manager.GetIsland(index + 1);

        bool unlockNext =
            nextIsland != null &&
            nextIsland.State == IslandState.Current;

        int finalStars = Mathf.Clamp(
            _SaveSystem.Load().Get(stageId).bestStars,
            0,
            3
        );

        completedIsland.SetState(
            IslandState.Cleared,
            finalStars
        );

        // =================================
        // PREPARE STARS
        // =================================

        SpriteRenderer[] stars = completedIsland.Stars;

        originalScales.Clear();

        if (stars != null)
        {
            foreach (SpriteRenderer star in stars)
            {
                if (star == null)
                    continue;

                Transform starTransform = star.transform;

                originalScales[starTransform] =
                    starTransform.localScale;

                starTransform.localScale = Vector3.zero;
            }
        }

        // Tam thoi khoa dao tiep theo.
        if (unlockNext)
        {
            nextIsland.SetState(
                IslandState.Locked,
                0
            );

            if (path != null)
                path.ShowUntil(index);

            if (completedIsland.MarkerTransform != null)
            {
                completedIsland.MarkerTransform
                    .gameObject.SetActive(true);
            }
        }

        // =================================
        // 1. FOCUS COMPLETED ISLAND
        // =================================

        if (cameraController != null)
        {
            cameraController.FocusOnIsland(
                completedIsland
            );
        }

        yield return new WaitForSecondsRealtime(
            cameraWait
        );

        // =================================
        // 2. STAR POP ANIMATION
        // =================================

        if (stars != null)
        {
            for (int i = 0; i < stars.Length; i++)
            {
                if (stars[i] == null)
                    continue;

                Transform star = stars[i].transform;

                if (i < finalStars && sfx != null)
                    sfx.PlayStar(i);

                yield return PopStar(
                    star,
                    originalScales[star]
                );

                yield return new WaitForSecondsRealtime(
                    starGap
                );
            }
        }

        // =================================
        // 3. UNLOCK NEXT ISLAND
        // =================================

        if (unlockNext)
        {
            if (path != null)
                yield return LightPath(index);

            nextIsland.SetState(
                IslandState.Current,
                0
            );

            if (sfx != null)
                sfx.PlayUnlock();

            if (completedIsland.MarkerTransform != null)
            {
                completedIsland.MarkerTransform
                    .gameObject.SetActive(false);
            }

            // =============================
            // 4. MOVE PLAYER MARKER
            // =============================

            yield return Hop(
                completedIsland,
                nextIsland
            );

            // =============================
            // 5. FOCUS NEXT ISLAND
            // =============================

            if (cameraController != null)
            {
                cameraController.FocusOnIsland(
                    nextIsland
                );
            }

            yield return new WaitForSecondsRealtime(
                0.5f
            );
        }

        // =================================
        // FINISH
        // =================================

        Finish(stageId);
    }

    // =====================================
    // STAR ANIMATION
    // =====================================

    private IEnumerator PopStar(
        Transform star,
        Vector3 targetScale)
    {
        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, starPopTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            float scale;

            if (t < 0.7f)
            {
                scale = Mathf.Lerp(
                    0f,
                    1.4f,
                    t / 0.7f
                );
            }
            else
            {
                scale = Mathf.Lerp(
                    1.4f,
                    1f,
                    (t - 0.7f) / 0.3f
                );
            }

            star.localScale = targetScale * scale;

            yield return null;
        }

        star.localScale = targetScale;
    }

    // =====================================
    // PATH LIGHT ANIMATION
    // =====================================

    private IEnumerator LightPath(int segment)
    {
        List<int> segmentDots = new List<int>();

        for (int i = 0; i < path.DotCount; i++)
        {
            if (path.DotSegmentAt(i) == segment)
                segmentDots.Add(i);
        }

        if (segmentDots.Count == 0)
            yield break;

        float elapsed = 0f;

        float duration = Mathf.Max(
            0.01f,
            pathLightTime
        );

        int litCount = 0;

        while (litCount < segmentDots.Count)
        {
            elapsed += Time.unscaledDeltaTime;

            float progress = Mathf.Clamp01(
                elapsed / duration
            );

            int targetCount = Mathf.CeilToInt(
                progress * segmentDots.Count
            );

            while (litCount < targetCount)
            {
                path.SetDotLit(
                    segmentDots[litCount],
                    true
                );

                litCount++;
            }

            yield return null;
        }

        path.ShowUntil(segment + 1);
    }

    // =====================================
    // PLAYER MARKER HOP
    // =====================================

    private IEnumerator Hop(
        IslandStage from,
        IslandStage to)
    {
        Transform marker = to.MarkerTransform;

        if (marker == null)
            yield break;

        movingMarker = marker;

        markerRestPosition = marker.localPosition;

        Vector3 endWorld = marker.position;

        Vector3 startWorld =
            from.MarkerTransform != null
            ? from.MarkerTransform.position
            : from.transform.position;

        marker.gameObject.SetActive(true);
        marker.position = startWorld;

        if (sfx != null)
            sfx.PlayHop();

        float elapsed = 0f;
        float duration = Mathf.Max(0.01f, hopTime);

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;

            float t = Mathf.Clamp01(
                elapsed / duration
            );

            Vector3 position = Vector3.Lerp(
                startWorld,
                endWorld,
                t
            );

            position.y +=
                Mathf.Sin(t * Mathf.PI) * hopHeight;

            marker.position = position;

            yield return null;
        }

        marker.localPosition = markerRestPosition;

        movingMarker = null;
    }

    // =====================================
    // RESTORE ANIMATION TRANSFORMS
    // =====================================

    private void RestoreTransforms()
    {
        foreach (var entry in originalScales)
        {
            if (entry.Key != null)
                entry.Key.localScale = entry.Value;
        }

        originalScales.Clear();

        if (movingMarker != null)
        {
            movingMarker.localPosition =
                markerRestPosition;
        }

        movingMarker = null;
    }

    // =====================================
    // FINISH SEQUENCE
    // =====================================

    private void Finish(string stageId)
    {
        RestoreTransforms();

        _SaveData save = _SaveSystem.Load();

        // Chi xoa pendingReveal sau khi chay xong.
        if (save.pendingReveal == stageId)
        {
            save.pendingReveal = "";

            _SaveSystem.Save();
        }

        // Refresh khi IsPlaying van true
        // de tranh chay lai sequence.
        manager.Refresh();

        if (selector != null)
        {
            selector.InputLocked = false;
            selector.Reselect();
        }

        IsPlaying = false;
        sequence = null;

        Debug.Log(
            "IslandUnlockSequence: Hoan thanh " +
            stageId
        );
    }
}
