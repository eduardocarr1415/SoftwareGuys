using Mirror;
using kcp2k;
using UnityEngine;
using System;
using System.Linq;
using System.Net;
using System.Net.Sockets;

namespace SoftwareGuys
{
    public class SoftwareGuysNetworkManager : NetworkManager
    {
        public GameObject racePrefab;
        public GameSettings settings;
        [HideInInspector] public bool practice;
        bool leavingIntentionally;
        string connectionFailure="";
        LanRoomDiscovery rooms;
        public bool IsRoomSession {get;private set;}
        public string CurrentRoomCode {get;private set;}="";
        public string DisplayRoomCode=>RoomCode.Display(CurrentRoomCode);
        public bool ConnectionBusy=>rooms!=null&&rooms.Searching||NetworkClient.active||NetworkServer.active;
        public override void Awake()
        {
            rooms=GetComponent<LanRoomDiscovery>();if(rooms==null)rooms=gameObject.AddComponent<LanRoomDiscovery>();
            var gate=GetComponent<RoomAuthenticator>();if(gate==null)gate=gameObject.AddComponent<RoomAuthenticator>();authenticator=gate;
            base.Awake();
        }
        bool ValidPlayer()=>GameRules.CleanName(PlayerPrefs.GetString("playerName","Jugador")).Length>0;
        public bool CreateRoom()
        {
            if(ConnectionBusy)return false;
            if(!ValidPlayer()){ConnectionMessage="Escribe tu nombre antes de crear la sala.";return false;}
            IsRoomSession=true;CurrentRoomCode=RoomCode.NewCode();practice=false;maxConnections=settings.maxPlayers;leavingIntentionally=false;connectionFailure="";
            try
            {
                using(var socket=new UdpClient(0))GetComponent<KcpTransport>().Port=(ushort)((IPEndPoint)socket.Client.LocalEndPoint).Port;
                if(!rooms.OpenRoom()){IsRoomSession=false;CurrentRoomCode="";return false;}
                networkAddress="127.0.0.1";ConnectionMessage="Abriendo tu sala…";StartHost();
                if(!NetworkServer.active){rooms.Close();RoomError("No pude abrir la sala. Inténtalo otra vez.");return false;}
                return true;
            }
            catch(SocketException){rooms.Close();RoomError("No pude abrir la sala. Revisa el Wi-Fi e inténtalo otra vez.");return false;}
        }
        public bool JoinRoom(string input)
        {
            if(ConnectionBusy)return false;
            string code=RoomCode.Normalize(input);
            if(code.Length==0){ConnectionMessage="Escribe el código completo que te dio tu amigo. Por ejemplo GUYS-7K4P8R.";return false;}
            if(!ValidPlayer()){ConnectionMessage="Escribe tu nombre antes de entrar.";return false;}
            IsRoomSession=true;CurrentRoomCode=code;practice=false;leavingIntentionally=false;connectionFailure="";ConnectionMessage="Buscando la sala en este Wi-Fi…";
            return rooms.Search(code);
        }
        public void ConnectDiscoveredRoom(IPAddress address,ushort port,string code)
        {
            if(NetworkClient.active||NetworkServer.active)return;
            IsRoomSession=true;CurrentRoomCode=code;networkAddress=address.ToString();GetComponent<KcpTransport>().Port=port;
            ConnectionMessage="Sala encontrada. Conectando…";StartClient();
        }
        public void RoomError(string message){rooms?.Close();IsRoomSession=false;CurrentRoomCode="";ConnectionMessage=message;}
        public void SetConnectionFailure(string message){connectionFailure=message;ConnectionMessage=message;}
        public void CancelRoomSearch()
        {if(NetworkServer.active)return;leavingIntentionally=true;rooms?.Close();if(NetworkClient.active)StopClient();IsRoomSession=false;CurrentRoomCode="";ConnectionMessage="";}
        public override void OnStopServer(){rooms?.Close();IsRoomSession=false;CurrentRoomCode="";base.OnStopServer();}
        public override void OnStopClient(){rooms?.Close();if(!NetworkServer.active){IsRoomSession=false;CurrentRoomCode="";}base.OnStopClient();}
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
            int slot=Enumerable.Range(0,settings.maxPlayers).Where(i=>!NetworkServer.connections.Values.Any(c=>c.identity!=null&&c.identity.GetComponent<PlayerNetworkController>()!=null&&c.identity.GetComponent<PlayerNetworkController>().slot==i)).DefaultIfEmpty(-1).First();
            if(slot<0){conn.Disconnect();return;}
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
            ConnectionMessage = leavingIntentionally?"":connectionFailure.Length>0?connectionFailure:"Conexión cerrada. Quien creó la sala salió o se perdió el Wi-Fi.";
            base.OnClientDisconnect();
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        public override void OnClientError(TransportError error, string reason)
        {
            if(connectionFailure.Length==0)ConnectionMessage = "No pude entrar. Revisa que todos usen el mismo Wi-Fi y la misma versión. El celular o el firewall pueden bloquear la conexión.";
            Debug.LogWarning($"[SoftwareGuys] {error}: {reason}");
        }

        public bool Connect(string address, string port, bool host, bool solo)
        {
            if (!GameRules.ValidAddress(address, port, out ushort number))
            { ConnectionMessage = "Revisa el código del equipo y el número de sala."; return false; }
            if (GameRules.CleanName(PlayerPrefs.GetString("playerName", "Jugador")).Length == 0)
            { ConnectionMessage = "El nombre debe tener entre 1 y 16 caracteres, sin etiquetas."; return false; }
            rooms?.Close();IsRoomSession=false;CurrentRoomCode="";connectionFailure="";
            ConnectionMessage = "Conectando…";
            leavingIntentionally=false;
            practice = solo;maxConnections=solo?1:settings.maxPlayers;
            networkAddress = address;
            GetComponent<KcpTransport>().Port = number;
            if (host) StartHost(); else StartClient();
            return true;
        }

        public void Leave()
        {
            leavingIntentionally=true;rooms?.Close();
            if (NetworkServer.active && NetworkClient.active) StopHost();
            else if (NetworkClient.active) StopClient();
            else if(NetworkServer.active)StopServer();
        }
    }
}
