using UnityEngine;
using UnityEngine.EventSystems;
namespace RainSevenThree {
 public sealed class WindowFocus:MonoBehaviour,IPointerDownHandler {
    public System.Action raise;
    public void OnPointerDown(PointerEventData e)=>raise?.Invoke();
 }
}
