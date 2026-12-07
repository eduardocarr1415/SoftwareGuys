using UnityEngine;
using Mirror;
namespace SoftwareGuys
{
    public class NightLaserGate : MonoBehaviour
    {
        public Transform beam;public Collider zone;public Renderer lamp;
        public float cycle=5.8f,active=1.4f,offset;
        public bool Dangerous {get;private set;}
        MaterialPropertyBlock block;
        public static bool IsActive(double time,float cycle,float active,float offset)=>Mathf.Repeat((float)time+offset,cycle)>=cycle-active;
        void Awake(){block=new MaterialPropertyBlock();if(zone!=null)zone.enabled=false;}
        void FixedUpdate()
        {
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            float phase=Mathf.Repeat((float)time+offset,cycle);Dangerous=IsActive(time,cycle,active,offset);
            if(beam!=null)beam.gameObject.SetActive(Dangerous);if(zone!=null)zone.enabled=Dangerous;
            if(lamp!=null){var color=Dangerous?new Color(1,.1f,.4f):phase>cycle-active-1?new Color(1,.65f,.08f):new Color(.08f,.8f,.7f);block.SetColor("_Color",color);block.SetColor("_EmissionColor",color*.8f);lamp.SetPropertyBlock(block);}
        }
    }
}
