using System;
using System.Collections.Generic;
using System.Linq;
namespace RainSevenThree {
 [Serializable] public class Rules {
    public int checkLow=-10,checkMid=-5,leakOpinion=3,rumorLoss=3,roadDay=3,barnDay=5;public bool submitted=true,rescueOverridesAlert=true;public bool reportAlerts=true;public string[] core={"E1","E2","E3"};
    public int hero=55,passRate=70,warnRate=40,carelessLimit=4,carelessLoss=10;public string lowJusticeEnding="孤獨的真相";
    public int rep,justice,curtain,pressure,archiveJ,patrolR;
    public string morning;
    public Answer[] call,responses;
 }
 [Serializable] public class Episode { public string title; public int opinion,decay; public string narration; public Visit[] visits; }
 [Serializable] public class Visit { public string id,tailQuestion;public string[] lineIds; public string name,note; public int face,pauseAt; public string[] lines,bridge,tail; public Answer[] options; }
 [Serializable] public class Answer { public string id;public bool sensitive; public string text,flag,reply; public int r,j,reaction; }
 [Serializable] public class Card { public int day,source,rating; public string body; public int mark; public float x,y; }
 [Serializable] public class CaseState {
    public static Rules config=new Rules(); public List<int> wordDays=new List<int>();
    public void Collect(string word){if(!words.Contains(word)){words.Add(word);wordDays.Add(day);}}
    public int day=1,r=70,j=50,visitor,bonus,shortDay,careless;
    public bool nightSource; public bool closed,leaked,briefed;
    public string end="";
    public List<string> flags=new List<string>(),history=new List<string>(),words=new List<string>(),threads=new List<string>();
    public List<string> sessions=new List<string>(); public List<int> offsets=new List<int>();
    public List<Card> cards=new List<Card>();
    public static string[] Evidence=new string[7];
    public int Rate=>100*cards.Count(c=>c.mark>0)/Math.Max(1,cards.Count);
    public bool Has(string f)=>flags.Contains(f);
    public int Count=>Enumerable.Range(1,6).Count(i=>Has("E"+i));
    public void Note(string s){
        if(!cards.Any(c=>c.body==s))cards.Add(new Card{body=s,day=day,source=nightSource?-1:sessions.Count-1});
    }
    public void Flag(string f){
        // Ignore absent flags. Day 2's existing telephone choice must work whether
        // the caller uses Resolve(a) or calls Flag(a.flag) directly.
        if(string.IsNullOrEmpty(f))return;
        if(f=="callShort"&&day==2)shortDay=3;
        if(Has(f))return;
        flags.Add(f);
        if(f.Length==2&&f[0]=='E'&&f[1]>='1'&&f[1]<='6') Note(f+"  "+Evidence[f[1]-'0']);
        if(f=="trust")Note("半夜餵貓｜謝家舊穀倉");
        if(f=="help")Note("陳柏揚主動代班");
        if(f=="clear")Note("老蔡頭痛，小揚代班");
        if(f=="bottle")Note("空瓶｜缺少對帳紀錄");if(f=="witness")Note("守夜紀錄");if(f=="doubt")Note("守夜紀錄｜可信度存疑");if(f=="gift")Note("匿名禮物");
        // Keep the original E3 assembly rule exactly.
        if(Has("key")&&(Has("trust")||Has("lock")))Flag("E3");
    }
    public string Change(int a,int b){
        int u=r,v=j;
        r=Math.Max(0,Math.Min(100,r+a)); j=Math.Max(0,Math.Min(100,j+b));
        if(r==0)end="眾口的處刑";else if(j==0)end="失控的審判";
        return (r==u?"":"聲譽 "+(r-u).ToString("+0;-0")+"   ")+(j==v?"":"公正 "+(j-v).ToString("+0;-0"));
    }
    public string Resolve(Answer a){
        if(a.flag=="risk"&&!config.core.All(k=>Has(k)))Flag("alert");
        if(a.flag=="short")shortDay=6;
        if(!closed&&day>1){
            if(day<=3&&!leaked)bonus=config.leakOpinion;
            if(day==4||day==5)Flag("rumor"+day);
            if(a.sensitive){Flag("overheard");if(day==6)Flag("alert");}
            leaked=true;
        }
        // Day 2's revised accusation merges the old cold/hurt choices into hurt.
        // Keep the same contradiction threshold/penalty, include that merged flag.
        bool contradict=Has("E4")&&new[]{"sign","sin","push","cold","hurt","waitHusband","short"}.Contains(a.flag)
            || Has("E2")&&new[]{"praise","escort"}.Contains(a.flag);
        int penalty=contradict&&++careless==config.carelessLimit?config.carelessLoss:0;

        Flag(a.flag);return Change(a.r,a.j-penalty)+(penalty==config.carelessLoss&&penalty>0?"  筆錄矛盾":"");
    }
    public void Judge(string who,List<string> proof){
        if(who=="陳柏揚"&&((Has("saved")&&config.rescueOverridesAlert)||!Has("alert"))&&config.core.All(k=>config.submitted?proof.Contains(k):Has(k)))
            end=j<config.hero?config.lowJusticeEnding:r>=config.hero?"民意的英雄":"孤獨的真相";
        else if(who=="陳柏揚")end="放虎歸山";
        else if(who=="無法結案")end="眾口的處刑";
        else {j=0;end="失控的審判";}
    }
 }
}
