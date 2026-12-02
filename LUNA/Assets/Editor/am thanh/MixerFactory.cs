using System;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.Audio;
namespace AutoAudioMixer {
internal static class MixerFactory {
 const BindingFlags F=BindingFlags.Public|BindingFlags.NonPublic|BindingFlags.Instance|BindingFlags.Static;
 static object Call(object o,string n,params object[] a){var t=o as Type??o.GetType();var m=t.GetMethods(F).FirstOrDefault(x=>x.Name==n&&x.GetParameters().Length==a.Length&&x.GetParameters().Select((p,i)=>a[i]==null||p.ParameterType.IsInstanceOfType(a[i])).All(v=>v));if(m==null)throw new MissingMethodException(t.FullName,n);return m.Invoke(o is Type?null:o,a);}
 static object Get(object o,string n)=>o.GetType().GetProperty(n,F)?.GetValue(o)??throw new MissingMemberException(n);
 static void Expose(AudioMixer mixer,object group,string channel){
  var guid=Call(group,"GetGUIDForVolume"); var prop=mixer.GetType().GetProperty("exposedParameters",F);
  if(prop==null||!prop.CanWrite)throw new MissingMemberException("exposedParameters setter");
  var old=(Array)prop.GetValue(mixer); var type=prop.PropertyType.GetElementType();
  if(type==null)throw new InvalidOperationException("Unexpected exposed parameter type");
  var gf=type.GetField("guid",F);var nf=type.GetField("name",F);
  if(gf==null||nf==null)throw new MissingMemberException("Exposed parameter fields");
  int index=-1;string name=channel+"Volume";
  for(int i=0;i<old.Length;i++){var p=old.GetValue(i);if(Equals(gf.GetValue(p),guid))index=i;else if(Equals(nf.GetValue(p),name))throw new InvalidOperationException("Parameter name already used: "+name);}
  if(index>=0&&Equals(nf.GetValue(old.GetValue(index)),name))return;
  var next=Array.CreateInstance(type,old.Length+(index<0?1:0));Array.Copy(old,next,old.Length);
  if(index<0)index=old.Length;
  var entry=Activator.CreateInstance(type,true);gf.SetValue(entry,guid);nf.SetValue(entry,name);next.SetValue(entry,index);prop.SetValue(mixer,next);
 }
 static void Attach(AudioMixer mixer, object parent, object child){
  var p=parent.GetType().GetProperty("children",F);
  if(p==null || !p.CanWrite || !p.PropertyType.IsArray)
   throw new InvalidOperationException("Mixer group children API unavailable. Create missing groups manually in Audio Mixer window.");
  var old=(Array)p.GetValue(parent) ?? Array.CreateInstance(p.PropertyType.GetElementType(),0);
  if(old.Cast<object>().Any(x=>Equals(x,child)))return;
  var next=Array.CreateInstance(p.PropertyType.GetElementType(),old.Length+1);
  Array.Copy(old,next,old.Length);next.SetValue(child,old.Length);
  var obj=(UnityEngine.Object)child;
  if(!EditorUtility.IsPersistent(obj))AssetDatabase.AddObjectToAsset(obj,mixer);
  Undo.RecordObject((UnityEngine.Object)parent,"Attach mixer group");
  p.SetValue(parent,next);
  EditorUtility.SetDirty((UnityEngine.Object)parent);
  EditorUtility.SetDirty(obj);
 }
 public static AudioMixer Create(string path){
  var folder=System.IO.Path.GetDirectoryName(path).Replace('\\','/');var parts=folder.Split('/');string current=parts[0];
  for(int i=1;i<parts.Length;i++){string next=current+"/"+parts[i];if(!AssetDatabase.IsValidFolder(next)){if(string.IsNullOrEmpty(AssetDatabase.CreateFolder(current,parts[i])))throw new InvalidOperationException("Cannot create "+next);}current=next;}
  var t=AppDomain.CurrentDomain.GetAssemblies().Select(a=>a.GetType("UnityEditor.Audio.AudioMixerController")).FirstOrDefault(x=>x!=null)??throw new Exception("Mixer editor API unavailable");
  var mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);bool fresh=!mixer;
  if(fresh){Call(t,"CreateMixerControllerAtPath",path);mixer=AssetDatabase.LoadAssetAtPath<AudioMixer>(path);}if(!mixer)throw new Exception("Mixer creation failed");
  var master=Get(mixer,"masterGroup");
  foreach(var channel in AutoAudioSettings.Channels){var group=channel=="Master"?master:mixer.FindMatchingGroups(channel).FirstOrDefault(g=>g.name==channel);if(group==null){var candidates=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AudioMixerGroup>().Where(g=>g.name==channel).ToArray();
   if(candidates.Length>1)throw new InvalidOperationException("Duplicate detached groups: "+channel+". Use a fresh mixer or inspect existing groups.");
   group=candidates.Length==1?(object)candidates[0]:Call(mixer,"CreateNewGroup",channel,false);
   Attach(mixer,master,group);}try{Expose(mixer,group,channel);}catch(Exception e){Debug.LogWarning("Auto Audio Mixer: expose "+channel+" volume manually as "+channel+"Volume. "+e.GetBaseException().Message);}}
  EditorUtility.SetDirty(mixer);AssetDatabase.SaveAssets();
  foreach(var channel in AutoAudioSettings.Channels){
   if(!mixer.FindMatchingGroups(channel).Any(g=>g.name==channel))throw new InvalidOperationException("Missing mixer group: "+channel+". Do not apply routing yet.");
   if(!mixer.GetFloat(channel+"Volume",out _))Debug.LogWarning("Auto Audio Mixer: missing exposed parameter "+channel+"Volume. Expose it manually in Audio Mixer.");
  }
  return mixer;
 }
}}
