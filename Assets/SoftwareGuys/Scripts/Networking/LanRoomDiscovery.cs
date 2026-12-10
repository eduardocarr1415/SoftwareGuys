using System;
using System.Collections.Generic;
using System.Net;
using System.Net.NetworkInformation;
using System.Net.Sockets;
using Mirror;
using Mirror.Discovery;
using UnityEngine;
namespace SoftwareGuys
{
    public struct LanRoomRequest : NetworkMessage {public int protocol;public string code;}
    public struct LanRoomResponse : NetworkMessage {public int protocol;public string code;public ushort port;public byte status;}
    public class LanRoomDiscovery : NetworkDiscoveryBase<LanRoomRequest,LanRoomResponse>
    {
        SoftwareGuysNetworkManager Manager=>GetComponent<SoftwareGuysNetworkManager>();
        public bool Searching {get;private set;}
        public bool Advertising {get;private set;}
        string target="";float deadline,nextProbe;
        public override void Start(){Configure();} // Do not auto-advertise headless clients.
        void Configure(){secretHandshake=RoomCode.DiscoveryHandshake;serverBroadcastListenPort=RoomCode.DiscoveryPort;transport=GetComponent<kcp2k.KcpTransport>();enableActiveDiscovery=false;}
        public bool OpenRoom()
        {Close();Configure();try{AdvertiseServer();Advertising=true;return true;}catch(SocketException){Close();Manager.RoomError("No pude abrir la sala. Cierra otra copia que esté creando una sala en este equipo.");return false;}}
        public bool Search(string code)
        {Close();Configure();target=RoomCode.Normalize(code);if(target.Length==0)return false;try{StartDiscovery();Searching=true;deadline=Time.realtimeSinceStartup+16;nextProbe=0;return true;}catch(SocketException){Close();Manager.RoomError("No pude buscar la sala. Revisa la conexión al Wi-Fi e inténtalo otra vez.");return false;}}
        public void Close(){Searching=Advertising=false;target="";StopDiscovery();}
        void Update()
        {
            if(!Searching)return;
            if(Time.realtimeSinceStartup>=deadline){Close();Manager.RoomError("No encontré esa sala. Revisen el código y que todos usen el mismo Wi-Fi. El celular o el firewall pueden bloquear la conexión.");return;}
            if(Time.realtimeSinceStartup>=nextProbe){nextProbe=Time.realtimeSinceStartup+1;Probe();}
        }
        public static IPAddress DirectedBroadcast(IPAddress address,IPAddress mask)
        {byte[] a=address.GetAddressBytes(),m=mask.GetAddressBytes();if(a.Length!=4||m.Length!=4)throw new ArgumentException("IPv4 required");for(int i=0;i<4;i++)a[i]=(byte)(a[i]|(m[i]^255));return new IPAddress(a);}
        IEnumerable<IPAddress> Targets()
        {
            var addresses=new HashSet<IPAddress>{IPAddress.Broadcast,IPAddress.Loopback};
            try
            {
                foreach(var nic in NetworkInterface.GetAllNetworkInterfaces())
                {
                    if(nic.OperationalStatus!=OperationalStatus.Up||nic.NetworkInterfaceType==NetworkInterfaceType.Loopback||nic.NetworkInterfaceType==NetworkInterfaceType.Tunnel)continue;
                    foreach(var ip in nic.GetIPProperties().UnicastAddresses)
                        if(ip.Address.AddressFamily==AddressFamily.InterNetwork&&ip.IPv4Mask!=null)addresses.Add(DirectedBroadcast(ip.Address,ip.IPv4Mask));
                }
            }catch(NetworkInformationException){}
            return addresses;
        }
        void Probe()
        {
            using(var writer=NetworkWriterPool.Get())
            {
                writer.WriteLong(secretHandshake);writer.Write(new LanRoomRequest{protocol=RoomCode.Protocol,code=target});var data=writer.ToArraySegment();
                foreach(var address in Targets())try{clientUdpClient?.Send(data.Array,data.Count,new IPEndPoint(address,RoomCode.DiscoveryPort));}catch(SocketException){}catch(ObjectDisposedException){}
            }
        }
        protected override void ProcessClientRequest(LanRoomRequest request,IPEndPoint endpoint)
        {if(Advertising&&NetworkServer.active&&Manager.IsRoomSession&&RoomCode.Accepts(Manager.CurrentRoomCode,request.code,request.protocol))base.ProcessClientRequest(request,endpoint);}
        protected override LanRoomResponse ProcessRequest(LanRoomRequest request,IPEndPoint endpoint)
        {
            var race=NetworkRaceManager.Instance;byte status=RoomCode.JoinStatus(race!=null&&race.phase==RacePhase.Lobby,Manager.numPlayers,Manager.settings.maxPlayers);
            return new LanRoomResponse{protocol=RoomCode.Protocol,code=Manager.CurrentRoomCode,port=Manager.GetComponent<kcp2k.KcpTransport>().Port,status=status};
        }
        protected override void ProcessResponse(LanRoomResponse response,IPEndPoint endpoint)
        {
            if(!Searching||!RoomCode.Accepts(target,response.code,response.protocol)||response.port==0)return;
            string code=target;Close();
            if(response.status!=0){Manager.RoomError(response.status==1?"La sala está llena. Pide a tu amigo que haga espacio.":"La carrera ya comenzó. Espera a que vuelvan a la sala.");return;}
            Manager.ConnectDiscoveredRoom(endpoint.Address,response.port,code);
        }
    }
}
