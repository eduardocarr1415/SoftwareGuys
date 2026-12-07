using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    // Fixed altitude and depth: the shark crosses the lane in a straight line.
    public class SharkPatrol : MonoBehaviour
    {
        public float phase,speed=5f,halfWidth=8f;
        public int side=1;public Transform tail;
        Vector3 origin;Rigidbody body;ImpactHazard impact;
        public Vector3 PositionAt(Vector3 center,double time)
        {return center+Vector3.right*(Mathf.PingPong((float)(time*speed)+phase,halfWidth*2)-halfWidth)*side;}
        void Awake(){origin=transform.position;body=GetComponent<Rigidbody>();impact=GetComponent<ImpactHazard>();}
        void FixedUpdate()
        {
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            Vector3 p=PositionAt(origin,time);
            float direction=PositionAt(origin,time+.02).x>=p.x?1:-1;
            body.MovePosition(p);body.MoveRotation(Quaternion.Euler(0,direction*90,0));
            if(impact!=null){impact.direction=HazardDirection.Fixed;impact.fixedDirection=Vector3.right*direction;}
            if(tail!=null)tail.localRotation=Quaternion.Euler(0,Mathf.Sin((float)time*7+phase)*24,0);
        }
    }
}
