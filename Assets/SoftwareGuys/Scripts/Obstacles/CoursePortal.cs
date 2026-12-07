using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class CoursePortal : MonoBehaviour
    {
        public CoursePortal destination;
        public int requiredCheckpoint=-1;
        public Color color=Color.cyan;
        public Transform exitPoint;
        public static bool Allowed(bool racing,bool dead,int place,int checkpoint,int required,double time,double until)
            =>racing&&!dead&&place==0&&checkpoint>=required&&time>=until;
        void OnTriggerEnter(Collider other)
        {if(NetworkServer.active){var player=other.GetComponentInParent<PlayerNetworkController>();if(player!=null)TryTransport(player);}}
        [Server] public bool TryTransport(PlayerNetworkController player)
        {
            var race=NetworkRaceManager.Instance;
            if(destination==null||destination.exitPoint==null||player==null||race==null||!Allowed(race.phase==RacePhase.Racing,player.dead,player.place,player.checkpoint,requiredCheckpoint,NetworkTime.time,player.portalUntil))return false;
            Vector3 old=player.transform.position;
            player.portalUntil=NetworkTime.time+2;
            player.StopMotion();player.Teleport(destination.exitPoint.position,Quaternion.identity);
            player.RpcPortalTrail(old,color);
            return true;
        }
    }
}
