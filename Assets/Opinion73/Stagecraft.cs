using UnityEngine;
using UnityEngine.UI;
using System;
using System.Collections;
namespace RainSevenThree {
 [Serializable] public class PortraitSlot {
    public string name;
    public Sprite normal,upset;
    public RuntimeAnimatorController animation;
 }
 [Serializable] public class Prop {
    public string name;
    public Rect area;
    public Sprite replacement;
    public Prop(string n,int x,int y,int w,int h){name=n;area=new Rect(x,y,w,h);}
 }
 public partial class RainGame {
    public Texture2D furniture,guests,closedCurtainImage;
    public RawImage keyPrefab;
    public PortraitSlot[] portraits;
    public Prop[] props={
        new Prop("房門",31,78,336,420),new Prop("窗戶",407,71,847,408),
        new Prop("案件板",1310,109,395,190),new Prop("檯燈",49,350,291,176),
        new Prop("電話",331,515,308,194),new Prop("調令",160,728,397,147),
        new Prop("筆記",620,632,432,244),new Prop("終端機",1211,311,461,374)
    };
    public Color[] grades;
    [HideInInspector] public bool useWebTargets=true;
    [HideInInspector] public Rect[] webTargets={
        new Rect(48,117,336,396),new Rect(416,90,784,414),new Rect(1264,135,352,180),
        new Rect(49,353,291,176),new Rect(384,531,320,207),new Rect(208,747,368,153),
        new Rect(656,711,368,189),new Rect(1136,324,496,378)
    };
    RectTransform foreground;
    RawImage actor;
    int expression;
    bool leaving,bridgeTaken;
    string idleText;
    bool curtainImageMissingReported;
    void SetSprite(RawImage img,Sprite sprite){
        if(!sprite)return;
        var r=sprite.rect;var t=sprite.texture;
        img.texture=t;img.uvRect=new Rect(r.x/t.width,r.y/t.height,r.width/t.width,r.height/t.height);
    }
    void OfficeLayers(bool moving){
        var parent=root;root=world;
        scene.GetComponent<RawImage>().color=grades[s.day-1];
        if(s.closed&&s.briefed){
            root=scene;
            const float curtainWidth=487.448f,curtainHeight=399.228f;
            var curtain=Box("窗簾",602f,119f,curtainWidth,curtainHeight);root=curtain;
            if(closedCurtainImage){
                var image=Art(closedCurtainImage,-1,0,0,curtainWidth,curtainHeight);
                image.uvRect=new Rect(.35526316f,.4453125f,.2850877f,.4296875f);
            }else{
                if(!curtainImageMissingReported){
                    Debug.LogError("關窗圖片尚未指定，暫時使用原本的窗簾樣式。",this);
                    curtainImageMissingReported=true;
                }
                for(int i=0;i<40;i++){
                    float tone=.095f+.085f*Mathf.Sin(i*1.59f);
                    float stripeWidth=curtainWidth/40f;
                    Art(null,-1,stripeWidth*i,0,stripeWidth,curtainHeight).color=new Color(tone+.07f,tone*.51f,tone*.59f+.033f,1);
                }
            }
            if(drawingCurtain){drawingCurtain=false;StartCoroutine(DrawCurtain(curtain));}root=world;
        }else if(s.day>1&&s.briefed){
            root=scene;
            for(int i=0;i<(s.day<=3?1:s.day<=5?2:3);i++){
                var sh=Art(guests,5,530+165*i,313+i%2*37,207,213,"283946AA");
                StartCoroutine(Shadow(sh,view,i));
            }
            root=world;
        }
        foreground=Art(furniture,-1,moving?-72:0,0,moving?1744:1600,900).rectTransform;
        for(int i=0;i<props.Length;i++){
            var p=props[i];if(!p.replacement)continue;
            root=i<3?scene:foreground;var r=p.area;float k=moving?1:1600f/1744;
            SetSprite(Art(null,-1,r.x*k,r.y,r.width*k,r.height),p.replacement);
        }
        root=parent;
    }
    IEnumerator Shadow(RawImage sh,int id,int i){
        var p=sh.rectTransform.anchoredPosition;
        for(float t=0;view==id&&sh;t+=Time.unscaledDeltaTime){
            float a=s.day<4?Mathf.PingPong(t,3):1;
            sh.color=new Color(.055f,.10f,.14f,s.day<4?Mathf.Clamp01(1.2f-a):.77f);
            sh.rectTransform.anchoredPosition=p+new Vector2(Mathf.Sin(t*1.4f+i)*20,0);yield return null;
        }
    }
    void Target(int i,string label,Action action){
        var r=new[]{door733,curtain733,board733,default(Rect),phone733,letter733,book733,pc733,knob733}[i];
        root=ui;
        var hit=Hit(Art(null,-1,r.x,r.y,r.width,r.height,showZones733?"7FEAD638":"FFFFFF00"),()=>{if(!journal&&!veil)action();});
        hit.name="Hit "+label;
        HoverTarget(hit,(i==0||i==8)&&Done?Skin.night:i==8?words733.knob:i==5&&!s.briefed?Skin.sealedLabel:i==1&&s.closed?Skin.shut:Skin.objects[i]);
    }
    IEnumerator PlayDoorSequence()
{
    sound.Play(Cue.RoomDoorOpen);

    yield return new WaitForSecondsRealtime(1.5f);

    sound.Play(Cue.RoomDoorClose);
}
    void Props(){
        void Door()
{
    journal = false;

    StartCoroutine(PlayDoorSequence());

    if (Done)
        Night();
    else
        StartCoroutine(AnswerDoor());
}
        Target(0,Done?L("Sta132"):L("Sta133"),Door);
        Target(1,s.closed?"已拉上窗簾":L("Sta134"),()=>CloseWindow(Desk));
        Target(2,L("Sta135"),()=>Board(false));
        Target(8,words733.knob,Door);
        Target(4,L("Sta137"),Phone);
        Target(5,L("Sta138"),Letter);
        Target(6,L("Sta139"),()=>Book(Desk));
        Target(7,L("Sta140"),()=>{sound.Play(Cue.Power);PC();});
        string key=s.day+"-"+s.visitor;
        if(!Done&&knocked!=key){knocked=key;StartCoroutine(Pulse(263,449,true,view));}
        hints=new[]{L("Sta143"),L("Sta144"),Done?L("Sta145"):L("Sta146")};
    }
    string knocked;bool drawingCurtain;
    IEnumerator DrawCurtain(RectTransform panel){
        for(float f=0;panel&&f<1;f+=Time.unscaledDeltaTime*1.65f){
            panel.localScale=new Vector3(Mathf.SmoothStep(0,1,f),1,1);yield return null;
        }
        if(panel)panel.localScale=Vector3.one;
    }
    IEnumerator Pulse(float x,float y,bool door,int token){
        var prev=root;root=ui;
        var ring=Box("Ripple",x-80,y-80,160,160).gameObject.AddComponent<Ripple733>();ring.raycastTarget=false;ring.enabled=false;
        RawImage slab=null;
        if(door){
            root=scene;slab=Art(office,-1,0,0,370,556);
            slab.uvRect=new Rect(0,1-556f/954,370f/1696,556f/954);slab.color=scene.GetComponent<RawImage>().color;slab.enabled=false;
        }
        root=prev;
        if(door)yield return new WaitForSecondsRealtime(s.day==1&&s.visitor==1?16f:.55f);while(veil&&token==view)yield return null;
        if(token!=view||!ring){if(door)knocked=null;yield break;}
        if(door)sound.Play(Cue.Knock);
        ring.enabled=true;
        for(float t=0;token==view&&ring&&t<3.45f;t+=veil?0:Time.unscaledDeltaTime){
            float u=Mathf.Repeat(t,1.15f)/1.15f;
            ring.radius=Mathf.Lerp(4.8f,79.2f,1-(1-u)*(1-u));ring.SetVerticesDirty();
            ring.color=new Color(.85f,.89f,.87f,1-u);
            if(slab){
                slab.enabled=t<.63f;
                slab.rectTransform.anchoredPosition=new Vector2(Mathf.Sin(t*30)*.85f,0);
            }
            yield return null;
        }
        if(ring)Destroy(ring.gameObject);if(slab)Destroy(slab.gameObject);
    }
    IEnumerator AnswerDoor(){
        Begin(office);var shade=Art(null,-1,0,0,1600,900,"02080B00");
        for(float t=0;t<.36f;t+=Time.unscaledDeltaTime){
            shade.color=new Color(.01f,.03f,.045f,t/.36f);yield return null;
        }
        Meet();transition.alpha=0;
    }
    void Phone(){
        Begin(office);next=back=Desk;sound.Play(Cue.Phone);
        Art(paper,2,365,179,870,536);T(L("Sta147")+s.day,484,270,683,69,41,ink);
        T(D.narration+"\n\n"+(Done?L("Sta148"):L("Sta149")+D.visits[s.visitor].name),486,352,655,183,29,ink);
        B(U73("ui001"),642,585,316,Desk,62,25,1);
    }
    void Portrait(int face,bool choice){
        int id=face<0?(guest.name=="老魏"?6:7):face;
        var slot=portraits[id];
        Art(Ramp("030A11AD","030A1100"),-1,0,56,980,844);
        actor=Art(id<3?faces:guests,id<3?id+expression*3:id-3,400,54,800,810);
        SetSprite(actor,expression==1&&slot.upset?slot.upset:slot.normal);
        if(pos==0&&guest!=null&&!choice)StartCoroutine(Enter733(actor,view));
        if(slot.animation)actor.gameObject.AddComponent<Animator>().runtimeAnimatorController=slot.animation;

    }
    IEnumerator Enter733(RawImage image,int token){
        var col=image.color;
        for(float t=0;image&&view==token&&t<.42f;t+=veil?0:Time.unscaledDeltaTime){
            image.color=new Color(col.r,col.g,col.b,col.a*t/.42f);yield return null;
        }
        if(image&&view==token)image.color=col;
    }
    IEnumerator ExitVisit(){
        leaving=true;sound.Play(Cue.Exit);next=back=null;typing=null;
        transition.blocksRaycasts=false;
        for(float t=0;t<.56f;t+=Time.unscaledDeltaTime){
            if(actor){actor.color=new Color(1,1,1,1-t/.56f);}
            yield return null;
        }
        transition.blocksRaycasts=true;leaving=false;
        s.Flag(guest.id);s.Note(guest.note);if(guest.id=="d2v3"){s.Note("隔天報案");s.Note("焚燒草稿");}s.visitor++;Desk();if(!(assist&&s.day==1&&s.visitor==1))Toast(L("Sta151")+guest.name+L("Sta152"));

    }
 }
}
