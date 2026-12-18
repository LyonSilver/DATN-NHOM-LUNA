using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using Unity.Profiling;
using Unity.Profiling.LowLevel.Unsafe;

/// <summary>
/// Short, low-overhead Editor Play Mode capture for comparing scenes before a player build exists.
/// Results are explicitly marked as Editor measurements and must not be treated as standalone FPS.
/// </summary>
[InitializeOnLoad]
internal static class PlayModeProfilerCapture
{
    private const int CaptureFrames = 300;
    private const int WarmupFrames = 30;
    private static readonly List<double> frameMilliseconds = new();
    private static readonly List<long> allocatedBytes = new();
    private static readonly List<CounterSeries> counters = new();
    private static bool capturing;
    private static int framesSeen;
    private static string capturedScene;
    private static int capturedWidth;
    private static int capturedHeight;
    private static DateTime captureTimestampUtc;

    private sealed class CounterSeries
    {
        public string name;
        public string category;
        public string unit;
        public ProfilerRecorder recorder;
        public readonly List<long> values = new();
    }

    static PlayModeProfilerCapture()
    {
        EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
    }

    [MenuItem("Chaos Card/Game Completion/Optimization/Capture 5s Play Mode Metrics")]
    private static void StartCapture()
    {
        if (!EditorApplication.isPlaying)
        {
            Debug.LogWarning("[Runtime Profiler] Enter Play Mode in the target scene, wait for it to settle, then start this capture.");
            return;
        }
        if (capturing)
        {
            Debug.LogWarning("[Runtime Profiler] A capture is already running.");
            return;
        }

        capturedScene = SceneManager.GetActiveScene().name;
        capturedWidth = Screen.width;
        capturedHeight = Screen.height;
        captureTimestampUtc = DateTime.UtcNow;
        framesSeen = 0;
        frameMilliseconds.Clear();
        allocatedBytes.Clear();
        DisposeCounters();
        StartAvailableCounters();
        capturing = true;
        EditorApplication.update += Tick;
        Debug.Log($"[Runtime Profiler] Capturing {CaptureFrames} frames in {capturedScene} at {capturedWidth}x{capturedHeight}; discarding {WarmupFrames} warmup frames. Editor Play Mode only.");
    }

    [MenuItem("Chaos Card/Game Completion/Optimization/Stop Play Mode Metrics Capture")]
    private static void StopCapture()
    {
        if (!capturing) return;
        FinishCapture("manual stop");
    }

    [MenuItem("Chaos Card/Game Completion/Optimization/List Runtime Profiler Counters")]
    private static void ListCounters()
    {
        var handles = new List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(handles);
        var matches = new List<string>();
        foreach (ProfilerRecorderHandle handle in handles)
        {
            ProfilerRecorderDescription description = ProfilerRecorderHandle.GetDescription(handle);
            if (!IsRelevant(description.Name)) continue;
            matches.Add($"{description.Category.Name} | {description.Name} | {description.UnitType}");
        }
        matches.Sort(StringComparer.OrdinalIgnoreCase);
        Debug.Log("[Runtime Profiler] Available relevant counters:\n" +
                  (matches.Count == 0 ? "(none on this graphics/API configuration)" : string.Join("\n", matches)));
    }

    private static void StartAvailableCounters()
    {
        var handles = new List<ProfilerRecorderHandle>();
        ProfilerRecorderHandle.GetAvailable(handles);
        foreach (ProfilerRecorderHandle handle in handles)
        {
            ProfilerRecorderDescription description = ProfilerRecorderHandle.GetDescription(handle);
            if (!IsRelevant(description.Name)) continue;
            try
            {
                ProfilerRecorderOptions options = ProfilerRecorderOptions.Default;
                if (description.Name.IndexOf("GPU", StringComparison.OrdinalIgnoreCase) >= 0)
                    options |= ProfilerRecorderOptions.GpuRecorder;
                var recorder = new ProfilerRecorder(handle, CaptureFrames, options);
                if (!recorder.Valid) { recorder.Dispose(); continue; }
                recorder.Start();
                if (!recorder.IsRunning) { recorder.Dispose(); continue; }
                counters.Add(new CounterSeries
                {
                    name = description.Name,
                    category = description.Category.Name,
                    unit = description.UnitType.ToString(),
                    recorder = recorder
                });
            }
            catch (Exception exception)
            {
                Debug.LogWarning($"[Runtime Profiler] Could not record '{description.Name}': {exception.Message}");
            }
        }
    }

