using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class DigitalSpikeTile : MonoBehaviour
    {
        public Transform spikes;public Renderer panel;public Collider zone;
        public float cycle=7,warning=1.4f,active=1.2f,offset;
        public bool Dangerous {get;private set;}
        MaterialPropertyBlock block;
        public static bool ActiveAt(double time,float cycle,float active,float offset)=>Mathf.Repeat((float)time+offset,cycle)>=cycle-active;
        void Awake(){block=new MaterialPropertyBlock();zone.enabled=false;}
        void FixedUpdate()
        {
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            var race=NetworkRaceManager.Instance;if(race!=null)time-=race.startTime;
            float phase=Mathf.Repeat((float)time+offset,cycle);Dangerous=ActiveAt(time,cycle,active,offset)&&time>=0;
            float rise=Dangerous?Mathf.Clamp01((phase-(cycle-active))/.15f):.02f;
            zone.enabled=Dangerous&&rise>.25f;spikes.localScale=new Vector3(1,rise,1);
            Color color=Dangerous?new Color(1,.12f,.48f):phase>cycle-active-warning?new Color(1,.7f,.05f):new Color(.04f,.35f,.46f);
            block.SetColor("_Color",color);block.SetColor("_EmissionColor",color*.5f);panel.SetPropertyBlock(block);
        }
    }
}
