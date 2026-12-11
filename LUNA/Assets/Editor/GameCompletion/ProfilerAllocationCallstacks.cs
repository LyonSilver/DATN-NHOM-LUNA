#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.Profiling;

/// <summary>Enables managed allocation call stacks for short, targeted Profiler captures.</summary>
internal static class ProfilerAllocationCallstacks
{
    private const string MenuPath = "Chaos Card/Game Completion/Optimization/Toggle GC Allocation Call Stacks";

    [InitializeOnLoadMethod]
    private static void DisableCaptureAfterAssemblyReload()
    {
        if (!Profiler.enableAllocationCallstacks)
            return;

        Profiler.enableAllocationCallstacks = false;
        Debug.Log("[Profiler] GC allocation call stacks disabled after assembly reload.");
    }

    [MenuItem(MenuPath)]
    private static void Toggle()
    {
        Profiler.enableAllocationCallstacks = !Profiler.enableAllocationCallstacks;
        Menu.SetChecked(MenuPath, Profiler.enableAllocationCallstacks);
        Debug.Log($"[Profiler] GC allocation call stacks {(Profiler.enableAllocationCallstacks ? "enabled" : "disabled")}. Keep this enabled only for short diagnostic captures.");
    }

    [MenuItem(MenuPath, true)]
    private static bool ValidateToggle()
    {
        Menu.SetChecked(MenuPath, Profiler.enableAllocationCallstacks);
        return true;
    }
}
#endif
