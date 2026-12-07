using UnityEngine;
using UnityEngine.UI;

namespace SoftwareGuys
{
    public class EducationalRobotController : MonoBehaviour
    {
        GameObject robot,stage;
        RenderTexture image;
        Camera avatarCamera;
        public void Setup(GameObject prefab)
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)return;
            stage=new GameObject("BIT_PreviewStage");robot=Instantiate(prefab,stage.transform);
            robot.name="BIT";robot.transform.position=new Vector3(1000,1000,1000);robot.transform.rotation=Quaternion.Euler(0,180,0);
            foreach(var child in robot.GetComponentsInChildren<Transform>(true))child.gameObject.layer=31;
            var appearance=robot.GetComponent<PlayerAppearance>();appearance.previewCharacter=0;appearance.previewAccessory=1;appearance.previewPaint=0;appearance.previewOutfit=0;
            var cameraObject=new GameObject("BIT_Camera",typeof(Camera));cameraObject.transform.SetParent(stage.transform);
            cameraObject.transform.position=new Vector3(1000,1001,997);cameraObject.transform.LookAt(robot.transform.position+Vector3.up);
            var camera=cameraObject.GetComponent<Camera>();camera.orthographic=true;camera.orthographicSize=1.35f;camera.clearFlags=CameraClearFlags.SolidColor;camera.backgroundColor=Color.clear;camera.cullingMask=1<<31;
            var fill=new GameObject("BIT_Fill",typeof(Light));fill.transform.SetParent(stage.transform);fill.transform.rotation=Quaternion.Euler(35,180,0);var light=fill.GetComponent<Light>();light.type=LightType.Directional;light.intensity=1.2f;light.cullingMask=1<<31;light.shadows=LightShadows.None;
            image=new RenderTexture(192,192,16);image.Create();camera.targetTexture=image;
            avatarCamera=camera;avatarCamera.enabled=false;
            var graphic=gameObject.AddComponent<RawImage>();graphic.texture=image;graphic.raycastTarget=false;
            Camera.main.cullingMask&=~(1<<31);
        }
        void OnEnable()
        {
            if(stage!=null)stage.SetActive(true);
            if(robot!=null){var pose=robot.GetComponent<PlayerAnimationController>();pose.previewEmote=0;pose.previewEmoteUntil=Time.time+2;}
        }
        void OnDisable(){if(stage!=null)stage.SetActive(false);}
        void LateUpdate()
        {
            if(robot!=null)robot.transform.position=new Vector3(1000,1000+Mathf.Sin(Time.time*3)*.07f,1000);
            if(avatarCamera!=null)avatarCamera.Render();
        }
        void OnDestroy(){if(stage!=null)Destroy(stage);if(image!=null){image.Release();Destroy(image);}}
    }
}
