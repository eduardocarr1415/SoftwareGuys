using System;
using System.Collections;
using System.Linq;
using Mirror;
using UnityEngine;
using UnityEngine.UI;
namespace SoftwareGuys
{
    public partial class DevelopmentChecks
    {
        int tournamentFailures;
        void VerifyTournament(bool ok,string label){Debug.Log((ok?"[TOURNAMENT] PASS ":"[TOURNAMENT] FAIL ")+label);if(!ok)tournamentFailures++;}
        IEnumerator TournamentCheck(string[] args)
        {
            string Arg(string k,string d){int i=Array.IndexOf(args,k);return i>=0&&i+1<args.Length?args[i+1]:d;}
            bool host=Arg("--role","host")=="host",gallery=args.Contains("--capture");int count=int.Parse(Arg("--players","1"));
            yield return new WaitForSeconds(2);
            if(gallery)
            {
                GameUI.Instance.Navigate("Emotes");yield return new WaitForSeconds(.5f);
                VerifyTournament(FindObjectsByType<Button>(FindObjectsSortMode.None).Count()>=18,"emote menu has twelve choices and five slots");
                yield return Capture("Championship_Emote_Menu");GameUI.Instance.Navigate("Inicio");
            }
            if(args.Contains("--rooms"))yield return ConnectRoomFromMenu(host,gallery);
            else SoftwareGuysNetworkManager.Instance.Connect("127.0.0.1",Arg("--port","7795"),host,count==1);
            float limit=Time.realtimeSinceStartup+45;
            while(PlayerNetworkController.Local==null&&Time.realtimeSinceStartup<limit)yield return null;
            if(PlayerNetworkController.Local==null){VerifyTournament(false,"connected");Application.Quit(2);yield break;}
            yield return new WaitForSeconds(1);var p=PlayerNetworkController.Local;var race=NetworkRaceManager.Instance;
            p.CmdAppearance(host?"IngenieroQA":"AmigoQA",host?0:2,0,host?4:3);p.CmdEquipEmotes(EmoteLoadout.Equip(EmoteLoadout.Default,0,5));
            yield return new WaitForSeconds(.4f);p.CmdReady();
            if(!host)
            {
                while(race!=null&&race.phase!=RacePhase.Results&&Time.realtimeSinceStartup<limit+100)yield return null;
                if(race!=null){VerifyTournament(race.phase==RacePhase.Results&&p.completedRounds==2&&p.TotalScore>0,"client receives final two-round scores");VerifyTournament(race.Players.All(x=>x.liveRank>0),"client receives live ranks");}
                else VerifyTournament(false,"client stayed connected");
                yield return new WaitForSeconds(10);Application.Quit(tournamentFailures==0?0:2);yield break;
            }
            while((!race.CanStart||race.Players.Length<count)&&Time.realtimeSinceStartup<limit)yield return null;
            VerifyTournament(race.CanStart&&race.Players.Length==count,"ready roster");
            if(!race.CanStart){Application.Quit(2);yield break;}race.StartRace();
            while(race.phase==RacePhase.Countdown)yield return null;
            var players=race.Players.OrderBy(x=>x.slot).ToArray();
            for(int round=0;round<2;round++)
            {
                VerifyTournament(race.level==round&&race.phase==RacePhase.Racing,"correct round "+round);
                var course=CourseBuilder.Instance;var camera=Camera.main.GetComponent<PlayerCameraController>();
                p.TouchCheckpoint(0);p.Teleport(new Vector3(0,-8,10),Quaternion.identity);p.Die();
                VerifyTournament(!p.dead&&p.knockdownUntil==0&&p.respawnUntil==0&&Vector3.Distance(p.transform.position,course.Checkpoints[0])<.2f,"instant checkpoint respawn round "+round);
                yield return new WaitForSeconds(.2f);
                VerifyTournament(p.GetComponent<PlayerAnimationController>().CurrentState!=SoftwaritoAnimationState.VoidDeath,"no frozen death pose "+round);
                if(players.Length>1)
                {
                    players[1].checkpoint=0;players[1].Teleport(course.Checkpoints[0]+Vector3.forward*5,Quaternion.identity);race.UpdateRanks();VerifyTournament(players[1].liveRank==1,"overtaking updates rank");
                    p.Teleport(course.Checkpoints[1]-Vector3.forward*3,Quaternion.identity);race.UpdateRanks();VerifyTournament(p.liveRank==1,"counter-overtake updates rank");
                }
                p.StopMotion();p.Teleport(course.Checkpoints[0]+Vector3.up*.08f,Quaternion.identity);
                if(gallery){yield return new WaitForSeconds(.3f);yield return Capture("Championship_Play_"+round);}
                p.CmdEquippedEmote(0);yield return new WaitForSeconds(.1f);VerifyTournament(p.emote==5,"equipped Take the L resolves on server");
                for(int e=0;e<GameRules.EmoteNames.Length;e++){yield return new WaitForSeconds(.47f);p.CmdEmote(e);yield return new WaitForSeconds(.04f);VerifyTournament(p.emote==e&&p.emoteUntil>NetworkTime.time,"emote animation "+e+" round "+round);
                    if(gallery&&round==0&&(e==5||e==6||e==11)){camera.enabled=false;Camera.main.transform.position=p.transform.position+new Vector3(3,2,4);Camera.main.transform.LookAt(p.transform.position+Vector3.up);yield return new WaitForSeconds(.3f);yield return Capture("Championship_Dance_"+e);camera.enabled=true;}}
                p.CancelEmote();
                yield return CheckFairCourse(p,round,gallery);
                if(round==1)
                {
                    var cyber=FindObjectsByType<CyberPatrol>(FindObjectsSortMode.None);VerifyTournament(cyber.Length==6,"six cyber patrols");
                    foreach(bool virus in new[]{true,false})
                    {
                        var target=cyber.First(x=>x.virus==virus);bool launched=false;
                        for(int retry=0;retry<30&&!launched;retry++)
                        {p.StopMotion();p.Teleport(target.transform.position+(virus?Vector3.down*.6f:Vector3.up*.3f),Quaternion.identity);yield return new WaitForSeconds(.025f);launched=p.knockdownUntil>NetworkTime.time;}
                        VerifyTournament(launched&&p.Body.linearVelocity.magnitude>20,(virus?"virus":"robot")+" actual collision launches player");
                        if(gallery){camera.enabled=false;var cam=Camera.main;cam.transform.position=target.transform.position+new Vector3(6,3,-6);cam.transform.LookAt(target.transform.position+Vector3.up*.5f);yield return Capture(virus?"Championship_Virus":"Championship_Robot");camera.enabled=true;}
                        yield return new WaitForSeconds(.7f);p.Die();yield return new WaitForSeconds(.2f);
                    }
                }
                if(gallery)
                {
                    camera.enabled=false;var cam=Camera.main;cam.transform.position=course.FinishPosition+new Vector3(10,7,-15);cam.transform.LookAt(course.FinishPosition+Vector3.up*2);yield return Capture("Championship_Finish_"+round);camera.enabled=true;
                }
                // Server integration checks skip traversal; they do not claim a manual full-course completion.
                race.startTime=NetworkTime.time-(round==0?90:120);
                for(int i=0;i<players.Length;i++)
                {
                    var runner=players[(round==0?i:players.Length-1-i)];for(int cp=runner.checkpoint+1;cp<course.Checkpoints.Count;cp++)runner.TouchCheckpoint(cp);
                    runner.StopMotion();runner.Teleport(course.FinishPosition+Vector3.up*.08f,Quaternion.identity);
                    yield return new WaitForSeconds(.2f);VerifyTournament(runner.place>0,"finish trigger validates racer round "+round+" slot "+runner.slot);
                    if(runner.place==0)race.RegisterFinish(runner);
                    if(i==0&&players.Length>1){race.endTime=NetworkTime.time-100;yield return new WaitForSeconds(.1f);VerifyTournament(race.phase==RacePhase.Racing,"first finisher waits for all racers without timeout");}
                }
                if(round==0)
                {
                    VerifyTournament(race.phase==RacePhase.RoundResults&&players.All(x=>x.completedRounds==1&&x.TotalScore>0),"inter-round scoreboard preserves scores");
                    if(gallery){yield return new WaitForSeconds(.4f);yield return Capture("Championship_Round_Scoreboard");}
                    while(race.phase==RacePhase.RoundResults||race.phase==RacePhase.Countdown)yield return null;
                }
            }
            VerifyTournament(race.phase==RacePhase.Results&&players.All(x=>x.completedRounds==2),"all racers reach final podium");
            var order=race.Standings();for(int i=0;i<order.Length;i++)VerifyTournament(order[i].place==i+1&&order[i].TotalScore==order[i].roundOnePoints+order[i].roundTwoPoints,"podium follows combined points "+i);
            if(gallery){yield return new WaitForSeconds(1);yield return Capture("Championship_Final_Podium");}
            Debug.Log("[TOURNAMENT] COMPLETE failures="+tournamentFailures);yield return new WaitForSeconds(3);SoftwareGuysNetworkManager.Instance.Leave();Application.Quit(tournamentFailures==0?0:2);
        }
    }
}
