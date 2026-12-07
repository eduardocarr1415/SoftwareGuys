using Mirror;
using kcp2k;
using UnityEngine;

namespace SoftwareGuys
{
    public class SoftwareGuysNetworkManager : NetworkManager
    {
        public GameObject racePrefab;
        public GameSettings settings;
        [HideInInspector] public bool practice;
        bool leavingIntentionally;
        public static string ConnectionMessage = "";
        public static SoftwareGuysNetworkManager Instance => (SoftwareGuysNetworkManager)singleton;

        public override void OnStartServer()
        {
            maxConnections = practice ? 1 : settings.maxPlayers;
            NetworkServer.Spawn(Instantiate(racePrefab));
            Debug.Log("[SoftwareGuys] Servidor KCP iniciado.");
        }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            if (NetworkRaceManager.Instance != null && NetworkRaceManager.Instance.phase != RacePhase.Lobby)
                conn.Disconnect();
        }

        public override void OnServerAddPlayer(NetworkConnectionToClient conn)
        {
            int slot = numPlayers;
            GameObject player = Instantiate(playerPrefab, CourseBuilder.LobbyPosition(slot), Quaternion.Euler(0,180,0));
            player.GetComponent<PlayerNetworkController>().slot = slot;
            NetworkServer.AddPlayerForConnection(conn, player);
            Debug.Log($"[SoftwareGuys] Jugador conectado: {numPlayers}/{maxConnections}.");
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            base.OnServerDisconnect(conn);
            NetworkRaceManager.Instance?.CheckAllFinished();
        }

        public override void OnClientConnect()
        {
            ConnectionMessage = "";
            base.OnClientConnect();
        }

        public override void OnClientDisconnect()
        {
            ConnectionMessage = leavingIntentionally?"":"Conexión cerrada. Quien creó la sala salió, la sala está llena o la carrera ya comenzó.";
            base.OnClientDisconnect();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public override void OnClientError(TransportError error, string reason)
        {
            ConnectionMessage = "No se pudo conectar. Revisa el código del equipo y el número de sala con tu amigo.";
            Debug.LogWarning($"[SoftwareGuys] {error}: {reason}");
        }

        public bool Connect(string address, string port, bool host, bool solo)
        {
            if (!GameRules.ValidAddress(address, port, out ushort number))
            { ConnectionMessage = "Revisa el código del equipo y el número de sala."; return false; }
            if (GameRules.CleanName(PlayerPrefs.GetString("playerName", "Jugador")).Length == 0)
            { ConnectionMessage = "El nombre debe tener entre 1 y 16 caracteres, sin etiquetas."; return false; }
            ConnectionMessage = "Conectando…";
            leavingIntentionally=false;
            practice = solo;
            networkAddress = address;
            GetComponent<KcpTransport>().Port = number;
            if (host) StartHost(); else StartClient();
            return true;
        }

        public void Leave()
        {
            leavingIntentionally=true;
            if (NetworkServer.active && NetworkClient.active) StopHost();
            else if (NetworkClient.active) StopClient();
        }
    }
}
