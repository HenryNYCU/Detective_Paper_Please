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
    string finalTarget,choice733;
    string Origin733(string code){
        var card=s.cards.FirstOrDefault(c=>c.body.StartsWith(code));
        if(card==null)return "";
        return card.source>=0&&card.source<s.sessions.Count?s.sessions[card.source]:string.Format(Skin.folder,card.day)+"　"+Skin.nightSource;
    }
    void Receipt733(){
        var item=s.cards.LastOrDefault(c=>c.body.StartsWith("E"));
        if(item==null||item.body.Length<2)return;
        int i=item.body[1]-48;if(i<1||i>6)return;
        var parent=root;root=ui;
        var receipt=Box("Receipt",1072,81,480,225);root=receipt;
        Art(null,-1,0,0,480,225,"0B171BEC");Art(null,-1,0,0,3,225,"BDA882");
        Art(proofImages[i],-1,382,22,74,74);
        T(Origin733("E"+i)+"　·　"+words733.receipt,23,15,353,39,18.4f,"C5D7D5").font=Song;
        T(CaseState.Evidence[i],23,54,353,46,23,"FFEBC4").font=Song;
        T(bank.details[i],23,100,433,109,18.4f,"C5D7D5").font=Song;
        root=parent;StartCoroutine(FadeReceipt733(receipt.gameObject.AddComponent<CanvasGroup>()));
    }
    IEnumerator FadeReceipt733(CanvasGroup group){
        group.blocksRaycasts=false;
        for(float t=0;group&&t<5.2f;t+=veil?0:Time.unscaledDeltaTime){
            group.alpha=Mathf.Clamp01(Mathf.Min(t,5.2f-t)/.4f);yield return null;
        }
        if(group)Destroy(group.gameObject);
    }
    // The final day still enters the same Board / Trial / ConfirmReport flow.
    void ReportPrelude733(int index){
        string[] lines={
            "商店暫停營業，居民們放下手邊的工作，聚集在警所前方。他們等待的是一場遲來的審判。",
            "克萊兒｜來了來了！大家安靜一下，我要錄影！\n村民｜反正只要把人抓起來，我們就能安心了。",
            "謝寶｜眼鏡哥哥！\n村民｜謝寶！不要靠近那個人！\n謝寶｜可是……眼鏡哥哥又沒有做壞事……",
            "七天似乎已足以讓尚未被定罪的人，成為所有人眼中的犯人。",
            "你要提出的結論，究竟來自證據，還是來自你自己的判斷？"
        };
        if(index>=lines.Length){s.Flag("reportPrelude733");Store();ReportOpening();return;}
        Begin(night,1);sound.Play(Cue.Crowd);Brief(96,208,1120,462);
        T(lines[index],150,258,1008,265,34,"E0EBEA").lineSpacing+=18;
        next=()=>ReportPrelude733(index+1);
        Link(U73("ui095"),155,550,675,next,24,72);
    }
    void ReportOpening(){
        if(s.day==7&&!s.Has("reportPrelude733")){ReportPrelude733(0);return;}
        Begin(night,1);sound.Play(Cue.Crowd);Brief(96,142,928,616);
        T(s.day==7?Skin.plaza:Skin.early,144,185,815,95,49,"E0EBEA").characterSpacing+=12;
        Art(null,-1,144,294,814,1,"B5D4D258");
        T(s.day==7?L(s.Has("saved")?"D7ReportSaved":"D7ReportUnsaved"):s.Has("saved")?Skin.savedReport:Skin.openReport,144,318,814,180,25,"E0EBEA").lineSpacing+=21;
        Link(U73("ui113"),144,530,720,()=>Board(false));
        Link(U73("ui114"),144,610,720,Trial);
        next=Trial;back=()=>Board(false);
    }
    void Trial(){
        Begin(night,1);sound.Play(Cue.Crowd);sound.Play(Cue.Finale);Brief(120,95,1360,725);
        back=()=>Board(false);
        T(s.Has("saved")?Skin.rescueHint:Skin.reportHint,194,140,1215,84,35);
        T(U73("ui115")+proof.Count+" / 3",199,225,1140,57,26);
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
                    if(!proof.Remove(code)){if(proof.Count>=3){Toast(U73("ui118"));return;}proof.Add(code);}Trial();
                });B(U73("ui019"),810,582,405,Trial);
            },44,22,3);n++;
        }
        if(n==0)T(L("Res092"),210,377,968,78);
        if(s.Has("saved")){choice733="陳柏揚";T(U73("ui020"),445,588,720,62,25,cream,true);}
        else {
            void Select733(string who,string key,float x){
                B((choice733==who?"● ":"○ ")+U73(key),x,588,360,()=>{choice733=who;Trial();});
            }
            Select733("林書遠","ui021",200);Select733("陳柏揚","ui022",605);Select733("無法結案","ui023",1010);
        }
        B(U73("ui117"),300,704,400,back);
        B(U73("ui116"),780,704,516,()=>{if(choice733==null)Toast(U73("ui119"));else ConfirmReport(choice733);});
    }
    void ConfirmReport(string who){
        Begin(night,1);back=Trial;Brief(286,140,1028,620);
        T((who=="無法結案"?"宣布":"指認")+who,392,206,754,77,43);
        T(U73("ui025")+proof.Count+" / 3\n"+string.Join("\n",proof.Select(k=>CaseState.Evidence[k[1]-'0']+"　"+Origin733(k)))+Skin.finalWarning,392,295,797,275,30);
        B(U73("ui026"),374,617,353,Trial);B(U73("ui027"),808,617,355,()=>{finalTarget=who;s.Judge(who,proof);Ending();});
    }
    // Additional report dialogue is played before the existing named ending reel.
    // It never changes R/J, selected proof, the verdict, or the ending count.
    List<Take73> ReportTakes733(){
        var takes=new List<Take73>();
        void Add(string scene,string text,string cue="Rain"){takes.Add(new Take73{scene=scene,text=text,cue=cue,seconds=9,zoom=1.03f,fade=1});}
        if(finalTarget==null||s.r==0)return takes;
        bool saved=s.Has("saved");
        bool truth=s.end=="民意的英雄"||s.end=="孤獨的真相";
        Add("crowd","你｜各位居民，關於蘇晚晴失蹤一案，警方已完成現階段的調查。\n村民｜到底是不是林書遠？","Crowd");
        if(saved){
            Add("crowd","你｜警方已成功找到蘇晚晴。她正在接受醫療照護。\n克萊兒｜蛤？！她還活著？！","Crowd");
            Add("lin","林書遠｜……晚晴？你們找到她了？\n你｜是的。\n林書遠｜太好了……真的太好了……");
        }else Add("lin","林書遠｜探長……您找到晚晴了嗎？");
        if(finalTarget=="林書遠"){
            Add("board","你｜林書遠曾與妻子爭執、延遲報案，也曾燒毀物品。警方認為他是主要涉案對象。");
            Add("crowd","村民｜我就知道！終於啊！\n克萊兒｜我之前就說過了吧！","Crowd");
            Add("lin","林書遠｜……所以，晚晴呢？\n你們查了這麼久，最後連她在哪裡都不知道，就決定是我做的？");
            Add("chen","陳柏揚｜探長，辛苦了。接下來的事情，就交給我們處理吧。");
        }else if(finalTarget=="無法結案"){
            Add("crowd","你｜很抱歉，目前證據不足，我無法宣布案件結束。\n村民｜查了七天，你就給我們這種答案？","Crowd");
            Add("crowd","你｜為了結案而指認一個沒有足夠證據證明涉案的人，並不是解決問題。","Crowd");
            Add("desk","方局長｜案件將由市局繼續調查。今天沒有結論，不代表我們會停止尋找蘇晚晴。");
            Add("desk","方局長｜你沒有完成這次的任務。但至少，你沒有用另一個人的人生來掩飾自己的失敗。");
        }else if(truth){
            Add("board","你｜診所的藥品紀錄、案發時段的巡邏空白，以及謝家穀倉的備份鑰匙，都需要陳柏揚提出合理解釋。");
            if(saved){
                Add("crowd","你｜警方就在那座穀倉內找到了蘇晚晴。林書遠並非造成她失蹤的人。\n村民｜小陳？怎麼可能是他？","Crowd");
                Add("chen","陳柏揚｜我才是那個真正關心她的人！她明明可以過得更好！");
                Add("chen","方局長｜那也不是你可以剝奪她自由的理由。\n陳柏揚｜我只是想帶她離開這裡！\n你｜她從來沒有同意過。");
                Add("desk","方局長｜帶走。後續由市局依法偵辦。");
                Add("lin","在醫護確認狀況且晚晴同意後，兩人短暫見面。\n林書遠｜對不起，那時候我沒有認真聽妳說話。");
                Add("lin","晚晴｜書遠，我現在……只想先回去休息。\n林書遠｜……好。我知道了。");
                Add("desk","謝寶｜姐姐！這張貓咪貼紙送給妳！\n晚晴｜……謝謝你。");
            }else{
                Add("chen","陳柏揚｜那又怎麼樣？你們找到她了嗎？");
                Add("desk","方局長｜這些證據足以讓市局展開正式調查。是否有罪，不是廣場上的任何人可以決定的。");
                Add("lin","林書遠｜那晚晴呢？\n你｜……我們還沒有找到她。\n林書遠｜那你們還會繼續找她嗎？\n你｜會。");
            }
        }else{
            Add("chen","陳柏揚｜探長，您有足夠證據嗎？紀錄漏寫，就代表我是犯人嗎？");
            Add("crowd","村民｜小陳說得有道理啊！這個探長到底在查什麼？","Crowd");
            Add("desk",s.Has("alert")&&!saved?"方局長｜穀倉的人已經不在。現有證據還無法留住他，市局必須繼續尋找晚晴。":"方局長｜目前的報告不能支持這項指控。沒有證據，就不能把推測當成事實。");
            Add("chen","陳柏揚｜沒關係的，局長。我相信探長只是一時判斷錯誤。");
        }
        return takes;
    }
    void Ending(){
        var reel=JsonUtility.FromJson<Reel73>(cinemaFile.text);
        var route=reel.routes.First(r=>r.name==s.end);
        var list=new List<Take73>(s.r==0?reel.earlyR:s.j==0&&finalTarget==null?reel.earlyJ:route.shots);
        if(s.day==7&&finalTarget!=null)list.InsertRange(0,ReportTakes733());
        var answer=s.history.LastOrDefault(t=>t.Contains("  你｜"));
        for(int a=s.history.Count;a>0;a--)if(s.Has("memory733:"+a)){answer=s.history[a-1];break;}
        if(answer!=null&&answer.Length>2)list.Add(new Take73{scene="desk",text=string.Format(words733.memory,answer[1],answer.Substring(answer.IndexOf('｜')+1)),seconds=8});
        if(s.Has("sin"))list.Add(new Take73{scene="black",seconds=5,text=L("Res099")});
        list.Add(new Take73{scene="black",text="",seconds=2});
        list.Add(new Take73{scene="black",text=L("Res100"),seconds=9});
        void EndTitle(){Begin();transition.alpha=0;sound.Play(Cue.End);T(s.end,114,325,1372,160,59.52f,"E4E5DA",true).characterSpacing+=46;B(U73("ui028"),550,621,500,Menu);next=back=Menu;}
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
             case "board":
                Begin(paper,1);root=world;
                for(int n=0;n<proof.Count;n++)Art(proofImages[proof[n][1]-48],-1,320+n*384,225,288,288);
                root=ui;break;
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
            subtitle.font=subtitleTypeface?subtitleTypeface:Song;
            subtitle.characterSpacing+=13;subtitle.lineSpacing+=32;StartCoroutine(FadeText733(subtitle,view,2));
            subtitle.gameObject.AddComponent<UnityEngine.UI.Shadow>().effectDistance=new Vector2(1,-2);
            back=EndTitle;next=Advance;Hit(Art(null,-1,0,0,1600,900,"00000000"),Advance);
            if(index<=list.Count-2)B(U73("ui029"),1370,38,164,EndTitle,56,23,3);
            StartCoroutine(HoldShot(view,shot,Advance));
        }
        Advance();
    }
    IEnumerator FadeText733(TMP_Text text,int token,float length){
        for(float t=0;token==view&&text&&t<length;t+=Time.unscaledDeltaTime){text.alpha=t/length;yield return null;}
        if(text&&token==view)text.alpha=1;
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