    private static bool IsRelevant(string name)
    {
        if (string.IsNullOrEmpty(name)) return false;
        return name.IndexOf("Main Thread", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("Render Thread", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("GPU Frame Time", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("GC Allocated In Frame", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("Total Used Memory", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("System Used Memory", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("Texture Memory", StringComparison.OrdinalIgnoreCase) >= 0 ||
               name.IndexOf("Gfx Used Memory", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static void Tick()
    {
        if (!EditorApplication.isPlaying)
        {
            FinishCapture("Play Mode ended");
            return;
        }

        string scene = SceneManager.GetActiveScene().name;
        if (!string.Equals(scene, capturedScene, StringComparison.Ordinal))
        {
            FinishCapture($"scene changed to {scene}");
            return;
        }

        framesSeen++;
        if (framesSeen > WarmupFrames)
        {
            frameMilliseconds.Add(Time.unscaledDeltaTime * 1000.0);
            allocatedBytes.Add(UnityEngine.Profiling.Profiler.GetTotalAllocatedMemoryLong());
            foreach (CounterSeries counter in counters)
                if (counter.recorder.Valid)
                    counter.values.Add(counter.recorder.LastValue);
        }

        if (framesSeen >= CaptureFrames + WarmupFrames)
            FinishCapture("capture complete");
    }

    private static void OnPlayModeStateChanged(PlayModeStateChange state)
    {
        if (capturing && state == PlayModeStateChange.ExitingPlayMode)
            FinishCapture("Play Mode ended");
    }

    private static void FinishCapture(string reason)
    {
        if (!capturing) return;
        capturing = false;
        EditorApplication.update -= Tick;
        string reportDirectory = Path.Combine(Directory.GetParent(Application.dataPath)?.FullName ?? Application.dataPath, "ProfilerAudits");
        Directory.CreateDirectory(reportDirectory);
        string reportPath = Path.Combine(reportDirectory, "playmode-profiler.csv");
        bool writeHeader = !File.Exists(reportPath) || new FileInfo(reportPath).Length == 0;
        using (var writer = new StreamWriter(reportPath, append: true))
        {
            if (writeHeader)
                writer.WriteLine("timestamp_utc,scene,screen,environment,metric,unit,samples,median,p95,min,max,stop_reason");
            WriteSeries(writer, "Frame Time", "ms", frameMilliseconds.Select(v => (long)Math.Round(v * 1_000_000.0)).ToList(), reason, convertNanoseconds: true);
            WriteSeries(writer, "Profiler Total Allocated Memory", "bytes", allocatedBytes, reason, convertNanoseconds: false);
            foreach (CounterSeries counter in counters)
                WriteSeries(writer, $"{counter.category}/{counter.name}", counter.unit, counter.values, reason, convertNanoseconds: false);
        }

        Debug.Log($"[Runtime Profiler] Saved {frameMilliseconds.Count} post-warmup frame samples and {counters.Count} counter series for {capturedScene} to {reportPath}. Measurements include Editor Play Mode overhead; compare only captures made with the same Game View size and settings.");
        DisposeCounters();
    }

    private static void WriteSeries(StreamWriter writer, string metric, string unit, List<long> values,
        string reason, bool convertNanoseconds)
    {
        if (values == null || values.Count == 0) return;
        if (values.All(value => value == 0))
        {
            Debug.LogWarning($"[Runtime Profiler] Skipped '{metric}' because the current Editor/device configuration returned only zero samples.");
            return;
        }
        List<long> sorted = values.OrderBy(value => value).ToList();
        long median = sorted[(sorted.Count - 1) / 2];
        long p95 = sorted[Math.Min(sorted.Count - 1, (int)Math.Ceiling(sorted.Count * 0.95) - 1)];
        double scale = convertNanoseconds ? 1_000_000.0 : 1.0;
        string timestamp = captureTimestampUtc.ToString("O", CultureInfo.InvariantCulture);
        writer.WriteLine(string.Join(",", Csv(timestamp), Csv(capturedScene), Csv($"{capturedWidth}x{capturedHeight}"),
            Csv("Unity Editor Play Mode"), Csv(metric), Csv(unit), values.Count.ToString(CultureInfo.InvariantCulture),
            (median / scale).ToString("F3", CultureInfo.InvariantCulture),
            (p95 / scale).ToString("F3", CultureInfo.InvariantCulture),
            (sorted[0] / scale).ToString("F3", CultureInfo.InvariantCulture),
            (sorted[sorted.Count - 1] / scale).ToString("F3", CultureInfo.InvariantCulture), Csv(reason)));
    }

    private static string Csv(string value) => "\"" + (value ?? string.Empty).Replace("\"", "\"\"") + "\"";

    private static void DisposeCounters()
    {
        foreach (CounterSeries counter in counters)
            if (counter.recorder.Valid) counter.recorder.Dispose();
        counters.Clear();
    }
}
