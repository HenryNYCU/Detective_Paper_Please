using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System;
using System.Linq;
using System.Collections.Generic;
using UnityEngine.EventSystems;
#if UNITY_EDITOR
using UnityEditor;
#endif
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif
namespace RainSevenThree {
 public partial class RainGame:MonoBehaviour {
    public TextAsset rulesData; Rules rules;
    public TMP_FontAsset font;
    public Texture2D office,film,faces,paper,night,logo,lowValueWarning;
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
    RawImage ProofArt(int index,float x,float y,float w,float h,float scale=1f){
        var image=Art(proofImages[index],-1,x,y,w,h);
        var rect=image.rectTransform;
        rect.pivot=new Vector2(.5f,.5f);
        rect.anchoredPosition=new Vector2(x+w*.5f,-y-h*.5f);
        rect.localScale=Vector3.one*scale;
        return image;
    }
    TMP_Text T(string str,float x,float y,float w,float h,float size=27,string col=cream,bool center=false){
        var t=Box("文字",x,y,w,h).gameObject.AddComponent<TextMeshProUGUI>();
        var profile=atPC?terminalType:size>=40?headingType:bodyType;t.font=profile.asset?profile.asset:!atPC&&size>=40?Song:Sans;t.characterSpacing=profile.tracking;t.lineSpacing=profile.leading;t.fontStyle=profile.style;size*=Mathf.Max(.5f,profile.scale);t.fontSize=size;t.enableAutoSizing=true;t.fontSizeMin=size*.7f;t.fontSizeMax=size;
        t.alignment=center?TextAlignmentOptions.Center:TextAlignmentOptions.MidlineLeft;if(y==0&&h==56&&headsUpFont)t.font=headsUpFont;
        if(journal&&journalRoot&&root.IsChildOf(journalRoot))t.font=notebookTypeface?notebookTypeface:Song;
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
        if(style==0||style==3){t.color=menuColor;t.characterSpacing+=6;t.font=menuTypeface?menuTypeface:Song;}
        var b=Hit(a,act);var color=t.color;var normal=a.color;
        b.enter=()=>{t.color=C(style==1?"96351B":"FFFFFF");a.color=C(style==1?"B88E5229":style==2?"89D2AF38":"8BC8D326");};
        b.leave=()=>{t.color=color;a.color=normal;};return b;
    }
    void Clear(RectTransform p){
        foreach(Transform c in p){c.gameObject.SetActive(false);Destroy(c.gameObject);}
    }
    void Begin(Texture tex=null,int frame=-1,bool move=false){
        var fadeWorld=world.GetComponent<CanvasGroup>();
        if(!fadeWorld)fadeWorld=world.gameObject.AddComponent<CanvasGroup>();
        fadeWorld.alpha=1;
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
    RawImage warningLeft,warningRight,warningFrame;
    bool warningImageErrorReported;
    void Hud(){
        if(s.r<20||s.j<20){
            if(!lowValueWarning){
#if UNITY_EDITOR
                lowValueWarning=AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Opinion73/Art/閃爍.png");
#endif
            }
            if(lowValueWarning)warningFrame=Art(lowValueWarning,-1,0,0,1600,900);
            else{
                if(!warningImageErrorReported){
                    Debug.LogError("找不到低值提示圖片：Assets/Opinion73/Art/閃爍.png",this);
                    warningImageErrorReported=true;
                }
                warningLeft=Art(null,-1,0,78,10,822,"BE3627");
                warningRight=Art(null,-1,1590,78,10,822,"BE3627");
            }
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
        Init733();ReadScript();rules=JsonUtility.FromJson<Rules>(rulesData.text);CaseState.config=rules;ApplyPrefs();pages=JsonUtility.FromJson<Archive>(sites.text).pages;
        days=scripts.Select(a=>JsonUtility.FromJson<Episode>(a.text)).ToArray();
        assist=PlayerPrefs.GetInt(save+"guide",1)==1;fast=PlayerPrefs.GetInt(save+"speed")==1;
        Menu();
    }
    void Store(){PlayerPrefs.SetString(save,JsonUtility.ToJson(s));PlayerPrefs.Save();}
    void Update(){
        if(s.Count>lastProof&&string.IsNullOrEmpty(s.end))Receipt733();
        lastProof=s.Count;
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
        if(veil){started-=dt;idle-=dt;if(esc)Resume733();return;}
        transition.alpha=Mathf.Min(1,transition.alpha+dt/.65f);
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
        if(pan&&assist&&!journal&&idleStep733<3&&idle>=15*(idleStep733+1)){
            string help=!s.briefed?L("Rai025"):Done?U73("ui075"):Lesson?HelpText():hints[0];
            Toast(idleStep733++==1&&s.briefed?words733.recall:help);
        }
        if(arrow&&typing){
            arrow.enabled=typed>=plainLength;
            arrow.rectTransform.anchoredPosition=new Vector2(1435,-826+5*Mathf.Sin(Time.unscaledTime*3));
        }
        float warningAlpha=.47f+.38f*Mathf.Sin(Time.unscaledTime*3.6f);
        if(warningFrame)warningFrame.color=new Color(1,1,1,warningAlpha);
        else if(warningLeft&&warningRight)warningLeft.color=warningRight.color=new Color(.87f,.18f,.1f,warningAlpha);
        if(typing&&typed<plainLength){typed+=dt/Mathf.Max(.001f,fast?fastSecondsPerChar:normalSecondsPerChar);typing.maxVisibleCharacters=(int)typed;if(typed>=plainLength)typing.text=Mark(liveText733,false);}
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
        if(logo){
            var title=Art(logo,-1,144,y-160,910,426);
            title.uvRect=new Rect(.0776f,.4805f,.504f,.4055f);
            title.rectTransform.localScale=new Vector3(.75f,.75f,1);
        }else{
            var title=T(L("Rai008").Replace("<b>","").Replace("</b>",""),144,y-78,910,130,86.4f);
            title.color=captionColor;title.characterSpacing+=17;title.rectTransform.localScale=new Vector3(1,1.2f,1);
        }
        Link(U73("ui090"),144,y+204,332,()=>{if(resume)Confirm();else New();});
        if(resume)Link(U73("ui091"),144,y+266,332,()=>{s=JsonUtility.FromJson<CaseState>(PlayerPrefs.GetString(save));choice733=finalTarget=null;lastProof=s.Count;Desk();});
        Link(U73("ui050"),144,resume?y+328:y+266,332,Settings);
#if !UNITY_EDITOR
        Link(U73("ui049"),144,770,244,()=>Application.Quit(),18,48);
#endif
    }
    void Confirm(){
        Begin(office);Art(paper,3,320,125,960,650);
        T(words733.restart,418,229,764,86,47,"E0EBEA",true);
        T(words733.warning,418,332,764,76,27,"E0EBEA",true);
        B(U73("ui073"),452,470,696,Menu);B(U73("ui052"),452,551,696,New);back=Menu;
    }
    void New(){choice733=finalTarget=null;wire733=false;pendingOnly=false;lastProof=0;confirmWindow=0;knocked=null;s=new CaseState{r=rules.rep,j=rules.justice};proof.Clear();ResetPC();Intro(0);}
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
        if(s.day>1){
            if(s.day==7)Begin(night,1);else Begin(fields,0);
            Brief(96,219,928,462);
            T(U73("ui015")+s.day+" 天　"+D.title,144,262,832,88,46,"E0EBEA").characterSpacing+=17;
            Art(null,-1,144,355,832,1,"B5D4D256");
            T(D.narration,144,373,832,137,25,"E0EBEA").lineSpacing+=22;
            next=back=Desk;Link(U73("ui095"),144,542,550,Desk);
            return;
        }
        if(s.day==1){Begin(office);foreground.gameObject.SetActive(false);Art(null,-1,0,0,1600,900,"030811AB");}else Begin();T(U73("ui054")+s.day+"  天",400,269,800,67,29,gold,true);T(D.title,280,357,1040,133,88,cream,true).characterSpacing+=11;
        T(D.narration,250,493,1100,85,27,cream,true);
        next=Desk;B(U73("ui055"),643,603,314,Desk,68,28,3);
    }
    // If the optional Day 5 guest is unavailable, a shortened day still removes
    // one of the actual remaining visits rather than an already-skipped slot.
    bool Done=>s.visitor>=D.visits.Length-(s.shortDay==s.day?1:0)-
        (s.day==5&&s.shortDay==s.day&&(!s.Has("trust")||s.Has("alert")||s.Has("saved"))?1:0);
    string Outside=>s.closed?Skin.closed:s.day==1?L("Rai019"):s.day<=3?L("Rai020"):s.day<=5?L("Rai021"):L("Rai022");
    void CloseWindow(Action resume){
        if(s.closed)return;if(s.day==1){Toast(L("Rai019"));return;}if(confirmWindow!=s.day){confirmWindow=s.day;Toast(U73("ui056"));return;}
        s.closed=true;drawingCurtain=true;
        if(resume==(Action)Talk&&lines!=null)for(int i=lines.Count-1;i>pos;i--)if(lines[i].StartsWith("窗外｜"))lines.RemoveAt(i);
        sound.Play(Cue.Window);var diff=s.Change(rules.curtain,0);
        if(s.end!="")Ending();else{float prior=typed;resume();if(typing){typed=prior;if(typed>=plainLength)typing.text=Mark(liveText733,false);typing.maxVisibleCharacters=(int)typed;}Toast(L("Rai023")+diff);}
    }
    void Desk(){
        s.nightSource=false;
        if(s.end!=""){Ending();return;}
        if(s.day==7){ReportOpening();return;}
        SkipScriptVisitors733();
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
            StartCoroutine(Pulse(letter733.center.x,letter733.center.y,false,view));
        }else{
            Props();
            if(s.day>=2&&!s.closed)sound.Play(Cue.Steps);
        }
        if(!s.closed){
            root=scene;var rainFrame=Box("Rain on glass",432,54,656,360);rainFrame.gameObject.AddComponent<RectMask2D>();
            root=rainFrame;rainFrame.gameObject.AddComponent<CanvasGroup>().alpha=.56f;Rain731();root=ui;
        }
        SetupDesk();
        idleText="";DeskTips();back=Pause733;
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
        note.font=title.font=body.font=documentFont?documentFont:Song;
        float bottom=Mathf.Clamp(250+body.GetPreferredValues(body.text,672,5000).y,575,706);
        next=()=>{s.briefed=true;Desk();};Plate(U73("ui061"),464,bottom,672,next);back=next;
    }
    Visit guest;List<string> lines;int pos;bool answered,limited;
    // Story compatibility: skip inaccessible repeat interviews before the desk is drawn.
    void SkipScriptVisitors733(){
        while(!Done){
            string id=D.visits[s.visitor].id;
            bool skip=(id=="d4v1"&&s.Has("hurt"))||(id=="d4v3"&&s.Has("silent"))||
                (id=="d5v4"&&(!s.Has("trust")||s.Has("alert")||s.Has("saved")));
            if(!skip)break;
            s.visitor++;
        }
    }

