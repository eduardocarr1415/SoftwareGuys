using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    [RequireComponent(typeof(PlayerNetworkController))]
    public class PlayerMovement : NetworkBehaviour
    {
        PlayerNetworkController player;
        Vector2 input;
        float yaw;
        double lastInput, lastGround = -10, lastJump = -10;
        double nextSend, nextAllowedInput;
        bool jumpConsumed = true;
        Vector3 platformDelta;
        void Awake() => player = GetComponent<PlayerNetworkController>();
        public void ClearInput() { input = Vector2.zero; lastJump = -10; jumpConsumed = true; }

        void Update()
        {
            if (!isLocalPlayer) return;
            bool blocked = GameUI.Instance == null || GameUI.Instance.BlockInput;
            Vector2 move = blocked ? Vector2.zero : Vector2.ClampMagnitude(new Vector2(Input.GetAxisRaw("Horizontal"),Input.GetAxisRaw("Vertical")),1);
            bool jump = !blocked && Input.GetKeyDown(KeyCode.Space);
            if(Debug.isDebugBuild && DevelopmentChecks.AutoDrive){move=DevelopmentChecks.AutoInput;jump=DevelopmentChecks.AutoJump;}
            if(!blocked)for(int i=0;i<5;i++)if(Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1+i))||Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1+i)))player.CmdEquippedEmote(i);
            if (NetworkTime.localTime >= nextSend || jump)
            { nextSend = NetworkTime.localTime + 1.0/30; CmdInput(move, PlayerCameraController.Yaw, jump); }
        }

        [Command(channel = Channels.Unreliable)]
        void CmdInput(Vector2 direction, float cameraYaw, bool jump)
        {
            if (!GameRules.ValidInput(direction,cameraYaw) || NetworkTime.time < nextAllowedInput) return;
            nextAllowedInput = NetworkTime.time + .008;
            input = direction; yaw = cameraYaw; lastInput = NetworkTime.time;
            if (jump) lastJump = NetworkTime.time;
        }

        [ServerCallback]
        void FixedUpdate()
        {
            var race = NetworkRaceManager.Instance;
            var body = player.Body;
            if (race == null || race.phase != RacePhase.Racing || player.dead || player.place > 0)
            { body.linearVelocity = Vector3.zero;player.motion=0;player.verticalSpeed=0; return; }
            var settings = player.Settings;
            if (NetworkTime.time - lastInput > .3) input = Vector2.zero;
            player.grounded = Physics.SphereCast(transform.position + Vector3.up * .42f, .28f, Vector3.down, out RaycastHit hit, .22f, ~LayerMask.GetMask("Player"), QueryTriggerInteraction.Ignore);
            if (player.grounded)
            { lastGround = NetworkTime.time; jumpConsumed = false; }
            // Durante el derribo se conserva el impulso: el control normal no lo frena al instante.
            if(NetworkTime.time<player.knockdownUntil)
            {
                Vector3 thrown=body.linearVelocity;
                thrown.y=Mathf.Max(-40,thrown.y-settings.gravity*Time.fixedDeltaTime);
                if(player.grounded && thrown.y<0)
                {thrown.y=-1;thrown.x=Mathf.MoveTowards(thrown.x,0,5*Time.fixedDeltaTime);thrown.z=Mathf.MoveTowards(thrown.z,0,5*Time.fixedDeltaTime);}
                body.linearVelocity=thrown;player.motion=new Vector2(thrown.x,thrown.z).magnitude;player.verticalSpeed=thrown.y;
                lastJump=-10;return;
            }
            if(input.sqrMagnitude>.02f || NetworkTime.time-lastJump<.12)player.CancelEmote();
            Vector3 desired = Quaternion.Euler(0,yaw,0) * new Vector3(input.x,0,input.y) * settings.speed;
            Vector3 velocity = body.linearVelocity;
            Vector3 horizontal = Vector3.MoveTowards(new Vector3(velocity.x,0,velocity.z), desired, settings.acceleration * Time.fixedDeltaTime * (player.grounded ? 1 : settings.airControl));
            if (!jumpConsumed && NetworkTime.time - lastGround <= settings.coyoteTime && NetworkTime.time - lastJump <= settings.jumpBuffer)
            { velocity.y = settings.jumpSpeed; lastGround = -10; lastJump = -10; jumpConsumed = true; player.grounded = false; player.RpcFeedback(0); }
            velocity = new Vector3(horizontal.x, Mathf.Max(-35, velocity.y - settings.gravity * Time.fixedDeltaTime), horizontal.z);
            if (player.grounded && hit.rigidbody != null && hit.rigidbody.isKinematic)
            { var obstacle = hit.rigidbody.GetComponent<NetworkObstacleController>(); if (obstacle != null) platformDelta = obstacle.Delta; }
            else platformDelta = Vector3.zero;
            body.position += platformDelta;
            body.linearVelocity = velocity;
            if (input.sqrMagnitude > .01f)
                body.MoveRotation(Quaternion.Slerp(body.rotation,Quaternion.LookRotation(desired),14 * Time.fixedDeltaTime));
            player.motion = horizontal.magnitude;
            player.verticalSpeed=velocity.y;
        }
    }
}
