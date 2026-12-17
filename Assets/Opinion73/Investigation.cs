using UnityEngine;
using TMPro;
using UnityEngine.UI;
using System;
using System.Linq;
using System.Collections.Generic;
using System.Text.RegularExpressions;
namespace RainSevenThree {
 [Serializable] public class EntryPage {
    public string url,by,title,date,body,heard,flag;
    public string[] keys,requires;
    public int day;

 }
 [Serializable] public class Archive { public EntryPage[] pages; }
 public partial class RainGame {
    public TextAsset sites;
    string[] vocab;
    static readonly Dictionary<string,string> aliases=new Dictionary<string,string>{
        {"林先生","林書遠"},{"讀書人","林書遠"},{"林太太","蘇晚晴"},{"小揚","陳柏揚"},{"謝家穀倉","穀倉"}};
    static string Canon(string t)=>aliases.TryGetValue(t,out var key)?key:t;
    string Mark(string text,bool paperView,HashSet<string> seen=null){
        seen=seen??new HashSet<string>(s.words);
        var pattern=string.Join("|",vocab.Concat(aliases.Keys).OrderByDescending(t=>t.Length).Select(Regex.Escape));
        return Regex.Replace(text,pattern,m=>{
            var k=Canon(m.Value);
            return seen.Add(k)?"<link=\""+k+"\"><color=#"+(paperView?"8B351C":"F1CA95")+"><u>"+m.Value+"</u></color></link>":m.Value;
        });
    }
    bool journal,terms,atPC;
    float lift=342,scrollY;
    int record;
    RectTransform journalRoot;
    ScrollRect ScrollArea(float x,float y,float width,float height,float total){
        var panel=Box("閱覽區",x,y,width,height);
        var bg=panel.gameObject.AddComponent<RawImage>();bg.color=Color.clear;bg.raycastTarget=true;
        panel.gameObject.AddComponent<RectMask2D>();root=panel;
        var scroll=panel.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal=false;scroll.viewport=panel;scroll.movementType=ScrollRect.MovementType.Clamped;
        scroll.scrollSensitivity=38;
        root=Box("內容",0,0,width,Mathf.Max(height,total));scroll.content=root;
        return scroll;
    }
    void Book(Action resume){
        journal=true;wordDay=0;record=Math.Max(0,s.sessions.Count-1);scrollY=0;
        sound.Play(Cue.Page);if(atPC)PC();else DrawBook(resume);
        StartCoroutine(LiftSheet(journalRoot));
    }
    System.Collections.IEnumerator LiftSheet(RectTransform sheet){
        for(float f=0;sheet&&f<1;f+=Time.unscaledDeltaTime*4){
            sheet.anchoredPosition=new Vector2(144,Mathf.SmoothStep(-880,lift-900,f));yield return null;
        }
        if(sheet)sheet.anchoredPosition=new Vector2(144,lift-900);
    }
    void DrawBook(Action resume){
        if(journalRoot){journalRoot.gameObject.SetActive(false);Destroy(journalRoot.gameObject);}
        lift=Mathf.Clamp(lift,241,atPC?490:763);
        root=ui;root=journalRoot=Box("單頁筆記",144,900-lift,1312,800);
        back=()=>{journal=false;resume();};
        void Refresh(){sound.Play(Cue.Page);DrawBook(resume);}
        var grip=Hit(Art(paper,2,0,0,1312,810),null);
        grip.endDrag=()=>{if(lift<212){lift=342;back();}else if(atPC)PC();else Refresh();};
        grip.drag=d=>{lift=Mathf.Clamp(lift+d.y,149,atPC?490:763);journalRoot.anchoredPosition=new Vector2(144,lift-900);};
        B(U73("ui030"),60,33,95,()=>{wordDay=0;Refresh();},48,20,1);
        for(int d=1;d<=s.day;d++){int k=d;B((wordDay==k?"●":"")+"D"+d,158+d*66,33,66,()=>{wordDay=k;Refresh();},48,19,1);}
        B(U73("ui031"),1167,27,75,back,55,31,1);
        {
            T(U73("ui032"),656,36,497,44,20,ink);
            var sc=ScrollArea(85,101,1140,lift-122,68*((s.words.Count+4)/5));
            int i=0;
            foreach(string word in s.words){if(wordDay>0&&s.wordDays[s.words.IndexOf(word)]!=wordDay)continue;
                float x=i%5*226,y=i/5*68;i++;
                B(word,x,y,160,()=>{
                    var words=Split(search).ToList();if(!words.Contains(word))words.Add(word);
                    if(words.Count>2){Toast(U73("ui033"));return;}search=string.Join(" ",words);Open(1);
                },54,24,1);
                B("×",x+160,y,49,()=>{s.wordDays.RemoveAt(s.words.IndexOf(word));s.words.Remove(word);bool first=!s.Has("deleted");s.Flag("deleted");Store();Refresh();if(first&&assist)Toast(U73("ui034"));},54,22,1);
                Art(null,-1,x+14,y+55,185,1,"92654C");
            }
            if(i==0)T(U73("ui035"),21,6,874,58,22,ink);
        }
        root=ui;
    }
    int wordDay,folder,opened=-1;
    void Records(float w,float h){
        var frame=root;
        void Refresh(){PC();}
        B(U73("ui036"),10,45,124,()=>{folder=0;opened=-1;Refresh();},48,22,2);
        if(folder>0)B(U73("ui015")+folder+" 天",142,45,140,()=>{opened=-1;Refresh();},48,22,2);
        if(opened<0){
            if(s.sessions.Count==0)T(U73("ui037"),70,109,400,56,24,green);
            for(int i=0;i<(folder==0?s.day:s.sessions.Count);i++){
                int k=i;
                if(folder==0)Art(folderIcon,-1,39+i%4*233,104+i/4*65,42,42);
                else if(s.sessions[i].StartsWith("D"+folder+" "))Art(fileIcon,-1,36+(i%4)*240,108,41,41);
                if(folder==0)B(U73("ui015")+(i+1)+" 天",39+i%4*233,105+i/4*65,220,()=>{folder=k+1;Refresh();},55,22,2);
                else if(s.sessions[i].StartsWith("D"+folder+" "))B(s.sessions[i],77+(i%4)*240,103,187,()=>{opened=k;scrollY=0;Refresh();},60,22,2);
            }
        }else{
            record=opened;
            T(s.sessions[record],275,45,410,48,23,green);
            int start=s.offsets[record],end=record+1<s.offsets.Count?s.offsets[record+1]:s.history.Count;
            var seen=new HashSet<string>(s.words);
            var sc=ScrollArea(22,100,w-44,h-110,1);sc.onValueChanged.AddListener(_=>{if(sc&&sc.content)scrollY=sc.content.anchoredPosition.y;});
            float y=0;
            for(int n=start;n<end;n++){
                string line=s.history[n].Replace("現場｜","｜");int pos=line.IndexOf('｜');
                T(line.Substring(0,Math.Max(0,pos)),6,y,169,42,21,green);
                var t=T(Mark(line.Substring(pos+1),false,seen),181,y,w-241,100,23,cream);
                t.enableAutoSizing=false;t.alignment=TextAlignmentOptions.TopLeft;
                float rowHeight=t.GetPreferredValues(t.text,w-241,10000).y+16;
                t.rectTransform.sizeDelta=new Vector2(w-241,rowHeight);t.raycastTarget=true;
                t.gameObject.AddComponent<TermTap>().pick=k=>{
                    scrollY=sc.content.anchoredPosition.y;
                    s.Collect(k);Store();Refresh();
                };
                y+=rowHeight+7;Art(null,-1,4,y,1104,1,"78503955");y+=14;
            }
            root.sizeDelta=new Vector2(w-44,Mathf.Max(y,h-110));
            root.anchoredPosition=Vector2.up*scrollY;
        }
        root=frame;
    }
 }
}
