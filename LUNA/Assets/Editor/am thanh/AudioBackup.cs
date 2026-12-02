using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
namespace AutoAudioMixer {
internal static class AudioBackup {
 static string Root=>Path.GetFullPath("AudioMixerBackups");
 public static string Create(string[] paths){var dir=Path.Combine(Root,DateTime.UtcNow.ToString("yyyyMMdd-HHmmss-fff"));foreach(var p in paths.Distinct()){if(!File.Exists(p))continue;var dest=Path.Combine(dir,p);Directory.CreateDirectory(Path.GetDirectoryName(dest));File.Copy(p,dest);if(File.Exists(p+".meta"))File.Copy(p+".meta",dest+".meta");}return dir;}
 public static void Restore(){if(!Directory.Exists(Root))return;var dir=EditorUtility.OpenFolderPanel("Select backup",Root,"");if(string.IsNullOrEmpty(dir)||!Directory.Exists(Path.Combine(dir,"Assets")))return;if(!EditorUtility.DisplayDialog("Restore","Overwrite matching project assets with backup?","Restore","Cancel"))return;if(!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())return;var setup=EditorSceneManager.GetSceneManagerSetup();EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);try{foreach(var f in Directory.GetFiles(Path.Combine(dir,"Assets"),"*",SearchOption.AllDirectories)){var p=f.Substring(dir.Length+1);Directory.CreateDirectory(Path.GetDirectoryName(p));File.Copy(f,p,true);}AssetDatabase.Refresh();}finally{EditorSceneManager.RestoreSceneManagerSetup(setup);}}
}}
