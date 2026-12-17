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
    bool pendingOnly;
    void Board(bool filing,int page=0,int pin=-1){
        Begin(paper,1);sound.Play(Cue.Pin);
        back=filing?(Action)Night:(Action)Desk;
        int filed=s.cards.Count(c=>c.mark>0);
        Art(null,-1,0,0,1600,900,"0D171AAA");
        T(U73("ui003")+filed+" / "+s.cards.Count+"　"+s.Rate+"%",60,24,690,70,32);
        B(pendingOnly?"全部資料":"未歸檔 "+(s.cards.Count-filed),750,28,259,()=>{pendingOnly=!pendingOnly;boardPan=Vector2.zero;Board(filing);});
        B(U73("ui004"),1030,28,199,()=>{boardPan=Vector2.zero;boardZoom=Mathf.Min(.94f,645f/(174*Mathf.Max(1,Mathf.CeilToInt(s.cards.Count/4f))));Board(filing);});
        B(U73("ui005"),1304,28,214,back);
        root=Box("案件板視野",0,106,1600,658);root.gameObject.AddComponent<UnityEngine.UI.RectMask2D>();
        var plane=Hit(Art(null,-1,0,0,1600,658,"0B111529"),()=>{});
        root=Box("調查線索",0,0,1600,658);var space=root;
        void Apply(){space.anchoredPosition=boardPan;space.localScale=new Vector3(boardZoom,boardZoom,1);}
        plane.drag=d=>{boardPan+=d;Apply();};
        plane.gameObject.AddComponent<BoardZoom>().change=d=>{float old=boardZoom;boardZoom=Mathf.Clamp(old*Mathf.Pow(1.11f,d),.17f,2.2f);boardPan+=(new Vector2(800,-329)-boardPan)*(1-boardZoom/old);Apply();};
        Apply();
        int start=0;
        var cards=s.cards;
        Vector2 Point(int i)=>new Vector2(40+i%4*439+cards[i].x,20+i/4*174+cards[i].y);
        var wires=new List<Action>();
        for(int i=0;i<cards.Count;i++)for(int j=i+1;j<cards.Count;j++){
            int a=i,b=j;if(pendingOnly&&(cards[i].mark>0||cards[j].mark>0))continue;if(!s.threads.Contains((start+i)+"-"+(start+j)))continue;
            var r=Art(null,-1,0,0,1,6,"992219").rectTransform;
            void Line(){var u=Point(a)+new Vector2(197,13);var d=Point(b)-Point(a);
                r.anchoredPosition=new Vector2(u.x,-u.y);r.sizeDelta=new Vector2(d.magnitude,6);
                r.localEulerAngles=new Vector3(0,0,-Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg);}
            wires.Add(Line);Line();
        }
        if(cards.Count==0)Art(paper,2,360,291,880,243);
        if(cards.Count==0)T(L("Res059"),416,360,769,90,34,ink,true);
        for(int i=0;i<cards.Count;i++){
            int n=i,id=i+start;var c=cards[i];if(pendingOnly&&c.mark>0)continue;var p=Point(i);
            root=Box("線索 "+id,p.x,p.y,400,131);var tile=root;
            bool exhibit=c.body.StartsWith("E");
            var card=exhibit?Art(null,-1,0,0,400,131,"BACFCA"):Art(paper,2,0,0,400,131);
            if(exhibit)Art(proofImages[c.body[1]-'0'],-1,12,44,55,55);
            T(c.body,exhibit?68:26,26,exhibit?322:348,56,26,ink,true);
            int mark=filing?draft[id]:c.rating;
            T((c.mark>0?"已歸檔　":"")+new[]{"待查","可信","存疑","待查"}[mark],56,81,290,39,22,"8F3724",true);
            T("●",173,-7,54,41,32,pin==id?"FFF260":"BB3127",true);
            var h=Hit(card,()=>ReviewCard(id,filing,page));Hit(Art(null,-1,170,0,61,30,"FFFFFF00"),()=>{
                
                if(pin<0){Board(filing,page,id);return;}
                if(pin!=id){string k=Math.Min(pin,id)+"-"+Math.Max(pin,id);if(!s.threads.Remove(k))s.threads.Add(k);}
                Board(filing,page);
            });
            h.drag=d=>{
                tile.SetAsLastSibling();
                c.x+=d.x/boardZoom;c.y-=d.y/boardZoom;
                var z=Point(n);tile.anchoredPosition=new Vector2(z.x,-z.y);foreach(var w in wires)w();};
            root=space;
        }
        root=ui;
        T(filing?"一次歸檔全部線索，待查也計入。確認後結束今晚。":"點紙張判斷，拖空白處平移，滾輪縮放。點兩枚圖釘可連線或取消。",61,786,855, 80,25);
        if(!filing)B(U73("ui006"),1150,795,322,()=>{foreach(var c in cards)c.x=c.y=0;boardPan=Vector2.zero;Board(false);});
        if(filing)B(L("Res062"),920,795,543,()=>{
            for(int i=0;i<draft.Count;i++){s.cards[i].mark=draft[i]==0?3:draft[i];s.cards[i].rating=s.cards[i].mark;}
            sound.Play(Cue.File);Settle(L("Res063"),0,rules.archiveJ);},80,27);
    }
    void Night(){
        s.nightSource=true;
        Begin(office);Hud();back=Desk;sound.Play(Cue.Evening);sound.Play(s.day==4?Cue.Phone:Cue.Night);
        Art(paper,3,307,111,986,739);
        T(L("Res064"),418,183,780,78,38,gold);
        T((s.day==4?L("Res065"):L("Res066"))+"　已歸檔 "+s.Rate+"%　第五天查核需達 70%。",419,266,762,75,26);
        B(U73("ui007"),440,365,709,()=>{draft=s.cards.Select(c=>c.rating).ToList();Board(true);},73,30,3);
        B(L("Res067"),440,451,709,()=>{
            bool caught=s.day>=4&&!s.closed&&(s.Has("watch")||s.day>=5);
            if(caught)s.Flag("E6");Settle(caught?L("Res068"):L("Res069"),rules.patrolR,0);
        },75,30,3);
        if(s.day>=2)B(U73("ui008"),440,540,709,Field,76,30,3);
        B(U73("ui009"),645,681,310,Desk);
    }
    void Barn(){
        Place();back=Explore;Art(null,-1,0,580,1600,320,"051017EE");
        if(s.Has("alert")||s.Has("escort")||s.Has("saved")){
            T(L("Res076"),110,627,1300,81,38);
            B(U73("ui010"),109,738,374,()=>{s.Flag("barn");Settle(L("Res077"),0,0);});return;
        }
        T(L("Res078"),110,627,1300,81,38);
        B(L("Res079"),109,746,380,()=>{s.Flag("barn");s.Flag("saved");Settle(L("Res080"),0,0);});
        B(U73("ui011"),541,746,376,()=>{s.Flag("barn");if(rules.reportAlerts)s.Flag("alert");else s.Flag("saved");Settle(L(rules.reportAlerts?"Res081":"Res080"),0,0);});
    }
    void Settle(string message,int a,int b){
        string change=s.Change(a,b);if(s.end!=""){Ending();return;}
        if(s.r>=rules.pressure){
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
        Begin(office);Hud();Art(paper,2,330,118,940,685);
        T(U73("ui015")+s.day+L("Res085"),456,204,700,86,44,ink);
        T(msg+"\n"+delta+L("Res086")+loss+(rumor?L("Res087"):"")+L("Res088")+s.Rate+"%"+(s.bonus>0?L("Res089"):""),459,313,687,277,30,ink);
        next=()=>{s.day++;s.visitor=s.bonus=0;s.closed=s.leaked=false;proof.Clear();Store();Title();};
        B(U73("ui016"),633,647,334,next);
    }
 }
}