    // Filter options once, before choosing the layout or opening an answer screen.
    List<Answer> ScriptAnswers733(){
        var result=new List<Answer>();
        if(guest.options==null)return result;
        foreach(var a in guest.options){
            if((s.day==4&&s.visitor==1&&s.Has("refuse")&&a.flag=="E1")||
               (a.flag=="trap"&&!s.Has("E6"))||(limited&&result.Count>=2))continue;
            // No physical gifts are produced on the branch where they were not brought.
            if(guest.id=="d4v1"&&a.flag=="hand"&&!s.Has("E4"))continue;
            if(guest.id=="d3v4"&&!s.Has("trust")&&a.flag=="lock"){
                if(s.Has("laugh")){
                    result.Add(new Answer{text="好，那就說說你的笑話吧。",r=0,j=0,flag="wait",
                        reply="青蛙為什麼不戴安全帽？因為牠會跳！嘻嘻！",reaction=0});
                    continue;
                }
                if(s.Has("shut")){
                    result.Add(new Answer{text="謝寶，上次對不起。你看到的事情，我想認真聽一次。",
                        r=a.r-2,j=a.j,flag=a.flag,reply="真的嗎？那我就跟你說喔！/"+
                        "我今天早上去舊穀倉看貓咪，門口的鎖變成亮晶晶的新鎖了！",reaction=0});
                    continue;
                }
            }
            result.Add(a);
        }
        return result;
    }

