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
        journal=true;wordDay=0;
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
        lift=Mathf.Clamp(lift,241,atPC?423:774);
        root=ui;root=journalRoot=Box("單頁筆記",144,900-lift,1312,800);
        back=()=>{journal=false;resume();};
        void Refresh(){sound.Play(Cue.Page);DrawBook(resume);}
        var grip=Hit(noteSheet?Art(noteSheet,-1,0,0,1312,810):Art(paper,2,0,0,1312,810),null);
        Art(null,-1,66,81,1178,1,"6843279E");
        Art(null,-1,wordDay==0?144:177+62*wordDay,78,wordDay==0?88:51,3,"913C29");
        grip.endDrag=()=>{if(lift<212){lift=342;back();}else Refresh();};
        grip.drag=d=>{lift=Mathf.Clamp(lift+d.y,149,atPC?423:774);journalRoot.anchoredPosition=new Vector2(144,lift-900);};
        B(U73("ui030"),139,27,96,()=>{wordDay=0;Refresh();},48,20,1);
        for(int d=1;d<=s.day;d++){int k=d;B((wordDay==k?"●":"")+"D"+d,171+d*62,27,62,()=>{wordDay=k;Refresh();},48,19,1);}
        B(Skin.fold,1167,27,91,back,46,21,1);
        {
            T(Skin.tabs,676,27,450,44,18,ink);
            var sc=ScrollArea(92,94,1140,lift-108,68*((s.words.Where((v,n)=>wordDay==0||s.wordDays[n]==wordDay).Count()+5)/6));
            int i=0;
            foreach(string word in s.words){if(wordDay>0&&s.wordDays[s.words.IndexOf(word)]!=wordDay)continue;
                float x=i%6*190,y=i/6*68;i++;
                B(word,x,y,139,()=>{
                    var words=Split(search).ToList();if(cursor>=0&&urls[cursor]=="?"+search)words.Clear();if(!words.Contains(word))words.Add(word);
                    if(words.Count>2){Toast(U73("ui033"));return;}search=string.Join(" ",words);Open(1);
                },54,24,1);
                B("×",x+139,y,45,()=>{s.wordDays.RemoveAt(s.words.IndexOf(word));s.words.Remove(word);bool first=!s.Has("deleted");s.Flag("deleted");Store();if(atPC)PC();else Refresh();if(first&&assist)Toast(U73("ui034"));},54,22,1);
                Art(null,-1,x+12,y+55,165,1,"92654C");
            }
            if(i==0)T(Lesson?HelpText():U73("ui035"),21,6,1080,58,21,ink);
        }
        root=ui;
    }
    int wordDay,folder,opened=-1;
    void Records(float w,float h){
        var frame=root;
        void Refresh(){PC();}
        if(folder>0)TerminalButton(U73("ui084"),12,52,112,40,()=>{if(opened>=0)opened=-1;else folder=0;scrollY=0;Refresh();});
        TerminalButton(U73("ui085"),folder>0?130:28,52,110,40,()=>{folder=0;opened=-1;scrollY=0;Refresh();});
        if(folder>0)TerminalButton("›　"+string.Format(Skin.folder,folder),245,52,134,40,()=>{opened=-1;scrollY=0;Refresh();});
        string Name(int i){
            string value=s.sessions[i];value=value.Substring(value.IndexOf(' ')+1);
            return value=="老魏"?"老魏（守墓人）":value;
        }
        if(opened<0){
            if(s.sessions.Count==0){T(U73("ui037"),34,105,400,56,20,green);return;}
            int visible=0;
            for(int i=0;i<(folder==0?s.day:s.sessions.Count);i++){
                int k=i;bool date=folder==0;
                if(date&&!s.sessions.Any(v=>v.StartsWith("D"+(k+1)+" ")))continue;
                if(!date&&!s.sessions[k].StartsWith("D"+folder+" "))continue;
                float x=22+visible%4*((w-44)/4),y=116+visible/4*146;visible++;
                float width=(w-44)/4;
                var plate=Art(null,-1,x,y,width-6,132,"FFFFFF00");
                Art(date?folderIcon:fileIcon,-1,x+width/2-40,y+7,77,77);
                var tag=T(date?string.Format(Skin.folder,k+1):Name(k),x+4,y+85,width-8,39,19,green,true);
                var file=Hit(plate,()=>{if(date)folder=k+1;else{opened=k;scrollY=0;}Refresh();});
                file.enter=()=>{plate.color=C("A6D6BC29");tag.color=Color.white;};
                file.leave=()=>{plate.color=Color.clear;tag.color=C(green);};
            }
        }else{
            record=opened;
            T("›　"+Name(record),385,49,340,45,20,green);
            if(assist&&!s.Has("records732")){s.Flag("records732");Toast(U73("ui086"));}
            int start=s.offsets[record],end=record+1<s.offsets.Count?s.offsets[record+1]:s.history.Count;
            bool guide=Lesson&&folder==1&&record==0;
            if(guide)T(Absent.Length==0?Skin.pair:string.Format(Skin.record,Absent),27,96,w-54,45,18,"FFE9BE");
            var seen=new HashSet<string>(s.words);
            var sc=ScrollArea(22,guide?148:100,w-44,h-(guide?158:110),1);sc.onValueChanged.AddListener(_=>{if(sc&&sc.content)scrollY=sc.content.anchoredPosition.y;});
            float y=0;
            for(int n=start;n<end;n++){
                string line=s.history[n].Replace("現場｜","｜");int pos=line.IndexOf('｜');
                string who=line.Substring(0,Math.Max(0,pos));
                if(who.StartsWith("D")&&who.Contains("  "))who=who.Substring(who.IndexOf("  ",StringComparison.Ordinal)+2);
                T(who,6,y,132,35,19,"80B098");
                var t=T(Mark(line.Substring(pos+1),false,seen),143,y,w-212,100,20,green);
                t.enableAutoSizing=false;t.alignment=TextAlignmentOptions.TopLeft;
                float rowHeight=t.GetPreferredValues(t.text,w-212,10000).y+16;
                t.rectTransform.sizeDelta=new Vector2(w-212,rowHeight);t.raycastTarget=true;
                t.gameObject.AddComponent<TermTap>().pick=k=>{
                    scrollY=sc.content.anchoredPosition.y;
                    s.Collect(k);Store();Refresh();Toast("＋　"+k);
                };
                y+=rowHeight+7;Art(null,-1,4,y,w-52,1,"A4CEBE30");y+=14;
            }
            root.sizeDelta=new Vector2(w-44,Mathf.Max(y,h-(guide?158:110)));
            root.anchoredPosition=Vector2.up*scrollY;
        }
        root=frame;
    }
 }
}
