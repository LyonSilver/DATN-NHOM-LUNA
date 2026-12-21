# LUNA — implementation and release QA report

- Date: 2026-12-21
- Unity: 6000.3.18f1
- Branch at start of this QA pass: `Nguyen_Glitch`

## Result summary

The project builds and opens in a Windows Development Player. The main menu and Local Profile panel render at 16:9, and the Play button opens the profile UI. The fresh QA player then crashes when the confirmed Exit Game action closes the process. This reproduces with Direct3D 12 and Direct3D 11, so the current project is **not release ready**.

The Unity `Validate Playable Build` check passed. The fresh QA output folder `Builds/Windows-QA/20261221-073043-284` is 871,836,416 bytes across 350 files; `LUNA.exe` itself is 667,136 bytes. It is a Development build, not a release build. A follow-up build that deferred quit by one frame still crashed; that ineffective workaround was reverted. Do not use `20261221-074216-782` as a candidate build.

## Release QA matrix

| Area | Status | Evidence and remaining work |
| --- | --- | --- |
| Enemy, mini-boss and boss skills | **Partial** | Audited attack/skill dispatch, intents, hit loops, CC application and visible telegraphs. Fixed Dragon and Medusa Animator controller references. Common status and enemy-action paths were covered by the existing isolated campaign and six-arena Pause QA. A full live test of every authored skill, hit sequence, animation state and summon interaction was not completed. |
| Responsive UI | **Partial** | All six battle pause screens passed the existing 1280×720 Play Mode QA. At 1024×768, Quests, Wallet, Gacha and Wardrobe were inspected in Play Mode; tabs, wallet mode, reward/card selection and primary content stayed visible and mouse-operable. At 1920×1080, the player menu/profile and representative editor scenes were checked. A full every-scene × every-locale sweep, ultrawide and narrow portrait layouts remain untested. |
| Audio and display | **Partial** | Existing Music/SFX bridge, Master/Music/SFX controls, settings persistence, Shop/Gacha cues, and battle audio bindings were checked in prior QA and build validation. No AudioMixer was introduced. Sound cues and tracks were not directly auditioned in this pass; standalone resolution switching was not exhaustively retested. |
| Runtime allocations and performance | **Blocked** | Prior Editor captures report 10.62–11.80 KB/frame median GC allocation across LV1–LV3/ICE1–ICE3; frame median was 6.82–6.94 ms and p95 7.39–9.29 ms. GPU frame time was unavailable in this DX12 Editor setup. No C# method-level allocation stack was captured. The source contains no method/class named `UpdateScene`; the earlier `UpdateScene` label is a profiler sample. No allocation code was changed from guesswork. |
| Gacha, Inventory and economy | **Partial** | 200,000 deterministic samples of the production Gacha roller passed the configured distribution (details below), without spending currency or touching a save. Local account/save flows and wallet/quest rewards were already covered by isolated QA. Inventory has element filtering and Show All, but no sorting control or sort API was found. Real-money purchase, remote account sync and cross-device sync require a backend and were not tested or simulated. |
| Project and release audit | **Failed** | Build settings, stage mapping, official card catalog, reachable prefab scripts and configured battle/Gacha audio references passed the Unity validator. Asset dependency report is refreshed. The standalone Exit Game crash is a release blocker. Exhaustive missing non-script references and every Animator transition across every unreferenced asset were not verified. |

## Enemy and boss skill review

- `EnemyIntentManager` prepares one intent before the player action window and consumes it once. The battle action path clears the selected skill and uses an `isAttacking` coroutine guard, preventing the normal flow from resolving the same attack repeatedly.
- `EnemyAttackBase` resolves the authored hit count and interval in one coroutine. Poison/freeze riders are applied only on the first hit in the loop. Arrow Rain, Critical Strike and Freeze Breath have their own active guards and stop their routines when disabled.
- Enemy skill effects are currently scheduled by coroutines after the Animator trigger. The enemy animation clips scanned in this project do not contain Animation Events; damage timing is therefore not synchronized to a clip event. Existing telegraphs are prepared before execution.
- `ChaosEnti` support behavior was reviewed: Florence receives the authored support animation, a shield, and the support damage bonus; the support is dismissed when the boss dies. No separate enemy summon-skill component was found. A complete live test of every summon/support edge case remains open.
- Player Stun/Freeze skip behavior, Stun Cleanse, immunity and common status effects are covered by the existing isolated campaign QA. This pass did not retune gameplay values.
- Dragon and Medusa prefabs pointed at the wrong Animator controller GUIDs. Their references now match `Dragon.controller` and `Medusa.controller`. Unity build validation passed after the correction.

