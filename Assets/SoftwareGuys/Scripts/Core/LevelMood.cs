using UnityEngine;
using UnityEngine.Rendering;

namespace SoftwareGuys
{
    public class LevelMood : MonoBehaviour
    {
        public bool night;
        public Material skybox;
        void OnEnable()
        {
            if(!Application.isPlaying)return;
            if(skybox!=null){RenderSettings.skybox=skybox;if(Camera.main!=null)Camera.main.clearFlags=CameraClearFlags.Skybox;}
            RenderSettings.ambientMode=AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=night?new Color(.65f,.7f,.9f):new Color(.68f,.8f,1);
            RenderSettings.ambientEquatorColor=night?new Color(.46f,.52f,.72f):new Color(.56f,.65f,.74f);
            RenderSettings.ambientGroundColor=night?new Color(.3f,.35f,.5f):new Color(.3f,.35f,.44f);
            if(night){var sun=GameObject.Find("Sun");if(sun!=null){var light=sun.GetComponent<Light>();light.intensity=.95f;light.color=new Color(.82f,.9f,1);}}
            RenderSettings.fogColor=night?new Color(.045f,.09f,.18f):new Color(.5f,.75f,.94f);RenderSettings.fogDensity=night?.003f:.0018f;
        }
    }
}
