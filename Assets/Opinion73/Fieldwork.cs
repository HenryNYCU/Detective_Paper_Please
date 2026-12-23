using UnityEngine;
using UnityEngine.UI;
using System;
using System.Linq;
namespace RainSevenThree {
 public partial class RainGame {
    public Texture2D fields;
    public Sprite[] fieldOverrides=new Sprite[4];
    public Sprite[] exhibits=new Sprite[7];
    int confirmWindow,location,mask;
    static readonly string[] prefNames={"亮度","主音量","背景音樂","環境聲","音效"};
    float Pref(int i)=>PlayerPrefs.GetFloat(save+"vol"+i,new float[]{1,.8f,.75f,.6f,.8f}[i]);
    RawImage dim;
    void ApplyPrefs(){
        if(!dim){root=stage;dim=Art(null,-1,0,0,1600,900);root=ui;}
        dim.color=Pref(0)>1?new Color(1,1,1,(Pref(0)-1)*.45f):new Color(0,0,0,1-Pref(0));AudioListener.volume=Pref(1);
        sound.SetVolumes(Pref(2),Pref(3),Pref(4));
    }
    void Settings(){DrawSettings(false);}
    void DrawSettings(bool paused){
        if(paused){Clear(veil);root=veil;Shade733();}
        else{Begin(titleBackdrop?titleBackdrop:fields,titleBackdrop?-1:0);Art(null,-1,0,0,1600,900,"03151CCE");}Art(null,-1,496,156,608,1,"B5D4D256");
        T(L("Rai012"),496,78,608,74,42,"E0EBEA").characterSpacing+=17;
        for(int i=0;i<5;i++){
            int id=i;float y=176+i*66;
            T(prefNames[i],496,y,191,53,23,"E0EBEA");
            var percent=T(Mathf.RoundToInt(Pref(i)*100)+"%",1002,y,102,53,21,"E0EBEA",true);
            var parent=root;
            root=Box(prefNames[i],680,y,311,53);
            var track=Art(null,-1,0,0,311,53,"FFFFFF00");track.raycastTarget=true;
            Art(null,-1,0,25,311,4,"5E7776");
            var rail=Box("Rail",8,0,295,53);root=rail;
            var knob=Art(null,-1,0,0,16,23,"BAD1C9").rectTransform;
            knob.pivot=new Vector2(.5f,.5f);knob.anchoredPosition=Vector2.zero;
            var slider=rail.parent.gameObject.AddComponent<Slider>();
            slider.transition=Selectable.Transition.None;slider.minValue=id==0 ? .55f : 0;slider.maxValue=id==0 ? 1.35f : 1;
            slider.handleRect=knob;slider.value=Pref(id);
            slider.onValueChanged.AddListener(value=>{
                PlayerPrefs.SetFloat(save+"vol"+id,value);ApplyPrefs();
                percent.text=Mathf.RoundToInt(value*100)+"%";
            });
            root=parent;
        }
        Link(U73("ui092")+(fast?"快速":"標準"),496,509,585,()=>{fast=!fast;PlayerPrefs.SetInt(save+"speed",fast?1:0);DrawSettings(paused);});
        Link(U73("ui093")+(assist?"開啟":"關閉"),496,571,585,()=>{assist=!assist;PlayerPrefs.SetInt(save+"guide",assist?1:0);DrawSettings(paused);});
        Link(U73("ui038"),496,633,585,()=>Screen.fullScreen=!Screen.fullScreen);
        Link(U73("ui005"),496,695,585,paused?(Action)Resume733:Menu);root=ui;if(!paused)back=Menu;
    }
    void Field(){
        Begin(fields,0);back=Night;Brief(96,115,928,620);
        T(U73("ui039"),151,153,710,91,50);T(words733.travel,144,247,800,49,24);
        void Travel(int i){location=i;mask=0;Explore();}
        // Revised screenplay: the clinic alley becomes available from the Day 2 night.
        if(s.day>=2)Link(U73("ui040"),143,297,650,()=>Travel(1),23,73);
        else T("目前尚未解鎖可調查地點。請返回，選擇其他夜晚行動。",143,297,760,100,24,"E0EBEA");
        if(s.day>=rules.roadDay)Link(U73("ui041"),143,390,650,()=>Travel(2),23,73);
        if(s.day>=rules.barnDay&&!s.Has("saved")&&(s.Has("E3")||s.Has("track")||s.Has("trap")))Link(s.day==6&&s.Has("trap")&&!s.Has("alert")?L("D6TrapTravel"):U73("ui042"),143,483,650,()=>Travel(3),23,73);
        Link(U73("ui005"),143,603,650,Night,23,73);
    }
    void Place(){Begin(fields,location);SetSprite(scene.GetComponent<RawImage>(),fieldOverrides[location]);}
    void Explore(){
        Place();back=Field;
        if(location!=3)Rain731();
        Art(null,-1,0,0,1600,56,"051017F5");
        T(words733.sites[location],55,0,490,56,19);
        Link(U73("ui005"),1360,0,208,Field,23,56);
        for(int i=0;i<2;i++){
            int id=i,index=(location-1)*2+i;var r=fieldAreas733[index];
            var h=Hit(Art(null,-1,r.x,r.y,r.width,r.height,showZones733?"7FEAD638":"FFFFFF00"),()=>Inspect(id));
            HoverTarget(h,words733.spots[index]);
            if(assist&&(mask&(1<<id))==0)StartCoroutine(Pulse(r.center.x,r.center.y,false,view));
        }
        hoverBox=Art(null,-1,0,0,130,38,Skin.tooltipFill).rectTransform;root=hoverBox;
        hoverLabel=T("",6,0,118,38,Skin.tooltipSize,"EEEEEE",true);root=ui;hoverBox.gameObject.SetActive(false);
    }
    public Rect[] fieldAreas733={new Rect(96,648,432,243),new Rect(896,522,608,369),new Rect(384,495,688,387),new Rect(1136,675,336,216),new Rect(160,513,400,342),new Rect(1152,135,400,693)};
    void Inspect(int i){
        mask|=1<<i;
        if(location==3&&i==1){Barn();return;}
        Place();back=Explore;Letterbox731();Brief(80,600,1440,265);
        T(L("Field"+location+i),90,625,1380,90,32);
        if(location==3)B(U73("ui043"),98,750,388,Explore);
        else if(mask!=3)B(U73("ui043"),98,750,388,Explore);
        else if(location==1){
            // Option A: preserve original +4 justice and verified E1 reward.
            // Matching the clinic records also makes the existing ledger gate available.
            B(U73("ui106"),99,750,399,()=>{
                s.nightSource=true;
                s.Flag("alley");
                s.Flag("ledger");
                s.Flag("E1");
                Settle(L("Res071"),0,4);
            });
            // Option B: carrying physical evidence is not the same as confirming E1.
            // Always preserve the original -1 reputation cost; Day 4 can verify bottle.
            B(U73("ui045"),555,750,399,()=>{
                s.nightSource=true;
                if(!s.Has("E1"))s.Flag("bottle");
                s.Note(L("Res072"));
                Settle(s.Has("E1")?L("Res071"):L("Res073"),-1,0);
            });
        }else B(U73("ui046"),99,750,427,()=>{
            s.nightSource=true;
            s.Flag("track");
            s.Note(L("Res074"));
            if(s.Has("witness"))s.Flag("E2");
            Settle(L("Res075"),0,0);
        });
    }
    void ReviewCard(int id,bool filing,int page){
        Begin(paper,1);var c=s.cards[id];back=()=>Board(filing,page);
        Art(null,-1,0,0,1600,900,"140F0B77");Brief(96,78,1100,744);
        T(c.body,151,125,823,84,42,"E0EBEA");
        string source=Skin.nightSource,excerpt=c.body;
        if(c.source>=0&&c.source<s.sessions.Count){
            source=s.sessions[c.source];int a=s.offsets[c.source],b=c.source+1<s.offsets.Count?s.offsets[c.source+1]:s.history.Count;
            excerpt=bank.questions.FirstOrDefault(q=>q.title==c.body)?.ask??c.body;
        }
        T(U73("ui015")+c.day+" 天　／　"+source,151,223,784,50,23,"B2C6BF");
        int index=c.body.StartsWith("E")&&c.body.Length>1?c.body[1]-'0':0;
        if(index>0&&index<7){excerpt=bank.details[index];var proofImage=ProofArt(index,1000,120,126,126,4.51f);proofImage.rectTransform.anchoredPosition=new Vector2(1320,-420);}excerpt+="\n\n"+Skin.assess;if(index>0&&index<exhibits.Length&&exhibits[index])SetSprite(Art(null,-1,985,108,163,160),exhibits[index]);
        var scroll=ScrollArea(151,304,884,311,315);
        var words=T(excerpt,0,0,854,315,24,"E0EBEA");words.enableAutoSizing=false;words.alignment=TMPro.TextAlignmentOptions.TopLeft;
        float total=words.GetPreferredValues(excerpt,854,100000).y+25;
        root.sizeDelta=new Vector2(884,Mathf.Max(total,315));words.rectTransform.sizeDelta=new Vector2(854,Mathf.Max(total,315));root=ui;
        T(U73("ui047"),151,667,183,60,25,"E0EBEA");
        for(int n=1;n<=3;n++){int k=n;B((((filing?draft[id]:c.rating)==0?3:(filing?draft[id]:c.rating))==k?"● ":"")+new[]{"",Skin.trusted,Skin.doubt,Skin.waiting}[k],255+143*n,666,129,()=>{c.rating=k;if(filing)draft[id]=k;back();},60,24,3);}
        B(U73("ui005"),967,665,160,back,60,24,3);
    }
 }
}
