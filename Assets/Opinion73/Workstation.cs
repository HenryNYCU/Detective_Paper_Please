using System;
using System.Linq;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace RainSevenThree {
 public partial class RainGame {
    class Pane { public int id; public bool hidden,max; public float x,y; public RectTransform frame; }
    readonly List<Pane> windows=new List<Pane>();
    readonly List<string> urls=new List<string>{""};
    readonly string[] labels={"","Gaagle","案件資料","訪談紀錄","現場相片"};
    int cursor,photo,offset;
    string search="";
    Texture2D scan;
    EntryPage[] pages;
    IEnumerable<EntryPage> IndexPages(){
        foreach(var page in pages)if(Available(page))yield return page;
        for(int n=0;n<s.history.Count;n++){
            var line=s.history[n];
            int idx=s.offsets.FindLastIndex(k=>k<=n);
            if(idx<0||idx>=s.sessions.Count)continue;
            var tags=vocab.Where(k=>line.Contains(k)||aliases.Any(pair=>pair.Value==k&&line.Contains(pair.Key))).ToArray();
            yield return new EntryPage{url="record.local/"+n,title=line.Length<=25?line:line.Substring(0,25)+"…",by="訪談摘錄，尚待核實",date=s.sessions[idx],body=line,keys=tags};
        }
    }
    bool Available(EntryPage p)=>(p.requires==null||p.requires.All(s.Has))&&p.day<=s.day&&(string.IsNullOrEmpty(p.flag)||s.Has(p.flag))&&
        (string.IsNullOrEmpty(p.heard)||s.history.Any(t=>t.Contains(p.heard)));
    static string[] Split(string text)=>text.Split(new[]{' ','　','+'},StringSplitOptions.RemoveEmptyEntries).Select(Canon).Distinct().ToArray();
    void ResetPC(){
        folder=0;opened=-1;search="";urls.Clear();urls.Add("");cursor=photo=offset=0;windows.Clear();journal=false;
    }
    void Open(int id){
        var p=windows.Find(x=>x.id==id)??new Pane{id=id,x=151-id*32,y=id*25};
        windows.Remove(p);windows.Add(p);p.hidden=false;PC();
    }
    void OnDestroy(){if(scan)Destroy(scan);}
    void PC(int app=0){
        if(app>0){Open(app);return;}
        Begin(office);atPC=true;back=()=>{journal=false;Desk();};
        Art(null,-1,0,0,1600,900,"030E15D8");
        Art(null,-1,115,20,1370,804,"A99D83");Art(null,-1,125,30,1350,778,"514D40");
        Art(office,-1,140,47,1320,751,"346955");Art(null,-1,140,47,1320,751,"02291ED5");
        T("７",862,321,345,285,229,"74A08D",true);
        T("R A I N    /    O S",961,567,253,54,24,green);
        float bar=747;
        Art(null,-1,140,bar,1320,51,"153F32");
        T("07",148,bar,80,50,21,green,true);
        var pics=new List<int>();
        if(s.Has("alley"))pics.Add(2);if(s.Has("track"))pics.Add(0);if(s.Has("barn"))pics.Add(3);
        for(int i=1;i<=(pics.Count>0?4:3);i++){
            int id=i;float y=76+(i-1)*136;
            Icon(id,180,y);
            B(labels[i],147,y+65,144,()=>Open(id),42,20,2);
            Hit(Art(null,-1,157,y,129,65,"FFFFFF00"),()=>Open(id));
            if(windows.Any(w=>w.id==id))B(labels[id],237+(id-1)*191,bar+2,180,()=>Open(id),42,21,2);
        }
        foreach(var win in windows.ToArray())if(!win.hidden)Window(win,pics);
        if(!scan){
            scan=new Texture2D(1,4,TextureFormat.RGBA32,false);scan.filterMode=FilterMode.Point;scan.wrapMode=TextureWrapMode.Repeat;
            scan.SetPixels(new[]{Color.white,Color.clear,Color.clear,Color.clear});scan.Apply();
        }
        Art(scan,-1,140,47,1320,751,"001A1133").uvRect=new Rect(0,0,1,187);
        T("PHOSPHOR   /   73",148,837,314,54,20);
        if(!journal)B(U73("ui065"),1200,837,246,back,54,22,3);
        if(journal)DrawBook(()=>PC());
        else {
            var tip=Art(paper,2,535,855,520,268);
            tip.rectTransform.localEulerAngles=new Vector3(0,0,3);
            Hit(tip,()=>Book(()=>PC()));
        }
    }
    void Icon(int id,float x,float y){
        if(icons!=null&&icons.Length>=id&&icons[id-1]){SetSprite(Art(null,-1,x,y,64,64),icons[id-1]);return;}
        void Bar(float dx,float dy,float w,float h){Art(null,-1,x+dx,y+dy,w,h,"A2E2BD");}
        if(id==1){
            T("○",x,y-15,56,73,63,green,true);
            Art(null,-1,x+43,y+38,8,26,"A2E2BD").rectTransform.localEulerAngles=new Vector3(0,0,40);
        }else{
            Bar(0,9,62,48);Art(null,-1,x+4,y+13,54,40,"12392D");
            if(id==2){Bar(0,3,26,8);Bar(10,25,41,5);Bar(10,37,28,4);}
            else {Bar(10,19,42,5);Bar(10,29,16,17);Bar(31,30,21,4);Bar(31,40,21,4);}
        }
    }
    public Sprite[] icons=new Sprite[3];
    void Window(Pane pane,List<int> pics){
        float w=pane.max?1320:1060,h=pane.max?700:569;
        
        int id=pane.id;
        root=pane.frame=Box(labels[id],140+(pane.max?0:pane.x),47+(pane.max?0:pane.y),w,h);
        void Raise(){pane.frame.SetAsLastSibling();windows.Remove(pane);windows.Add(pane);}
        pane.frame.gameObject.AddComponent<WindowFocus>().raise=Raise;
        Art(null,-1,0,0,w,h,"8FBFA3");
        Hit(Art(null,-1,2,42,w-4,h-44,"09291E"),Raise);
        var cap=Hit(Art(null,-1,0,0,w-160,42,"A1CDB3"),Raise);
        T(labels[id],15,0,w-173,42,22,"072D20");
        cap.drag=d=>{
            if(pane.max)return;
            pane.x=Mathf.Clamp(pane.x+d.x,0,1320-w);pane.y=Mathf.Clamp(pane.y-d.y,0,700-h);
            pane.frame.anchoredPosition=new Vector2(140+pane.x,-47-(pane.y));
        };
        B("−",w-154,0,47,()=>{pane.hidden=true;PC();},42,24,1);
        B(pane.max?"▣":"□",w-104,0,47,()=>{pane.max=!pane.max;PC();},42,24,1);
        B("×",w-54,0,47,()=>{
            if(id==3){opened=-1;folder=0;scrollY=0;}if(id==1){urls.Clear();urls.Add("");cursor=offset=0;search="";}

            windows.Remove(pane);PC();
        },42,25,1);
        if(id==1)Browser(w,h);
        if(id==2){
            Art(null,-1,39,69,8,h-96,"B69762");
            T(U73("ui066"),80,60,w-120,49,30,green);
            var parent=root;
            ScrollArea(80,111,w-127,h-125,342);
            T(L("Rai030"),0,0,w-131,336,24,cream);root=parent;
        }
        if(id==3)Records(w,h);if(id==4&&pics.Count>0){
            photo%=pics.Count;Art(night,pics[photo],70,69,w-140,h-157);
            B(U73("ui067"),w-221,h-75,199,()=>{photo++;PC();},58,23,2);
        }
        root=ui;
    }
    void Go(string url){
        urls.RemoveRange(cursor+1,urls.Count-cursor-1);urls.Add(url);cursor++;offset=0;PC();
    }
    void InputBox(float x,float y,float w,string value,Action<string> change,Action<string> submit){
        var bg=Art(null,-1,x,y,w,48,"154B38");bg.raycastTarget=true;bg.gameObject.SetActive(false);
        var input=bg.gameObject.AddComponent<TMP_InputField>();
        input.onSelect.AddListener(_=>bg.GetComponentInParent<WindowFocus>()?.raise?.Invoke());
        var text=(TextMeshProUGUI)T("",x+10,y,w-20,48,22,green);text.richText=false;
        text.transform.SetParent(bg.transform,true);
        input.textViewport=bg.rectTransform;input.textComponent=text;input.fontAsset=font;input.targetGraphic=bg;
        input.customCaretColor=true;input.caretColor=C(green);input.text=value;
        input.onValueChanged.AddListener(t=>{sound.Play(Cue.Key);change?.Invoke(t);});
        input.onSubmit.AddListener(t=>{if(bg&&bg.gameObject.activeInHierarchy)submit(t);});
        bg.gameObject.SetActive(true);
    }
    void Browser(float w,float h){
        string url=urls[cursor];
        B("←",10,48,57,()=>{if(cursor>0){cursor--;offset=0;PC();}},48,25,2);
        B("→",68,48,57,()=>{if(cursor+1<urls.Count){cursor++;offset=0;PC();}},48,25,2);
        B(U73("ui068"),132,48,91,()=>Go(""),48,21,2);
        InputBox(227,48,w-241,url==""?"gaagle.local":url,null,t=>Go(t=="gaagle.local"?"":t.Trim()));
        float y=url==""?202:110;
        if(url=="")T("Gaagle",50,102,w-100,95,60,green,true);
        void Find(){if(Split(search).Length>2){Toast(U73("ui033"));return;}sound.Play(Cue.Search);Go("?"+search);}
        InputBox(16,y,w-150,search,t=>search=t,t=>{search=t;Find();});
        B(U73("ui069"),w-129,y,115,Find,49,23,2);
        if(url==""){T(assist&&s.day==1&&s.visitor==1&&!s.Has("taught")?"按 N 點診所與警車，搜尋後點開資料。":"按 N 拿出紙本，點選一至兩詞。漏記可從訪談紀錄補收。",34,y+54,w-68,59,23,green,true);return;}
        if(url.StartsWith("?")){
            var words=Split(url.Substring(1));
            ListPages(IndexPages().Where(p=>words.Length>0&&words.Length<=2&&words.All(t=>p.keys.Contains(t))).ToList(),w,h);
        }else{
            var p=IndexPages().FirstOrDefault(a=>a.url==url);
            if(p==null)T(U73("ui070"),28,196,w-56,90,24,green);else {if(cursor>0&&urls[cursor-1].StartsWith("?")&&urls[cursor-1].Contains("診所")&&urls[cursor-1].Contains("警車"))s.Flag("taught");Read(p,w,h,173);}
        }
    }
    void ListPages(List<EntryPage> docs,float w,float h){
        if(docs.Count==0)T(U73("ui071"),34,167,w-68,70,23,green);
        int limit=Math.Max(1,Math.Min(4,(int)((h-218)/70)));
        if(offset>=docs.Count)offset=0;
        float y=165;
        foreach(var p in docs.Skip(offset).Take(limit)){
            B(p.title+"　 /　"+p.by,29,y,w-58,()=>Go(p.url),63,22,2);y+=70;
        }
        if(offset>0||docs.Count>limit)B(U73("ui072"),w-192,h-54,137,()=>{
            offset=offset+limit>=docs.Count?0:offset+limit;PC();
        },46,23,2);
    }
    void Read(EntryPage p,float w,float h,float y){
        Art(null,-1,16,y,w-32,h-y-10,"174132");
        var panel=root;
        var content=ScrollArea(34,y+4,w-67,h-y-20,291);
        T(p.by+"　 /　"+p.date,9,0,w-94,36,19,green);
        T(p.title,9,38,w-94,50,30,green);
        T(p.body,9,89,w-94,187,23,green);
        root=panel;
    }
 }
}
