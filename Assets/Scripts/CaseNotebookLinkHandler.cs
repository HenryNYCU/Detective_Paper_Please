using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

public class CaseNotebookLinkHandler : MonoBehaviour, IPointerClickHandler
{
    // Kept for old serialized Inspector field; replaced by read-only record search.
    public CaseResearchUI research;
    public CaseRecordsUI records;
    private TMP_Text words;
    void Awake() { words=GetComponent<TMP_Text>(); }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (words==null) return;
        Canvas c=words.GetComponentInParent<Canvas>();
        Camera cam=c!=null && c.renderMode!=RenderMode.ScreenSpaceOverlay ? c.worldCamera : null;
        int idx=TMP_TextUtilities.FindIntersectingLink(words,eventData.position,cam);
        if (idx<0) return;
        string id=words.textInfo.linkInfo[idx].GetLinkID();
        CaseRecordsUI target=records!=null?records:CaseRecordsUI.Instance;
        if (target!=null)
        {
            target.SelectFromNotebook(id);
            CaseClueCatalog.Entry e=CaseClueCatalog.Find(id);
            CaseFeedbackToast.TryShow("已將「"+(e!=null?e.title:id)+"」設為電腦的搜尋字。",2.5f);
            CaseExperienceAudio.TryPlay("click");
        }
    }
}
