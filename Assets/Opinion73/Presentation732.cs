using System;
using System.Linq;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
#endif

namespace RainSevenThree {
 [Serializable] public sealed class Display732 {
    public string[] objects,apps;
    public string night,sealedLabel,shut,forward,door,network,placeholder,hint,missing,pair,record,read,noSource,first,fold,tabs,results,folder,today;
    public string guide,closed,fileHelp,boardHelp,rescueHint,reportHint,attach,detach,finalWarning,sourceHint;
    public string plaza,early,savedReport,openReport,nightSource,assess,home;
    public string question,waiting,trusted,doubt,filed,pending,all,caseHeading,person,caseBody;
    public float officeScale,bodySize,terminalSize,tooltipSize;
    public string terminalInk,terminalFill,windowBar,hoverFill,tooltipFill,buttonFill,buttonHover;
 }
 public partial class RainGame {
    [Header("V7.3.2")]
    public TextAsset displayFile;
    public TMP_FontAsset documentFont,browserHeadingFont,headsUpFont;
    public Texture2D buttonSkin,hoverSkin,frameSkin,taskSkin,inputSkin;
    Display732 skin732;
    Display732 Skin=>skin732??(skin732=JsonUtility.FromJson<Display732>((displayFile?displayFile:Resources.Load<TextAsset>("Rain732/Display")).text));
    RectTransform hoverBox;
    TMP_Text hoverLabel;
    string hovered;
    RawImage thought;
    bool Lesson=>assist&&s.day==1&&s.visitor==1&&!s.Has("taught");
    string Absent=>string.Join("、",new[]{"診所","警車"}.Where(t=>!s.words.Contains(t)).Select(t=>"「"+t+"」"));
    bool HasPair(string query){
        var terms=Split(query);
        return terms.Length==2&&terms.Contains("診所")&&terms.Contains("警車");
    }
    string HelpText(){
        if(!Lesson)return Skin.hint;
        if(!s.history.Any(t=>t.Contains("診所")&&t.Contains("警車")))return Skin.noSource;
        return Absent.Length==0?Skin.pair:string.Format(Skin.missing,Absent);
    }
    void TrackPointer(){
        if(thought)thought.enabled=hint&&!journal&&!string.IsNullOrEmpty(hint.text);
        if(!hoverBox)return;
        hoverBox.gameObject.SetActive(!journal&&hovered!=null);
        if(journal||hovered==null)return;
        Vector2 point=Vector2.zero;
#if ENABLE_INPUT_SYSTEM
        if(Mouse.current!=null)point=Mouse.current.position.ReadValue();
#elif ENABLE_LEGACY_INPUT_MANAGER
        point=Input.mousePosition;
#endif
        if(RectTransformUtility.ScreenPointToLocalPointInRectangle(ui,point,null,out var at))
            hoverBox.anchoredPosition=new Vector2(Mathf.Clamp(at.x+16,5,1595-hoverBox.sizeDelta.x),Mathf.Clamp(at.y+48,-855,-60));
    }
    void HoverTarget(Handle h,string label){
        h.enter=()=>{
            if(!hoverBox||journal)return;
            hovered=label;hoverLabel.text=Caption(label);
            float width=Mathf.Clamp(hoverLabel.preferredWidth+28,62,450);
            hoverBox.sizeDelta=new Vector2(width,38);
            hoverLabel.rectTransform.sizeDelta=new Vector2(width-12,38);
            TrackPointer();
        };
        h.leave=()=>{if(hovered==label)hovered=null;};
    }
    void SetupDesk(){
        thought=Art(Ramp("041018F4","041018D9"),-1,207,710,1186,110);
        hint=T("",229,714,1142,102,23,"E6EEE8",true);
        thought.enabled=false;
        var circle=Art(Disc(),-1,1541,832,50,50,"081419DD");
        T("？",1541,832,50,50,20,"EEEADB",true);
        var help=Hit(circle,Guide);
        help.enter=()=>circle.color=C("33525EEE");help.leave=()=>circle.color=C("081419DD");
        hoverBox=Art(hoverSkin,-1,0,0,130,38,hoverSkin?"FFFFFF":Skin.tooltipFill).rectTransform;
        root=hoverBox;
        hoverLabel=T("",6,0,118,38,Skin.tooltipSize,"EEEEEE",true);
        root=ui;hoverBox.gameObject.SetActive(false);
    }
    Texture2D ScreenTint(){
        if(ramps.TryGetValue("crt",out var t))return t;
        t=new Texture2D(256,144,TextureFormat.RGBA32,false);
        var a=C("205444AA");var b=C("011911DD");
        for(int y=0;y<144;y++)for(int x=0;x<256;x++){
            float dx=(x/255f-.67f)/.95f,dy=(y/143f-.68f)/.96f;
            float edge=Mathf.Min(Mathf.Min(x,255-x),Mathf.Min(y,143-y));
            var c=Color.Lerp(a,b,Mathf.Sqrt(dx*dx+dy*dy));
            t.SetPixel(x,y,Color.Lerp(c,new Color(.003f,.04f,.033f,.95f),Mathf.Max(0,1-edge/8f)*.48f));
        }
        t.wrapMode=TextureWrapMode.Clamp;t.Apply(false,true);return ramps["crt"]=t;
    }
    Texture2D Disc(){
        if(ramps.TryGetValue("disc",out var t))return t;
        t=new Texture2D(64,64,TextureFormat.RGBA32,false);
        for(int y=0;y<64;y++)for(int x=0;x<64;x++)
            t.SetPixel(x,y,new Color(1,1,1,Mathf.Clamp01(32-Vector2.Distance(new Vector2(31.5f,31.5f),new Vector2(x,y)))));
        t.Apply(false,true);return ramps["disc"]=t;
    }
    void Plate(string label,float x,float y,float w,Action action){
        var a=Art(buttonSkin,-1,x,y,w,64,buttonSkin?"FFFFFF":Skin.buttonFill);
        Art(null,-1,x,y,5,64,"BB6343");
        var t=T(label,x+15,y,w-30,64,23.68f,"E8E3D4",true);
        var c=a.color;var b=Hit(a,action);
        b.enter=()=>{a.color=C(Skin.buttonHover);t.color=Color.white;};
        b.leave=()=>{a.color=c;t.color=C("E8E3D4");};
    }
    void TerminalButton(string label,float x,float y,float width,float height,Action action,string fill="FFFFFF00",float size=19){
        var plate=Art(null,-1,x,y,width,height,fill);
        var t=T(label,x+3,y,width-6,height,size,Skin.terminalInk,true);
        var hit=Hit(plate,action);
        hit.enter=()=>{plate.color=C(Skin.hoverFill);t.color=C("052419");};
        hit.leave=()=>{plate.color=C(fill);t.color=C(Skin.terminalInk);};
    }
    int composingFrame=-10;
    bool composing;
#if ENABLE_INPUT_SYSTEM
    Keyboard imeBoard;
    void Composition(IMECompositionString text){
        composing=text.ToString().Length>0;composingFrame=Time.frameCount;
    }
    void OnEnable(){
        imeBoard=Keyboard.current;
        if(imeBoard!=null)imeBoard.onIMECompositionChange+=Composition;
    }
    void OnDisable(){if(imeBoard!=null)imeBoard.onIMECompositionChange-=Composition;}
#endif
    bool Editing(){
        var focusObject=UnityEngine.EventSystems.EventSystem.current?.currentSelectedGameObject;
        var edit=focusObject?focusObject.GetComponentInParent<TMP_InputField>():null;
        if(!edit||!edit.isFocused)return false;
#if ENABLE_LEGACY_INPUT_MANAGER
        if(!string.IsNullOrEmpty(Input.compositionString))composingFrame=Time.frameCount;
#endif
        return true;
    }
    sealed class CompositionText : ITextPreprocessor {
        public string PreprocessText(string text)=>text.Replace("<u>","").Replace("</u>","");
    }
 }
}
