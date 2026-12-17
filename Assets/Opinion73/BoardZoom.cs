using UnityEngine;
using UnityEngine.EventSystems;
namespace RainSevenThree {
 public class BoardZoom:MonoBehaviour,IScrollHandler {
    public System.Action<float> change;
    public void OnScroll(PointerEventData data){change?.Invoke(data.scrollDelta.y);}
 }
}
