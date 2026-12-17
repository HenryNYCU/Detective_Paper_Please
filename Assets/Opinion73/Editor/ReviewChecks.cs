using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Collections.Generic;
namespace RainSevenThree {
 public static class ReviewChecks {
    static T Load<T>(string id) where T:class {
        var a=AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Opinion73/Story/"+id+".json");
        if(!a)throw new Exception("找不到 "+id+".json");
        return JsonUtility.FromJson<T>(a.text);
    }
    static void Check(bool valid,string msg){if(!valid)throw new Exception("V7 驗收失敗　"+msg);}
    [MenuItem("Tools/輿論與罪惡/V7.3 驗證劇情與結局（不寫入存檔）")]
    public static void Verify(){
        var bank=Load<ScriptBank>("Script");
        Check(bank.evidence.Length==7&&bank.entries.Select(t=>t.id).Distinct().Count()==bank.entries.Length,"證據或文字代碼重複");
        CaseState.Evidence=bank.evidence;
        var days=Enumerable.Range(1,7).Select(i=>Load<Episode>("Day"+i)).ToArray();
        Check(days.Select(d=>d.visits.Length).SequenceEqual(new[]{3,3,4,3,3,3,0}),"逐日訪客數");
        foreach(var d in days)foreach(var v in d.visits){
            Check(v.face>=-1&&v.face<6&&v.lines.Length>0&&v.options.Length>=2,v.name);
            foreach(var a in v.options)Check(!string.IsNullOrEmpty(a.flag)&&!string.IsNullOrEmpty(a.reply),v.name+" 選項缺漏");
        }
        int total=0;
        foreach(var a in days[0].visits[0].options)
        foreach(var b in days[0].visits[1].options)
        foreach(var c in days[0].visits[2].options)
        foreach(bool closed in new[]{false,true})
        foreach(bool patrol in new[]{false,true}){
            var s=new CaseState{closed=closed};
            if(closed)s.closed=false;
            foreach(var opt in new[]{a,b,c})s.Resolve(opt);
            s.Change(patrol?5:0,patrol?0:2);s.Change(-days[0].decay,0);
            Check(s.r==70+a.r+b.r+c.r+(patrol?0:-5)&&s.j==50+a.j+b.j+c.j+(patrol?0:2),"第一天分數");
            var r=JsonUtility.FromJson<CaseState>(JsonUtility.ToJson(s));
            Check(r.Has(a.flag)&&r.Has(b.flag)&&r.Has(c.flag)&&r.r==s.r&&r.j==s.j,"存讀檔");total++;
        }
        void Judge(int r,int j,string suspect,string expected,bool alert=false,bool full=true){
            var x=new CaseState{r=r,j=j};if(alert)x.Flag("alert");
            x.Judge(suspect,full?new List<string>{"E1","E2","E3"}:new List<string>{"E1","E2","E5"});
            Check(x.end==expected,expected);
        }
        Judge(55,55,"陳柏揚","民意的英雄");Judge(54,55,"陳柏揚","孤獨的真相");Judge(55,54,"陳柏揚","孤獨的真相");
        Judge(60,60,"陳柏揚","放虎歸山",true);Judge(60,60,"陳柏揚","放虎歸山",false,false);
        Judge(60,60,"林書遠","失控的審判");Judge(60,60,"無法結案","眾口的處刑");
        var fail=new CaseState();fail.Change(-100,0);Check(fail.end=="眾口的處刑","聲譽歸零");
        fail=new CaseState();fail.Change(0,-100);Check(fail.end=="失控的審判","公正歸零");
        Debug.Log("V7 七日資料、第一天 "+total+" 組基礎計分、存讀檔與結局條件通過。尚需 Play Mode 操作檢查。");
    }
 }
}
