using System.Collections;
using System.Linq;
using Mirror;
using TMPro;
using UnityEngine;
namespace SoftwareGuys
{
    public partial class DevelopmentChecks
    {
        IEnumerator CheckFairCourse(PlayerNetworkController p,int round,bool gallery)
        {
            var race=NetworkRaceManager.Instance;race.startTime=NetworkTime.time-8;
            var marks=FindObjectsByType<FairTrapPlacement>(FindObjectsSortMode.None);VerifyTournament(marks.Length>=40,"many supported traps round "+round);
            var badge=p.transform.Find("LivePixelPlace");VerifyTournament(badge!=null&&badge.localScale.x<.65f&&badge.GetComponentsInChildren<Renderer>().All(r=>r.sharedMaterial.name!="Place_Ink"),"small rank without background");
            if(gallery)
            {
                int originalHat=p.accessory;bool allClear=true;
                for(int hat=0;hat<GameRules.AccessoryCount;hat++)
                {
                    p.accessory=hat;yield return new WaitForSeconds(.12f);
                    var placement=p.GetComponent<PlayerRankBadge>();float bottom=float.PositiveInfinity;
                    foreach(var r in badge.GetComponentsInChildren<Renderer>())bottom=Mathf.Min(bottom,r.bounds.min.y);
                    allClear&=bottom>placement.HeadwearTop+.1f;
                    if(hat==3||hat==7||hat==8)yield return Capture("Rank_Above_Hat_"+round+"_"+hat);
                }
                VerifyTournament(allClear,"rank clears all twelve hats round "+round);p.accessory=originalHat;
            }
            var camera=Camera.main.GetComponent<PlayerCameraController>();
            var sample=marks.First(m=>round==0?m.platform.name.StartsWith("Parkour_Pad_"):m.name=="Night_Spike_Drum");
            p.StopMotion();p.Teleport(sample.SafePoint+Vector3.back*1.3f,Quaternion.identity);yield return new WaitForSeconds(.3f);int falls=p.falls;
            AutoDrive=true;AutoInput=Vector2.up;float until=Time.time+.32f;
            while(Time.time<until){yield return null;}AutoDrive=false;AutoInput=Vector2.zero;p.Movement.ClearInput();
            VerifyTournament(p.knockdownUntil<=NetworkTime.time&&p.falls==falls,"real movement passes clear trap lane round "+round);
            if(gallery)
            {
                camera.enabled=false;var cam=Camera.main;cam.transform.position=sample.transform.position+new Vector3(6,4,-7);cam.transform.LookAt(sample.platform.transform.position+Vector3.up*.7f);
                yield return Capture("Fair_Trap_Lane_"+round);
                p.StopMotion();p.Teleport(CourseBuilder.Instance.StartPosition(p.slot),Quaternion.identity);camera.enabled=true;yield return new WaitForSeconds(.4f);yield return Capture("Fair_Small_Transparent_Rank_"+round);
            }
            yield return new WaitForSeconds(.2f);
            var audio=GameAudio.Instance;VerifyTournament(audio.MusicPlaying&&audio.MusicName==(round==0?"MUS_CloudCode":"MUS_CyberNight"),"correct ambient music round "+round);
            float peak=0;for(int i=0;i<6;i++){peak=Mathf.Max(peak,audio.MusicOutputPeak());yield return new WaitForSeconds(.06f);}VerifyTournament(peak>.00001f,"music produces nonzero audio round "+round);
            if(round==1)
            {
                var robot=FindObjectsByType<CyberPatrol>(FindObjectsSortMode.None).First(x=>!x.virus);var arm=robot.transform.Find("PatrolVisual/Robot_Arm_Left");var before=arm.localRotation;yield return new WaitForSeconds(.2f);VerifyTournament(Quaternion.Angle(before,arm.localRotation)>1,"bad robot arms animate in play");
            }
            if(gallery&&round==0)
            {
                // Measure every lesson in the actual in-game card at its final width.
                race.startTime=NetworkTime.time-16;yield return new WaitForSeconds(.2f);
                var text=FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).First(t=>t.name=="GuideText");bool fit=true;
                for(int i=0;i<BitLessons.All.Length;i++){text.text=BitLessons.At(i).Text;text.ForceMeshUpdate();fit&=!text.isTextOverflowing;}
                VerifyTournament(fit,"all 64 natural BIT tips fit the game card");
                var hud=FindAnyObjectByType<PlayfulRaceHud>();hud.enabled=false;
                text.text=BitLessons.All[2].Text;text.ForceMeshUpdate();FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).First(t=>t.name=="GuideName").text="BIT · MIRROR";yield return Capture("Fair_BIT_Mirror");hud.enabled=true;
                race.startTime=NetworkTime.time-8;
            }
        }
    }
}
