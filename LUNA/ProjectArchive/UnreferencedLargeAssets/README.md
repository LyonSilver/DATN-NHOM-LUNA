# Archived unreferenced large Unity assets

These files were moved out of `Assets/` after a GUID reference scan found no serialized references. The project script scan found no Addressables loader, runtime AssetBundle loader, or path-based asset loader for these files; its only `Resources.Load` calls target the two ScriptableObjects retained under `Assets/Resources/`. They are retained with their original `.meta` files and relative paths. This reduces Unity import/index work; it does not reduce runtime or build size because the files were not referenced by enabled build scenes.

To restore a file, move it from this folder back under `Assets/` using the matching relative path below, including its `.meta` sidecar.

| Original path under `Assets/` | Bytes |
| --- | ---: |
| `AssetGame/UI/UI (Minh)/Button/Gemini_Generated_Image_16dqdk16dqdk16dq.png` | 7846664 |
| `AssetGame/VFX Free Pack/Effect_Explosion/60fps/Spritesheets/Effect_Explosion_1_517x517.png` | 5862662 |
| `AssetGame/Sprites/UIReward/result.png` | 5599758 |
| `VFX/Pipoya VFX TimeMagic/Pipoya VFX TimeMagic/480x480/pipo-btleffect213_480.png` | 5399876 |
| `VFX/Pipoya VFX TimeMagic/Pipoya VFX TimeMagic/480x480/pipo-btleffect212_480.png` | 5316027 |
| `AssetGame/VFX Free Pack/Effect_PowerChords/60fps/Spritesheets/Effect_PowerChords_1_517x353.png` | 4425219 |
