# LUNA — Asset license inventory (local evidence)

Reviewed 2026-12-18 from license/readme files present under `Assets`. This is a provenance inventory, not legal advice or a complete chain-of-title clearance. A bundled license only establishes the terms stated in that file; it does not prove where a copy came from, whether a purchase/attribution condition was satisfied, or that every imported file belongs to that package.

## Local evidence found

| Asset/package | Evidence in project | Terms stated by local evidence | Status / action |
|---|---|---|---|
| Kenney Impact Sounds; Kenney RPG Audio | `Assets/Audio/Gameplay/KenneyImpact/License.txt`; `Assets/Resources/Audio/KenneyRpgAudio/License.txt` | CC0; commercial use permitted; credit optional | Terms documented locally. Preserve notices in source/archive. |
| Sword Slash Pixel FX v1 | package `README.txt`, `LICENSE.txt` | README states CC0 and commercial use | Terms documented locally. |
| Buff FX Free | `Assets/AssetGame/buff-fx-free/LICENSE.txt` | CC BY 4.0; commercial use permitted with the specified credit | Add `Buff FX Free by heyheythere - https://heyheythere.itch.io/buff-fx-free - CC BY 4.0` to game credits if included in a release. Verify runtime use before release. |
| PVFX Foundry 1.4 (`Assets/AssetGame/453VFX`) | `LICENSE.txt`, `THIRD_PARTY_NOTICES.txt`, `README.md` | CC0 scope is explicitly limited to listed shipped effects/metadata/docs; notice includes MIT terms for a cited toolkit | Retain both license and third-party notices with project/release source. Do not infer that excluded software/source/marks are included. Verify exact shipped files are inside the stated scope. |
| Gilded Fantasy UI Kit Lite | package `LICENSE.txt` and `README.md` | Commercial game use and modification allowed; standalone redistribution/resale prohibited; credit optional | Terms documented locally. Keep artwork integrated in the game. |
| Character art (Warrior, Pyromancer, Medusa, Dragon) | each pack's `License.txt` | Local texts allow commercial projects; prohibit standalone asset resale/redistribution; credit optional | Evidence is present. Verify source/download records and which sprites are actually shipped before release. |
| Frostwindz Warlock / Frost Knight VFX | each pack includes `Frostwindz Asset License Agreement.docx` | Text permits commercial use and modification, prohibits standalone redistribution/resale and AI training; attribution optional | Agreement is present. Verify the exact included pack/version and acquisition record. |
| VFX skill pack | `Assets/VFX/skill/README.txt` | Commercial use permitted; prohibits standalone/asset-pack redistribution; credit appreciated | Keep integrated; verify original source and included files. |
| Elemental Magic VFX Lite | `Assets/VFX/Elemental_Magic_VFX_LITE/Elemental_Magic_VFX_LITE/README.txt` | The README explicitly grants use in commercial and non-commercial games, apps, and videos and permits edits. Credit is appreciated but not required. It prohibits reselling/redistributing the assets as a standalone pack. No separate LICENSE file was found. | Local permission evidence is present; retain the README and do not redistribute the pack separately. Source/download provenance and exact package version still need confirmation. Static GUID scan found the 8 HD `fire_projectile` frames used by `Assets/AssetGame/GeneratedVFX/FireballProjectile/FireballProjectile.anim` and `FireballProjectile.prefab`; this asset is runtime reachable. |
| TMP Example font Pixel Game | `Assets/TextMesh Pro 1/Examples & Extras/Resources/Fonts & Materials/1001fonts-pixel-game-eula.txt` | “Free For Personal Use”; commercial use requires prior written permission | The licensed font file and EULA are in the TMP Examples & Extras subtree. Its font GUID was not referenced by any scanned scene/prefab/asset/material/controller files under Assets; runtime-use conclusion is still not guaranteed by static scan. Keep it out of commercial runtime unless written permission is on file. |
| Roboto Bold (TMP example) | `Assets/TextMesh Pro 1/Examples & Extras/Fonts/Roboto-Bold - License.txt` | Apache License 2.0 is stated | Preserve notice if this bundled font is shipped/used. Exact runtime usage remains to be verified. |
| Chaos Card pixel UI and Arena transparent assets | local README files | README documents asset contents/import guidance and says the Arena source is an image supplied by the user; no separate license grant is stated there | Treat as project/user-provided source pending provenance confirmation; README alone is not a license. |

## Gaps before commercial release

- Audit actual scene/prefab/runtime references and the final player build's included assets; this inventory is based on local evidence and static path discovery.
- Find license/source records for every image, character, music/audio, video, font, and VFX package that lacks an explicit local grant, especially user-provided artwork. Elemental Magic VFX Lite has a commercial-use grant in its bundled README; its original download provenance/version still needs confirmation.
- Confirm attribution requirements are met in an in-game Credits screen or shipped notices where required (notably Buff FX Free if used).
- Remove or replace any personal-use-only asset if it is found in runtime content and written commercial permission is unavailable.
- Confirm the specific downloaded version matches the bundled agreement. Do not redistribute source assets as a standalone pack.
- PVFX Foundry README identifies version 1.4 while its bundled `THIRD_PARTY_NOTICES.txt` header identifies 1.0.0; confirm the notice is valid for the included release and correct/retain versioned notices before shipping.

## Scope and limitations

The scan found local license/notice/readme files in Assets but did not validate a purchase receipt, original download URL, copyright ownership, cloud service terms, or every asset's runtime reachability. No external asset terms were assumed. This file records the evidence and unresolved checks for later release QA.
