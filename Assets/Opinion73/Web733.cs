using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
namespace RainSevenThree {
 public partial class RainGame {
    [Header("7.3.3 • Typography")]
    public TMP_FontAsset serif733,sans733,thoughtFont;
    public bool useBundledFonts=true;
    TMP_FontAsset autoSong,autoSans;
    TMP_FontAsset Song=>serif733?serif733:autoSong?autoSong:font;
    TMP_FontAsset Sans=>sans733?sans733:autoSans?autoSans:font;
    TMP_FontAsset LoadFace733(string key){
        var source=Resources.Load<Font>("Rain733/"+key);
        if(!source)return null;
        var face=TMP_FontAsset.CreateFontAsset(source);
        if(face){face.name="Rain733 "+key;face.isMultiAtlasTexturesEnabled=true;
            if(font&&font!=face)face.fallbackFontAssetTable=new System.Collections.Generic.List<TMP_FontAsset>{font};}
        return face;
    }
    void Release733(TMP_FontAsset face){
        if(!face)return;
        foreach(var atlas in face.atlasTextures)if(atlas)Destroy(atlas);
        if(face.material)Destroy(face.material);Destroy(face);
    }
    [Header("7.3.3 • Stage 1600 x 900, top left")]
    public bool showZones733;
    public Rect door733=new Rect(0,90,2411.49f,810),knob733=new Rect(38,378,160,144),
      curtain733=new Rect(528,63,532.259f,414),board733=new Rect(1328,56,289.32f,493.742f),
      phone733=new Rect(480,575,277,207),letter733=new Rect(608,757,368,143),
      book733=new Rect(608,684,368,189),pc733=new Rect(1045,522,496,310),
      visitCurtain733=new Rect(944,72,192,387),doorVoice733=new Rect(96,126,144,216),
      windowVoice733=new Rect(560,270,144,216);
    public Texture2D voiceShape733,thoughtShade733;
    public float tipSecondsPerChar=.038f,normalSecondsPerChar=.032f,fastSecondsPerChar=.010f;
    [System.Serializable] class Copy733 {public string pause,restart,warning,pc,knob,wire,finish,help,recall,receipt,night,call,status,check,last,log,summary,travel,memory; public string[] sites,spots;}
    Copy733 words733;
    void Init733(){
        words733=JsonUtility.FromJson<Copy733>(Resources.Load<TextAsset>("Rain733/Copy").text);
        if(!useBundledFonts)return;
        if(!serif733)autoSong=LoadFace733("Serif");
        if(!sans733)autoSans=LoadFace733("Sans");
    }
    RectTransform veil;
    void Shade733(){Hit(Art(null,-1,0,0,1600,900,"010B10DD"),()=>{});}
    void Pause733(){
        if(veil||leaving)return;
        hovered=null;if(hoverBox)hoverBox.gameObject.SetActive(false);
        root=ui;veil=Box("Pause",0,0,1600,900);root=veil;Shade733();
        T(words733.pause,144,302,432,74,42,"E0EBEA").characterSpacing+=17;
        Art(null,-1,144,382,353,1,"B5D4D256");
        Link(U73("ui095"),144,405,353,Resume733);
        Link(U73("ui050"),144,467,353,()=>DrawSettings(true));
        Link(U73("ui096"),144,529,353,()=>{Resume733();Menu();});
        root=ui;
    }
    void Resume733(){
        if(!veil)return;
        veil.gameObject.SetActive(false);Destroy(veil.gameObject);veil=null;root=ui;
        idle=0;
    }
    Texture2D Fade733(){
        if(thoughtShade733)return thoughtShade733;
        if(ramps.TryGetValue("thought",out var t))return t;
        t=new Texture2D(256,1,TextureFormat.RGBA32,false);t.wrapMode=TextureWrapMode.Clamp;
        for(int i=0;i<256;i++){Color c=C("020A10EB");c.a*=Mathf.Clamp01(Mathf.Min(i,255-i)/38.25f);t.SetPixel(i,0,c);}
        t.Apply(false,true);ramps["thought"]=t;return t;
    }
    void CreateThought(bool machine){
        float h=machine?71:89,y=machine?820:757;
        thought=Art(Fade733(),-1,272,y,1056,h);thought.enabled=false;
        hint=T("",296,y,1008,h,machine?19.2f:24,"E6EEE8",true);
        hint.font=thoughtFont?thoughtFont:Song;hint.characterSpacing=0;hint.lineSpacing=0;
    }
    IEnumerator TypeTip(string value,float x,float y){
        int token=view,i=0;float t=0;
        while(view==token&&hint&&t<9){
            if(!veil&&!journal){
                t+=Time.unscaledDeltaTime;
                int n=Mathf.Min(value.Length,(int)(t/Mathf.Max(.001f,tipSecondsPerChar)));
                if(n!=i){
                    hint.text=value.Substring(0,n);
                    int at=Mathf.Min(15,value.Length);
                    if(i<at&&n>=at)StartCoroutine(Pulse(x,y,false,view));
                    i=n;
                }
            }
            yield return null;
        }
        if(view==token&&hint)hint.text="";
    }
    int idleStep733;
    void DeskTips(){
        idleStep733=0;
        if(!assist||!s.briefed)return;
        if(Done)StartCoroutine(TypeTip(U73("ui075"),263,449));
        else if(s.day==1&&s.visitor==1&&!s.Has("first733")&&!s.Has("taught")){
            s.Flag("first733");StartCoroutine(TypeTip(L("Rai028")+words733.pc,pc733.center.x,pc733.center.y));
        }else if(s.day==1&&s.visitor>0&&!s.Has("board732")){
            s.Flag("board732");StartCoroutine(TypeTip(U73("ui074"),board733.center.x,board733.center.y));
        }else if(s.day==2&&s.visitor==0&&!s.Has("warn733")){
            s.Flag("warn733");StartCoroutine(TypeTip(U73("ui076"),curtain733.center.x,curtain733.center.y));
        }
        Store();
    }
    void Voice733(Rect area,string tint){
        Texture2D shape=voiceShape733;
        if(!shape&&!ramps.TryGetValue("voice",out shape)){
            shape=new Texture2D(100,100,TextureFormat.RGBA32,false);shape.filterMode=FilterMode.Point;
            for(int y=0;y<100;y++){
                float half=y<5?-1:y<20?Mathf.Lerp(15,25,(y-5)/15f):y<43?Mathf.Lerp(25,17,(y-20)/23f):y<60?Mathf.Lerp(17,48,(y-43)/17f):48+(y-60)/20f;
                for(int x=0;x<100;x++)shape.SetPixel(x,99-y,Mathf.Abs(x-50)<=half?Color.white:Color.clear);
            }
            shape.Apply(false,true);ramps["voice"]=shape;
        }
        Art(shape,-1,area.x,area.y,area.width,area.height,tint);
    }
 }
}
