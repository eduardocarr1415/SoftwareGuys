using TMPro;
using UnityEngine;

namespace SoftwareGuys
{
    public class LobbyMapLabel : MonoBehaviour
    {
        TMP_Text label;
        void Awake()=>label=GetComponent<TMP_Text>();
        void Update(){var race=NetworkRaceManager.Instance;if(race!=null)label.text="ISLA AVENTURA → FÁBRICA LUNAR"+$"\n{race.Players.Length}/{SoftwareGuysNetworkManager.Instance.maxConnections} jugadores";}
    }
}
