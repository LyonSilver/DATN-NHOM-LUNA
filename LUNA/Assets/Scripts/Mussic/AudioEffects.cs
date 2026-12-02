using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Audio;
namespace AutoAudioMixer {
public class AudioEffects:MonoBehaviour {
 public AudioMixerGroup output; public AudioMixer mixer; [Range(1,64)] public int maxVoices=16; public bool ducking=true; [Range(-40,0)] public float duckDb=-12; public float releaseSeconds=.4f;
 readonly List<AudioSource> pool=new(); Coroutine duck; float original; bool captured;
 public void Play(AudioClip clip){PlayAt(clip,transform.position,0);}
 public void PlayAt(AudioClip clip,Vector3 position,float spatialBlend=0){if(!clip)return;var s=pool.Find(x=>!x.isPlaying);if(!s){if(pool.Count>=maxVoices)return;var go=new GameObject("Pooled Audio");go.transform.SetParent(transform);s=go.AddComponent<AudioSource>();s.playOnAwake=false;pool.Add(s);}s.transform.position=position;s.outputAudioMixerGroup=output;s.spatialBlend=Mathf.Clamp01(spatialBlend);s.clip=clip;s.Play();}
 public void Duck(float seconds){if(!ducking||!mixer)return;if(duck!=null)StopCoroutine(duck);if(!captured){if(!mixer.GetFloat("BGMVolume",out original))return;captured=true;}duck=StartCoroutine(DuckRoutine(Mathf.Max(0,seconds)));}
 IEnumerator DuckRoutine(float seconds){mixer.SetFloat("BGMVolume",Mathf.Max(-80,original+duckDb));yield return new WaitForSecondsRealtime(seconds);float start; mixer.GetFloat("BGMVolume",out start);for(float t=0;t<releaseSeconds;t+=Time.unscaledDeltaTime){mixer.SetFloat("BGMVolume",Mathf.Lerp(start,original,t/releaseSeconds));yield return null;}Restore();}
 void Restore(){if(captured&&mixer)mixer.SetFloat("BGMVolume",original);captured=false;duck=null;}
 void OnDisable(){if(duck!=null)StopCoroutine(duck);Restore();foreach(var s in pool)if(s)s.Stop();}
}}
