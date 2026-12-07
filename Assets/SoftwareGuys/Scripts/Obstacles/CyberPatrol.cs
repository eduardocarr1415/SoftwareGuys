using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class CyberPatrol : MonoBehaviour
    {
        public bool virus;public float speed=4.2f,phase,halfWidth=7.5f;
        Vector3 origin;Rigidbody body;ImpactHazard impact;Transform model;
        public Vector3 PositionAt(Vector3 center,double time)=>center+Vector3.right*(Mathf.PingPong((float)(time*speed)+phase,halfWidth*2)-halfWidth);
        void Awake(){origin=transform.position;body=GetComponent<Rigidbody>();impact=GetComponent<ImpactHazard>();model=transform.Find("PatrolVisual");}
        void FixedUpdate()
        {
            double t=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            Vector3 pos=PositionAt(origin,t);float sign=PositionAt(origin,t+.02).x>=pos.x?1:-1;body.MovePosition(pos);
            impact.fixedDirection=Vector3.right*sign;
            if(model!=null)model.localRotation=virus?Quaternion.Euler((float)t*36,(float)t*48,0):Quaternion.Euler(0,sign*90,0);
        }
    }
}
