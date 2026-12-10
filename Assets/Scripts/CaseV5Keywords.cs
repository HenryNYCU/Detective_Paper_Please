using System.Text.RegularExpressions;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Keeps quoted dialogue verbatim; only marks surface strings the original record already contains.
public static class CaseV5Keywords
{
    static readonly Regex LinkPattern=new Regex(@"<link=""casekw:([^""]+)"">(.*?)</link>",RegexOptions.Singleline);
    public static string HighlightOwned(string original)
    {
        string decorated=CaseArchiveKeywords.Highlight(original??"");
        InvestigationDataManager data=InvestigationDataManager.Instance;
        return LinkPattern.Replace(decorated,m=>{
            string id=m.Groups[1].Value;
            if(CaseArchiveKeywords.IsPlainResearchNote(id) || (data!=null && data.HasClue(id)))return m.Value;
            return Regex.Replace(m.Groups[2].Value,"<[^>]*>","");
        });
    }
}
public sealed class CaseV5KeywordClick : MonoBehaviour, IPointerClickHandler
{
    public CaseV5DesktopUI desktop;
    public void OnPointerClick(PointerEventData eventData)
    {
        TMP_Text words=GetComponent<TMP_Text>(); if(words==null||desktop==null)return;
        Canvas c=words.GetComponentInParent<Canvas>();
        Camera camera=c!=null && c.renderMode!=RenderMode.ScreenSpaceOverlay?c.worldCamera:null;
        int index=TMP_TextUtilities.FindIntersectingLink(words,eventData.position,camera);
        if(index<0)return;
        TMP_LinkInfo info=words.textInfo.linkInfo[index];
        string id=info.GetLinkID();if(!id.StartsWith("casekw:"))return;
        desktop.ClickTranscriptKeyword(id.Substring(7),info.GetLinkText());
    }
}
