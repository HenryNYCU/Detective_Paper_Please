using UnityEngine;
using System;
using System.Collections.Generic;
namespace RainSevenThree {
 [Serializable] public class TextEntry {public string id,text;}
 [Serializable] public class QueryCard {public string id,title,ask;}
 [Serializable] public class ScriptBank {
    public TextEntry[] entries,labels;
    public string[] terms,evidence,details; public QueryCard[] questions; public TextEntry[] aliases;
 }
 public partial class RainGame {
    public TextAsset copyFile; ScriptBank bank;
    public TextAsset interfaceFile;string U73(string id)=>copy[id];
    readonly Dictionary<string,string> labelOverrides=new Dictionary<string,string>();
    string Caption(string t)=>t!=null&&labelOverrides.TryGetValue(t.Trim(),out var value)?value:t;
    readonly Dictionary<string,string> copy=new Dictionary<string,string>();
    void ReadScript(){
        bank=JsonUtility.FromJson<ScriptBank>(copyFile.text);
        foreach(var label in JsonUtility.FromJson<ScriptBank>(interfaceFile.text).entries)copy[label.id]=label.text;
        foreach(var e in bank.entries)copy.Add(e.id,e.text);
        if(bank.labels!=null)foreach(var e in bank.labels)if(e.text!=e.id)labelOverrides[e.id]=e.text;
        aliases.Clear();foreach(var pair in bank.aliases)aliases[pair.id]=pair.text;vocab=bank.terms;CaseState.Evidence=bank.evidence;
    }
    string L(string key)=>copy[key];
 }
}
