using UnityEngine;
using Mirror;
namespace SoftwareGuys
{
    public class PulseBridgePlatform : MonoBehaviour
    {
        public float offset;public float cycle=8.8f,solidTime=6.8f;
        Collider surface;Renderer[] visuals;
        void Awake(){surface=GetComponent<Collider>();visuals=GetComponentsInChildren<Renderer>();}
        void FixedUpdate()
        {
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            float phase=Mathf.Repeat((float)time+offset,cycle);bool solid=phase<solidTime;
            surface.enabled=solid;bool visible=solid&&(phase<solidTime-1.3f||Mathf.Repeat(phase*4,1)<.7f);
            foreach(var renderer in visuals)renderer.enabled=visible;
        }
    }
}
