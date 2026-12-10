using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Creates a lightweight, drifting arcane dust field for the hero selection screen.</summary>
public sealed class ChaosCard25DParticleField : MonoBehaviour
{
    [Min(0)] public int particleCount = 34;
    public Color tint = new Color(0.58f, 0.72f, 1f, 0.65f);
    [Min(0f)] public float driftSpeed = 18f;

    readonly List<RectTransform> particles = new List<RectTransform>();
    readonly List<Vector2> speeds = new List<Vector2>();
    RectTransform root;

    void Start()
    {
        root = transform as RectTransform;
        if (!root) return;

        for (int i = 0; i < particleCount; i++)
        {
            var go = new GameObject("ArcaneDust", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(transform, false);
            var rect = go.GetComponent<RectTransform>();
            float size = Random.Range(2.5f, 7f);
            rect.sizeDelta = new Vector2(size, size);
            rect.anchorMin = rect.anchorMax = new Vector2(Random.value, Random.value);
            rect.anchoredPosition = Vector2.zero;

            var image = go.GetComponent<Image>();
            image.color = new Color(tint.r, tint.g, tint.b, Random.Range(0.15f, 0.7f));
            image.raycastTarget = false;
            particles.Add(rect);
            speeds.Add(new Vector2(Random.Range(-0.15f, 0.15f), Random.Range(0.15f, 0.7f)));
        }
    }

    void Update()
    {
        if (!root) return;
        for (int i = 0; i < particles.Count; i++)
        {
            RectTransform particle = particles[i];
            particle.anchorMin += speeds[i] * (driftSpeed * Time.unscaledDeltaTime / 1000f);
            if (particle.anchorMin.y > 1.05f) particle.anchorMin = new Vector2(Random.value, -0.04f);
            if (particle.anchorMin.x < -0.05f) particle.anchorMin = new Vector2(1.04f, particle.anchorMin.y);
            if (particle.anchorMin.x > 1.05f) particle.anchorMin = new Vector2(-0.04f, particle.anchorMin.y);
            particle.anchorMax = particle.anchorMin;
        }
    }
}
