using UnityEngine;
using UnityEngine.UI;

namespace SoftwareGuys
{
    [RequireComponent(typeof(CanvasRenderer))]
    [DisallowMultipleComponent]
    public class CrownGraphic : MaskableGraphic
    {
        protected override void Awake(){base.Awake();raycastTarget=false;}
        public override bool Raycast(Vector2 point,Camera eventCamera)=>false;
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();Rect rect=rectTransform.rect;
            Vector2[] points={new Vector2(0,1),new Vector2(.28f,.48f),new Vector2(.5f,1.1f),new Vector2(.72f,.48f),new Vector2(1,1),new Vector2(.86f,0),new Vector2(.14f,0)};
            Vector2 center=new Vector2(.5f,.3f);
            helper.AddVert(new Vector3(rect.x+center.x*rect.width,rect.y+center.y*rect.height,0),color,Vector2.zero);
            foreach(var p in points)helper.AddVert(new Vector3(rect.x+p.x*rect.width,rect.y+p.y*rect.height,0),color,Vector2.zero);
            for(int i=0;i<points.Length;i++)helper.AddTriangle(0,i+1,(i+1)%points.Length+1);
        }
    }
}
