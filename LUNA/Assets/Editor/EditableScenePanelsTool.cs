using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

/// <summary>
/// Materializes the custom runtime-authored menus into ordinary scene hierarchy
/// so their RectTransforms, text, sprites, and controls can be tuned in Unity.
/// Dynamic quest, wallet-offer, and card data is still populated by its controller.
/// </summary>
internal static class EditableScenePanelsTool
{
    private static readonly string[] ScenePaths =
    {
        "Assets/Scenes/Gacha.unity",
        "Assets/Scenes/Quests.unity",
        "Assets/Scenes/Wallet.unity",
        "Assets/Scenes/Wardrobe.unity"
    };

    [MenuItem("Chaos Card/UI/Materialize Editable Scene Panels")]
    private static void MaterializeEditableScenePanels()
    {
        for (int index = 0; index < SceneManager.sceneCount; index++)
        {
            Scene openScene = SceneManager.GetSceneAt(index);
            if (openScene.isDirty)
            {
                EditorUtility.DisplayDialog("Editable UI Panels",
                    $"Save or discard unsaved edits in {openScene.name} before materializing the UI panels.", "OK");
                return;
            }
        }

        SceneSetup[] originalSetup = EditorSceneManager.GetSceneManagerSetup();
        int created = 0;
        try
        {
            foreach (string path in ScenePaths)
            {
                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                GameObject[] roots = scene.GetRootGameObjects();
                bool materialized = false;

                GachaSceneController gacha = roots
                    .SelectMany(root => root.GetComponentsInChildren<GachaSceneController>(true))
                    .FirstOrDefault();
                if (gacha != null)
                {
                    gacha.CreateEditableLayout();
                    materialized = gacha.transform.Find("Summoning Canvas") != null;
                }

                QuestSceneController quests = roots
                    .SelectMany(root => root.GetComponentsInChildren<QuestSceneController>(true))
                    .FirstOrDefault();
                if (!materialized && quests != null)
                {
                    quests.CreateEditableLayout();
                    materialized = quests.transform.Find("Quest Canvas") != null;
                }

                WalletSceneController wallet = roots
                    .SelectMany(root => root.GetComponentsInChildren<WalletSceneController>(true))
                    .FirstOrDefault();
                if (!materialized && wallet != null)
                {
                    wallet.CreateEditableLayout();
                    materialized = wallet.transform.Find("Wallet Canvas") != null;
                }

                WardrobeSceneController wardrobe = roots
                    .SelectMany(root => root.GetComponentsInChildren<WardrobeSceneController>(true))
                    .FirstOrDefault();
                if (!materialized && wardrobe != null)
                {
                    wardrobe.CreateEditableLayout();
                    materialized = wardrobe.transform.Find("Main Character Profile UI") != null;
                }

                if (!materialized)
                {
                    Debug.LogError($"No editable panel was created in {path}. The scene was left unsaved.");
                    continue;
                }

                int removedEventSystems = RemoveDuplicateEventSystems(scene);

                EditorSceneManager.MarkSceneDirty(scene);
                if (EditorSceneManager.SaveScene(scene, path))
                {
                    created++;
                    Debug.Log($"Materialized editable UI hierarchy in {path}; removed {removedEventSystems} duplicate EventSystem object(s).");
                }
            }
        }
        finally
        {
            EditorSceneManager.RestoreSceneManagerSetup(originalSetup);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"Materialized {created} editable scene panels. Static layout now lives in the scene hierarchy; runtime controllers bind actions and fill dynamic data.");
    }

    private static int RemoveDuplicateEventSystems(Scene scene)
    {
        EventSystem[] systems = scene.GetRootGameObjects()
            .SelectMany(root => root.GetComponentsInChildren<EventSystem>(true))
            .ToArray();
        for (int i = systems.Length - 1; i > 0; i--)
            Undo.DestroyObjectImmediate(systems[i].gameObject);
        return Mathf.Max(0, systems.Length - 1);
    }
}