## Gacha distribution sample

The Editor QA menu calls the production `RollStandardLevel` method for 200,000 pulls with seed `20261220`. It saves/restores Unity's random state and does not spend currency or edit a player save.

| Result | Configured | Sampled | Count | Result |
| --- | ---: | ---: | ---: | --- |
| Level 1 | 36.538% | 36.735% | 73,470 | Pass |
| Level 2 | 29.231% | 29.034% | 58,068 | Pass |
| Level 3 | 18.269% | 18.121% | 36,241 | Pass |
| Level 4 | 10.962% | 11.052% | 22,103 | Pass |
| Metal | 5.000% | 5.059% | 10,118 | Pass |

No Gacha odds or prices were changed. Existing currency and player data remain local to this build; there is no service in this project that synchronizes accounts across devices.

## Audio and display notes

- The existing `FantasyAudioChannelSource` bridge applies Music/SFX routing. Settings persist Master, Music, SFX and Display values through the existing settings manager.
- Existing QA verified Settings save/reset, live SFX preview, Shop interaction cues and Gacha summon/reveal routing. The playable-build validator checks authored battle audio and Gacha bindings.
- Direct subjective audition of the following remains **Not Tested**: menu music, shop cues, Gacha summon/reveal, each battle loop and enemy/card SFX. The current environment did not provide a usable audio audition result.
- The player attempted connections to Unity Cloud endpoints and logged Curl error 7 in this environment. No game backend, real payment flow or remote profile sync was exercised.

## Performance evidence and limits

`ProfilerAudits/campaign-editor-baseline-2026-12-18.md` remains the comparable evidence. Its six battle captures were Editor Play Mode only at 1920×1080. The GPU frame-time recorder returned zero samples. Those figures are not Development Player or target-device benchmarks.

The profiling tools available in the project provide frame/counter aggregates, but this pass did not obtain a clean allocation call stack for the profiler's `UpdateScene` sample. The method-level cause is **Blocked / Not Identified**. No CPU/GPU optimization claim is made. A clean Profiler CPU Hierarchy capture with GC.Alloc call stacks is required before changing hot-path code.

## Project audit

`PROJECT_OPTIMIZATION_AUDIT.md` was regenerated by Unity on 2026-12-21:

- 21 enabled Build Settings scenes (22 entries total; the hero-selection scene remains intentionally disabled).
- 828 unique serialized build-scene dependencies, 262.95 MiB raw dependency size and 19.53 MiB under `Assets/Resources`. These are source sizes, not build-size measurements.
- No exact large video/image duplicate groups were found.
- Large assets without serialized scene references remain in place because static dependency analysis cannot rule out string/reflection/runtime loading.
- `Validate Playable Build` passed scene paths, stages and the official card catalog, and its reachable-scene/prefab script/audio checks reported no configuration error.
- No broad asset deletion was performed. A complete scan for every missing non-script object reference, including assets outside the reachable build graph, remains **Not Tested**.

## Required follow-up before release

1. Reproduce and diagnose the standalone Exit Game crash from a native dump with symbols. Windows Error Reporting recorded `UnityPlayer.dll` access violation `0xc0000005` and callback exception `0xc000041d` at offset `0x0000000000c2e1a9`. The same offset appeared with Direct3D 12 and Direct3D 11. A one-frame deferred quit did not resolve it and was reverted.
2. Complete an all-scene EN/VI responsive sweep, including narrow/ultrawide cases and tooltip/long-copy checks.
3. Capture method-level GC.Alloc stacks in a clean battle Profiler session; then optimize only the measured method and record a comparable before/after sample.
4. Add Inventory sorting if it is part of the intended player experience; currently only filter/Show All behavior exists.
5. Directly audition all listed audio cues/tracks and test actual standalone display changes.
6. Obtain backend/payment requirements before claiming real Gem purchases or cross-device profile synchronization.

## Commit grouping

- `qa: verify enemy and boss skills` — Animator reference fixes and enemy QA evidence.
- `ui: improve responsive layouts` — editable scene hierarchies, serialized controller bindings, EventSystem/input fixes and sampled layout evidence.
- `audio: improve audio and display settings` — QA record only; existing bridge/settings passed, no AudioMixer or replacement system was added.
- `perf: optimize runtime allocations` — profiler evidence only; method attribution is blocked and no unverified runtime code change was made.
- `qa: verify gacha inventory and economy` — production-roller distribution test; no odds/prices changed.
- `release: complete project audit and qa report` — this report, refreshed asset audit and progress records.
