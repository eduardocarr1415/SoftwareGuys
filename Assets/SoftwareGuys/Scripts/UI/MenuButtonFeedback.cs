using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace SoftwareGuys
{
    [RequireComponent(typeof(Button))]
    public class MenuButtonFeedback : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerDownHandler, IPointerUpHandler, ISelectHandler, IDeselectHandler
    {
        Button button;
        bool hovered,pressed;
        void Awake()=>button=GetComponent<Button>();
        void OnDisable(){hovered=false;pressed=false;transform.localScale=Vector3.one;}
        void Update()
        {
            float scale=button.interactable?(pressed?.975f:hovered?1.025f:1):1;
            transform.localScale=Vector3.Lerp(transform.localScale,Vector3.one*scale,Time.unscaledDeltaTime*18);
        }
        public void OnPointerEnter(PointerEventData data)=>hovered=true;
        public void OnPointerExit(PointerEventData data){hovered=false;pressed=false;}
        public void OnPointerDown(PointerEventData data){if(data.button==PointerEventData.InputButton.Left)pressed=true;}
        public void OnPointerUp(PointerEventData data)=>pressed=false;
        public void OnSelect(BaseEventData data)=>hovered=true;
        public void OnDeselect(BaseEventData data){hovered=false;pressed=false;}
    }
}
