using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace RainSevenThree {
 public partial class RainGame {
    [Header("V7.3.1 / Presentation")]
    public Texture2D titleBackdrop, dialogueFill, briefFill, terminalWallpaper, bezel, noteSheet, boardSurface, cluePaper, evidencePaper;
    public Texture2D[] introFrames = new Texture2D[3];
    public TMP_FontAsset menuTypeface, notebookTypeface, subtitleTypeface;
    public Color captionColor = new Color32(224,235,234,255);
    public Color menuColor = new Color32(190,210,212,255);
    [Range(0,1)] public float rainOpacity=.15f;
    readonly Dictionary<string,Texture2D> ramps=new Dictionary<string,Texture2D>();
    Texture2D Ramp(string left,string right,bool down=false){
        string id=left+right+down;
        if(ramps.TryGetValue(id,out var result))return result;
        var t=new Texture2D(down?1:96,down?96:1,TextureFormat.RGBA32,false);
        t.wrapMode=TextureWrapMode.Clamp;t.filterMode=FilterMode.Bilinear;
        var a=C(left);var b=C(right);
        for(int i=0;i<96;i++)t.SetPixel(down?0:i,down?95-i:0,Color.Lerp(a,b,i/95f));
        t.Apply(false,true);ramps[id]=t;return t;
    }
    void Brief(float x,float y,float w,float h){
        Art(briefFill?briefFill:Ramp("031117F6","061017CB"),-1,x,y,w,h);
        Art(null,-1,x,y,1.5f,h,"BACCC77D");
    }
    void Link(string label,float x,float y,float width,Action press,int size=23,float height=62){
        var a=Art(Ramp("8BC8D31F","8BC8D300"),-1,x,y,width,height,"FFFFFF00");
        var line=Art(null,-1,x-6,y+height*.5f,22,1.5f,"FFFFFF00");
        var t=T(label,x+28,y,width-36,height,size);
        t.font=menuTypeface?menuTypeface:Song;
        t.characterSpacing+=12;t.color=menuColor;
        var b=Hit(a,press);var at=t.rectTransform.anchoredPosition;
        b.enter=()=>{a.color=line.color=t.color=Color.white;t.rectTransform.anchoredPosition=at+Vector2.right*7;};
        b.leave=()=>{a.color=line.color=Color.clear;t.color=menuColor;t.rectTransform.anchoredPosition=at;};
    }
    void Rain731(){
        if(rainOpacity<=0)return;
        var parent=root;root=Box("Rain",0,-300,1600,1200);
        var rng=new System.Random(731);
        for(int i=0;i<96;i++){
            var drop=Art(null,-1,rng.Next(1630),rng.Next(1130),1,rng.Next(25,70));
            drop.color=new Color(.7f,.84f,.91f,rainOpacity*(float)rng.NextDouble());
            drop.rectTransform.localEulerAngles=new Vector3(0,0,-13);
        }
        StartCoroutine(Drizzle(root,view));root=parent;
    }
    IEnumerator Drizzle(RectTransform layer,int token){
        while(layer&&view==token){
            float d=Mathf.Repeat(Time.unscaledTime*420,280);
            layer.anchoredPosition=new Vector2(-d*.23f,300-d);yield return null;
        }
    }
    void Letterbox731(){
        Art(Ramp("06132255","06132200",true),-1,0,0,1600,360);
        Art(Ramp("02060800","020608ED",true),-1,0,360,1600,540);
    }
    Texture2D Rim(){
        if(bezel)return bezel;
        if(ramps.TryGetValue("rim",out var r))return r;
        r=new Texture2D(692,410,TextureFormat.RGBA32,false);
        var pixels=new Color32[692*410];
        Color32 edge=C("1A1A16"),light=C("958C75"),side=C("8B856E"),inner=C("393833"),lower=C("AAA185"),left=C("514D40");
        for(int y=0;y<410;y++)for(int x=0;x<692;x++){
            float dx=Mathf.Abs(x-345.5f),dy=Mathf.Abs(y-204.5f);
            float d=Vector2.Distance(Vector2.zero,new Vector2(Mathf.Max(0,dx-323),Mathf.Max(0,dy-182)));
            pixels[692*y+x]=d>23?new Color32(0,0,0,0):d>21?edge:d>13?light:dx-323>dy-182?(x<346?left:side):y<205?lower:inner;
        }
        r.SetPixels32(pixels);r.Apply(false,true);ramps["rim"]=r;return r;
    }
 }
}
