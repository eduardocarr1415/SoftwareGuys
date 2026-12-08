using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class CyberPatrol : MonoBehaviour
    {
        public bool virus;public float speed=4.2f,phase,halfWidth=7.5f;
        Vector3 origin;Rigidbody body;ImpactHazard impact;Transform model;
        Transform[] arms,legs;Vector3 visualRest;
        public float AnimationStride(double t)=>Mathf.Sin((float)t*speed*2.4f+phase)*32;
        public Vector3 PositionAt(Vector3 center,double time)=>center+Vector3.right*(Mathf.PingPong((float)(time*speed)+phase,halfWidth*2)-halfWidth);
        void Awake(){origin=transform.position;body=GetComponent<Rigidbody>();impact=GetComponent<ImpactHazard>();model=transform.Find("PatrolVisual");if(model!=null){visualRest=model.localPosition;arms=new[]{model.Find("Robot_Arm_Left"),model.Find("Robot_Arm_Right")};legs=new[]{model.Find("Robot_Leg_Left"),model.Find("Robot_Leg_Right")};}}
        void FixedUpdate()
        {
            double t=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            Vector3 pos=PositionAt(origin,t);float sign=PositionAt(origin,t+.02).x>=pos.x?1:-1;body.MovePosition(pos);
            impact.fixedDirection=Vector3.right*sign;
            if(model!=null)
            {
                model.localRotation=virus?Quaternion.Euler(0,Mathf.Sin((float)t*1.3f+phase)*20,Mathf.Sin((float)t*4+phase)*7):Quaternion.Euler(0,sign*90,0);
                model.localPosition=visualRest+Vector3.up*(virus?Mathf.Sin((float)t*3+phase)*.08f:Mathf.Abs(Mathf.Sin((float)t*speed*2.4f+phase))*.055f);
                if(!virus)for(int i=0;i<2;i++){float stride=AnimationStride(t)*(i==0?1:-1);if(arms[i]!=null)arms[i].localRotation=Quaternion.Euler(-stride*.8f,0,i==0?-12:12);if(legs[i]!=null)legs[i].localRotation=Quaternion.Euler(stride,0,0);}
            }
        }
    }
}
