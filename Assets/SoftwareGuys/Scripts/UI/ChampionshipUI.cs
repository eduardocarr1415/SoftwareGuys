using Mirror;
using TMPro;
using UnityEngine;
namespace SoftwareGuys
{
    public partial class GameUI
    {
        int selectedEmoteSlot;TMP_Text roundNotice;
        void BuildEmotes()
        {
            CourseBuilder.Instance.SetWardrobeView(true);CreatePreviews(true);
            FixedLabel(new Vector2(.04f,.86f),new Vector2(.55f,.97f),"TU RUEDA DE BAILES",38,Color.white);
            FixedLabel(new Vector2(.04f,.79f),new Vector2(.55f,.86f),"Elige una tecla y después un baile",21,Color.white);
            uint packed=EmoteLoadout.Load();
            for(int i=0;i<5;i++)
            {
                int slot=i;float x=.04f+i*.102f;
                FixedAction(new Vector2(x,.66f),new Vector2(x+.095f,.77f),(i+1)+"\n<size=14>"+GameRules.EmoteNames[EmoteLoadout.At(packed,i)]+"</size>",()=>{selectedEmoteSlot=slot;Navigate("Emotes");},i==selectedEmoteSlot?gold:purple);
            }
            for(int i=0;i<GameRules.EmoteNames.Length;i++)
            {
                int id=i;float x=.04f+(i%3)*.174f,y=.5f-(i/3)*.115f;
                FixedAction(new Vector2(x,y),new Vector2(x+.165f,y+.09f),GameRules.EmoteNames[i],()=>
                {
                    uint next=EmoteLoadout.Equip(EmoteLoadout.Load(),selectedEmoteSlot,id);
                    PlayerPrefs.SetInt("emoteLoadout",unchecked((int)next));PlayerPrefs.Save();PlayerNetworkController.Local?.CmdEquipEmotes(next);
                    Navigate("Emotes");var anim=selectedPreview.GetComponent<PlayerAnimationController>();anim.previewEmote=id;anim.previewEmoteUntil=Time.time+8;
                },cyan);
            }
            FixedAction(new Vector2(.10f,.045f),new Vector2(.49f,.12f),"LISTO, ¡A BAILAR!",()=>Navigate("Inicio"),gold);
            FixedLabel(new Vector2(.59f,.11f),new Vector2(.96f,.2f),"Tus bailes viajan contigo.\nÚsalos con las teclas 1, 2, 3, 4 y 5.",22,Color.white);
        }
        void BuildChampionshipResults()
        {
            var race=NetworkRaceManager.Instance;bool final=race.phase==RacePhase.Results;
            if(!final)Box(root,"Round_Background",Vector2.zero,Vector2.one,new Color(.08f,.18f,.38f));
            FixedLabel(new Vector2(.05f,.84f),new Vector2(.95f,.97f),final?"¡CAMPEONATO COMPLETADO!":"¡PRIMERA RONDA COMPLETADA!",38,gold);
            content=Panel(final?"GANADOR: "+race.winner:"PUNTOS PARA LA GRAN FINAL",new Vector2(final?.5f:.18f,.12f),new Vector2(final?.97f:.82f,.82f));
            int rank=0;foreach(var p in race.Standings())
            {
                string day=p.roundOnePoints+" pts / "+p.roundOneTime.ToString("0.00")+" s";
                string night=p.completedRounds<2?"Por correr":p.roundTwoPoints+" pts / "+p.roundTwoTime.ToString("0.00")+" s";
                var row=Label(content,(++rank)+". "+p.displayName+"     <color=#FFD452>"+p.TotalScore+" PUNTOS</color>\n<size=17>Día: "+day+"    Noche: "+night+"</size>",22);
                row.GetComponent<UnityEngine.UI.LayoutElement>().preferredHeight=64;
            }
            Label(content,"Menos tiempo = más puntos. Se suman ambas rondas.\nEmpate: gana el menor tiempo total.",17);
            if(final)
            {if(NetworkServer.active)Action(content,"VOLVER A LA SALA",()=>PlayerNetworkController.Local?.CmdReturn(),gold);Action(content,"SALIR AL MENÚ",()=>SoftwareGuysNetworkManager.Instance.Leave());}
            else{roundNotice=Label(content,"",23,gold);roundNotice.gameObject.AddComponent<RoundNotice>();}
        }
    }
    public class RoundNotice : MonoBehaviour
    {
        void Update(){var r=NetworkRaceManager.Instance;if(r!=null)GetComponent<TMP_Text>().text="FÁBRICA LUNAR EN "+Mathf.Max(0,(int)System.Math.Ceiling(r.endTime-NetworkTime.time))+"…";}
    }
}
