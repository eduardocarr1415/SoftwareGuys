using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class PulseBridgePlatform : MonoBehaviour
    {
        public float offset,cycle=14.5f,solidTime=10.5f;
        public bool alwaysSolid;
        Collider surface;Renderer[] visuals;
        public bool SolidAt(double elapsed)=>alwaysSolid||elapsed<offset||Mathf.Repeat((float)elapsed-offset,cycle)<solidTime;
        void Awake(){surface=GetComponent<Collider>();visuals=GetComponentsInChildren<Renderer>();}
        void FixedUpdate()
        {
            var race=NetworkRaceManager.Instance;
            double elapsed=race!=null?NetworkTime.time-race.startTime:Time.timeAsDouble;
            bool solid=SolidAt(elapsed);surface.enabled=solid;
            float phase=Mathf.Repeat((float)elapsed-offset,cycle);
            bool visible=solid&&(alwaysSolid||elapsed<offset||phase<solidTime-1.6f||Mathf.Repeat(phase*4,1)<.7f);
            foreach(var r in visuals)r.enabled=visible;
        }
    }
}
