using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;
namespace AutoAudioMixer {
public class SceneMusic : MonoBehaviour {
 [System.Serializable] public class Entry {public string scene; public AudioClip clip;}
 public Entry[] tracks; public AudioMixerGroup output; [Min(0)] public float fadeSeconds=1.5f;
 static SceneMusic instance; AudioSource a,b; Coroutine transition;
 void Awake(){if(instance!=null && instance!=this){Destroy(this);return;} instance=this; DontDestroyOnLoad(gameObject); a=Make();b=Make();SceneManager.activeSceneChanged+=Changed; Changed(default,SceneManager.GetActiveScene());}
 AudioSource Make(){var s=gameObject.AddComponent<AudioSource>();s.playOnAwake=false;s.loop=true;s.spatialBlend=0;s.outputAudioMixerGroup=output;s.volume=0;return s;}
 void Changed(Scene oldScene,Scene next){if(tracks==null)return; foreach(var t in tracks) if(t!=null && t.scene==next.name){Play(t.clip);return;}}
 public void Play(AudioClip clip){if(clip==null || a==null)return; if(transition!=null)StopCoroutine(transition); if(b.clip==clip && b.isPlaying){var temp=a;a=b;b=temp;} if(a.clip==clip && a.isPlaying){transition=StartCoroutine(Fade(a,b));return;} if(b.volume>a.volume){var temp=a;a=b;b=temp;} b.Stop();b.clip=clip;b.volume=0;b.Play();transition=StartCoroutine(Fade(b,a));}
 IEnumerator Fade(AudioSource up,AudioSource down){float u=up.volume,d=down.volume,t=0;while(t<fadeSeconds){t+=Time.unscaledDeltaTime;float k=Mathf.Clamp01(t/Mathf.Max(.001f,fadeSeconds));up.volume=Mathf.Lerp(u,1,k);down.volume=Mathf.Lerp(d,0,k);yield return null;}up.volume=1;down.volume=0;down.Stop();transition=null;}
 void OnDestroy(){if(instance==this){SceneManager.activeSceneChanged-=Changed;instance=null;}}
}}
