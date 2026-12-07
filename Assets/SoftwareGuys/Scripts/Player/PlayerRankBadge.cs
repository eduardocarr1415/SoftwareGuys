using UnityEngine;
namespace SoftwareGuys
{
    // Cubic pixels stay crisp without depending on an installed font.
    public class PlayerRankBadge : MonoBehaviour
    {
        PlayerNetworkController player;Transform badge;int shown=-1;
        static readonly string[] Digits={"010110010010111","110001010100111","110001010001110","101101111001001"};
        static Material ink,gold;
        void Awake(){player=GetComponent<PlayerNetworkController>();badge=new GameObject("LivePixelPlace").transform;badge.SetParent(transform,false);}
        void Pixel(Vector3 pos,Vector3 size,Material mat)
        {var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Pixel";Destroy(g.GetComponent<Collider>());g.transform.SetParent(badge,false);g.transform.localPosition=pos;g.transform.localScale=size;g.GetComponent<Renderer>().sharedMaterial=mat;}
        void LateUpdate()
        {
            var race=NetworkRaceManager.Instance;bool visible=race!=null&&race.phase!=RacePhase.Lobby;
            badge.gameObject.SetActive(visible);if(!visible)return;
            int rank=Mathf.Clamp(player.liveRank,1,4);
            if(shown!=rank)
            {
                shown=rank;foreach(Transform t in badge)Destroy(t.gameObject);
                if(ink==null){ink=SoftwaritoModel.Material("Place_Ink",new Color(.035f,.055f,.16f));gold=SoftwaritoModel.Material("Place_Gold",new Color(1,.82f,.12f));}
                Pixel(Vector3.forward*.03f,new Vector3(.61f,.79f,.055f),ink);
                string bits=Digits[rank-1];for(int y=0;y<5;y++)for(int x=0;x<3;x++)if(bits[y*3+x]=='1')Pixel(new Vector3((x-1)*.135f,(2-y)*.135f,-.015f),new Vector3(.115f,.115f,.04f),gold);
            }
            badge.position=transform.position+Vector3.up*2.25f;
            if(Camera.main!=null)badge.rotation=Camera.main.transform.rotation;
        }
        void OnDestroy(){if(badge!=null)Destroy(badge.gameObject);}
    }
}
