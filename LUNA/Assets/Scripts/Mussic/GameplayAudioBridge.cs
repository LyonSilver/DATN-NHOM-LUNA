using System;
using UnityEngine;
using UnityEngine.UI;
namespace AutoAudioMixer {
[DisallowMultipleComponent] public class GameplayAudioBridge:MonoBehaviour {
 public enum Signal {Card,Skill,Attack,Damage,Boss,Victory,Defeat,Click}
 [Serializable] public class Binding {public Signal signal;public AudioClip clip;public bool duck;public float duckSeconds=0.5f;}
 public AudioEffects effects; public Binding[] bindings; public bool autoButtonClick; public Signal buttonSignal=Signal.Click; Button button;
 void OnEnable(){if(autoButtonClick){button=GetComponent<Button>();if(button)button.onClick.AddListener(OnButton);}}
 void OnDisable(){if(button)button.onClick.RemoveListener(OnButton);button=null;}
 void OnButton()=>Emit(buttonSignal);
 public void Emit(Signal signal){if(!effects||bindings==null)return;foreach(var b in bindings){if(b==null||b.signal!=signal||!b.clip)continue;effects.Play(b.clip);if(b.duck)effects.Duck(b.duckSeconds);}}
 public void Card()=>Emit(Signal.Card);public void Skill()=>Emit(Signal.Skill);public void Attack()=>Emit(Signal.Attack);public void Damage()=>Emit(Signal.Damage);public void Boss()=>Emit(Signal.Boss);public void Victory()=>Emit(Signal.Victory);public void Defeat()=>Emit(Signal.Defeat);public void Click()=>Emit(Signal.Click);
}}
