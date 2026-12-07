using UnityEngine;

namespace SoftwareGuys
{
    public class FrontendStageAnchor : MonoBehaviour
    {
        public Vector3 worldPosition;
        RectTransform rect;
        void Awake()=>rect=GetComponent<RectTransform>();
        void LateUpdate()
        {
            if(Camera.main==null)return;
            Vector3 point=Camera.main.WorldToViewportPoint(worldPosition);
            rect.anchorMin=rect.anchorMax=new Vector2(point.x,point.y);
            rect.anchoredPosition=Vector2.zero;
        }
    }
}
