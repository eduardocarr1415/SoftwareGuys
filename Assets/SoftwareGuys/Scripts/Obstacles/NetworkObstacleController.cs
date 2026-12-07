using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public enum ObstacleKind { Rotator, Hammer, Moving, Gate, Disappearing, Tilting, Bounce, Cannon }
    public class NetworkObstacleController : MonoBehaviour
    {
        public ObstacleKind kind;
        [Min(.1f)] public float speed=1;
        public Vector3 axis=Vector3.up;
        [Min(0)] public float distance=3;
        [Min(0)] public float impact=7;
        public float offset;
        public Transform movingPart;
        Vector3 origin,last;
        Quaternion rotation;
        Rigidbody body;
        Collider[] colliders;
        Renderer[] renderers;
        double nextShot;
        double nextSound;
        AudioSource sound;
        public Vector3 Delta { get; private set; }
        void Awake()
        {
            origin=transform.position; last=origin; rotation=transform.rotation;
            body=GetComponent<Rigidbody>(); colliders=GetComponentsInChildren<Collider>(); renderers=GetComponentsInChildren<Renderer>();
            if(SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null)
            {sound=gameObject.AddComponent<AudioSource>();sound.spatialBlend=1;sound.minDistance=1;sound.maxDistance=14;sound.rolloffMode=AudioRolloffMode.Linear;}
        }
        void FixedUpdate()
        {
            double time=NetworkClient.active||NetworkServer.active?NetworkTime.time:Time.timeAsDouble;
            float t=(float)(time*speed+offset);
            var local=PlayerNetworkController.Local;
            if(sound!=null && local!=null && GameAudio.Instance!=null && time>nextSound && Vector3.Distance(local.transform.position,transform.position)<12)
            {
                nextSound=time+3;
                int clip=kind==ObstacleKind.Hammer?12:kind==ObstacleKind.Rotator?13:kind==ObstacleKind.Gate?15:-1;
                if(clip>=0 && GameAudio.Instance.effects.Length>clip){sound.volume=PlayerPrefs.GetFloat("effects",.7f)*.1f;sound.PlayOneShot(GameAudio.Instance.effects[clip]);}
            }
            Transform target=movingPart!=null?movingPart:transform;
            if(kind==ObstacleKind.Rotator) target.localRotation=Quaternion.AngleAxis(t*45,axis);
            if(kind==ObstacleKind.Hammer) target.localRotation=Quaternion.AngleAxis(Mathf.Sin(t)*65,axis);
            if(kind==ObstacleKind.Tilting) target.localRotation=Quaternion.AngleAxis(Mathf.Sin(t)*18,axis);
            if(kind==ObstacleKind.Moving || kind==ObstacleKind.Gate)
            {
                Vector3 pos=origin+axis*Mathf.Sin(t)*distance;
                if(body!=null) body.MovePosition(pos); else transform.position=pos;
            }
            if(kind==ObstacleKind.Disappearing)
            {
                bool visible=Mathf.Repeat(t,7)<5;
                foreach(var c in colliders)c.enabled=visible;
                foreach(var r in renderers)r.enabled=visible;
            }
            Delta=transform.position-last; last=transform.position;
            if(kind==ObstacleKind.Cannon && NetworkServer.active && time>nextShot && NetworkRaceManager.Instance.phase==RacePhase.Racing)
            { nextShot=time+2.8; ProjectilePool.Instance?.Fire(transform.position+Vector3.up*1.6f,axis*10); }
        }
        void OnCollisionEnter(Collision collision)
        {
            if(!NetworkServer.active) return;
            var player=collision.gameObject.GetComponent<PlayerNetworkController>();
            if(player==null || player.dead || NetworkRaceManager.Instance.phase!=RacePhase.Racing) return;
            if(kind==ObstacleKind.Bounce){player.Body.linearVelocity=new Vector3(player.Body.linearVelocity.x,14,player.Body.linearVelocity.z);player.RpcFeedback(8);}
            else if(kind is ObstacleKind.Rotator or ObstacleKind.Hammer or ObstacleKind.Gate)
            {
                Vector3 away=Vector3.ProjectOnPlane(player.transform.position-collision.GetContact(0).point,Vector3.up).normalized;
                if(away.sqrMagnitude<.1f)away=Vector3.ProjectOnPlane(player.transform.position-transform.position,Vector3.up).normalized;
                if(away.sqrMagnitude<.1f)away=transform.forward;
                player.ApplyImpact(away*Mathf.Max(impact,kind==ObstacleKind.Hammer?28:18)+Vector3.up*(kind==ObstacleKind.Hammer?14:9),1.4f);
            }
        }
    }
}
