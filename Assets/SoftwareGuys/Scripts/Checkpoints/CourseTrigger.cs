using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public enum TriggerKind { Checkpoint, Death, Finish }
    public class CourseTrigger : MonoBehaviour
    {
        public TriggerKind kind;
        public int checkpointIndex;
        void OnTriggerEnter(Collider other)
        {
            if(!NetworkServer.active)return;
            var player=other.GetComponent<PlayerNetworkController>();
            if(player==null)return;
            if(kind==TriggerKind.Death)player.Die();
            else if(kind==TriggerKind.Checkpoint)player.TouchCheckpoint(checkpointIndex);
            else NetworkRaceManager.Instance.RegisterFinish(player);
        }
    }
}
