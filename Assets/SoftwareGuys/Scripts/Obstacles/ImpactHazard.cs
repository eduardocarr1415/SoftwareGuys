using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public enum HazardDirection { Radial, Fixed, Tangential }
    public class ImpactHazard : MonoBehaviour
    {
        [Header("Lanzamiento y derribo")]
        [Range(8,48)] public float launchForce=30;
        [Range(4,24)] public float lift=13;
        [Range(.5f,2.6f)] public float knockdownSeconds=1.6f;
        public HazardDirection direction=HazardDirection.Radial;
        public Vector3 fixedDirection=Vector3.right;
        public Transform impactOrigin;
        public TimedSpikeTrap timer;
        void OnTriggerEnter(Collider other)=>Touch(other);
        void OnTriggerStay(Collider other)=>Touch(other);
        void Touch(Collider other)
        {
            if(!NetworkServer.active || (timer!=null&&!timer.Dangerous))return;
            var player=other.GetComponentInParent<PlayerNetworkController>();if(player==null)return;
            Vector3 center=impactOrigin!=null?impactOrigin.position:transform.position;
            Vector3 radial=Vector3.ProjectOnPlane(player.transform.position-center,Vector3.up).normalized;
            if(radial.sqrMagnitude<.1f)radial=transform.forward;
            Vector3 push=direction==HazardDirection.Fixed?fixedDirection:direction==HazardDirection.Tangential?Vector3.Cross(Vector3.up,radial):radial;
            push=Vector3.ProjectOnPlane(push,Vector3.up).normalized;
            player.ApplyImpact(push*launchForce+Vector3.up*lift,knockdownSeconds);
        }
    }
}
