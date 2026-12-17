using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.EventSystems;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace RainSevenThree {
 public partial class RainGame:MonoBehaviour {
    public TextAsset rulesData; Rules rules;
    public TMP_FontAsset font;
    public Texture2D office,film,faces,paper,night;
    public TextAsset[] scripts;
    public SoundDesk sound;
    public RectTransform stage,world,ui,overlay;
    const string cream="FFE9BE",gold="F8BE70",ink="39281F",green="B3EECE",save="RainSevenThree.slot1";
    CaseState s=new CaseState();
    Episode[] days;
    Episode D=>days[s.day-1];
    RectTransform root,scene;
    Action back,next;
    TMP_Text typing,hint,notice;
    float idle,started,typed;
    bool pan,fast,assist=true;
    string[] hints;
    int view;
    CanvasGroup transition;
    RectTransform focus;
    bool push;
    float focusX;
    void PushIn(RectTransform picture){
        focus=picture;focusX=picture.anchoredPosition.x;push=true;
    }
    static Color C(string hex){ColorUtility.TryParseHtmlString("#"+hex,out Color c);return c;}
    RectTransform Box(string n,float x,float y,float w,float h){
        var r=(RectTransform)new GameObject(n,typeof(RectTransform)).transform;
        r.SetParent(root,false);r.anchorMin=r.anchorMax=r.pivot=new Vector2(0,1);
        r.anchoredPosition=new Vector2(x,-y);r.sizeDelta=new Vector2(w,h);return r;
    }
    RawImage Art(Texture tex,int index,float x,float y,float w,float h,string color="FFFFFF"){
        if(tex==paper&&index==3){tex=briefFill?briefFill:Ramp("031117F1","061017DD");index=-1;}
        var a=Box(tex?tex.name:"Shade",x,y,w,h).gameObject.AddComponent<RawImage>();
        a.texture=tex;a.color=C(color);a.raycastTarget=false;
        if(tex==paper&&index==1&&boardSurface){a.texture=boardSurface;return a;}
        if(tex==paper&&index==1){a.uvRect=new Rect(.529f,.538f,.442f,.423f);return a;}
        if(index>=0){float cols=(tex==faces||tex==guests)?3:2;
          a.uvRect=new Rect(index%(int)cols/cols+.004f,index<(int)cols ? .504f:.004f,1/cols-.008f,.492f);}
        return a;
    }
    TMP_Text T(string str,float x,float y,float w,float h,float size=27,string col=cream,bool center=false){
        var t=Box("文字",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        var profile=atPC?terminalType:size>=40?headingType:bodyType;t.font=profile.asset?profile.asset:font;t.characterSpacing=profile.tracking;t.lineSpacing=profile.leading;t.fontStyle=profile.style;size*=Mathf.Max(.5f,profile.scale);t.fontSize=size;t.enableAutoSizing=true;t.fontSizeMin=size*.7f;t.fontSizeMax=size;
        t.alignment=center?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;if(y==0&&h==56&&headsUpFont)t.font=headsUpFont;
        if(journal&&journalRoot&&root.IsChildOf(journalRoot))t.font=notebookTypeface?notebookTypeface:bodyType.asset?bodyType.asset:font;
        t.raycastTarget=false;t.color=C(col);t.text=Caption(str);return t;
    }
    Handle Hit(Graphic a,Action action){
        a.raycastTarget=true;var b=a.gameObject.AddComponent<Handle>();
        b.click=()=>{idle=0;sound.Play(Cue.Select);action?.Invoke();};return b;
    }
    Handle B(string label,float x,float y,float w,Action act,float h=62,int size=25,int style=0){
        RawImage a;
        if(style==0&&keyPrefab){
            a=Instantiate(keyPrefab,root,false);a.name=label;if(!a.texture)a.color=Color.clear;
            a.rectTransform.anchoredPosition=new Vector2(x,-y);a.rectTransform.sizeDelta=new Vector2(w,h);
        }else a=Art(null,-1,x,y,w,h,"FFFFFF00");
        var t=T(label,x+8,y+2,w-16,h-4,size,style==1?ink:style==2?green:cream,true);
        if(style==0||style==3){t.color=menuColor;t.characterSpacing+=6;if(menuTypeface)t.font=menuTypeface;}
        var b=Hit(a,act);var color=t.color;var normal=a.color;
        b.enter=()=>{t.color=C(style==1?"96351B":"FFFFFF");a.color=C(style==1?"B88E5229":style==2?"89D2AF38":"8BC8D326");};
        b.leave=()=>{t.color=color;a.color=normal;};return b;
    }
    void Clear(RectTransform p){
        foreach(Transform c in p){c.gameObject.SetActive(false);Destroy(c.gameObject);}
    }
    void Begin(Texture tex=null,int frame=-1,bool move=false){
        var fadeWorld=world.GetComponent<CanvasGroup>();if(fadeWorld)fadeWorld.alpha=1;
        hoverBox=null;hovered=null;thought=null;ui.localScale=Vector3.one;ui.anchoredPosition=Vector2.zero;world.localScale=Vector3.one;world.anchoredPosition=Vector2.zero;atPC=false;if(tex!=office)journal=false;Clear(world);Clear(ui);Clear(overlay);view++;idle=started=typed=0;next=back=null;typing=hint=null;pan=move;
        push=false;root=world;scene=Art(tex,frame,move?-72:0,0,move?1744:1600,900,tex?"FFFFFF":"080C10").rectTransform;
        root=ui;
        if(tex==office){
            OfficeLayers(move);
            float factor=Skin.officeScale;
            foreach(var layer in new[]{scene,foreground}){
                layer.sizeDelta=new Vector2(1600*factor,900*factor);
                layer.anchoredPosition=new Vector2(800*(1-factor),450*(factor-1));
            }
        }
        if(transition)transition.alpha=1f;
    }
    void Toast(string str){
        if(string.IsNullOrEmpty(str))return;
        Clear(overlay);var p=root;root=overlay;
        Art(paper,3,456,atPC?831:88,688,58);notice=T(str,473,atPC?833:90,654,54,20,"E0EBEA",true);
        root=p;overlay.GetComponent<CanvasGroup>().alpha=1;toastTime=Time.unscaledTime;
    }
    float toastTime;
    RawImage warningLeft,warningRight;
    void Hud(){
        if(s.r<20||s.j<20){
            warningLeft=Art(null,-1,0,78,10,822,"BE3627");
            warningRight=Art(null,-1,1590,78,10,822,"BE3627");
        }
        Art(null,-1,0,0,1600,56,"051017F5");Art(null,-1,0,55,1600,1,"BC98795E");
        T(U73("ui015")+s.day+L("Rai001")+D.title,55,0,425,56,19,gold);
        T(L("Rai002")+s.r,619,0,182,56,19,s.r<20?"FF805B":cream);
        T(L("Rai003")+s.j,757,0,182,56,19,s.j<20?"FF805B":cream);
        T(L("Rai004")+(D.opinion+s.bonus)+"%",1174,0,124,56,19,cream);
        if(s.r<20||s.j<20)T(s.r<20?L("Rai005"):L("Rai006"),399,12,197,53,21,"FF7854",true);
        Art(null,-1,1299,27,245,6,"50423A");
        Art(null,-1,1299,27,2.45f*(D.opinion+s.bonus),6,"CD6C47");
    }
    void Start(){
        transition=ui.gameObject.AddComponent<CanvasGroup>();
        ReadScript();rules=JsonUtility.FromJson<Rules>(rulesData.text);CaseState.config=rules;ApplyPrefs();pages=JsonUtility.FromJson<Archive>(sites.text).pages;
        days=scripts.Select(a=>JsonUtility.FromJson<Episode>(a.text)).ToArray();
        assist=PlayerPrefs.GetInt(save+"guide",1)==1;fast=PlayerPrefs.GetInt(save+"speed")==1;
        Menu();
    }
    void Store(){PlayerPrefs.SetString(save,JsonUtility.ToJson(s));PlayerPrefs.Save();}
    void Update(){if(s.Count>lastProof){lastProof=s.Count;var item=s.cards.LastOrDefault(c=>c.body.StartsWith("E"));if(item!=null){Toast(U73("ui048")+item.body);int n=item.body.Length>1?item.body[1]-48:0;if(n>0&&n<proofImages.Length){var parent=root;root=overlay;Art(proofImages[n],-1,378,atPC?821:78,78,78);root=parent;}}}else lastProof=s.Count;
        float dt=Time.unscaledDeltaTime;started+=dt;idle+=dt;
        overlay.GetComponent<CanvasGroup>().alpha=Mathf.Clamp01((toastTime+2-Time.unscaledTime)*3);
        bool esc=false,ok=false,paperKey=false;float x=.5f;
#if ENABLE_INPUT_SYSTEM
        var k=Keyboard.current;
        if(k!=null){paperKey=k.nKey.wasPressedThisFrame;esc=k.escapeKey.wasPressedThisFrame;ok=k.enterKey.wasPressedThisFrame||k.spaceKey.wasPressedThisFrame;}
        if(Mouse.current!=null)x=Mouse.current.position.ReadValue().x/Screen.width;
#elif ENABLE_LEGACY_INPUT_MANAGER
        paperKey=Input.GetKeyDown(KeyCode.N);esc=Input.GetKeyDown(KeyCode.Escape);ok=Input.GetKeyDown(KeyCode.Return)||Input.GetKeyDown(KeyCode.Space);x=Input.mousePosition.x/Screen.width;
#endif
        transition.alpha=Mathf.Min(1,transition.alpha+dt*3);
        if(push&&focus){
            float f=Mathf.SmoothStep(0,1,Mathf.Clamp01(started/1.8f))*.036f;
            focus.localScale=new Vector3(1+f,1+f,1);
            focus.anchoredPosition=new Vector2(focusX-focus.sizeDelta.x*f/2,focus.sizeDelta.y*f/2);
        }
        overlay.anchoredPosition=Vector2.up*(1-overlay.GetComponent<CanvasGroup>().alpha)*21;
        TrackPointer();
        if(pan&&!journal&&hovered==null){
            float offset=Mathf.Clamp((x-.5f)*2,-1,1);
            scene.anchoredPosition=Vector2.Lerp(scene.anchoredPosition,new Vector2(800*(1-Skin.officeScale)-32*offset,450*(Skin.officeScale-1)),4*dt);
            foreground.anchoredPosition=Vector2.Lerp(foreground.anchoredPosition,new Vector2(800*(1-Skin.officeScale)-40*offset,450*(Skin.officeScale-1)),6*dt);
        }
        if(hint&&!journal&&idle>6&&!Lesson){
            var slot=idle>=60?2:idle>=30?1:0;
            float gap=idle-(slot==2?60:slot==1?30:15);
            hint.text=assist&&gap>=0&&gap<5?(s.briefed?hints[slot]:L("Rai025")):"";
        }
        if(arrow&&typing){
            arrow.enabled=typed>=plainLength;
            arrow.rectTransform.anchoredPosition=new Vector2(1435,-826+5*Mathf.Sin(Time.unscaledTime*3));
        }
        if(warningLeft&&warningRight)warningLeft.color=warningRight.color=new Color(.87f,.18f,.1f,.47f+.38f*Mathf.Sin(Time.unscaledTime*3.6f));
        if(typing){typed+=dt*(fast?95:34);typing.maxVisibleCharacters=(int)typed;}
        if(atPC&&(Editing()||Time.frameCount<=composingFrame+1))return;
        if(paperKey&&(atPC||(pan&&hint&&s.briefed))){
            var selected=EventSystem.current?EventSystem.current.currentSelectedGameObject:null;
            if(!selected||!selected.GetComponentInParent<TMP_InputField>()){
                if(journal)back?.Invoke();else if(atPC)Book(()=>PC());else Book(Desk);
            }
            return;
        }
        if(esc)back?.Invoke();else if(ok&&started>.13f&&!atPC&&!journal)next?.Invoke();
    }
    void Menu(){
        proof.Clear();ResetPC();
        Begin(titleBackdrop?titleBackdrop:fields,titleBackdrop?-1:0);sound.Play(Cue.Rain);sound.Play(Cue.Opening);
        transition.alpha=0;
        Art(Ramp("010910AE","01091000"),-1,0,0,1170,900);Rain731();
        bool resume=PlayerPrefs.HasKey(save);
        float y=resume?303:334;
        var title=T(L("Rai008").Replace("<b>","").Replace("</b>",""),144,y-78,910,130,86.4f);
        title.color=captionColor;title.characterSpacing+=17;title.rectTransform.localScale=new Vector3(1,1.16f,1);
        Link(U73("ui090"),144,y+204,332,()=>{if(resume)Confirm();else New();});
        if(resume)Link(U73("ui091"),144,y+266,332,()=>{s=JsonUtility.FromJson<CaseState>(PlayerPrefs.GetString(save));Desk();});
        Link(U73("ui050"),144,resume?y+328:y+266,332,Settings);
#if !UNITY_EDITOR
        Link(U73("ui049"),144,770,244,()=>Application.Quit(),18,48);
#endif
    }
    void Confirm(){
        Begin(office);Art(paper,2,375,240,850,420);T(L("Rai015"),450,300,700,120,36,ink,true);
        B(U73("ui051"),475,491,290,Menu,62,25,1);B(U73("ui052"),825,491,290,New,62,25,1);back=Menu;
    }
    void New(){finalTarget=null;confirmWindow=0;knocked=null;s=new CaseState{r=rules.rep,j=rules.justice};proof.Clear();ResetPC();Intro(0);}
    void Intro(int i){
        if(i==3){Title();return;}var frame=introFrames!=null&&i<introFrames.Length?introFrames[i]:null;Begin(frame?frame:film,frame?-1:i);PushIn(scene);transition.alpha=0;Letterbox731();
        if(i<2)Rain731();
        Art(null,-1,0,756,1600,144,"04070B");
        T(new[]{L("Rai016"),L("Rai017"),L("Rai018")}[i],56,761,864,134,22.08f,"E4E5DA");
        next=()=>Intro(i+1);Hit(Art(null,-1,0,0,1600,900,"FFFFFF00"),next);
        B(U73("ui053"),930,800,145,Title,55,22,3);
        B(i==2?Skin.door:Skin.forward,1390,800,154,next,55,22,3);back=Title;
    }
    void Title(){
        if(s.day==1){Begin(office);foreground.gameObject.SetActive(false);Art(null,-1,0,0,1600,900,"030811AB");}else Begin();T(U73("ui054")+s.day+"  天",400,269,800,67,29,gold,true);T(D.title,280,357,1040,133,88,cream,true).characterSpacing+=11;
        T(D.narration,250,493,1100,85,27,cream,true);
        next=Desk;B(U73("ui055"),643,603,314,Desk,68,28,3);
    }
    bool Done=>s.visitor>=D.visits.Length-(s.shortDay==s.day?1:0);
    string Outside=>s.closed?Skin.closed:s.day==1?L("Rai019"):s.day<=3?L("Rai020"):s.day<=5?L("Rai021"):L("Rai022");
    void CloseWindow(Action resume){
        if(s.closed)return;if(s.day==1){Toast(L("Rai019"));return;}if(confirmWindow!=s.day){confirmWindow=s.day;Toast(U73("ui056"));return;}
        s.closed=true;drawingCurtain=true;
        if(resume==(Action)Talk&&lines!=null)for(int i=lines.Count-1;i>pos;i--)if(lines[i].StartsWith("窗外｜"))lines.RemoveAt(i);
        sound.Play(Cue.Window);var diff=s.Change(rules.curtain,0);
        if(s.end!="")Ending();else{float prior=typed;resume();if(typing)typed=prior;Toast(L("Rai023")+diff);}
    }
    void Desk(){
        s.nightSource=false;
        if(s.end!=""){Ending();return;}
        if(s.day==7){ReportOpening();return;}
        if(s.day==4&&s.Has("leak3")&&!s.Has("morningCorrected")&&!s.Has("morningIgnored")){
            Begin(office);Hud();Art(paper,3,371,199,858,498);
            T(rules.morning,439,254,720,128,35);
            int row=0;
            foreach(var a in rules.responses)B(a.text,447,428+90*row++,700,()=>{
                s.Flag(a.flag);string diff=s.Change(a.r,a.j);Desk();Toast(diff);
            });
            return;
        }
        journal=false;Store();Begin(office,-1,true);Hud();sound.Play(Cue.Room);sound.Play(Cue.Interview);
        if(!s.briefed){
            Target(5,L("Sta138"),Letter);next=Letter;
            StartCoroutine(Pulse(289,788,false,view));
        }else{
            Props();
            if(s.day>=2&&!s.closed)sound.Play(Cue.Steps);
        }
        SetupDesk();
        idleText="";if(assist&&s.day==2&&s.visitor==0)Toast(U73("ui057"));
        if(Lesson){hint.text=L("Rai028")+"　"+(Absent.Length>0?HelpText():U73("ui110"));StartCoroutine(Pulse(1310,448,false,view));}
        if(assist&&s.day==1&&s.visitor==1&&s.Has("taught")&&!s.Has("board732")){
            s.Flag("board732");hint.text=U73("ui074");StartCoroutine(Pulse(1360,189,false,view));
        }
        if(Done)hint.text=L("Rai026");
        back=()=>{Store();Menu();};
    }
    void Guide(){
        Begin(office);Art(paper,3,365,151,870,602);
        T(U73("ui058"),438,210,716,63,40);
        T(Skin.guide,438,298,711,237,27);
        B(U73("ui059")+(assist?"開":"關"),438,583,318,()=>{assist=!assist;PlayerPrefs.SetInt(save+"guide",assist?1:0);Guide();});
        B(U73("ui005"),809,583,300,Desk);back=Desk;
    }
    void Letter(){
        Begin(office);sound.Play(Cue.Page);
        Art(null,-1,358,46,896,828,"100A0790");Art(paper,2,352,36,896,828);
        var note=T(L("Rai029"),464,100,672,43,20,"8F3E21");
        var title=T(U73("ui060"),464,152,672,82,51.2f,ink);
        title.fontStyle|=FontStyles.Bold;
        var body=T(L("Rai030"),464,244,672,459,24.48f,ink);
        body.alignment=TextAlignmentOptions.TopLeft;body.lineSpacing+=14;
        if(documentFont)note.font=title.font=body.font=documentFont;
        float bottom=Mathf.Clamp(250+body.GetPreferredValues(body.text,672,5000).y,575,706);
        next=()=>{s.briefed=true;Desk();};Plate(U73("ui061"),464,bottom,672,next);back=next;
    }
    Visit guest;List<string> lines;int pos;bool answered,limited;
    void Meet(){
        journal=false;s.sessions.Add("D"+s.day+" "+D.visits[s.visitor].name);s.offsets.Add(s.history.Count);guest=D.visits[s.visitor];lines=new List<string>(guest.lines);pos=0;answered=limited=false;
        sound.Play(Cue.Door);string penalty="";expression=0;bridgeTaken=false;
        switch(int.Parse(guest.id.Substring(1,1))*10+int.Parse(guest.id.Substring(3))-1){
            case 30:if(s.Has("leak2"))lines.Insert(Math.Min(4,lines.Count),L("Rai031"));break;
            case 31:if(s.Has("trace")){lines.Add(L("Rai032"));s.Flag("E5");}
                else if(s.Has("offend"))lines.Add(L("Rai033"));break;
            case 32:lines.Add(s.Has("clear")?L("Rai034"):L("Rai035"));break;
            case 33:lines.Add(s.Has("trust")?L("Rai036"):L("Rai037"));break;
            case 40:if(s.Has("hurt"))lines=new List<string>{L("Rai038")};
                else if(s.Has("E4"))lines.Add(L("Rai039"));break;
            case 41:if(s.Has("refuse"))lines.Add(L("Rai040"));else if(s.Has("ledger"))lines.Insert(0,L("Rai041"));break;
            case 51:if(s.Has("overheard")){lines.Add(L("Rai042"));s.Flag("E6");}break;
            case 50:limited=s.Rate<rules.warnRate;penalty=s.Change(0,limited?rules.checkLow:s.Rate<rules.passRate?rules.checkMid:0);
                lines.Add("歸檔率 "+s.Rate+"%。"+(limited?L("Rai043"):s.Rate<rules.passRate?L("Rai044"):L("Rai045")));break;
            case 52:if(s.Has("rumor4"))lines.Insert(0,L("Rai046"));break;
            case 60:if(s.Has("rumor5")&&!s.Has("correct")){lines.Insert(0,L("Rai047"));penalty=s.Change(-rules.rumorLoss,0);}break;
            case 62:lines.Add(s.Has("alert")?L("Rai048"):L("Rai049"));break;
        }
        if(s.closed)lines.RemoveAll(t=>t.StartsWith("窗外｜"));
        if(!string.IsNullOrEmpty(guest.tailQuestion)&&!(guest.id=="d4v2"&&s.Has("refuse")))lines.Add(guest.tailQuestion);if(s.end!=""){Ending();return;}Talk();Toast(penalty);
    }
    void Talk(){
        if(leaving)return;
        if(pos==lines.Count&&answered){StartCoroutine(ExitVisit());return;}
        bool bridge=!bridgeTaken&&guest.bridge!=null&&guest.bridge.Length>0&&pos==guest.pauseAt;
        bool choice=bridge||pos>=lines.Count;
        string raw=choice?"":lines[pos];int sep=raw.IndexOf('｜');string speaker=sep<0?guest.name:raw.Substring(0,sep);
        if(speaker=="探長")speaker="你";int face=speaker=="陳柏揚"?4:guest.face;
        Begin(office);foreground.gameObject.SetActive(false);if(speaker!="現場"&&speaker!="門外"&&speaker!="窗外")Portrait(face,choice);else if(speaker=="門外")Art(guests,5,96,126,144,216,"050C1194");else if(speaker=="窗外"&&!s.closed)Art(guests,5,560,270,144,216,"050C11D9");
        back=PauseVisit;
        Hud();
        int top=choice&&(bridge?guest.bridge.Length:guest.options.Length)>3?529:603;
        Art(null,-1,80,top+5,1440,873-top,"060812B0");
        Art(dialogueFill?dialogueFill:Ramp("06151CF7","0B1B20F2"),-1,80,top,1440,873-top);
        Art(null,-1,80,top,1440,1.5f,"9BB7B4AA");
        if(!choice)Hit(Art(null,-1,0,0,1600,900,"FFFFFF00"),()=>next?.Invoke());
        hoverBox=Art(null,-1,0,0,100,38,Skin.tooltipFill).rectTransform;
        root=hoverBox;hoverLabel=T("",6,0,88,38,Skin.tooltipSize,"EEEEEE",true);root=ui;hoverBox.gameObject.SetActive(false);
        if(!s.closed)HoverTarget(Hit(Art(null,-1,944,72,192,387,"FFFFFF00"),()=>CloseWindow(Talk)),Skin.objects[1]);
        T(choice?Skin.question:speaker=="現場"?"":speaker=="老魏"?"老魏（守墓人）":speaker,144,top+21,choice?240:1170,54,27,"E3AF89").characterSpacing+=13;
        if(bridge){
            int index=0;
            foreach(string line in guest.bridge)Link(line,406,top+12+79*index++,1048,()=>{
                bridgeTaken=true;s.history.Add("D"+s.day+"  你｜"+line);Talk();
            },22,76);
        }else if(choice){
            int n=0;
            foreach(var a in guest.options){
                if((s.day==4&&s.visitor==1&&s.Has("refuse")&&a.flag=="E1")||(a.flag=="trap"&&!s.Has("E6"))||(limited&&n>=2))continue;
                int row=n++;
                Art(null,-1,406,top+88+row*79,1048,1,"FFFFFF26");
                T((row+1).ToString("00"),424,top+12+row*79,54,75,20,"CE926B");Link(a.text,467,top+12+row*79,980,()=>Choose(a),22,75);
            }
        }else{
            string body=raw.Substring(sep+1);
            plainLength=body.Length;typing=T(Mark(body,false),144,top+81,1312,143,Skin.bodySize);typing.alignment=TextAlignmentOptions.TopLeft;typing.lineSpacing+=16;typing.maxVisibleCharacters=0;
            sound.Play(Cue.Talk);next=()=>{
                if(typed<body.Length){typed=1000;typing.maxVisibleCharacters=1000;return;}
                if(!s.closed&&s.day>=2&&(body.Contains("穀倉")||body.Contains("鑰匙"))){
                    s.Flag("overheard");if(s.day==6)s.Flag("alert");
                }
                s.history.Add("D"+s.day+"  "+speaker+"｜"+body);pos++;Talk();
            };
            
            typing.transform.SetAsLastSibling();typing.raycastTarget=true;
            var tap=typing.gameObject.AddComponent<TermTap>();tap.other=next;
            tap.pick=k=>{
                if(typed<body.Length)next();
                s.Collect(k);
                typing.text=Mark(body,false);Toast("＋　"+k);
            };
            arrow=T("▼",1435,826,58,38,19,gold,true);arrow.enabled=false;
            if(assist&&s.day==1&&pos==0&&s.visitor==0)T(Skin.first,121,830,1200,34,17);
        }
    }
    TMP_Text arrow;int plainLength;
    void PauseVisit(){
        Begin(office);back=Talk;Art(paper,3,352,183,896,530);
        T(U73("ui063"),500,271,600,85,40,gold,true);
        B(U73("ui064"),525,400,550,Talk);
        B(L("Rai056"),525,505,550,()=>{s=JsonUtility.FromJson<CaseState>(PlayerPrefs.GetString(save));Desk();});
    }
    void Choose(Answer a){
        s.history.Add("D"+s.day+"  你｜"+a.text);
        string diff=s.Resolve(a);if(s.end!=""){Ending();return;}
        if((guest.id=="d3v1"||guest.id=="d5v2")&&a.flag=="risk"&&s.Count>=3){ReportOpening();return;}
        if(s.day==4&&s.visitor==0&&s.Has("hurt"))a=new Answer{text=a.text,flag=a.flag,reply=L("Rai038"),reaction=1};
        expression=a.reaction==1?1:0;answered=true;
        lines.AddRange(a.reply.Split('/').Where(line=>!s.closed||!line.StartsWith("窗外｜")));
        if(guest.tail!=null&&a.flag!="refuse")lines.AddRange(guest.tail);
        if(s.day==2&&s.visitor==0&&a.flag=="E1")s.Flag("ledger");
        Talk();if(diff!="")sound.Play(Cue.Score);Toast(diff);
    }
 }
}
