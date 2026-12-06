using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace ChaosMiniProfile {
public class ChaosProfile : MonoBehaviour {
 public Image avatar, frame, popupAvatar, popupFrame, expBar;
 public TMP_Text playerName, levelText, expText, details;
 public TMP_InputField nameInput;
 public GameObject popup, infoPage, avatarPage, framePage;
 public Sprite[] avatars, frames;
 public bool rotateFrame=true;
 public string uid="Local", title="New Player";
 public int level=1, exp=0, maxExp=100, matches=0, wins=0;
 public string saveKey="Chaos.Profile.Local";
 string nickname; int ai, fi;
 void Awake(){ nickname=PlayerPrefs.GetString(saveKey+".name","Player"); ai=PlayerPrefs.GetInt(saveKey+".avatar",0); fi=PlayerPrefs.GetInt(saveKey+".frame",0); Refresh(); popup.SetActive(false); }
 void Update(){ if(rotateFrame){ if(frame) frame.rectTransform.Rotate(0,0,18*Time.unscaledDeltaTime); if(popupFrame) popupFrame.rectTransform.Rotate(0,0,18*Time.unscaledDeltaTime); } }
 public void Toggle(){popup.SetActive(!popup.activeSelf); if(popup.activeSelf) ShowInfo();}
 public void Close(){popup.SetActive(false);}
 public void ShowInfo(){Page(infoPage); nameInput.SetTextWithoutNotify(nickname);}
 public void ShowAvatars(){Page(avatarPage);}
 public void ShowFrames(){Page(framePage);}
 void Page(GameObject p){infoPage.SetActive(p==infoPage); avatarPage.SetActive(p==avatarPage); framePage.SetActive(p==framePage);}
 public void Rename(){var n=nameInput.text.Trim(); if(n.Length==0)return; nickname=n; Save();}
 public void SelectAvatar(int i){if(i>=0 && i<avatars.Length){ai=i; Save();}}
 public void SelectFrame(int i){if(i>=0 && i<frames.Length){fi=i; Save();}}
 void Save(){PlayerPrefs.SetString(saveKey+".name",nickname); PlayerPrefs.SetInt(saveKey+".avatar",ai); PlayerPrefs.SetInt(saveKey+".frame",fi); PlayerPrefs.Save(); Refresh();}
 public void ApplyStats(string id,int lv,int xp,int cap,int played,int won,string rank){uid=id;level=Mathf.Max(1,lv);maxExp=Mathf.Max(1,cap);exp=Mathf.Clamp(xp,0,maxExp);matches=Mathf.Max(0,played);wins=Mathf.Clamp(won,0,matches);title=rank;Refresh();}
 public void Refresh(){playerName.text=nickname;levelText.text="Lv. "+level;expText.text=exp+" / "+maxExp+" EXP";expBar.fillAmount=Mathf.Clamp01((float)exp/Mathf.Max(1,maxExp));details.text=$"UID: {uid}\nDanh hieu: {title}\nTran dau: {matches}   |   Thang: {wins}\nTy le thang: {(matches>0?100f*wins/matches:0):0.0}%"; ApplySprite(avatar,popupAvatar,avatars,ai);ApplySprite(frame,popupFrame,frames,fi);}
 void ApplySprite(Image a,Image b,Sprite[] list,int i){if(list==null||list.Length==0)return; var s=list[Mathf.Clamp(i,0,list.Length-1)];a.sprite=s;b.sprite=s;}
}
}
