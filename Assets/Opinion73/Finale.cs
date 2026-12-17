using System;
using System.Linq;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
namespace RainSevenThree {
 [Serializable] public class TypeSetting {
    public TMP_FontAsset asset;
    public float tracking,leading,scale=1;
    public FontStyles style;
 }
 [Serializable] public class Take73 { public string scene,text,cue; public float zoom=1.03f,seconds=7,fade=1; }
 [Serializable] public class Route73 { public string name; public Take73[] shots; }
 [Serializable] public class Reel73 { public Route73[] routes;public Take73[] earlyJ,earlyR;public string[] credits; }
 [Serializable] public class ArtOverride { public string id;public Texture2D texture; }
 public partial class RainGame {
    public TypeSetting headingType=new TypeSetting(),bodyType=new TypeSetting(),terminalType=new TypeSetting();
    public Texture2D folderIcon,fileIcon;
    public Texture2D[] proofImages=new Texture2D[7];
    public ArtOverride[] shotOverrides=new ArtOverride[0];
    public TextAsset cinemaFile;
    int lastProof;
    string finalTarget;
    void ReportOpening(){
        Begin(night,1);sound.Play(Cue.Crowd);Brief(96,142,928,616);
        T(s.day==7?Skin.plaza:Skin.early,144,185,815,95,49,"E0EBEA").characterSpacing+=12;
        Art(null,-1,144,294,814,1,"B5D4D258");
        T(s.Has("saved")?Skin.savedReport:Skin.openReport,144,318,814,180,25,"E0EBEA").lineSpacing+=21;
        Link(U73("ui113"),144,530,720,()=>Board(false));
        Link(U73("ui114"),144,610,720,Trial);
        next=Trial;back=()=>Board(false);
    }
    void Trial(){
        Begin(night,1);sound.Play(Cue.Crowd);sound.Play(Cue.Finale);Brief(120,95,1360,725);
        back=()=>Board(false);
        T(s.Has("saved")?Skin.rescueHint:Skin.reportHint,194,140,1215,84,35);
        T(U73("ui017")+proof.Count+" / 3",199,225,1140,57,26);
        int n=0;
        for(int k=1;k<=6;k++){
            int i=k;string code="E"+i;if(!s.Has(code))continue;
            var card=s.cards.FirstOrDefault(c=>c.body.StartsWith(code));
            string src=card!=null&&card.source>=0&&card.source<s.sessions.Count?s.sessions[card.source]:Skin.nightSource;
            float x=190+n%2*602,y=295+n/2*93;
            T(src.StartsWith("D")?src:string.Format(Skin.folder,card?.day)+"　"+src,x+78,y+42,500,32,17,"ACC9C4",true);
            Art(null,-1,x,y+75,580,1,"AAD0CF44");Art(proofImages[i],-1,x,y,69,69);
            B((proof.Contains(code)?"●  ":"○  ")+CaseState.Evidence[i],x+74,y,512,()=>{
                Begin(night,1);back=Trial;Brief(230,170,1140,560);
                Art(proofImages[i],-1,1030,217,177,177);
                T(CaseState.Evidence[i],301,217,712,84,40);

                T(U73("ui015")+card?.day+" 天　"+src,301,311,690,62);
                T(bank.details[i],301,390,951,152);
                B(proof.Contains(code)?Skin.detach:Skin.attach,306,582,440,()=>{
                    if(!proof.Remove(code)){if(proof.Count>=3){Toast(U73("ui018"));return;}proof.Add(code);}Trial();
                });B(U73("ui019"),810,582,405,Trial);
            },44,22,3);n++;
        }
        if(n==0)T(L("Res092"),210,377,968,78);
        if(s.Has("saved"))B(U73("ui020"),445,588,720,()=>ConfirmReport("陳柏揚"));
        else {B(U73("ui021"),200,588,360,()=>ConfirmReport("林書遠"));B(U73("ui022"),605,588,360,()=>ConfirmReport("陳柏揚"));B(U73("ui023"),1010,588,360,()=>ConfirmReport("無法結案"));}
        B(U73("ui024"),600,704,400,back);
    }
    void ConfirmReport(string who){
        Begin(night,1);back=Trial;Brief(286,140,1028,620);
        T((who=="無法結案"?"宣布":"指認")+who,392,206,754,77,43);
        T(U73("ui025")+proof.Count+" / 3\n"+string.Join("\n",proof.Select(k=>CaseState.Evidence[k[1]-'0']))+Skin.finalWarning,392,295,797,275,30);
        B(U73("ui026"),374,617,353,Trial);B(U73("ui027"),808,617,355,()=>{finalTarget=who;s.Judge(who,proof);Ending();});
    }
    void Ending(){
        var reel=JsonUtility.FromJson<Reel73>(cinemaFile.text);
        var route=reel.routes.First(r=>r.name==s.end);
        var list=new List<Take73>(s.r==0?reel.earlyR:s.j==0&&finalTarget==null?reel.earlyJ:route.shots);
        var answer=s.history.LastOrDefault(t=>t.Contains("  你｜"));
        if(answer!=null)list.Add(new Take73{scene="desk",text=answer});
        if(s.Has("sin"))list.Add(new Take73{scene="black",text=L("Res099")});
        list.Add(new Take73{scene="black",text="",seconds=2});
        list.Add(new Take73{scene="black",text=L("Res100"),seconds=9});
        void EndTitle(){Begin();transition.alpha=0;sound.Play(Cue.End);T(s.end,114,325,1372,160,79,"E4E5DA",true).characterSpacing+=15;B(U73("ui028"),550,621,500,Menu);back=Menu;}
        int index=0;
        void Advance(){
            if(index>=list.Count){EndTitle();return;}
            var shot=list[index++];
            var replacement=shotOverrides?.FirstOrDefault(p=>p.id==shot.scene)?.texture;
            if(replacement)Begin(replacement);
            else switch(shot.scene){
             case "crowd":Begin(night,1);break;
             case "street":Begin(film,3);break;
             case "car":Begin(film,0);break;
             case "door":Begin(film,2);break;
             case "board":Begin(paper,1);break;
             case "road":Begin(fields,2);break;
             case "desk":Begin(office);break;
             case "lin":case "chen":Begin(office);foreground.gameObject.SetActive(false);expression=0;Portrait(shot.scene=="lin"?3:4,false);break;
             default:Begin();break;
            }
            if(Enum.TryParse<Cue>(shot.cue,out var cue))sound.Play(cue);
            bool dark=shot.scene=="black";
            if(dark){sound.ambient.Stop();sound.music.Stop();}
            if(!dark)Letterbox731();else Art(null,-1,0,0,1600,900,"010506");
            var subtitle=T(shot.text=="$release"?L(s.Has("saved")?"Res093":"Res094"):shot.text,112,dark?270:576,1376,dark?360:297,30,"E4E5DA",true);
            if(subtitleTypeface)subtitle.font=subtitleTypeface;
            subtitle.characterSpacing+=13;subtitle.lineSpacing+=32;
            subtitle.gameObject.AddComponent<UnityEngine.UI.Shadow>().effectDistance=new Vector2(1,-2);
            back=EndTitle;next=Advance;Hit(Art(null,-1,0,0,1600,900,"00000000"),Advance);
            if(!dark)B(U73("ui029"),1370,38,164,EndTitle,56,23,3);
            StartCoroutine(HoldShot(view,shot,Advance));
        }
        Advance();
    }
    IEnumerator HoldShot(int token,Take73 shot,Action done){
        var dissolve=world.GetComponent<CanvasGroup>()??world.gameObject.AddComponent<CanvasGroup>();
        for(float t=0;view==token&&t<shot.seconds;t+=Time.unscaledDeltaTime){
            float k=Mathf.Lerp(1,Mathf.Max(1,shot.zoom),t/shot.seconds);
            world.localScale=new Vector3(k,k,1);world.anchoredPosition=new Vector2(-800,450)*(k-1);
            dissolve.alpha=transition.alpha=Mathf.Clamp01(t/Mathf.Max(.05f,shot.fade));yield return null;
        }
        if(token==view)done();
    }
 }
}
