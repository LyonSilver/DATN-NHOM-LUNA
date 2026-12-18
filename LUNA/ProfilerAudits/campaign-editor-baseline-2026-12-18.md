# Campaign Play Mode baseline — Unity Editor

Captured in Unity 6.3 Editor Play Mode on 2026-12-18. Each scene was warmed for 30 frames and sampled for 300 frames at Game View 1920×1080 with the same editor layout/settings. Captures were made after combat initialization, with player hand and enemies/boss present where that scene spawns one. CSV source: `playmode-profiler.csv`.

| Scene | Samples | Frame median / p95 (ms) | GC allocated median (KB/frame) | Gfx used (MiB) | Texture memory (MiB) |
|---|---:|---:|---:|---:|---:|
| LV1 | 300 | 6.940 / 9.294 | 10.62 | 520.7 | 700.9 |
| LV2 | 300 | 6.941 / 9.080 | 10.62 | 536.3 | 731.3 |
| LV3 | 300 | 6.941 / 9.126 | 10.62 | 536.6 | 732.1 |
| ICE1 | 300 | 6.881 / 8.752 | 11.76 | 465.1 | 575.8 |
| ICE2 | 300 | 6.821 / 7.562 | 11.80 | 463.5 | 575.7 |
| ICE3 | 300 | 6.934 / 7.393 | 11.28 | 478.0 | 599.7 |

## Interpretation and next checks

- These are Editor Play Mode measurements, not standalone Player performance. The GPU frame-time recorder returned only zeros in the current DX12/Editor configuration; no GPU timing conclusion is available.
- Idle frame medians and p95s do not identify an obvious CPU bottleneck on this workstation, but do not cover prolonged combat, all VFX simultaneously, low-end hardware, or loading spikes.
- The GC Allocated In Frame counter shows a consistent 10.62–11.80 KB/frame median across all six scenes. Find the managed allocation call stacks in Unity Profiler with call-stack capture enabled; do not attribute the allocations to an individual script based on this counter alone.
- LV2/LV3 show the largest Editor texture memory counters (~731–732 MiB). Confirm texture formats, actual Player memory and GPU/frame-time behavior in a Development Player before changing import quality. Do not interpret these Editor counters as final compressed build size.
- Continue capture with gameplay actions and a Player build when authorized; no executable was built in this profiling pass.