    // Called after the last line, not simply when the visit opens.
    void FinishScriptNoChoice733(){
        if(guest.options!=null&&guest.options.Length>0)return;
        if(guest.id=="d4v2"){
            // Records alone are not proof of possession of the physical bottle.
            s.Flag("ledger");
            if(s.Has("bottle")||s.Has("E1"))s.Flag("E1");
        }
    }
    // A complete case needs the three core groups, not any three auxiliary cards.
    bool CoreReady733()=>rules.core.All(k=>s.Has(k));
    void Meet(){
        SkipScriptVisitors733();
        if(Done){Desk();return;}
        journal=false;s.sessions.Add("D"+s.day+" "+D.visits[s.visitor].name);s.offsets.Add(s.history.Count);guest=D.visits[s.visitor];lines=new List<string>(guest.lines);pos=0;answered=limited=false;
        sound.Play(Cue.Door);string penalty="";expression=0;bridgeTaken=false;
        switch(int.Parse(guest.id.Substring(1,1))*10+int.Parse(guest.id.Substring(3))-1){
            case 30:if(s.Has("leak2"))lines.Insert(Math.Min(4,lines.Count),L("Rai031"));break;
            case 31:if(s.Has("trace")){lines.Add(L("Rai032"));s.Flag("E5");}
                else lines.Add(L("Rai033"));break;
            case 32:lines.Add(s.Has("clear")?L("Rai034"):L("Rai035"));break;
            case 33:lines.Add(s.Has("trust")?L("Rai036"):L("Rai037"));break;
            case 40:if(s.Has("hurt"))lines=new List<string>{L("Rai038")};
                else if(s.Has("E4")){lines.Add(L("Rai039"));lines.Add("窗外｜……他把卡片拿出來了……");}break;
            case 41:{
                bool haveBottle=s.Has("bottle")||s.Has("E1");
                if(haveBottle){
                    lines.Add("探長｜我在診所後巷找到這個藥瓶，可是上面的標籤被撕掉了。");
                    lines.Add("探長｜你能幫我看看這是哪種藥物嗎？");
                    lines.Add("我看看……雖然標籤已經被撕掉，但是藥瓶底部刻有藥品批號。");
                    lines.Add("現場｜沈醫生戴上眼鏡，把藥瓶湊近燈光轉了一圈。");
                    lines.Add("窗外｜傳來一陣極輕的皮鞋停駐聲，接著是紙張摩擦聲。");
                    lines.Add("藥瓶底部的批號確實是我們診所的鎮靜劑。");
                }else{
                    lines.Add("探長｜目前想先核對案發前後的藥品領用紀錄。");
                }
                lines.Add("讓我看看前後幾天的藥品紀錄……咦？怎麼會？");
                lines.Add(L("Rai041"));
                lines.Add("窗外｜傳來壓低的紙張翻動聲。");
                lines.Add("我本來以為只是巧合，但現在看來……");
                lines.Add("探長｜這筆紀錄對釐清案情很關鍵。沈醫生，可以請你讓我複印一份，用來作內部調查參考嗎？");
                lines.Add("沒問題，希望能快點找到晚晴。");
                break;
            }
            case 50:{
                // Keep archival calculation, thresholds and low-archive option limit.
                int rate=s.Rate;limited=rate<rules.warnRate;
                penalty=s.Change(0,limited?rules.checkLow:rate<rules.passRate?rules.checkMid:5);
                lines.Add("現場｜歸檔率 "+rate+"%。");
                lines.AddRange((limited?L("D5AuditLow"):rate<rules.passRate?L("D5AuditMid"):L("D5AuditHigh")).Split('/'));
                break;
            }
            case 51:{
                if(s.Has("help"))lines.AddRange(L("D5ChenConflict").Split('/'));
                else lines.AddRange(L("D5ChenDuty").Split('/'));
                if(s.Has("overheard")){
                    lines.AddRange(L("D5ChenLeak").Split('/'));
                }else lines.Add(L("D5ChenNoLeak"));
                break;
            }
            case 52:if(s.Has("rumor4"))lines.Insert(0,L("Rai046"));break;
            case 60:if(s.Has("rumor5")&&!s.Has("correct")){lines.Insert(0,L("Rai047"));penalty=s.Change(-rules.rumorLoss,0);}break;
            case 62:lines.AddRange((s.Has("alert")?L("D6BaoGone"):L("D6BaoAlive")).Split('/'));break;
        }
        if(s.closed)lines.RemoveAll(t=>t.StartsWith("窗外｜"));
        if(!string.IsNullOrEmpty(guest.tailQuestion)&&!(guest.id=="d4v2"&&s.Has("refuse")))lines.Add(guest.tailQuestion);if(s.end!=""){Ending();return;}Talk();Toast(penalty);
    }
    void Talk(){
        if(leaving)return;
        if(pos>=lines.Count&&answered){
            FinishScriptNoChoice733();
            if(guest.id=="d5v2"&&s.Has("earlySearch5")&&!s.Has("alert")&&CoreReady733()){
                // Close the visit and use the existing night scene for the immediate search.
                s.Flag(guest.id);s.Note(guest.note);
                s.visitor=D.visits.Length;s.nightSource=true;location=3;mask=0;
                Store();Barn();return;
            }
            StartCoroutine(ExitVisit());return;
        }
        bool bridge=!bridgeTaken&&guest.bridge!=null&&guest.bridge.Length>0&&pos==guest.pauseAt;
        var available=pos>=lines.Count?ScriptAnswers733():new List<Answer>();
        // Never display an empty answer panel, even if all answers were filtered out.
        if(!bridge&&pos>=lines.Count&&available.Count==0){
            answered=true;
            if(guest.tail!=null)lines.AddRange(guest.tail.Where(line=>!s.closed||!line.StartsWith("窗外｜")));
            Talk();return;
        }
        bool choice=bridge||pos>=lines.Count;
        string raw=choice?"":lines[pos];int sep=raw.IndexOf('｜');string speaker=sep<0?guest.name:raw.Substring(0,sep);
        if(speaker=="探長")speaker="你";int face=speaker=="陳柏揚"?4:guest.face;
        Begin(office);foreground.gameObject.SetActive(false);if(speaker!="現場"&&speaker!="門外"&&speaker!="窗外"&&speaker!="方局長"&&guest.name!="方局長")Portrait(face,choice);else if(speaker=="門外")Voice733(doorVoice733,"050C1194");else if(speaker=="窗外"&&!s.closed)Voice733(windowVoice733,"050C11D9");
        back=Pause733;
        Hud();
        int top=choice&&(bridge?guest.bridge.Length:available.Count)>3?529:603;
        Art(null,-1,80,top+5,1440,873-top,"060812B0");
        Art(dialogueFill?dialogueFill:Ramp("06151CF7","0B1B20F2"),-1,80,top,1440,873-top);
        Art(null,-1,80,top,1440,1.5f,"9BB7B4AA");
        if(!choice)Hit(Art(null,-1,0,0,1600,900,"FFFFFF00"),()=>next?.Invoke());
        hoverBox=Art(null,-1,0,0,100,38,Skin.tooltipFill).rectTransform;
        root=hoverBox;hoverLabel=T("",6,0,88,38,Skin.tooltipSize,"EEEEEE",true);root=ui;hoverBox.gameObject.SetActive(false);
        if(!s.closed)HoverTarget(Hit(Art(null,-1,visitCurtain733.x,visitCurtain733.y,visitCurtain733.width,visitCurtain733.height,showZones733?"7FEAD638":"FFFFFF00"),()=>CloseWindow(Talk)),Skin.objects[1]);
        T(choice?Skin.question:speaker=="現場"?"":speaker=="老魏"?"老魏（守墓人）":speaker,144,top+21,choice?240:1170,54,27,"E3AF89").characterSpacing+=13;
        if(bridge){
            int index=0;
            foreach(string line in guest.bridge)Link(line,406,top+12+79*index++,1048,()=>{
                bridgeTaken=true;s.history.Add("D"+s.day+"  你｜"+line);Talk();
            },22,76);
        }else if(choice){
            int n=0;
            foreach(var a in available){
                int row=n++;
                Art(null,-1,406,top+88+row*79,1048,1,"FFFFFF26");
                T((row+1).ToString("00"),424,top+12+row*79,54,75,20,"CE926B");Link(a.text,467,top+12+row*79,980,()=>Choose(a),22,75);
            }
        }else{
            string body=raw.Substring(sep+1);
            liveText733=body;plainLength=body.Length;typing=T(body,144,speaker=="現場"?top+39:top+81,1312,143,Skin.bodySize);typing.alignment=TextAlignmentOptions.TopLeft;typing.lineSpacing+=16;typing.maxVisibleCharacters=0;
            sound.Play(Cue.Talk);next=()=>{
                if(typed<body.Length){typed=plainLength;typing.text=Mark(body,false);typing.maxVisibleCharacters=int.MaxValue;return;}
                if(!s.closed&&s.day>=2&&(body.Contains("穀倉")||body.Contains("鑰匙"))){
                    s.Flag("overheard");if(s.day==6)s.Flag("alert");
                }
                s.history.Add("D"+s.day+"  "+speaker+"｜"+body);
                if(guest.id=="d5v2"&&raw=="現場｜"+L("D5LeakReveal")){
                    s.Flag("E6");s.Note("陳柏揚知悉未公開的穀倉調查");
                }
                pos++;Talk();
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
    string liveText733;TMP_Text arrow;int plainLength;
    void Choose(Answer a){
        s.history.Add("D"+s.day+"  你｜"+a.text);
        if(guest.id=="d3v4"&&a.flag=="lock"&&s.Has("shut")&&!s.Has("trust")&&!s.Has("laugh"))s.Flag("trust");
        bool early5=guest.id=="d5v2"&&a.flag=="risk"&&CoreReady733()&&!s.Has("alert");
        if(guest.id=="d6v1"&&a.flag=="checkKey6"&&!CoreReady733())s.Flag("alert");
        if(guest.id=="d5v2"&&a.flag=="risk"&&!CoreReady733())s.Flag("alert");
        if(a.flag=="sin")s.Flag("memory733:"+s.history.Count);string diff=s.Resolve(a);if(s.end!=""){Ending();return;}
        if(guest.id=="d3v1"&&a.flag=="risk"&&CoreReady733()){ReportOpening();return;}
        if(early5){
            s.Flag("earlySearch5");
            a=new Answer{text=a.text,flag=a.flag,reply=L("D5ChenConfront"),reaction=1};
        }
        if(guest.id=="d5v2"&&a.flag=="E2")s.Note("巡邏紀錄空白｜陳柏揚無法合理解釋");
        if(guest.id=="d5v3"&&a.flag=="sin")s.Note("逮捕傳言｜經玩家默許後持續擴散");
        if(guest.id=="d5v4"&&(a.flag=="barnVoice"||a.flag=="barnVoicePending"))s.Note("穀倉內疑似有人｜謝寶證詞");
        if(guest.id=="d6v2"&&a.flag=="key")s.Note("老蔡正式簽名筆錄｜陳柏揚再次借用");
        if(guest.id=="d6v3"&&a.flag=="lock")s.Note("謝寶最後的目擊筆錄｜疑似人質曾在穀倉");
        if(s.day==4&&s.visitor==0&&s.Has("hurt"))a=new Answer{text=a.text,flag=a.flag,reply=L("Rai038"),reaction=1};
        expression=a.reaction==1?1:0;answered=true;
        lines.AddRange(a.reply.Split('/').Where(line=>!s.closed||!line.StartsWith("窗外｜")));
        if(guest.tail!=null&&a.flag!="refuse")lines.AddRange(guest.tail);
        if(s.day==2&&s.visitor==0&&a.flag=="E1")s.Flag("ledger");
        Talk();if(diff!="")sound.Play(Cue.Score);Toast(diff);
    }
 }
}
