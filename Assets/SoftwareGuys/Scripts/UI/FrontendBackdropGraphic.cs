using UnityEngine;
using UnityEngine.UI;

namespace SoftwareGuys
{
    [RequireComponent(typeof(CanvasRenderer))]
    public class FrontendBackdropGraphic : MaskableGraphic
    {
        protected override void Awake(){base.Awake();raycastTarget=false;}
        protected override void OnPopulateMesh(VertexHelper helper)
        {
            helper.Clear();Rect rect=rectTransform.rect;
            // Una sombra azul a la izquierda mantiene legibles los menús sin tapar el escenario 3D.
            helper.AddVert(new Vector3(rect.xMin,rect.yMin),new Color(.025f,.04f,.13f,.82f),Vector2.zero);
            helper.AddVert(new Vector3(rect.xMin,rect.yMax),new Color(.035f,.08f,.23f,.74f),Vector2.zero);
            helper.AddVert(new Vector3(rect.xMax,rect.yMax),new Color(.06f,.16f,.3f,.04f),Vector2.zero);
            helper.AddVert(new Vector3(rect.xMax,rect.yMin),new Color(.035f,.035f,.16f,.17f),Vector2.zero);
            helper.AddTriangle(0,1,2);helper.AddTriangle(0,2,3);
        }
    }
}
