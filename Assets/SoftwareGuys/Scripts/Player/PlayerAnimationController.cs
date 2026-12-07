using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    // Procedural poses use their own cached rotations: Animator cannot reset interpolation.
    public class PlayerAnimationController : MonoBehaviour
    {
        public int previewEmote=-1;public float previewEmoteUntil;
        public SoftwaritoAnimationState CurrentState {get;private set;}
        PlayerNetworkController player; Animator animator;
        Transform model,head,leftArm,rightArm,leftLeg,rightLeg,eye,other;
        Transform[] attachments; Vector3[] restPositions,restScales; Quaternion[] restRotations;
        Quaternion[] poses=new Quaternion[5]; Quaternion bodyPose=Quaternion.identity;
        Vector3 bodyScale=Vector3.one,previousPosition; float clock,speed,bob,landUntil;
        bool wasGrounded,hasAction;
        void Awake()
        {
            player=GetComponent<PlayerNetworkController>();animator=GetComponent<Animator>();
            model=transform.Find("Model");if(model==null){enabled=false;return;}
            head=model.Find("Head");leftArm=model.Find("LeftArm");rightArm=model.Find("RightArm");leftLeg=model.Find("LeftLeg");rightLeg=model.Find("RightLeg");
            eye=head.Find("LeftEye");other=head.Find("RightEye");
            attachments=new[]{model,transform.Find("Clothing"),transform.Find("ChestSymbol"),transform.Find("AccessorySockets")};
            restPositions=new Vector3[4];restScales=new Vector3[4];restRotations=new Quaternion[4];
            for(int i=0;i<4;i++)if(attachments[i]!=null){restPositions[i]=attachments[i].localPosition;restScales[i]=attachments[i].localScale;restRotations[i]=attachments[i].localRotation;}
            for(int i=0;i<5;i++)poses[i]=Quaternion.identity;
            previousPosition=transform.position;
            if(animator!=null)foreach(var p in animator.parameters)if(p.name=="Action")hasAction=true;
        }
        int Emote(double time)=>player!=null?(time<player.emoteUntil&&time>=player.knockdownUntil&&!player.dead?player.emote:-1):(Time.time<previewEmoteUntil?previewEmote:-1);
        SoftwaritoAnimationState SelectState(double time)
        {
            int gesture=Emote(time);
            if(gesture>=0)return gesture==0?SoftwaritoAnimationState.Wave:gesture==3?SoftwaritoAnimationState.Victory:SoftwaritoAnimationState.Dance;
            if(player!=null)
            {
                if(player.dead)return player.waterDeath?SoftwaritoAnimationState.WaterDeath:SoftwaritoAnimationState.VoidDeath;
                var race=NetworkRaceManager.Instance;
                if(race!=null&&race.phase==RacePhase.Results)return SoftwaritoAnimationState.Dance;
                if(player.place>0)return SoftwaritoAnimationState.Dance;
                if(time<player.respawnUntil)return SoftwaritoAnimationState.Respawn;
                if(time<player.knockdownUntil)return SoftwaritoAnimationState.Knockdown;
                double impact=player.impactUntil-time;
                if(impact>.5)return player.impactVariant==0?SoftwaritoAnimationState.Hit:player.impactVariant==1?SoftwaritoAnimationState.Pushed:SoftwaritoAnimationState.Stumble;
                if(impact>0)return SoftwaritoAnimationState.Recover;
                if(race!=null&&race.phase==RacePhase.Racing)
                {
                    if(!player.grounded)return player.verticalSpeed>0?SoftwaritoAnimationState.Jump:SoftwaritoAnimationState.Fall;
                    if(Time.time<landUntil)return SoftwaritoAnimationState.Land;
                }
            }
            if(speed>4)return SoftwaritoAnimationState.Run;
            if(speed>.35f)return SoftwaritoAnimationState.Walk;
            float idle=Mathf.Repeat((float)time+(player!=null?player.slot*4:0),25);
            return idle>18&&idle<21?SoftwaritoAnimationState.Wave:idle>11&&idle<16?SoftwaritoAnimationState.LookAround:SoftwaritoAnimationState.Breathing;
        }
        void LateUpdate()
        {
            float dt=Mathf.Min(Time.deltaTime,.05f),blend=1-Mathf.Exp(-14*dt);
            double time=NetworkClient.active||NetworkServer.active?NetworkTime.time:Time.timeAsDouble;
            speed=Mathf.Lerp(speed,player!=null?player.motion:0,1-Mathf.Exp(-9*dt));
            float distance=Vector3.ProjectOnPlane(transform.position-previousPosition,Vector3.up).magnitude;
            previousPosition=transform.position;if(distance<2)clock+=distance*2.7f;
            if(player!=null&&player.grounded&&!wasGrounded)landUntil=Time.time+.18f;
            if(player!=null)wasGrounded=player.grounded;
            CurrentState=SelectState(time);
            if(animator!=null&&animator.runtimeAnimatorController!=null)
            {
                animator.SetFloat("Speed",speed);animator.SetBool("Dead",player!=null&&player.dead);animator.SetBool("Grounded",player==null||player.grounded);animator.SetBool("Victory",player!=null&&player.place==1);
                if(hasAction)animator.SetInteger("Action",(int)CurrentState);
            }
            float moving=Mathf.Clamp01(speed/3),stride=Mathf.Sin(clock)*29*moving;
            float lx=-stride*.8f,rx=stride*.8f,lz=7,rz=-7,ly=0,ry=0,lean=5*moving,roll=0,hy=0,hx=0;
            float targetBob=Mathf.Abs(Mathf.Sin(clock))*.035f*moving+Mathf.Sin((float)time*2)*.004f;
            Vector3 scale=Vector3.one;float legL=stride,legR=-stride;
            switch(CurrentState)
            {
                case SoftwaritoAnimationState.LookAround:hy=Mathf.Sin((float)time*1.2f)*16;break;
                case SoftwaritoAnimationState.Wave:rz=-110+Mathf.Sin((float)time*7)*12;rx=-12;break;
                case SoftwaritoAnimationState.Jump:lx=rx=-22;lz=24;rz=-24;legL=-18;legR=14;lean=-4;break;
                case SoftwaritoAnimationState.Fall:lx=rx=12;lz=34;rz=-34;legL=10;legR=-12;lean=8;break;
                case SoftwaritoAnimationState.Land:scale=new Vector3(1.035f,.93f,1.035f);targetBob=-.035f;break;
                case SoftwaritoAnimationState.Knockdown:
                    float elapsed=(float)(time-player.knockdownStarted);
                    Vector3 local=transform.InverseTransformDirection(player.impactDirection);
                    lean=elapsed*280*Mathf.Sign(local.z==0?1:local.z);roll=-elapsed*220*Mathf.Sign(local.x==0?1:local.x);
                    lx=-55;lz=48;rx=35;rz=-65;legL=42;legR=-32;targetBob=.1f;break;
                case SoftwaritoAnimationState.Hit:lean=-18;lx=rx=-20;break;
                case SoftwaritoAnimationState.Stumble:lean=24;lz=40;rz=-40;break;
                case SoftwaritoAnimationState.Pushed:lean=18;lz=42;rz=-42;break;
                case SoftwaritoAnimationState.Recover:lean=18;lz=22;rz=-22;legL=legR=-10;break;
                case SoftwaritoAnimationState.VoidDeath:lean=35;roll=25;lz=60;rz=-60;break;
                case SoftwaritoAnimationState.WaterDeath:lean=-18;lz=70;rz=-70;targetBob=-.22f;break;
                case SoftwaritoAnimationState.Respawn:scale=Vector3.one*1.035f;break;
                case SoftwaritoAnimationState.Victory:lz=120;rz=-120;targetBob=Mathf.Abs(Mathf.Sin((float)time*5))*.08f;break;
                case SoftwaritoAnimationState.Dance:lz=120;rz=-120;roll=Mathf.Sin((float)time*4)*8;legL=Mathf.Sin((float)time*4)*18;legR=-legL;break;
                case SoftwaritoAnimationState.Sad:hx=18;lean=8;lz=rz=0;break;
            }
            int emote=Emote(time);
            if(emote>=0)
            {
                float t=(float)(player!=null?time-player.emoteStarted:Time.time)*6;
                legL=legR=0;lean=roll=0;targetBob=0;
                switch(emote)
                {
                    case 0:lx=0;lz=7;rx=-10;rz=-110+Mathf.Sin(t*1.8f)*15;hy=-8;break;
                    case 1:lx=Mathf.Sin(t)*48;rx=-lx;lz=65+Mathf.Cos(t)*25;rz=-65+Mathf.Cos(t)*25;roll=Mathf.Sin(t)*10;legL=Mathf.Sin(t)*24;legR=-legL;targetBob=Mathf.Abs(Mathf.Sin(t))*.09f;break;
                    case 2:float snap=Mathf.Round(Mathf.Sin(t)*2)/2;lx=-70;rx=-20;lz=20+snap*30;rz=-70+snap*25;hy=snap*28;lean=snap*8;legL=snap*12;break;
                    case 3:lz=120;rz=-120;lx=rx=-15;targetBob=Mathf.Abs(Mathf.Sin(t))*.14f;break;
                    case 5:lx=-15;lz=5;rx=-95;rz=-10;ry=-20;legL=Mathf.Max(0,Mathf.Sin(t))*65;legR=Mathf.Max(0,-Mathf.Sin(t))*65;roll=Mathf.Sin(t)*12;hy=-10;targetBob=Mathf.Abs(Mathf.Sin(t))*.07f;break;
                    case 6:lx=rx=Mathf.Sin(t)*70;lz=12;rz=-12;roll=-Mathf.Sin(t)*13;legL=Mathf.Sin(t)*15;legR=-legL;break;
                    case 7:lx=-30;rx=-120+Mathf.Sin(t)*35;lz=25;rz=-35;hy=Mathf.Sin(t)*18;legL=Mathf.Sin(t)*25;legR=-legL;break;
                    case 8:lx=25;rx=-25;lz=40;rz=-40;legL=Mathf.Sin(t*1.4f)*48;legR=-legL;roll=Mathf.Sin(t*.7f)*8;targetBob=Mathf.Abs(Mathf.Cos(t*1.4f))*.08f;break;
                    case 9:lx=rx=-85;lz=20;rz=-20;ly=45;ry=-45;hx=-12;targetBob=Mathf.Sin(t*.5f)*.025f;break;
                    case 10:lx=-80+Mathf.Sin(t)*35;rx=-80+Mathf.Cos(t)*35;lz=65;rz=-65;hy=Mathf.Round(Mathf.Sin(t)*3)*9;lean=Mathf.Sin(t*.5f)*14;legL=-20;legR=20;break;
                    case 11:lx=-110;rx=30;lz=80;rz=-60;lean=28+Mathf.Sin(t)*20;roll=Mathf.Sin(t)*22;legL=-65;legR=Mathf.Sin(t)*60;targetBob=-.12f;break;
                    case 4:lx=rx=-90;lz=rz=0;ly=55+Mathf.Abs(Mathf.Sin(t*1.6f))*25;ry=-ly;hx=-4;break;
                }
            }
            var targets=new[]{Quaternion.Euler(lx,ly,-lz),Quaternion.Euler(rx,ry,-rz),Quaternion.Euler(legL,0,0),Quaternion.Euler(legR,0,0),Quaternion.Euler(hx,hy,0)};
            var joints=new[]{leftArm,rightArm,leftLeg,rightLeg,head};
            for(int i=0;i<5;i++){poses[i]=Quaternion.Slerp(poses[i],targets[i],blend);joints[i].localRotation=poses[i];}
            bodyPose=Quaternion.Slerp(bodyPose,Quaternion.Euler(lean,0,roll),blend);bodyScale=Vector3.Lerp(bodyScale,scale,blend);bob=Mathf.Lerp(bob,targetBob,blend);
            Vector3 hip=new Vector3(0,.95f,0);
            for(int i=0;i<4;i++)if(attachments[i]!=null)
            {
                attachments[i].localPosition=hip+Vector3.up*bob+bodyPose*Vector3.Scale(restPositions[i]-hip,bodyScale);
                attachments[i].localRotation=bodyPose*restRotations[i];attachments[i].localScale=Vector3.Scale(restScales[i],bodyScale);
            }
            float blink=Mathf.Repeat((float)time+(player!=null?player.slot:0),4.7f);float opening=blink<.13f?Mathf.Abs(blink-.065f)/.065f:1;
            if(eye!=null&&other!=null){eye.localScale=new Vector3(.115f,.22f*Mathf.Max(.12f,opening),.025f);other.localScale=eye.localScale;}
        }
    }
}

