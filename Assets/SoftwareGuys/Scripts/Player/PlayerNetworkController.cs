using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    [RequireComponent(typeof(Rigidbody), typeof(NetworkIdentity))]
    public class PlayerNetworkController : NetworkBehaviour
    {
        [SyncVar] public string displayName = "";
        [SyncVar] public int slot;
        [SyncVar] public int character;
        [SyncVar] public int outfit;
        [SyncVar] public int accessory;
        [SyncVar] public int paint=-1;
        [SyncVar] public int pattern;
        [SyncVar] public int emote=-1;
        [SyncVar] public double emoteStarted;
        [SyncVar] public double emoteUntil;
        double nextEmote;
        [SyncVar] public bool ready;
        [SyncVar] public int checkpoint = -1;
        [SyncVar] public int falls;
        [SyncVar] public int place;
        [SyncVar] public double finishTime;
        [SyncVar] public bool dead;
        [SyncVar] public float motion;
        [SyncVar] public bool grounded;
        [SyncVar] public float verticalSpeed;
        [SyncVar] public bool waterDeath;
        [SyncVar] public double impactUntil;
        [SyncVar] public int impactVariant;
        [SyncVar] public double respawnUntil;
        [SyncVar] public double portalUntil;
        [SyncVar] public double knockdownUntil;
        [SyncVar] public double knockdownStarted;
        [SyncVar] public Vector3 impactDirection;
        double nextImpactAllowed;
        public static PlayerNetworkController Local { get; private set; }
        public Rigidbody Body { get; private set; }
        public PlayerMovement Movement { get; private set; }
        public GameSettings Settings => SoftwareGuysNetworkManager.Instance.settings;
        double nextRespawn;
        [SyncVar] public int liveRank=1,roundOnePoints,roundTwoPoints,completedRounds,totalFalls;
        [SyncVar] public double roundOneTime,roundTwoTime;
        [SyncVar] public uint equippedEmotes=EmoteLoadout.Default;
        public int TotalScore=>roundOnePoints+roundTwoPoints;
        public double TotalTime=>roundOneTime+roundTwoTime;
        double nextAppearance;

        void Awake() { Body = GetComponent<Rigidbody>(); Movement = GetComponent<PlayerMovement>(); if(GetComponent<PlayerRankBadge>()==null)gameObject.AddComponent<PlayerRankBadge>(); }
        public override void OnStartClient() { Body.isKinematic = !isServer; }
        public override void OnStartLocalPlayer()
        {
            Local = this;
            CmdAppearance(PlayerPrefs.GetString("playerName", "Jugador"), PlayerPrefs.GetInt("character"), PlayerPrefs.GetInt("outfit"), PlayerPrefs.GetInt("accessory"));
            CmdStyle(PlayerPrefs.GetInt("paint",PlayerPrefs.GetInt("character")),PlayerPrefs.GetInt("pattern"));
            CmdEquipEmotes(EmoteLoadout.Load());
        }
        void OnDestroy() { if (Local == this) Local = null; }

        [Command]
        public void CmdAppearance(string playerName, int selected, int clothing, int item)
        {
            if (NetworkTime.time < nextAppearance) return;
            nextAppearance = NetworkTime.time + .1;
            var race = NetworkRaceManager.Instance;
            if (race.phase != RacePhase.Lobby || !GameRules.ValidAppearance(selected, clothing, item)) return;
            string safeName = GameRules.CleanName(playerName);
            if (safeName.Length == 0) return;
            displayName = safeName; character = selected; outfit = clothing; accessory = item;
            ready = false;
        }

        [Command] public void CmdStyle(int color,int design)
        {
            if(NetworkRaceManager.Instance.phase!=RacePhase.Lobby||!GameRules.ValidStyle(color,design))return;
            paint=color;pattern=design;ready=false;
        }
        public bool CanEmote(int value,double now)=>NetworkRaceManager.Instance!=null&&GameRules.EmoteAllowed(value,dead,now<knockdownUntil,NetworkRaceManager.Instance.phase==RacePhase.Countdown,now<nextEmote);
        [Command] public void CmdEquipEmotes(uint packed){if(NetworkRaceManager.Instance.phase!=RacePhase.Lobby||!EmoteLoadout.Valid(packed))return;equippedEmotes=packed;ready=false;}
        [Command] public void CmdEquippedEmote(int slot){if(slot>=0&&slot<5)PlayEmote(EmoteLoadout.At(equippedEmotes,slot));}
        [Command] public void CmdEmote(int value)=>PlayEmote(value);
        [Server] void PlayEmote(int value)
        {
            if(!CanEmote(value,NetworkTime.time))return;
            emote=value;emoteStarted=NetworkTime.time;emoteUntil=emoteStarted+3.4;nextEmote=emoteStarted+.45;
        }
        [Server] public void CancelEmote(){emoteUntil=0;emote=-1;}
        [Command] public void CmdReady() { if (NetworkRaceManager.Instance.phase == RacePhase.Lobby && displayName.Length > 0) ready = !ready; }
        // El permiso se comprueba contra la conexión local del servidor, nunca contra un dato del cliente.
        bool IsHost => connectionToClient == NetworkServer.localConnection;
        [Command] public void CmdStart() { if (IsHost) NetworkRaceManager.Instance.StartRace(); }
        [Command] public void CmdSelectLevel(int value) { if (IsHost) NetworkRaceManager.Instance.SelectLevel(value); }
        [Command] public void CmdReturn() { if (IsHost) NetworkRaceManager.Instance.ReturnToLobby(); }

        [Server] public void ResetTournament(){roundOneTime=roundTwoTime=0;roundOnePoints=roundTwoPoints=completedRounds=totalFalls=0;}

        [Server]
        public void ResetRace(Vector3 position)
        { checkpoint = -1; falls = 0; place = 0; finishTime = 0; dead = false;knockdownUntil=impactUntil=portalUntil=0;nextImpactAllowed=nextRespawn=0;respawnUntil=0; StopMotion(); Teleport(position, Quaternion.identity); }

        [Server] public void StopMotion() { CancelEmote(); Movement.ClearInput(); Body.linearVelocity = Vector3.zero; Body.angularVelocity = Vector3.zero;knockdownUntil=0; }
        [Server] public void Teleport(Vector3 position, Quaternion rotation) { GetComponent<NetworkTransformReliable>().ServerTeleport(position, rotation); Body.position = position; Body.rotation = rotation; }

        [Server]
        public void TouchCheckpoint(int index)
        {
            if (dead || place > 0 || NetworkRaceManager.Instance.phase != RacePhase.Racing) return;
            if (!GameRules.CanAdvanceCheckpoint(checkpoint,index,CourseBuilder.Instance.Checkpoints.Count)) return;
            checkpoint = index;
            RpcFeedback(1);
        }

        [Server]
        public void Die(bool water=false)
        {
            if(place>0||NetworkRaceManager.Instance.phase!=RacePhase.Racing||NetworkTime.time<nextRespawn)return;
            nextRespawn=NetworkTime.time+.15;falls++;totalFalls++;
            StopMotion();dead=false;waterDeath=false;impactUntil=knockdownUntil=respawnUntil=portalUntil=0;
            motion=verticalSpeed=0;grounded=false;nextImpactAllowed=NetworkTime.time+.55;
            Vector3 spawn=checkpoint<0?CourseBuilder.Instance.StartPosition(slot):CourseBuilder.Instance.Checkpoints[checkpoint]+Vector3.up*.08f;
            Teleport(spawn,Quaternion.identity);RpcFeedback(3);
        }
        [ServerCallback] void Update(){if(transform.position.y< -5)Die();}

        [ClientRpc]
        public void RpcFeedback(byte type)
        {
            FeedbackEffects.Burst(transform.position + Vector3.up, type == 2 ? new Color(.3f,.8f,1) : Color.yellow, type == 4 ? 75 : 14);
            if (isLocalPlayer) GameAudio.Instance?.Effect(type==7?17:type==8?14:type==4&&place>1?16:type);
        }
        [ClientRpc] public void RpcPortalTrail(Vector3 origin,Color color)
        {FeedbackEffects.Burst(origin+Vector3.up,color,25);FeedbackEffects.Burst(transform.position+Vector3.up,color,25);if(isLocalPlayer)GameAudio.Instance?.Effect(8);}
        [Server]
        public void MarkImpact()
        {impactUntil=NetworkTime.time+.85;impactVariant=(impactVariant+1)%3;RpcFeedback(5);}
        [Server]
        public bool ApplyImpact(Vector3 velocity,float downTime)
        {
            if(dead || place>0 || NetworkRaceManager.Instance==null || NetworkRaceManager.Instance.phase!=RacePhase.Racing || NetworkTime.time<nextImpactAllowed)return false;
            if(!float.IsFinite(velocity.x)||!float.IsFinite(velocity.y)||!float.IsFinite(velocity.z))return false;
            CancelEmote();nextImpactAllowed=NetworkTime.time+.65;
            velocity=Vector3.ClampMagnitude(velocity,58);
            Body.linearVelocity=velocity;Body.angularVelocity=Vector3.zero;
            Movement.ClearInput();grounded=false;
            impactDirection=velocity.normalized;knockdownStarted=NetworkTime.time;
            knockdownUntil=NetworkTime.time+Mathf.Clamp(downTime,.5f,2.6f);
            impactUntil=knockdownUntil+.4;impactVariant=(impactVariant+1)%3;
            RpcFeedback(5);return true;
        }
    }
}
