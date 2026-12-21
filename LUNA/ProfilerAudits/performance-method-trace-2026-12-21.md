# Runtime allocation method trace — 2026-12-21

## Findings

- No C# type or method named `UpdateScene` exists under `Assets/Scripts`; `UpdateScene` is a profiler sample label.
- The latest comparable baseline is `campaign-editor-baseline-2026-12-18.md`: 300 post-warmup Editor Play Mode samples per battle scene at 1920×1080, with 10.62–11.80 KB/frame median GC allocation. Frame median was 6.82–6.94 ms and p95 7.39–9.29 ms.
- The GPU frame-time recorder returned zero on this DX12/Editor configuration.
- Available in-project capture code records aggregate frame and memory counters. This pass did not capture a clean method-level GC.Alloc call stack for `UpdateScene`.

## Status

Method attribution is **Blocked / Not Identified**. No runtime allocation code was changed by guesswork, and there is no before/after optimization result. Next step is a clean Profiler CPU Hierarchy capture with GC.Alloc call stacks enabled, then a same-scene/same-size comparison before and after a change to the measured method.
