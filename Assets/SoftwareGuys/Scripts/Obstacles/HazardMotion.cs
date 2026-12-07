using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public enum HazardMotionKind { Sweeper, Pendulum, Piston }
    public class HazardMotion : MonoBehaviour
    {
        public HazardMotionKind kind;
        [Range(.2f,3)]public float speed=1;
        [Range(1,90)]public float angle=56;
        [Range(0,8)]public float travel=5;
        public Vector3 axis=Vector3.forward;
        public float phase;
        Vector3 origin;
        Quaternion rest;
        Rigidbody body;
        void Awake(){origin=transform.position;rest=transform.rotation;body=GetComponent<Rigidbody>();}
        void FixedUpdate()
        {
            float t=(float)(NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble)*speed+phase;
            if(kind==HazardMotionKind.Piston)
            {
                float stroke=Mathf.SmoothStep(0,1,Mathf.Clamp01(Mathf.Sin(t)*2));Vector3 target=origin+axis*travel*stroke;
                if(body!=null)body.MovePosition(target);else transform.position=target;
            }
            else
            {
                Quaternion target=rest*Quaternion.AngleAxis(kind==HazardMotionKind.Sweeper?t*65:Mathf.Sin(t)*angle,axis);
                if(body!=null)body.MoveRotation(target);else transform.rotation=target;
            }
        }
    }
}
