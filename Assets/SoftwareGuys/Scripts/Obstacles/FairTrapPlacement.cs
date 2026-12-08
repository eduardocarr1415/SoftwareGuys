using UnityEngine;
namespace SoftwareGuys
{
    // Records the supporting deck and a genuinely open side lane for layout validation.
    public class FairTrapPlacement : MonoBehaviour
    {
        public BoxCollider platform;
        public Vector3 localSafePoint;
        public float safeHalfWidth=1.1f;
        public Vector3 SafePoint=>platform.transform.TransformPoint(localSafePoint);
    }
}
