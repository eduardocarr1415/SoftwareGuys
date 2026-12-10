using TMPro;
using UnityEngine;
namespace SoftwareGuys
{
    public class LocalRoomLabel : MonoBehaviour
    {
        TMP_Text label;void Awake(){label=GetComponent<TMP_Text>();label.fontStyle=FontStyles.Bold;label.outlineColor=new Color(.035f,.06f,.16f);label.outlineWidth=.12f;}
        void Update(){var m=SoftwareGuysNetworkManager.Instance;if(m==null)return;label.text=m.IsRoomSession?"<size=16>COMPARTE ESTE CÓDIGO</size>\n"+m.DisplayRoomCode:m.practice?"PRÁCTICA\n<size=16>Aprende a tu ritmo</size>":"SALA DE PRUEBA";}
    }
}
