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
- The sound is authored to match the slash animation duration. Other card assets remain unassigned unless a matching licensed clip is found.
