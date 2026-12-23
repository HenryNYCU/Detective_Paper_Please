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
    string[] labels=>Skin.apps;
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
            var utterance=line.Substring(line.IndexOf('｜')+1);var tags=vocab.Where(k=>utterance.Contains(k)||aliases.Any(pair=>pair.Value==k&&utterance.Contains(pair.Key))).ToArray();
            yield return new EntryPage{url="record.local/"+n,title=line.Length<=25?line:line.Substring(0,25)+"…",by=Skin.sourceHint,date=s.sessions[idx],body=line,keys=tags};
        }
    }
    bool Available(EntryPage p)=>(p.requires==null||p.requires.All(s.Has))&&p.day<=s.day&&(string.IsNullOrEmpty(p.flag)||s.Has(p.flag))&&
        (string.IsNullOrEmpty(p.heard)||s.history.Any(t=>t.Contains(p.heard)));
    static string[] Split(string text)=>text.Split(new[]{' ','　','+'},StringSplitOptions.RemoveEmptyEntries).Select(Canon).Distinct().ToArray();
    void ResetPC(){
        folder=0;opened=-1;search="";urls.Clear();urls.Add("");cursor=photo=offset=0;windows.Clear();journal=false;
    }
    void Open(int id){
        var p=windows.Find(x=>x.id==id)??new Pane{id=id,x=Mathf.Max(105,210-(id-1)*52.4f),y=21+(id-1)*34.85f};
        windows.Remove(p);windows.Add(p);p.hidden=false;PC();
    }
    void OnDestroy(){Release733(autoSong);Release733(autoSans);if(scan)Destroy(scan);foreach(var t in ramps.Values)if(t)Destroy(t);ramps.Clear();}
    void PC(int app=0){
        if(app>0){Open(app);return;}
        bool entering=!atPC;Begin(office);atPC=true;if(entering)StartCoroutine(ZoomTerminal(view));back=()=>{journal=false;Desk();};
        Art(null,-1,0,0,1600,900,"030807D3");
        Art(Rim(),-1,108,16,1384,823);
        Art(terminalWallpaper?terminalWallpaper:office,-1,145,53,1310,697);
        Art(ScreenTint(),-1,145,53,1310,697);
        var seven=T("７",1103,344,195,279,192,"89CEB852",true);
        seven.fontStyle|=FontStyles.Italic;
        if(browserHeadingFont)seven.font=browserHeadingFont;
        var brand=T(Skin.network,1010,623,288,64,16,"8CBDA5");brand.alignment=TextAlignmentOptions.MidlineRight;brand.lineSpacing+=28;
        Art(taskSkin,-1,145,750,1310,52,taskSkin?"FFFFFF":"0F392E");
        Art(null,-1,145,750,1310,1,"79BC98");
        T("◇　07",161,750,75,52,17,green);
        T(string.Format(Skin.today,s.day),1352,750,86,52,17,green,true);
        var pics=new List<int>();
        if(s.Has("alley"))pics.Add(2);if(s.Has("track"))pics.Add(0);if(s.Has("barn"))pics.Add(3);
        float barX=238;
        for(int i=1;i<=(pics.Count>0?4:3);i++){
            int id=i;float y=92+(i-1)*133;
            var bg=Art(null,-1,158,y,183,93,"FFFFFF00");
            Icon(id,223,y+4);
            var label=T(labels[i],158,y+59,183,33,17.28f,green,true);
            var appHit=Hit(bg,()=>Open(id));
            appHit.enter=()=>{bg.color=C("B2EBC529");label.color=Color.white;};
            appHit.leave=()=>{bg.color=Color.clear;label.color=C(green);};
            var pane=windows.Find(win=>win.id==id);
            if(pane!=null){
                float width=id==1?86:102;
                TerminalButton(labels[i],barX,757,width,38,()=>Open(id),"FFFFFF00",17);
                if(!pane.hidden)Art(null,-1,barX,792,width,3,"95DAB3");
                barX+=width+4;
            }
        }
        var desktop=Box("Applications",0,0,1600,900);
        foreach(var win in windows.ToArray())if(!win.hidden){root=desktop;Window(win,pics);}
        root=ui;
        if(!scan){
            scan=new Texture2D(1,4,TextureFormat.RGBA32,false);scan.filterMode=FilterMode.Point;scan.wrapMode=TextureWrapMode.Repeat;
            scan.SetPixels(new[]{Color.white,Color.clear,Color.clear,Color.clear});scan.Apply();
        }
        Art(scan,-1,145,53,1310,749,"00170A24").uvRect=new Rect(0,0,1,187);
        T("PHOSPHOR　 /　 73",144,850,314,45,17.6f).characterSpacing+=13;
        if(!journal)B(U73("ui109"),1255,847,201,back,51,18,3);
        
        if(journal)DrawBook(()=>PC());
        else {
            var tip=Art(paper,2,535,855,520,268);
            tip.rectTransform.localEulerAngles=new Vector3(0,0,3);
            root=tip.rectTransform;Art(null,-1,68,0,21,92,"963C32");root=ui;
            var corner=Hit(tip,()=>Book(()=>PC()));var at=tip.rectTransform.anchoredPosition;
            corner.enter=()=>tip.rectTransform.anchoredPosition=at+Vector2.up*14;
            corner.leave=()=>tip.rectTransform.anchoredPosition=at;
            if(Lesson&&entering&&!windows.Any(p=>!p.hidden)){CreateThought(true);StartCoroutine(TypeTip(Absent.Length>0?HelpText():U73("ui110"),249.5f,138.5f));}
        }
    }
    System.Collections.IEnumerator ZoomTerminal(int token){
        for(float t=0;view==token&&t<.38f;t+=Time.unscaledDeltaTime){
            float k=Mathf.SmoothStep(.91f,1,t/.38f);
            ui.localScale=new Vector3(k,k,1);ui.anchoredPosition=new Vector2(800,-450)*(1-k);
            yield return null;
        }
        if(view==token){ui.localScale=Vector3.one;ui.anchoredPosition=Vector2.zero;}
    }
    void Icon(int id,float x,float y){
        if(icons!=null&&icons.Length>=id&&icons[id-1]){SetSprite(Art(null,-1,x,y,53,53),icons[id-1]);return;}
        if(id<=3){
            var icon=Resources.Load<Texture2D>("Rain732/App"+id+"_V2");
            if(!icon)icon=Resources.Load<Texture2D>("Rain732/App"+id);
            if(icon){Art(icon,-1,x,y,53,53);return;}
        }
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
        float w=pane.max?1310:1048,h=pane.max?697:578;
        
        int id=pane.id;
        root=pane.frame=Box(labels[id],145+(pane.max?0:pane.x),53+(pane.max?0:pane.y),w,h);
        void Raise(){pane.frame.SetAsLastSibling();windows.Remove(pane);windows.Add(pane);}
        pane.frame.gameObject.AddComponent<WindowFocus>().raise=Raise;
        Art(null,-1,7,10,w,h,"020E0D88");Art(null,-1,0,0,w,h,"91C8A5");
        Hit(Art(null,-1,1,40,w-2,h-41,Skin.terminalFill),Raise);
        var cap=Hit(Art(frameSkin,-1,1,1,w-126,39,frameSkin?"FFFFFF":Skin.windowBar),Raise);
        T(labels[id],15,1,w-152,39,Skin.terminalSize,"0D291B").fontStyle|=FontStyles.Bold;
        for(int j=0;j<3;j++)Art(null,-1,w-126+j*42,1,1,39,"214735");
        cap.drag=d=>{
            if(pane.max)return;
            pane.x=Mathf.Clamp(pane.x+d.x,0,1310-w);pane.y=Mathf.Clamp(pane.y-d.y,0,697-h);
            pane.frame.anchoredPosition=new Vector2(145+pane.x,-53-(pane.y));
        };
        B("−",w-125,1,41,()=>{pane.hidden=true;PC();},39,19,1);
        B(pane.max?"▣":"□",w-83,1,41,()=>{pane.max=!pane.max;PC();},39,19,1);
        B("×",w-41,1,40,()=>{
            if(id==3){opened=-1;folder=0;scrollY=0;}if(id==1){urls.Clear();urls.Add("");cursor=offset=0;search="";}

            windows.Remove(pane);PC();
        },39,19,1);
        if(id==1)Browser(w,h);
        if(id==2){
            Art(null,-1,15,54,w-30,h-68,"193D35");
            Art(null,-1,15,54,9,h-68,"9A8461");
            T(Skin.caseHeading,52,75,w-100,50,20,green);
            T(Skin.person,52,138,w-100,62,28,green);
            Art(null,-1,52,207,w-104,2,"91C8A5");
            var parent=root;
            var scroll=ScrollArea(52,223,w-104,h-253,330);
            var desc=T(Skin.caseBody,0,0,w-110,330,21,green);
            desc.lineSpacing+=26;desc.alignment=TextAlignmentOptions.TopLeft;
            float preferred=Mathf.Max(330,desc.GetPreferredValues(desc.text,w-110,100000).y+8);
            desc.rectTransform.sizeDelta=new Vector2(w-110,preferred);
            scroll.content.sizeDelta=new Vector2(w-104,preferred);root=parent;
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
        var parent=root;
        var bg=Art(inputSkin,-1,x,y,w,39,inputSkin?"FFFFFF":"001A14");
        bg.raycastTarget=true;bg.gameObject.SetActive(false);
        var input=bg.gameObject.AddComponent<TMP_InputField>();
        input.transition=Selectable.Transition.None;
        root=bg.rectTransform;
        var viewport=Box("Viewport",9,1,w-18,37);
        viewport.gameObject.AddComponent<RectMask2D>();root=viewport;
        var text=(TextMeshProUGUI)T("",0,0,w-18,37,Skin.terminalSize,"D2F5CF");
        text.enableAutoSizing=false;text.alignment=TextAlignmentOptions.Left;
        text.richText=false;text.textPreprocessor=new CompositionText();
        text.rectTransform.anchorMin=Vector2.zero;text.rectTransform.anchorMax=Vector2.one;
        text.rectTransform.offsetMin=Vector2.zero;text.rectTransform.offsetMax=Vector2.zero;
        input.textViewport=viewport;input.textComponent=text;input.fontAsset=text.font;
        input.targetGraphic=bg;input.lineType=TMP_InputField.LineType.SingleLine;
        input.richText=false;
        input.customCaretColor=true;input.caretColor=C("B3EECE");input.caretWidth=2;
        input.selectionColor=C("77B79C70");input.text=value;
        if(change!=null){
            var ghost=T(Skin.placeholder,0,0,w-18,37,19,"80A497");
            ghost.alignment=TextAlignmentOptions.Left;input.placeholder=ghost;
        }
        root=bg.rectTransform;
        var line=Art(null,-1,0,38,w,1,"79BC98");line.enabled=false;
        input.onSelect.AddListener(_=>{line.enabled=true;composing=false;bg.GetComponentInParent<WindowFocus>()?.raise?.Invoke();});
        input.onDeselect.AddListener(_=>{if(line)line.enabled=false;});
        input.onValueChanged.AddListener(t=>{sound.Play(Cue.Key);change?.Invoke(t);});
        input.onSubmit.AddListener(t=>{
            if(!bg||!bg.gameObject.activeInHierarchy||input.wasCanceled)return;
            if(composing||Time.frameCount<=composingFrame+1){StartCoroutine(ReturnFocus(input,view));return;}
            submit(t);
        });
        root=parent;bg.gameObject.SetActive(true);
    }
    System.Collections.IEnumerator ReturnFocus(TMP_InputField field,int token){
        yield return null;
        if(token==view&&field&&field.gameObject.activeInHierarchy)field.ActivateInputField();
    }
    void Browser(float w,float h){
        string url=urls[cursor];
        TerminalButton("←",15,53,40,39,()=>{if(cursor>0){cursor--;offset=0;PC();}});
        TerminalButton("→",55,53,40,39,()=>{if(cursor+1<urls.Count){cursor++;offset=0;PC();}});
        TerminalButton(Skin.home,95,53,56,39,()=>Go(""));
        InputBox(151,53,w-166,url.StartsWith("?")?"gaagle.local/"+url:url==""?"gaagle.local":url,null,t=>{
            var path=t.Trim();if(path.StartsWith("gaagle.local/"))path=path.Substring(13);
            if(path.StartsWith("?")){search=path.Substring(1);if(Split(search).Length>2){Toast(U73("ui033"));return;}}
            Go(path=="gaagle.local"?"":path);
        });
        float y=url==""?187:101;
        if(url==""){
            var logo=T("Gaagle",15,102,w-30,65,48,green,true);
            logo.fontStyle=FontStyles.Bold|FontStyles.Italic;logo.characterSpacing=-6;
            if(browserHeadingFont)logo.font=browserHeadingFont;
        }
        void Find(){if(Split(search).Length>2){Toast(U73("ui033"));return;}sound.Play(Cue.Search);Go("?"+search);}
        InputBox(15,y,w-91,search,t=>search=t,t=>{search=t;Find();});
        TerminalButton(U73("ui069"),w-75,y,60,39,Find,"356650");
        if(url==""){T(HelpText(),15,y+48,w-30,50,19,green);return;}
        if(url.StartsWith("?")){
            var words=Split(url.Substring(1));
            ListPages(IndexPages().Where(p=>words.Length>0&&words.Length<=2&&words.All(t=>p.keys.Contains(t))).ToList(),w,h);
        }else{
            var p=IndexPages().FirstOrDefault(a=>a.url==url);
            if(p==null)T(U73("ui070"),28,196,w-56,90,20,green);
            else{
                if(Lesson&&cursor>0&&urls[cursor-1].StartsWith("?")&&HasPair(urls[cursor-1].Substring(1))&&
                   p.keys.Contains("診所")&&p.keys.Contains("警車")){
                    s.Flag("taught");Store();Toast(U73("ui111"));
                }
                Read(p,w,h,152);
            }
        }
    }
    void ListPages(List<EntryPage> docs,float w,float h){
        var frame=root;
        string query=urls[cursor].Substring(1);
        var sc=ScrollArea(15,149,w-30,h-163,59+docs.Count*101);
        T(string.Format(Skin.results,query,docs.Count)+(Lesson&&HasPair(query)&&docs.Count>0?"　"+Skin.read:""),2,0,w-42,38,17,"A4CEBE");
        if(docs.Count==0)T(U73("ui071"),4,43,w-56,55,19,green);
        float y=42;
        foreach(var p in docs){
            var doc=p;
            var bg=Art(null,-1,0,y,w-34,99,"FFFFFF00");
            Art(null,-1,0,y,w-34,1,"91C8A577");
            var title=T(doc.title,9,y+4,w-55,32,19.5f,green);title.fontStyle|=FontStyles.Bold;
            var by=T(doc.by+"　"+doc.date,9,y+36,w-55,29,18,"A4CEBE");
            var excerpt=T(doc.body.Length>30?doc.body.Substring(0,30)+"…":doc.body,9,y+65,w-55,30,18,green);
            var hit=Hit(bg,()=>Go(doc.url));
            hit.enter=()=>{bg.color=C(Skin.hoverFill);title.color=by.color=excerpt.color=C("052419");};
            hit.leave=()=>{bg.color=Color.clear;title.color=excerpt.color=C(green);by.color=C("A4CEBE");};
            y+=101;
        }
        root=frame;
    }
    void Read(EntryPage p,float w,float h,float y){
        Art(null,-1,16,y,w-32,h-y-10,"174132");
        var panel=root;
        var content=ScrollArea(34,y+4,w-67,h-y-20,291);
        T(p.by+"　 /　"+p.date,9,0,w-94,36,19,green);
        T(p.title,9,38,w-94,50,30,green);
        var body=T(p.body,9,103,w-94,187,20.5f,green);
        body.alignment=TextAlignmentOptions.TopLeft;body.lineSpacing+=24;
        float length=body.GetPreferredValues(body.text,w-94,99999).y+20;
        body.rectTransform.sizeDelta=new Vector2(w-94,length);
        content.content.sizeDelta=new Vector2(w-67,Mathf.Max(h-y-20,103+length));
        root=panel;
    }
 }
}
