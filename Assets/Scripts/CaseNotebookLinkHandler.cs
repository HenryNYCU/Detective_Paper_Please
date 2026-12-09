using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// 筆記本橘色字 -> 電腦查詢工作區（可以同時打開兩種工具）。
public class CaseNotebookLinkHandler : MonoBehaviour, IPointerClickHandler
{
    public CaseResearchUI research;
    private TMP_Text textComponent;

    void Awake() { textComponent = GetComponent<TMP_Text>(); }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (textComponent == null) return;
        Canvas canvas = textComponent.GetComponentInParent<Canvas>();
        Camera cam = canvas != null && canvas.renderMode != RenderMode.ScreenSpaceOverlay ? canvas.worldCamera : null;
        int index = TMP_TextUtilities.FindIntersectingLink(textComponent, eventData.position, cam);
        if (index < 0) return;
        string id = textComponent.textInfo.linkInfo[index].GetLinkID();
        if (research != null) research.AddClueToQuery(id);
        else CaseFeedbackToast.TryShow("已選擇筆記，請打開左側電腦繼續查詢。");
    }
}
