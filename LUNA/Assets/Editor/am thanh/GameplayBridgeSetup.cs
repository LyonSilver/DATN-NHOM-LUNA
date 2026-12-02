using UnityEditor;
using UnityEngine;
using UnityEngine.UI;
namespace AutoAudioMixer {
internal static class GameplayBridgeSetup {
 [MenuItem("Tools/Auto Audio Mixer - Add Bridge to Selection")] static void Add(){foreach(var go in Selection.gameObjects){if(EditorUtility.IsPersistent(go))continue;var b=go.GetComponent<GameplayAudioBridge>();if(!b)b=Undo.AddComponent<GameplayAudioBridge>(go);Undo.RecordObject(b,"Configure audio bridge");b.autoButtonClick=go.GetComponent<Button>()!=null;b.buttonSignal=GameplayAudioBridge.Signal.Click;EditorUtility.SetDirty(b);if(PrefabUtility.IsPartOfPrefabInstance(b))PrefabUtility.RecordPrefabInstancePropertyModifications(b);}}
}}
