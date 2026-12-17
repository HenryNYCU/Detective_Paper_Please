using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
namespace RainSevenThree {
 public class TermTap:MonoBehaviour,IPointerClickHandler {
    public System.Action other;
    public System.Action<string> pick;
    public void OnPointerClick(PointerEventData e){
        var t=GetComponent<TMP_Text>();
        int i=TMP_TextUtilities.FindIntersectingLink(t,e.position,e.pressEventCamera);
        if(i>=0)pick?.Invoke(t.textInfo.linkInfo[i].GetLinkID());else other?.Invoke();
    }
 }
}
