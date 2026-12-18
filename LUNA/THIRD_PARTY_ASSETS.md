# Third party asset sources and licenses

This inventory records only assets whose source and license have been verified during the current audit. It is not a complete clearance of all art, audio, fonts, video, or character assets in the project; the remaining project-wide provenance audit is still open.

## Kenney RPG Audio

- Source: [Kenney RPG Audio](https://kenney.nl/assets/rpg-audio)
- Author: Kenney (Kenney Vleugels)
- License: Creative Commons Zero (CC0 1.0). The package permits personal and commercial use; credit is appreciated but not required.
- License copy: `Assets/Resources/Audio/KenneyRpgAudio/License.txt`
- Integrated clips: `bookFlip1.ogg`, `bookFlip2.ogg`, `bookFlip3.ogg`.
- Usage: quiet randomized card-draw feedback through the existing SFX channel in `DeckManager`.
- Not integrated: all other clips in the downloaded package.
- Downloaded archive was under 1 MiB; only the three selected clips and license were copied into the Unity project.
## Existing sword slash effect

- Source: included package in `Assets/VFX/sword-slash-pixel-fx-v1/sword-slash-pixel-fx-v1/` (README credits Skulitom Rivskiy / Pixelbolt).
- License: CC0 1.0; the original `LICENSE.txt` is retained with the effect.
- Integrated clip: `sounds/fx-slash-swing.wav`, assigned to Flame Slash and Duo Slash and played by the active card cinematic through the existing SFX channel.
- The sound is authored to match the slash animation duration. Other official cards use short original, procedurally generated elemental cues under `Assets/Audio/CardCues/`; these WAVs were synthesized in-project and contain no third-party samples.

## PVFX Foundry 1.4 — selected gameplay effects

- Source and version: local package `Assets/AssetGame/453VFX/` (README identifies PVFX Foundry 1.4, 453 effects).
- License scope: the package's `LICENSE.txt` dedicates effect sprite sheets and manifests to CC0 1.0; the bundled MIT notice covers the omitted pixelfx toolkit source. Keep `LICENSE.txt`, `THIRD_PARTY_NOTICES.txt`, and package provenance with the project.
- Integrated prefabs: `Assets/Prefabs/VFXPlayerAndEnemy/453VFX/status/VFX_Status_ShieldedOrbit_Emerald.prefab` (persistent Stone Shield VFX) and `Assets/Prefabs/VFXPlayerAndEnemy/453VFX/nature/VFX_Nature_LotusBloom.prefab` (Minor Heal one-shot). Both reference included sprite sheets; the Lotus Bloom animation runs 1.12 seconds and the shield orbit loops.
- Unity in-game visual QA is pending before considering the effects finished.


## Original procedural card-use cues

- Files: `Assets/Audio/CardCues/FireSpell.wav`, `WaterSpell.wav`, `WoodHeal.wav`, `EarthImpact.wav`, and `MetalSummon.wav`.
- Source: generated specifically for this project from mathematical oscillators and deterministic noise; no sampled source material.
- License/provenance: original project content; no third-party license.
- Usage: assigned by element to official CardData when regenerating the catalog. Fire Flame Slash and Duo Slash retain the existing CC0 sword-swing recording.
- Gacha uses `MetalSummon.wav` on a successful pull and `FireSpell.wav` for each card reveal, routed through the shared SFX channel. Both clips are original generated project content.
- Additional short resources under `Assets/Resources/Audio/Gameplay/` provide heal, status-applied, victory and defeat cues. They are generated in-project from simple tones/noise and contain no third-party samples.

## Kenney Impact Sounds — selected combat feedback

- Source: [Kenney Impact Sounds](https://kenney.nl/assets/impact-sounds)
- Author: Kenney (Kenney Vleugels)
- License: Creative Commons Zero (CC0 1.0); the original package license is included at `Assets/Audio/Gameplay/KenneyImpact/License.txt`.
- Integrated clips: `impactPunch_medium_000.ogg` for normal impact, `impactPunch_heavy_001.ogg` for critical impact, and `impactMetal_heavy_000.ogg` for shield blocks.
- Usage: assigned to the six island battle scenes and Chaos Rift. Enemy attack cue uses the existing project swing clip. The package was downloaded temporarily; only the three selected clips and license were retained in the project.
- Remaining audio work: direct listening/mix review and evaluate routing through a Unity AudioMixer.

## OpenGameArt — selected scene music

All four original OpenGameArt listings identify the tracks as free CC0 1.0; attribution is optional. Source pages and author metadata are retained here and in each Unity AudioImporter `userData` field.

- `Assets/Resources/Audio/SceneMusic/WorldMapAmbient.ogg` — “Biolumina” by Tsorthan Grove, fantasy forest ambience. Source: [OpenGameArt listing](https://opengameart.org/content/biolumina).
- `Assets/Resources/Audio/SceneMusic/BattleTheme.wav` — “Attack!” by onehundredthousand, loopable RPG battle theme. Source: [OpenGameArt listing](https://opengameart.org/content/attack-1).
- `Assets/Resources/Audio/SceneMusic/FrostboundLoop.ogg` — “Through the Snow” by Cleyton Kauffman, seamless winter loop. Source: [OpenGameArt listing](https://opengameart.org/content/snow-theme).
- `Assets/Resources/Audio/SceneMusic/BossBattle.wav` — “Massive Battle” by Eldritch Grim, orchestral battle track. Source: [OpenGameArt listing](https://opengameart.org/content/massive-battle).
- Scene routing: map uses the ambient; LV1–2 use the battle loop; ICE1–2 use the winter loop; LV3, ICE3 and Chaos Rift use the orchestral battle track. The general lobby/menu theme remains the existing project track.
- Unity imports these as streaming audio with Vorbis compression for WAV sources. Only selected tracks were copied from the free packages; the rest of their archives were not added to the project.
