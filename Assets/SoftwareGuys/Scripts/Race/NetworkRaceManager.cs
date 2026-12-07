using System.Linq;
using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public class NetworkRaceManager : NetworkBehaviour
    {
        public static NetworkRaceManager Instance {get;private set;}
        [SyncVar] public RacePhase phase;
        [SyncVar] public int level;
        [SyncVar] public double startTime,endTime;
        [SyncVar] public string winner="";
        public PlayerNetworkController[] Players=>FindObjectsByType<PlayerNetworkController>(FindObjectsSortMode.None);
        public GameSettings Settings=>SoftwareGuysNetworkManager.Instance.settings;
        int nextPlace;double nextRanking;
        void Awake()=>Instance=this;
        void OnDestroy(){if(Instance==this)Instance=null;}
        public bool CanStart=>phase==RacePhase.Lobby&&Players.Length>=(SoftwareGuysNetworkManager.Instance.practice?1:2)&&Players.All(p=>p.ready&&p.displayName.Length>0);
        [Server] public void SelectLevel(int value){ /* Championship always begins in daylight. */ }
        [Server] public void StartRace()
        {if(!CanStart)return;foreach(var p in Players)p.ResetTournament();BeginRound(0);}
        [Server] void BeginRound(int index)
        {
            level=index;nextPlace=0;winner="";endTime=0;
            CourseBuilder.Instance.Show(level,true);
            startTime=NetworkTime.time+Settings.countdown;phase=RacePhase.Countdown;
            foreach(var p in Players.OrderBy(p=>p.slot))p.ResetRace(CourseBuilder.Instance.StartPosition(p.slot));
            UpdateRanks();Debug.Log("[Tournament] Countdown round "+(level+1));
        }
        [ServerCallback] void Update()
        {
            if(phase==RacePhase.Countdown&&NetworkTime.time>=startTime)phase=RacePhase.Racing;
            if(phase==RacePhase.RoundResults&&NetworkTime.time>=endTime)BeginRound(1);
            if(phase==RacePhase.Racing&&NetworkTime.time>=nextRanking){nextRanking=NetworkTime.time+.1;UpdateRanks();}
        }
        [Server] public void UpdateRanks()
        {
            int rank=1;
            foreach(var p in Players.OrderBy(p=>p.place>0?0:1).ThenBy(p=>p.place>0?p.place:0).ThenByDescending(p=>CourseBuilder.Instance.Progress(p)).ThenBy(p=>p.slot))p.liveRank=rank++;
        }
        public PlayerNetworkController[] Standings()=>Players.OrderByDescending(p=>p.TotalScore).ThenBy(p=>p.TotalTime).ThenBy(p=>p.slot).ToArray();
        [Server] public void RegisterFinish(PlayerNetworkController p)
        {
            if(phase!=RacePhase.Racing||p.place>0||p.dead||p.checkpoint!=CourseBuilder.Instance.Checkpoints.Count-1)return;
            p.place=++nextPlace;p.finishTime=System.Math.Max(.001,NetworkTime.time-startTime);
            if(level==0){p.roundOneTime=p.finishTime;p.roundOnePoints=TournamentRules.Points(p.finishTime);}
            else{p.roundTwoTime=p.finishTime;p.roundTwoPoints=TournamentRules.Points(p.finishTime);}
            p.completedRounds=level+1;p.StopMotion();
            p.Teleport(CourseBuilder.Instance.FinishPosition+new Vector3((p.slot-1.5f)*2.2f,.08f,3),Quaternion.Euler(0,180,0));
            p.RpcFeedback(4);UpdateRanks();CheckAllFinished();
        }
        [Server] public void CheckAllFinished()
        {
            var players=Players;
            if(phase!=RacePhase.Racing||players.Length==0||!players.All(p=>p.place>0))return;
            if(level==0){endTime=NetworkTime.time+TournamentRules.ScoreboardSeconds;phase=RacePhase.RoundResults;Debug.Log("[Tournament] Day complete; all racers finished.");return;}
            int rank=0;var order=Standings();winner=order[0].displayName;phase=RacePhase.Results;
            foreach(var p in order){p.place=p.liveRank=rank+1;p.StopMotion();p.Teleport(CourseBuilder.PodiumPosition(rank++),Quaternion.Euler(0,180,0));}
            Debug.Log("[Tournament] Final podium; two rounds complete.");
        }
        [Server] public void ReturnToLobby()
        {
            if(phase!=RacePhase.Results)return;phase=RacePhase.Lobby;level=0;
            foreach(var p in Players){p.ready=false;p.ResetTournament();p.ResetRace(CourseBuilder.LobbyPosition(p.slot));p.Teleport(CourseBuilder.LobbyPosition(p.slot),Quaternion.Euler(0,180,0));}
        }
    }
}
