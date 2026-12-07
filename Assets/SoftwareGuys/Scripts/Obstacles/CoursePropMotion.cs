using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class CoursePropMotion : MonoBehaviour
    {
        public bool spin;
        Quaternion initial;
        void Awake(){initial=transform.localRotation;}
        void Update(){float t=(float)(NetworkClient.active||NetworkServer.active?NetworkTime.time:Time.timeAsDouble);transform.localRotation=initial*Quaternion.Euler(0,0,spin?t*160:Mathf.Sin(t*2)*3);}
    }
}
