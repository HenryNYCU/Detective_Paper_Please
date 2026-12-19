using System;
using System.Linq;
using UnityEngine;
using System.Collections.Generic;
namespace RainSevenThree {
 public partial class RainGame {
    readonly List<string> proof=new List<string>();
    List<int> draft;
    Vector2 boardPan;
    float boardZoom=.82f;
    bool pendingOnly,wire733;
    void Board(bool filing,int page=0,int pin=-1){
        Begin(paper,1);sound.Play(Cue.Pin);
        back=()=>{wire733=pendingOnly=false;if(filing)Night();else Desk();};
        int filed=s.cards.Count(c=>c.mark>0);
        Art(null,-1,0,0,1600,900,"241C19A3");
        Art(null,-1,0,0,1600,56,"050E14F5");Art(null,-1,0,810,1600,90,"050E14F5");
        T(U73("ui003")+filed+" / "+s.cards.Count+"　"+s.Rate+"%",54,0,619,63,21);
        B(pendingOnly?Skin.all:Skin.pending+" "+(s.cards.Count-filed),570,0,247,()=>{pendingOnly=!pendingOnly;boardPan=Vector2.zero;if(pendingOnly){int first=s.cards.FindIndex(c=>c.mark==0);if(first>=0)boardPan.y=(first/4)*224*boardZoom;}Board(filing);});
        B(U73("ui004"),830,0,175,()=>{boardPan=Vector2.zero;boardZoom=Mathf.Min(.84f,698f/(224*Mathf.Max(1,Mathf.CeilToInt(s.cards.Count/4f))));Board(filing);});
        B(wire733?words733.finish:words733.wire,1015,0,310,()=>{wire733=!wire733;Board(filing);},55,22);
        B(U73("ui005"),1350,0,214,back);
        root=Box("案件板視野",0,63,1600,756);root.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        var plane=Hit(Art(null,-1,0,0,1600,756,"0B111529"),()=>{});
        root=Box("調查線索",0,0,1600,756);var space=root;
        void Apply(){space.anchoredPosition=boardPan;space.localScale=new Vector3(boardZoom,boardZoom,1);}
        plane.drag=d=>{boardPan+=d;Apply();};
        plane.gameObject.AddComponent<BoardZoom>().change=d=>{float old=boardZoom;boardZoom=Mathf.Clamp(old*Mathf.Pow(1.11f,d),.17f,2.2f);boardPan+=(new Vector2(800,-329)-boardPan)*(boardZoom/old-1);Apply();};
        Apply();
        int start=0;
        var cards=s.cards;
        Vector2 Point(int i)=>new Vector2(78+i%4*469+(i/4%2)*39+cards[i].x,52+i/4*224+i%2*33+cards[i].y);
        var wires=new List<Action>();
        for(int i=0;i<cards.Count;i++)for(int j=i+1;j<cards.Count;j++){
            int a=i,b=j;if(pendingOnly&&(cards[a].mark>0||cards[b].mark>0))continue;if(!s.threads.Contains((start+i)+"-"+(start+j)))continue;
            var r=Art(null,-1,0,0,1,6,"992219").rectTransform;
            void Line(){var u=Point(a)+new Vector2(197,13);var d=Point(b)-Point(a);
                r.anchoredPosition=new Vector2(u.x,-u.y);r.sizeDelta=new Vector2(d.magnitude,6);
                r.localEulerAngles=new Vector3(0,0,-Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);}
            wires.Add(Line);Line();
        }
        if(pendingOnly&&filed==cards.Count){root=ui;T(Skin.filed+"　"+filed+" / "+filed,350,330,900,150,38,"FFFFFF",true);root=space;}
        if(!pendingOnly&&cards.Count==0)Art(paper,2,360,291,880,243);
        if(!pendingOnly&&cards.Count==0)T(L("Res059"),416,360,769,90,34,ink,true);
        for(int i=0;i<cards.Count;i++){
            int n=i,id=i+start;var c=cards[i];if(pendingOnly&&c.mark>0)continue;var p=Point(i);
            root=Box("線索 "+id,p.x,p.y,400,203);var tile=root;tile.localEulerAngles=new Vector3(0,0,-(i%5-2)*.65f);
            bool exhibit=c.body.StartsWith("E");
            bool document=!exhibit&&(c.body.Contains("紀錄")||c.body.Contains("登記")||c.body.Contains("連署"));
            tile.localEulerAngles=new Vector3(0,0,id%2==0?.8f:-1.3f);
            Art(null,-1,3,8,400,203,"13090680");
            var skin=exhibit?evidencePaper:cluePaper;
            var card=Art(skin,-1,0,0,400,203,skin?"FFFFFF":exhibit?"17282C":document?"D3DAD1":"E0D6BC");
            if(document&&!skin)for(int y=34;y<200;y+=35)Art(null,-1,0,y,400,1,"B6C5B7");
            if(exhibit)Art(proofImages[c.body[1]-'0'],-1,286,48,98,98);
            string src=c.source>=0&&c.source<s.sessions.Count?s.sessions[c.source]:Skin.nightSource;
            T(src,22,32,exhibit?260:350,38,19,exhibit?"C2D6CE":"5A4834");
            T(exhibit?CaseState.Evidence[c.body[1]-48]:c.body.Split('｜')[0],22,74,exhibit?251:356,65,25,exhibit?"EFE8D7":"29271F");
            int mark=filing?draft[id]:c.rating;
            T((c.mark>0?Skin.filed+"　":Skin.pending+"　")+new[]{Skin.waiting,Skin.trusted,Skin.doubt,Skin.waiting}[mark],22,149,350,39,19,exhibit?"C2D6CE":"5A4834");
            T("●",173,-7,54,41,32,pin==id?"FFF260":"BB3127",true);
            var h=Hit(card,()=>{if(!wire733){ReviewCard(id,filing,page);return;}
                
                if(pin<0){Board(filing,page,id);return;}
                if(pin!=id){string k=Math.Min(pin,id)+"-"+Math.Max(pin,id);if(!s.threads.Remove(k))s.threads.Add(k);Store();}
                Board(filing,page);
            });
            h.endDrag=Store;h.drag=d=>{
                tile.SetAsLastSibling();
                c.x+=d.x/boardZoom;c.y-=d.y/boardZoom;var z=Point(n);tile.anchoredPosition=new Vector2(z.x,-z.y);foreach(var w in wires)w();};
            root=space;
        }
        root=ui;
        T(wire733?words733.help:filing?Skin.fileHelp:Skin.boardHelp,54,819,855,80,20);
        if(!filing)B(U73("ui006"),1150,829,322,()=>{foreach(var c in cards)c.x=c.y=0;boardPan=Vector2.zero;Board(false);});
        if(filing)B(L("Res062"),960,819,543,()=>{
            for(int i=0;i<draft.Count;i++){s.cards[i].mark=draft[i]==0?3:draft[i];s.cards[i].rating=s.cards[i].mark;}
            wire733=pendingOnly=false;sound.Play(Cue.File);Settle(L("Res063"),0,rules.archiveJ);},80,27);
    }
    void Night(){
        s.nightSource=true;
        Begin(office);back=Desk;sound.Play(Cue.Evening);sound.Play(s.day==4?Cue.Phone:Cue.Night);
        Brief(96,123,928,663);Art(null,-1,144,252,824,1,"B5D4D256");
        T(string.Format(words733.night,s.day),144,157,812,84,49,"E0EBEA");
        T((s.day==4?words733.call:"")+string.Format(words733.status,s.cards.Count(c=>c.mark>0),s.cards.Count,s.Rate)+(s.day<=4?words733.check:s.day==6&&!s.Has("saved")?words733.last:""),144,259,822,102,23,"E0EBEA");
        Link(U73("ui100"),144,365,813,()=>{draft=s.cards.Select(c=>c.rating).ToList();Board(true);},23,72);
        Link(U73("ui101"),144,451,813,()=>{
            bool caught=s.day>=4&&!s.closed&&(s.Has("watch")||s.day>=5);
            if(caught)s.Flag("E6");Settle(caught?L("Res068"):L("Res069"),rules.patrolR,0);
        },23,72);
        if(s.day>=2)Link(U73("ui102"),144,540,813,Field,23,72);
        Art(null,-1,144,643,824,1,"9BB7B855");Link(U73("ui009"),144,662,430,Desk);
    }
    // Subsequent story pages use the existing scene and button renderer.
    void LateBarnPages733(string[] pages,int i,Action done){
        if(i>=pages.Length){done();return;}
        Place();Letterbox731();Brief(80,600,1440,265);
        T(pages[i],120,618,1350,128,30).lineSpacing+=12;
        next=()=>LateBarnPages733(pages,i+1,done);
        B(U73("ui095"),1148,770,342,next,62,24,3);
    }
    void Barn(){
        s.nightSource=true;
        if(s.day==6&&s.Has("trap")&&!s.Has("alert")&&!s.Has("escort")&&!s.Has("trapFollowed733")){
            var scenes=new[]{
                "陳柏揚｜探長，今天晚上是不是比前幾天安靜多了？大家都在等明天的好消息呢。\n你｜所有人嗎？",
                "陳柏揚｜那個……警所還有一些事情沒處理完。今天要不就先到這裡？\n你｜好，你先去忙吧。",
                "市局警員｜報告，陳柏揚並沒有返回警所。他的行蹤與東郊穀倉的調查方向一致。",
                "你｜了解，繼續確認現場，等候局長指示。"
            };
            LateBarnPages733(scenes,0,()=>{
                s.Flag("trapFollowed733");s.Flag("track");
                s.Note("市局監視回報｜陳柏揚前往東郊");
                // Existing corroboration rule: road direction + witness.
                if(s.Has("witness"))s.Flag("E2");
                Barn();
            });return;
        }
        Place();back=Explore;Art(null,-1,0,580,1600,320,"051017EE");
        if(s.Has("alert")||s.Has("escort")||s.Has("saved")){
            string message=s.Has("saved")?"晚晴已經獲救。":s.Has("alert")?"穀倉內一片寂靜。地上只留下曾有人停留的痕跡。":"陳柏揚始終沒有離開你身邊。今晚的調查沒有進展。";
            T(message,110,627,1300,100,34);
            B(U73("ui010"),109,748,374,()=>{s.Flag("barn");Settle(message,0,0);});return;
        }
        bool ready=CoreReady733();
        T(ready?"門上的新鎖與周圍腐朽的木板格格不入。隔間裡傳來微弱的咳嗽聲。":"找到了可疑的地點，但三組核心證據尚未齊全。方局長要求先確認現場情況。",110,625,1370,105,34);
        // Official city support is distinct from the original local-station call.
        if(ready) B("聯絡方局長，申請市局支援",100,746,455,RescueLate733,68,23,3);
        B("記錄現場，返回警所",ready?580:100,746,398,()=>{
            s.Flag("barn");s.Note("穀倉已勘查｜現場狀況紀錄");
            Settle("已記錄現場。今晚的行動結束。",0,2);
        },68,23,3);
        if(ready) B("先通報鎮警所",1000,746,440,()=>{
            s.Flag("barn");
            if(rules.reportAlerts){s.Flag("alert");Settle("警方支援尚未抵達，穀倉已無人回應。",0,0);}
            else RescueLate733();
        },68,23,3);
    }
    void RescueLate733(){
        if(!CoreReady733()||s.Has("alert")||s.Has("escort")||s.Has("saved")){Barn();return;}
        var pages=new[]{
            "你｜局長，我想請求市局支援。\n現場｜你通報已掌握的核心證據，支援人員抵達現場。",
            "你｜蘇晚晴？你在這裡嗎？\n？？？｜……誰？",
            "你｜我是市警局派來調查妳失蹤案的探長。\n晚晴｜不要……不要再過來了……",
            "你｜方局長派我來找妳，他一直在等妳的消息。\n晚晴｜……爺爺？",
            "你｜妳現在安全了，我們會帶妳離開這裡。\n晚晴｜真的……可以回去了嗎？",
            "晚晴｜我以為……不會有人找到我了……他一直告訴我，大家都覺得是書遠做的。",
            "晚晴｜他說只要案子結束，我就可以跟他一起離開這裡……",
            "你｜妳現在不用急著說明，先讓醫護人員確認妳的身體狀況。",
            "晚晴｜探長……書遠他……還好嗎？\n你｜他一直在找妳。"
        };
        LateBarnPages733(pages,0,()=>{
            s.Flag("barn");s.Flag("saved");
            s.Note("晚晴獲救｜移交醫療照護");
            Settle("成功救出蘇晚晴。市局接手後續調查。",0,0);
        });
    }
    void Settle(string message,int a,int b){
        string change=s.Change(a,b);if(s.end!=""){Ending();return;}
        if(s.r>=rules.pressure&&!s.Has("saved")){
            Begin(office);sound.Play(Cue.Phone);Art(paper,3,259,103,1080,697);
            T(U73("ui012"),409,184,748,74,43,gold);
            T(L("Res082"),409,272,793,108,28);
            int row=0;
            foreach(var option in rules.call){
                B(option.text,402,399+81*row++,794,()=>{
                    s.Flag(option.flag);
                    if(option.flag=="callShort")s.shortDay=s.day+1;
                    string diff=s.Change(option.r,option.j);
                    if(s.end!=""){Ending();return;}
                    Begin(office);Hud();Art(paper,3,259,103,1080,697);
                    T(U73("ui013"),409,204,748,74,43,gold);T(option.reply,409,318,793,178,32);
                    next=()=>Report(message,change+"   "+diff);
                    B(U73("ui014"),637,604,330,next);Toast(diff);
                },74,25,3);
            }
        }else Report(message,change);
    }
    void Report(string msg,string delta){
        if(s.end!=""){Ending();return;}
        if(s.leaked)s.Flag("leak"+s.day);
        int loss=D.decay;
        bool rumor=s.day==5&&s.Has("rumor4")&&!s.Has("correct");
        s.Change(-loss-(rumor?rules.rumorLoss:0),0);
        if(s.end!=""){Ending();return;}
        Begin(fields,0);Brief(96,175,928,550);
        T(string.Format(words733.log,s.day),144,223,832,86,46,"E0EBEA");
        Art(null,-1,144,324,832,1,"B5D4D256");
        T(string.Format(words733.summary,msg,delta,loss+(rumor?rules.rumorLoss:0),s.r,s.j,s.Rate),144,349,832,190,26,"E0EBEA").lineSpacing+=20;
        // Complete today's decay first. An early rescue skips the remaining investigation.
        s.day=s.day>=5&&s.Has("saved")?7:s.day+1;
        s.visitor=s.bonus=0;s.closed=s.leaked=false;proof.Clear();Store();
        next=Title;back=Menu;Link(U73("ui104"),144,584,610,next);
    }
 }
}
