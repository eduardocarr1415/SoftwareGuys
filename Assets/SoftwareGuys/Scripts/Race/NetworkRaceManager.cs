using System.Linq;
using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public class NetworkRaceManager : NetworkBehaviour
    {
        public static NetworkRaceManager Instance { get; private set; }
        [SyncVar] public RacePhase phase;
        [SyncVar] public int level;
        [SyncVar] public double startTime;
        [SyncVar] public double endTime;
        [SyncVar] public string winner = "";
        public PlayerNetworkController[] Players => FindObjectsByType<PlayerNetworkController>(FindObjectsSortMode.None);
        public GameSettings Settings => SoftwareGuysNetworkManager.Instance.settings;
        int nextPlace;
        void Awake() => Instance = this;
        void OnDestroy() { if (Instance == this) Instance = null; }

        public bool CanStart => phase == RacePhase.Lobby && Players.Length >= (SoftwareGuysNetworkManager.Instance.practice ? 1 : 2) && Players.All(p => p.ready && p.displayName.Length > 0);

        [Server]
        public void SelectLevel(int value) { if (phase == RacePhase.Lobby && value >= 0 && value < 2) level = value; }

        [Server]
        public void StartRace()
        {
            if (!CanStart) return;
            nextPlace = 0; winner = "";
            startTime = NetworkTime.time + Settings.countdown;
            endTime = 0; // No deadline before the first valid winner.
            phase = RacePhase.Countdown;
            CourseBuilder.Instance.Show(level, true);
            int index = 0;
            foreach (var p in Players.OrderBy(p => p.slot)) p.ResetRace(CourseBuilder.Instance.StartPosition(index++));
            Debug.Log($"[SoftwareGuys] Cuenta regresiva: {Players.Length} participantes, mapa {level}.");
        }

        [ServerCallback]
        void Update()
        {
            if (phase == RacePhase.Countdown && NetworkTime.time >= startTime) { phase = RacePhase.Racing; Debug.Log("[SoftwareGuys] Carrera iniciada."); }
            if (phase == RacePhase.Racing && winner.Length > 0 && NetworkTime.time >= endTime) FinishRace();
        }

        [Server]
        public void RegisterFinish(PlayerNetworkController player)
        {
            if (phase != RacePhase.Racing || player.place > 0 || player.dead || player.checkpoint != CourseBuilder.Instance.Checkpoints.Count - 1) return;
            player.place = ++nextPlace;
            player.finishTime = NetworkTime.time - startTime;
            if (nextPlace == 1) { winner = player.displayName; endTime = NetworkTime.time + Settings.finishGrace; }
            player.RpcFeedback(4);
            Debug.Log($"[SoftwareGuys] Llegada validada: {player.displayName}, puesto {player.place}.");
            CheckAllFinished();
        }

        [Server]
        public void CheckAllFinished()
        { if (phase == RacePhase.Racing && nextPlace > 0 && Players.All(p => p.place > 0)) FinishRace(); }

        [Server]
        void FinishRace()
        {
            phase = RacePhase.Results;
            int index = 0;
            foreach (var p in Players.OrderBy(p=> p.place == 0 ? 99 : p.place))
            { p.StopMotion(); p.Teleport(CourseBuilder.PodiumPosition(index++), Quaternion.Euler(0,180,0)); }
            Debug.Log("[SoftwareGuys] Resultados publicados.");
        }

        [Server]
        public void ReturnToLobby()
        {
            if (phase != RacePhase.Results) return;
            phase = RacePhase.Lobby;
            foreach(var p in Players) { p.ready = false; p.dead = false; p.place = 0; p.StopMotion(); p.Teleport(CourseBuilder.LobbyPosition(p.slot), Quaternion.Euler(0,180,0)); }
        }
    }
}
