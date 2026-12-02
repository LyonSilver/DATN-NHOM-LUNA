using UnityEngine;
using UnityEngine.Audio;
namespace AutoAudioMixer {
public class AutoAudioSettings : MonoBehaviour {
 public AudioMixer mixer;
 public static readonly string[] Channels = {"Master","BGM","SFX","UI","Voice","Ambient"};
 void Start(){foreach(var c in Channels) SetVolume(c,PlayerPrefs.GetFloat("AAM."+c,1f));}
 public void SetVolume(string channel,float value){value=Mathf.Clamp01(value); if(mixer!=null && mixer.SetFloat(channel+"Volume",value<=0.0001f?-80f:20f*Mathf.Log10(value))) PlayerPrefs.SetFloat("AAM."+channel,value);}
 public void Master(float v)=>SetVolume("Master",v); public void BGM(float v)=>SetVolume("BGM",v); public void SFX(float v)=>SetVolume("SFX",v); public void UI(float v)=>SetVolume("UI",v); public void Voice(float v)=>SetVolume("Voice",v); public void Ambient(float v)=>SetVolume("Ambient",v);
 public void Save()=>PlayerPrefs.Save(); void OnApplicationPause(bool paused){if(paused) Save();} void OnApplicationQuit()=>Save();
}}
