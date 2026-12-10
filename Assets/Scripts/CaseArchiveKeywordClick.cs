using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Works on the scrollable transcript and both comparison columns.
public class CaseArchiveKeywordClick : MonoBehaviour, IPointerClickHandler, IPointerEnterHandler, IPointerExitHandler
{
    public CaseRecordsUI records;
    private TMP_Text words;
    void Awake() { words=GetComponent<TMP_Text>(); }
    public void OnPointerClick(PointerEventData data)
    {
        if (words==null) words=GetComponent<TMP_Text>();
        if (words==null) return;
        Canvas canvas=words.GetComponentInParent<Canvas>();
        Camera camera=canvas!=null && canvas.renderMode!=RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        int i=TMP_TextUtilities.FindIntersectingLink(words,data.position,camera);
        if (i<0) return;
        string link=words.textInfo.linkInfo[i].GetLinkID();
        if (!link.StartsWith("casekw:")) return;
        CaseRecordsUI target=records!=null ? records : GetComponentInParent<CaseRecordsUI>();
        if (target!=null) target.ClickKeyword(link.Substring("casekw:".Length));
    }
    public void OnPointerEnter(PointerEventData data) { /* Text links stay underlined even without a cursor change. */ }
    public void OnPointerExit(PointerEventData data) { }
}
