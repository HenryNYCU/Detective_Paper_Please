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
    float Pref(int i)=>PlayerPrefs.GetFloat(save+"vol"+i,1);
    RawImage dim;
    void ApplyPrefs(){
        if(!dim){root=stage;dim=Art(null,-1,0,0,1600,900);root=ui;}
        dim.color=new Color(0,0,0,1-Pref(0));AudioListener.volume=Pref(1);
        sound.SetVolumes(Pref(2),Pref(3),Pref(4));
    }
    void Settings(){
        Begin(fields,0);Art(null,-1,0,0,1600,900,"03151CCE");
        T(L("Rai012"),520,78,560,74,42,cream,true);
        for(int i=0;i<5;i++){
            int id=i;float y=176+i*66;
            T(prefNames[i],512,y,210,53,25);
            T(Mathf.RoundToInt(Pref(i)*100)+"%",793,y,170,53,23,cream,true);
            void Step(float step){PlayerPrefs.SetFloat(save+"vol"+id,Mathf.Clamp(Pref(id)+step,id==0 ? .5f:0,1));ApplyPrefs();Settings();}
            B("−",706,y,73,()=>Step(-.1f),53,27,3);B("+",975,y,73,()=>Step(.1f),53,27,3);
        }
        B(U73("ui038"),530,510,540,()=>Screen.fullScreen=!Screen.fullScreen,53,25,3);
        B(L("Rai013")+(fast?"快速":"標準"),530,571,540,()=>{fast=!fast;PlayerPrefs.SetInt(save+"speed",fast?1:0);Settings();},53,25,3);
        B(L("Rai014")+(assist?"開啟":"關閉"),530,632,540,()=>{assist=!assist;PlayerPrefs.SetInt(save+"guide",assist?1:0);Settings();},53,25,3);
        B(U73("ui005"),660,726,280,Menu,60,26,3);back=Menu;
    }
    void Field(){
        Begin(fields,0);back=Night;
        T(U73("ui039"),151,153,710,100,50);
        void Travel(int i){location=i;mask=0;Explore();}
        B(U73("ui040"),143,297,370,()=>Travel(1),73,30,3);
        if(s.day>=rules.roadDay)B(U73("ui041"),143,390,370,()=>Travel(2),73,30,3);
        if(s.day>=rules.barnDay&&!s.Has("saved")&&(s.Has("E3")||s.Has("track")||s.Has("trap")))B(U73("ui042"),143,483,370,()=>Travel(3),73,30,3);
        B(U73("ui005"),143,603,370,Night,73,27,3);
    }
    void Place(){Begin(fields,location);SetSprite(scene.GetComponent<RawImage>(),fieldOverrides[location]);}
    void Explore(){
        Place();back=Field;
        void Spot(int id,int x,int y,int width,int height){
            Hit(Art(null,-1,x,y,width,height,"FFFFFF00"),()=>Inspect(id));
            if(assist&&(mask&(1<<id))==0)StartCoroutine(Pulse(x+width/2,y+height/2,false,view));
        }
        if(location==1){Spot(0,92,653,420,232);Spot(1,904,506,600,374);}
        if(location==2){Spot(0,390,507,629,385);Spot(1,1140,674,340,216);}
        if(location==3){Spot(0,160,510,399,351);Spot(1,1150,149,412,684);}
        B(U73("ui005"),1360,24,208,Field,58,24,3);
    }
    void Inspect(int i){
        mask|=1<<i;
        if(location==3&&i==1){Barn();return;}
        Place();back=Explore;Art(null,-1,0,600,1600,300,"04151DEF");
        T(L("Field"+location+i), 90,625,1380,90,32);
        if(mask!=3)B(U73("ui043"),98,750,388,Explore);
        else if(location==1){
            B(U73("ui044"),99,750,399,()=>{s.Flag("alley");s.Flag("E1");Settle(L("Res071"),0,4);});
            B(U73("ui045"),555,750,399,()=>{s.Flag("alley");s.Note(L("Res072"));Settle(L("Res073"),-1,0);});
        }else B(U73("ui046"),99,750,427,()=>{s.Flag("track");s.Note(L("Res074"));if(s.Has("witness"))s.Flag("E2");Settle(L("Res075"),0,0);});
    }
    void ReviewCard(int id,bool filing,int page){
        Begin(paper,1);var c=s.cards[id];back=()=>Board(filing,page);
        Art(paper,2,252,61,1096,776);
        T(c.body,362,141,889,84,36,ink);
        string source="夜間調查",excerpt=c.body;
        if(c.source>=0&&c.source<s.sessions.Count){
            source=s.sessions[c.source];int a=s.offsets[c.source],b=c.source+1<s.offsets.Count?s.offsets[c.source+1]:s.history.Count;
            excerpt=bank.questions.FirstOrDefault(q=>q.title==c.body)?.ask??c.body;
        }
        T(U73("ui015")+c.day+" 天　／　"+source,364,226,784,50,23,ink);
        int index=c.body.StartsWith("E")&&c.body.Length>1?c.body[1]-'0':0;
        if(index>0&&index<7){excerpt=bank.details[index];Art(proofImages[index],-1,1060,120,126,126);}excerpt+="\n\n比對訪談與文件，資料不足可保留待查。判斷日後可改。";if(index>0&&index<exhibits.Length&&exhibits[index])SetSprite(Art(null,-1,1070,108,163,160),exhibits[index]);
        var scroll=ScrollArea(360,304,884,311,315);
        var words=T(excerpt,0,0,854,315,24,ink);words.enableAutoSizing=false;words.alignment=TMPro.TextAlignmentOptions.TopLeft;
        float total=words.GetPreferredValues(excerpt,854,100000).y+25;
        root.sizeDelta=new Vector2(884,Mathf.Max(total,315));words.rectTransform.sizeDelta=new Vector2(854,total);root=ui;
        T(U73("ui047"),357,667,183,60,25,ink);
        for(int n=1;n<=3;n++){int k=n;B(new[]{"","可信","存疑","待查"}[k],512+143*n,666,129,()=>{c.rating=k;if(filing)draft[id]=k;back();},60,24,1);}
        B(U73("ui005"),1105,665,160,back,60,24,1);
    }
 }
}
