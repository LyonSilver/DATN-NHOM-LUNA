#if UNITY_EDITOR
using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>Samples the production Gacha roll methods without spending currency or changing saves.</summary>
internal static class GachaDistributionQA
{
    private const int SampleCount = 200_000;
    private const string GachaScenePath = "Assets/Scenes/Gacha.unity";

    [MenuItem("Chaos Card/Game Completion/Economy/Sample configured Gacha odds")]
    private static void Run()
    {
        SceneSetup[] setup = EditorSceneManager.GetSceneManagerSetup();
        UnityEngine.Random.State randomState = UnityEngine.Random.state;
        try
        {
            Scene scene = EditorSceneManager.OpenScene(GachaScenePath, OpenSceneMode.Additive);
            GachaSceneController controller = scene.GetRootGameObjects()
                .SelectMany(root => root.GetComponentsInChildren<GachaSceneController>(true))
                .FirstOrDefault();
            if (controller == null)
                throw new InvalidOperationException("Gacha scene has no GachaSceneController.");

            Type type = typeof(GachaSceneController);
            const BindingFlags flags = BindingFlags.Instance | BindingFlags.NonPublic;
            FieldInfo chanceField = type.GetField("summonPercent", flags);
            FieldInfo weightsField = type.GetField("standardLevelWeights", flags);
            MethodInfo rollLevel = type.GetMethod("RollStandardLevel", flags);
            if (chanceField == null || weightsField == null || rollLevel == null)
                throw new MissingMemberException("The production Gacha odds fields or roll method changed.");

            float summonPercent = Mathf.Clamp((float)chanceField.GetValue(controller), 0f, 100f);
            Vector4 weights = (Vector4)weightsField.GetValue(controller);
            float[] expected = ExpectedPercentages(summonPercent, weights);
            var counts = new int[5];
            UnityEngine.Random.InitState(20261220);
            for (int i = 0; i < SampleCount; i++)
            {
                if (UnityEngine.Random.value * 100f < summonPercent)
                    counts[4]++;
                else
                    counts[(int)rollLevel.Invoke(controller, null)]++;
            }

            bool passed = true;
            var results = new string[5];
            for (int group = 0; group < counts.Length; group++)
            {
                double actual = counts[group] * 100.0 / SampleCount;
                double sigma = Math.Sqrt(SampleCount * expected[group] / 100.0 *
                                         (1.0 - expected[group] / 100.0)) * 100.0 / SampleCount;
                double tolerance = Math.Max(0.5, sigma * 5.0);
                bool withinExpectedNoise = Math.Abs(actual - expected[group]) <= tolerance;
                passed &= withinExpectedNoise;
                string label = group == 4 ? "Metal" : $"Level {group + 1}";
                results[group] = $"{label}: config {expected[group]:F3}%, sampled {actual:F3}% " +
                                 $"({counts[group]}/{SampleCount}), tolerance ±{tolerance:F3}% " +
                                 (withinExpectedNoise ? "PASS" : "FAIL");
            }

            string message = $"Gacha distribution sample (seed 20261220, {SampleCount:N0} pulls, no currency spent):\n" +
                             string.Join("\n", results);
            if (passed) Debug.Log("[LUNA Gacha QA] " + message, controller);
            else Debug.LogError("[LUNA Gacha QA] " + message, controller);
        }
        catch (Exception error)
        {
            Debug.LogError("[LUNA Gacha QA] " + error);
        }
        finally
        {
            UnityEngine.Random.state = randomState;
            EditorSceneManager.RestoreSceneManagerSetup(setup);
        }
    }

    private static float[] ExpectedPercentages(float summonPercent, Vector4 weights)
    {
        float total = 0f;
        for (int i = 0; i < 4; i++) total += Mathf.Max(0f, weights[i]);
        float standardPercent = 100f - summonPercent;
        var expected = new float[5];
        expected[4] = summonPercent;
        for (int i = 0; i < 4; i++)
            expected[i] = total > 0f
                ? standardPercent * Mathf.Max(0f, weights[i]) / total
                : standardPercent / 4f;
        return expected;
    }
}
#endif
