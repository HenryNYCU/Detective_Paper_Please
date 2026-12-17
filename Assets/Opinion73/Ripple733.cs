using UnityEngine;
using UnityEngine.UI;
namespace RainSevenThree {
 [RequireComponent(typeof(CanvasRenderer))]   
 public sealed class Ripple733:MaskableGraphic {
    public float radius;
    protected override void OnPopulateMesh(VertexHelper vh){
        vh.Clear();var center=rectTransform.rect.center;
        for(int i=0;i<=96;i++){
            float f=i*Mathf.PI/48;
            Vector2 d=new Vector2(Mathf.Cos(f),Mathf.Sin(f));
            vh.AddVert(center+d*radius,color,Vector2.zero);
            vh.AddVert(center+d*(radius+1.25f),color,Vector2.zero);
            int j=i*2;if(i==0)continue;
            vh.AddTriangle(j-2,j-1,j);vh.AddTriangle(j,j-1,j+1);
        }
    }
 }
}
