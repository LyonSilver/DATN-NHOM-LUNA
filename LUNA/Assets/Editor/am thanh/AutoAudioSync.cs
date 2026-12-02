using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
namespace AutoAudioMixer {
[InitializeOnLoad] internal class AutoAudioSync:AssetPostprocessor {
 internal static bool Enabled {get=>EditorPrefs.GetBool("AAM.Sync."+Application.dataPath,false);set=>EditorPrefs.SetBool("AAM.Sync."+Application.dataPath,value);}
 static readonly HashSet<string> pending=new(); static bool busy;
 static AutoAudioSync(){EditorApplication.update+=Tick;EditorSceneManager.sceneSaved+=s=>Queue(s.path);}
 static void Queue(string p){if(Enabled&&!busy&&p.StartsWith("Assets/")&&(p.EndsWith(".unity")||p.EndsWith(".prefab")))pending.Add(p);}
 static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] old){foreach(var p in imported.Concat(moved))Queue(p);}
 internal static void QueueAll(){foreach(var id in AssetDatabase.FindAssets("t:Scene",new[]{"Assets"}).Concat(AssetDatabase.FindAssets("t:Prefab",new[]{"Assets"})))Queue(AssetDatabase.GUIDToAssetPath(id));}
 static void Tick(){if(!Enabled||busy||pending.Count==0||EditorApplication.isPlayingOrWillChangePlaymode||EditorApplication.isCompiling||EditorApplication.isUpdating||PrefabStageUtility.GetCurrentPrefabStage()!=null)return;for(int i=0;i<SceneManager.sceneCount;i++)if(SceneManager.GetSceneAt(i).isDirty)return;var m=AssetDatabase.LoadAssetAtPath<AudioMixer>("Assets/AutoAudioMixer/GameAudio.mixer");if(!m)return;var p=pending.First();pending.Remove(p);busy=true;try{if(p.EndsWith(".unity"))SyncScene(p,m);else SyncPrefab(p,m);}catch(Exception e){Debug.LogException(e);}finally{busy=false;}}
 static bool Route(IEnumerable<GameObject> roots,string p,AudioMixer m){var changes=new List<(AudioSource,AudioMixerGroup)>();foreach(var root in roots)foreach(var s in root.GetComponentsInChildren<AudioSource>(true)){if(s.outputAudioMixerGroup)continue;var c=AutoAudioMixerWindow.Classify(s);if(c==null)continue;var g=m.FindMatchingGroups(c).FirstOrDefault(x=>x.name==c);if(g)changes.Add((s,g));}if(changes.Count==0)return false;AudioBackup.Create(new[]{p});foreach(var pair in changes){Undo.RecordObject(pair.Item1,"Auto audio routing");pair.Item1.outputAudioMixerGroup=pair.Item2;EditorUtility.SetDirty(pair.Item1);if(PrefabUtility.IsPartOfPrefabInstance(pair.Item1))PrefabUtility.RecordPrefabInstancePropertyModifications(pair.Item1);}return true;}
 static void SyncScene(string p,AudioMixer m){if(!AssetDatabase.LoadAssetAtPath<SceneAsset>(p))return;var s=SceneManager.GetSceneByPath(p);bool opened=!s.IsValid()||!s.isLoaded;if(opened)s=EditorSceneManager.OpenScene(p,OpenSceneMode.Additive);try{if(Route(s.GetRootGameObjects(),p,m)){EditorSceneManager.MarkSceneDirty(s);if(!EditorSceneManager.SaveScene(s))throw new Exception("Could not save "+p);}}finally{if(opened&&!s.isDirty)EditorSceneManager.CloseScene(s,true);}}
 static void SyncPrefab(string p,AudioMixer m){var a=AssetDatabase.LoadAssetAtPath<GameObject>(p);if(!a||PrefabUtility.GetPrefabAssetType(a)==PrefabAssetType.Model)return;var root=PrefabUtility.LoadPrefabContents(p);try{if(Route(new[]{root},p,m))PrefabUtility.SaveAsPrefabAsset(root,p);}finally{PrefabUtility.UnloadPrefabContents(root);}}
}}
