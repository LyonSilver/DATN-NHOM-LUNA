using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

/// <summary>
/// Builds the Dragon skin's sprite clips and compatible player override controller
/// from the licensed sprite sheets already included in the project.
/// </summary>
public static class DragonSkinAssetGenerator
{
    private const string Source = "Assets/AssetGame/Sprites/Character/Dragon 2D Pixel Art v1.2/Dragon 2D Pixel Art v1.2/Sprites/with_outline";
    private const string Output = "Assets/Resources/Dragon";
    private const string ControllerPath = "Assets/Resources/Dragon.overrideController";
    private const string BaseControllerPath = "Assets/AssetGame/Sprites/Character/Animation/Player/MainCharacter/MainCharacter.controller";
    private const string BaseClips = "Assets/AssetGame/Sprites/Character/Animation/Player/MainCharacter";

    [MenuItem("Chaos Card/Game Completion/Generate Frost Dragon Skin Assets")]
    public static void Generate()
    {
        if (AssetDatabase.LoadAssetAtPath<UnityEngine.Object>(ControllerPath) != null)
        {
            Debug.Log("Frost Dragon skin assets already exist; generation skipped to preserve them.");
            return;
        }

        Directory.CreateDirectory(Output);
        AnimationClip idle = CreateClip("Dragon_Idle", "IDLE.png", true, 10f);
        AnimationClip attack = CreateClip("Dragon_Attack", "ATTACK 1.png", false, 14f);
        AnimationClip skill = CreateClip("Dragon_Skill", "ATTACK 2.png", false, 14f);
        AnimationClip hurt = CreateClip("Dragon_Hurt", "HURT.png", false, 12f);
        AnimationClip death = CreateClip("Dragon_Death", "DEATH.png", false, 10f);

        var baseController = AssetDatabase.LoadAssetAtPath<AnimatorController>(BaseControllerPath);
        if (baseController == null)
            throw new InvalidOperationException("MainCharacter Animator Controller is missing.");

        var controller = new AnimatorOverrideController(baseController)
        {
            name = "Dragon"
        };
        SetOverride(controller, "Main_Idle", idle);
        SetOverride(controller, "Main_Attack", attack);
        SetOverride(controller, "Main_Skill", skill);
        SetOverride(controller, "Main_Hurt", hurt);
        SetOverride(controller, "Main_Death", death);
        AssetDatabase.CreateAsset(controller, ControllerPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("Generated Frost Dragon idle, attack, skill, hurt and death animations with a compatible player controller.");
    }

    private static AnimationClip CreateClip(string clipName, string textureName, bool loop, float framesPerSecond)
    {
        string texturePath = Source + "/" + textureName;
        var sprites = AssetDatabase.LoadAllAssetsAtPath(texturePath)
            .OfType<Sprite>()
            .OrderBy(sprite => FrameNumber(sprite.name))
            .ToArray();
        if (sprites.Length == 0)
            throw new InvalidOperationException($"No sliced sprites were found in {texturePath}.");

        var clip = new AnimationClip
        {
            name = clipName,
            frameRate = framesPerSecond,
            wrapMode = loop ? WrapMode.Loop : WrapMode.Once
        };
        var keys = new ObjectReferenceKeyframe[sprites.Length];
        for (int i = 0; i < sprites.Length; i++)
        {
            keys[i] = new ObjectReferenceKeyframe
            {
                time = i / framesPerSecond,
                value = sprites[i]
            };
        }

        EditorCurveBinding binding = EditorCurveBinding.PPtrCurve(
            string.Empty, typeof(SpriteRenderer), "m_Sprite");
        AnimationUtility.SetObjectReferenceCurve(clip, binding, keys);
        AnimationClipSettings settings = AnimationUtility.GetAnimationClipSettings(clip);
        settings.loopTime = loop;
        settings.loopBlend = loop;
        AnimationUtility.SetAnimationClipSettings(clip, settings);

        string assetPath = Output + "/" + clipName + ".anim";
        AssetDatabase.CreateAsset(clip, assetPath);
        return clip;
    }

    private static void SetOverride(AnimatorOverrideController controller, string baseClipName, AnimationClip replacement)
    {
        var overrides = new List<KeyValuePair<AnimationClip, AnimationClip>>();
        controller.GetOverrides(overrides);
        for (int i = 0; i < overrides.Count; i++)
        {
            if (overrides[i].Key == null || overrides[i].Key.name != baseClipName)
                continue;
            overrides[i] = new KeyValuePair<AnimationClip, AnimationClip>(overrides[i].Key, replacement);
            controller.ApplyOverrides(overrides);
            return;
        }
        throw new InvalidOperationException($"Base player animation '{baseClipName}' is missing.");
    }

    private static int FrameNumber(string name)
    {
        int underscore = name.LastIndexOf('_');
        return underscore >= 0 && int.TryParse(name.Substring(underscore + 1), out int number)
            ? number
            : int.MaxValue;
    }
}
