using System.Collections.Generic;
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.TestTools;
using UnityEditor.TestTools;

namespace SoftwareGuys.Tests
{
    public class FrontendInteractionTests
    {
        [Test]
        public void CrownAlwaysHasCanvasRenderer()
        {
            var go=new GameObject("QA_Crown",typeof(RectTransform));
            try
            {
                var crown=go.AddComponent<CrownGraphic>();
                Assert.NotNull(go.GetComponent<CanvasRenderer>());
                Assert.IsFalse(crown.Raycast(Vector2.zero,null));
            }
            finally{Object.DestroyImmediate(go);}
        }
        [UnityTest]
        public IEnumerator DecorativeCrownDoesNotBlockButtonClick()
        {
            yield return new EnterPlayMode();
            var root=new GameObject("QA_Canvas",typeof(Canvas),typeof(GraphicRaycaster));
            var events=new GameObject("QA_Events",typeof(EventSystem));
            try
            {
                var canvas=root.GetComponent<Canvas>();canvas.renderMode=RenderMode.ScreenSpaceOverlay;canvas.sortingOrder=32000;
                var buttonObject=new GameObject("QA_Button",typeof(RectTransform),typeof(Image),typeof(Button));buttonObject.transform.SetParent(root.transform,false);
                var rect=buttonObject.GetComponent<RectTransform>();rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);rect.sizeDelta=new Vector2(300,120);
                var decoration=new GameObject("QA_Crown",typeof(RectTransform),typeof(CrownGraphic));decoration.transform.SetParent(root.transform,false);
                decoration.GetComponent<RectTransform>().sizeDelta=new Vector2(100,100);
                yield return null;
                Canvas.ForceUpdateCanvases();
                var pointer=new PointerEventData(events.GetComponent<EventSystem>()){position=RectTransformUtility.WorldToScreenPoint(null,rect.position),button=PointerEventData.InputButton.Left};
                var results=new List<RaycastResult>();root.GetComponent<GraphicRaycaster>().Raycast(pointer,results);
                Assert.IsTrue(results.Any(r=>r.gameObject==buttonObject),"El raycaster debe encontrar el botón aunque exista la corona.");
                bool clicked=false;buttonObject.GetComponent<Button>().onClick.AddListener(()=>clicked=true);
                ExecuteEvents.Execute(buttonObject,pointer,ExecuteEvents.pointerClickHandler);
                Assert.IsTrue(clicked,"El botón debe recibir el clic.");
            }
            finally{Object.DestroyImmediate(root);Object.DestroyImmediate(events);}
            yield return new ExitPlayMode();
        }
    }
}
