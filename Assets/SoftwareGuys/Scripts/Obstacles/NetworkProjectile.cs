using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public class NetworkProjectile : NetworkBehaviour
    {
        [SyncVar] public bool flying;
        [SyncVar] Vector3 initial;
        [SyncVar] Vector3 velocity;
        [SyncVar] double launched;
        Renderer visual;
        Collider hitbox;
        void Awake() { visual=GetComponent<Renderer>(); hitbox=GetComponent<Collider>(); }
        public void Launch(Vector3 position,Vector3 direction) { initial=position;velocity=direction;launched=NetworkTime.time;flying=true; }
        void FixedUpdate()
        {
            float elapsed=(float)(NetworkTime.time-launched);
            visual.enabled=flying;hitbox.enabled=flying && isServer;
            if(!flying)return;
            transform.position=initial+velocity*elapsed+Vector3.down*(2*elapsed*elapsed);
            if(isServer && elapsed>4)flying=false;
        }
        [ServerCallback] void OnTriggerEnter(Collider other)
        {
            var player=other.GetComponent<PlayerNetworkController>();
            if(player==null||player.dead)return;
            player.ApplyImpact(Vector3.ProjectOnPlane(velocity,Vector3.up).normalized*24+Vector3.up*11,1.2f);flying=false;
        }
    }
}
