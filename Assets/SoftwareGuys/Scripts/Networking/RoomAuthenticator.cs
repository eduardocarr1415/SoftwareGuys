using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
namespace SoftwareGuys
{
    public struct RoomAuthRequest : NetworkMessage {public int protocol;public string code;}
    public struct RoomAuthResponse : NetworkMessage {public byte result;}
    public class RoomAuthenticator : NetworkAuthenticator
    {
        readonly HashSet<int> rejecting=new HashSet<int>();
        SoftwareGuysNetworkManager Manager=>GetComponent<SoftwareGuysNetworkManager>();
        public override void OnStartServer()=>NetworkServer.RegisterHandler<RoomAuthRequest>(Request,false);
        public override void OnStopServer(){NetworkServer.UnregisterHandler<RoomAuthRequest>();StopAllCoroutines();rejecting.Clear();}
        public override void OnServerAuthenticate(NetworkConnectionToClient conn)=>StartCoroutine(Timeout(conn));
        IEnumerator Timeout(NetworkConnectionToClient conn){yield return new WaitForSecondsRealtime(8);if(NetworkServer.active&&NetworkServer.connections.ContainsKey(conn.connectionId)&&!conn.isAuthenticated)ServerReject(conn);}
        void Request(NetworkConnectionToClient conn,RoomAuthRequest request)
        {
            if(conn.isAuthenticated||rejecting.Contains(conn.connectionId))return;
            bool version=request.protocol==RoomCode.Protocol;bool valid=version&&(!Manager.IsRoomSession||RoomCode.Accepts(Manager.CurrentRoomCode,request.code,request.protocol));
            conn.Send(new RoomAuthResponse{result=valid?(byte)0:version?(byte)1:(byte)2});
            if(valid)ServerAccept(conn);else{rejecting.Add(conn.connectionId);StartCoroutine(RejectLater(conn));}
        }
        IEnumerator RejectLater(NetworkConnectionToClient conn){yield return new WaitForSecondsRealtime(.3f);ServerReject(conn);rejecting.Remove(conn.connectionId);}
        public override void OnStartClient()=>NetworkClient.RegisterHandler<RoomAuthResponse>(Response,false);
        public override void OnStopClient()=>NetworkClient.UnregisterHandler<RoomAuthResponse>();
        public override void OnClientAuthenticate()=>NetworkClient.Send(new RoomAuthRequest{protocol=RoomCode.Protocol,code=Manager.CurrentRoomCode});
        void Response(RoomAuthResponse response)
        {if(response.result==0)ClientAccept();else{Manager.SetConnectionFailure(response.result==2?"Necesitan la misma versión del juego para entrar.":"El código no corresponde a esta sala. Revisa lo que compartió tu amigo.");ClientReject();}}
    }
}
