using UnityEngine;
using Mirror;
namespace SoftwareGuys
{
    public class VictoryComputer : MonoBehaviour
    {
        public Transform art;Vector3 rest;
        void Awake(){if(art!=null)rest=art.localPosition;}
        void Update()
        {
            if(art==null)return;
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            art.localPosition=rest+Vector3.up*Mathf.Sin((float)time*1.8f)*.14f;
            art.localRotation=Quaternion.Euler(0,Mathf.Sin((float)time*.65f)*8,0);
        }
    }
}
