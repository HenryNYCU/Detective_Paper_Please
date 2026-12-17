using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
namespace RainSevenThree {
 public class Handle:MonoBehaviour,IEndDragHandler,IDragHandler,IPointerClickHandler,IPointerEnterHandler,IPointerExitHandler,IPointerDownHandler,IPointerUpHandler {
    public System.Action click,enter,leave,endDrag;
    public void OnEndDrag(PointerEventData e)=>endDrag?.Invoke();
    public System.Action<Vector2> drag;
    public void OnPointerClick(PointerEventData e){if(!e.dragging&&e.button==PointerEventData.InputButton.Left)click?.Invoke();}
    public void OnDrag(PointerEventData e){if(drag!=null){e.eligibleForClick=false;drag(e.delta/GetComponentInParent<Canvas>().scaleFactor);}}
    public void OnPointerEnter(PointerEventData e)=>enter?.Invoke();
    public void OnPointerExit(PointerEventData e)=>leave?.Invoke();
    public void OnPointerDown(PointerEventData e){GetComponentInParent<WindowFocus>()?.raise?.Invoke();GetComponent<Graphic>().CrossFadeColor(new Color(.74f,.66f,.54f),.05f,true,false);}
    public void OnPointerUp(PointerEventData e)=>GetComponent<Graphic>().CrossFadeColor(Color.white,.1f,true,false);
 }
}
