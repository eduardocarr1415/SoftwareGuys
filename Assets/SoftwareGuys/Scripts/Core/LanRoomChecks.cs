using System.Collections;
using System.Linq;
using System.IO;
using System.Text.RegularExpressions;
using Mirror;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
namespace SoftwareGuys
{
    public partial class DevelopmentChecks
    {
        const string RoomQaFile=".internal/lan-room-qa.json";
        [System.Serializable]class RoomQaData{public string code;public int port;}
        bool NoAddressOnMenu()=>FindObjectsByType<TMP_Text>(FindObjectsSortMode.None).All(t=>!Regex.IsMatch(t.text,@"\b(?:\d{1,3}\.){3}\d{1,3}\b"));
        IEnumerator ConnectRoomFromMenu(bool host,bool gallery)
        {
            var manager=SoftwareGuysNetworkManager.Instance;GameUI.Instance.Navigate(host?"Crear partida":"Unirse");yield return new WaitForSeconds(.3f);
            var inputs=FindObjectsByType<TMP_InputField>(FindObjectsSortMode.None);VerifyTournament(inputs.Length==(host?1:2),"room menu asks only for name and optional code");
            inputs.First(f=>f.name=="Tu nombre").text=host?"IngenieroQA":"AmigoQA";VerifyTournament(NoAddressOnMenu(),"connection menu contains no IP address");
            if(gallery)yield return Capture(host?"Rooms_Create":"Rooms_Join");
            if(!host)
            {
                float until=Time.realtimeSinceStartup+35;while(!File.Exists(RoomQaFile)&&Time.realtimeSinceStartup<until)yield return null;
                if(!File.Exists(RoomQaFile)){VerifyTournament(false,"received shared room code");yield break;}
                var data=JsonUtility.FromJson<RoomQaData>(File.ReadAllText(RoomQaFile));
                VerifyTournament(!manager.JoinRoom("127.0.0.1")&&!manager.ConnectionBusy,"IP cannot be used as room code");
                inputs.First(f=>f.name=="Código de sala").text=RoomCode.Display(data.code);
            }
            FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name==(host?"Button_CreateRoom":"Button_JoinRoom")).onClick.Invoke();
            float limit=Time.realtimeSinceStartup+30;while(PlayerNetworkController.Local==null&&Time.realtimeSinceStartup<limit)yield return null;
            VerifyTournament(PlayerNetworkController.Local!=null&&manager.IsRoomSession,"Mirror authenticated connection by room code");
            if(PlayerNetworkController.Local==null)yield break;
            if(host){Directory.CreateDirectory(".internal");File.WriteAllText(RoomQaFile,JsonUtility.ToJson(new RoomQaData{code=manager.CurrentRoomCode,port=manager.GetComponent<kcp2k.KcpTransport>().Port}));}
            yield return new WaitForSeconds(.4f);VerifyTournament(NoAddressOnMenu(),"lobby shows code without IP address");
            VerifyTournament(FindObjectsByType<LocalRoomLabel>(FindObjectsSortMode.None).Any(),"shareable code is visible in lobby");
            if(gallery){yield return Capture(host?"Rooms_Host_Code":"Rooms_Client_Code");var copy=FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.GetComponentInChildren<TMP_Text>().text=="COPIAR CÓDIGO");copy.onClick.Invoke();VerifyTournament(GUIUtility.systemCopyBuffer==manager.DisplayRoomCode,"copy button copies room code only");}
        }
        IEnumerator RoomMenuGallery()
        {
            yield return new WaitForSeconds(2);GameUI.Instance.Navigate("Crear partida");yield return new WaitForSeconds(.3f);yield return Capture("Rooms_Create");
            GameUI.Instance.Navigate("Unirse");yield return new WaitForSeconds(.3f);yield return Capture("Rooms_Join");
            VerifyTournament(NoAddressOnMenu(),"both room menus hide IP and port fields");
            GameUI.Instance.Navigate("Crear partida");yield return new WaitForSeconds(.2f);
            FindObjectsByType<Button>(FindObjectsSortMode.None).First(b=>b.name=="Button_CreateRoom").onClick.Invoke();
            float limit=Time.realtimeSinceStartup+10;while(PlayerNetworkController.Local==null&&Time.realtimeSinceStartup<limit)yield return null;
            VerifyTournament(PlayerNetworkController.Local!=null,"final room menu opens host lobby");yield return new WaitForSeconds(.4f);yield return Capture("Rooms_Host_Code");
            SoftwareGuysNetworkManager.Instance.Leave();Application.Quit(tournamentFailures==0?0:2);
        }
        IEnumerator NegativeRoomChecks()
        {
            yield return new WaitForSeconds(2);float until=Time.realtimeSinceStartup+35;
            while(!File.Exists(RoomQaFile)&&Time.realtimeSinceStartup<until)yield return null;
            if(!File.Exists(RoomQaFile)){VerifyTournament(false,"negative check found host");Application.Quit(2);yield break;}
            var data=JsonUtility.FromJson<RoomQaData>(File.ReadAllText(RoomQaFile));var manager=SoftwareGuysNetworkManager.Instance;
            string wrong=data.code=="ZZZZZZ"?"YYYYYY":"ZZZZZZ";
            manager.JoinRoom(wrong);yield return new WaitForSeconds(.3f);manager.CancelRoomSearch();VerifyTournament(!manager.ConnectionBusy&&!NetworkClient.active,"room search can be cancelled");
            manager.JoinRoom(wrong);until=Time.realtimeSinceStartup+20;while(manager.ConnectionBusy&&Time.realtimeSinceStartup<until)yield return null;
            VerifyTournament(!manager.ConnectionBusy&&PlayerNetworkController.Local==null&&SoftwareGuysNetworkManager.ConnectionMessage.Contains("No encontré"),"wrong room code times out without joining another room");
            manager.Connect("127.0.0.1",data.port.ToString(),false,false);until=Time.realtimeSinceStartup+10;yield return new WaitForSeconds(.2f);while(NetworkClient.active&&Time.realtimeSinceStartup<until)yield return null;
            VerifyTournament(PlayerNetworkController.Local==null&&!NetworkClient.active&&SoftwareGuysNetworkManager.ConnectionMessage.Contains("código"),"direct address cannot bypass room authentication");
            Debug.Log("[ROOMS] NEGATIVE COMPLETE failures="+tournamentFailures);Application.Quit(tournamentFailures==0?0:2);
        }
    }
}
