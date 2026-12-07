using UnityEngine;
namespace SoftwareGuys
{
    // The original downloaded texture stays intact; each card faces the game camera.
    public class CloudBillboard : MonoBehaviour
    {
        void LateUpdate(){if(Camera.main!=null)transform.rotation=Camera.main.transform.rotation;}
    }
}
