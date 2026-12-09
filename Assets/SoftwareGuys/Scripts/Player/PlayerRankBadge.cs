using UnityEngine;
namespace SoftwareGuys
{
    // Cubic pixels stay crisp without depending on an installed font.
    [DefaultExecutionOrder(100)]
    public class PlayerRankBadge : MonoBehaviour
    {
        PlayerNetworkController player;Transform badge;int shown=-1;
        static readonly string[] Digits={"010110010010111","110001010100111","110001010001110","101101111001001"};
        static Material fill,edge;
        Renderer[] headwear;
        public float HeadwearTop {get;private set;}
        void Awake(){player=GetComponent<PlayerNetworkController>();badge=new GameObject("LivePixelPlace").transform;badge.SetParent(transform,false);var head=transform.Find("Model/Head");var hats=transform.Find("AccessorySockets");
            var list=new System.Collections.Generic.List<Renderer>();if(head!=null)list.AddRange(head.GetComponentsInChildren<Renderer>(true));if(hats!=null)list.AddRange(hats.GetComponentsInChildren<Renderer>(true));headwear=list.ToArray();}
        void Pixel(Vector3 pos,Vector3 size,Material mat)
        {var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name="Pixel";Destroy(g.GetComponent<Collider>());g.transform.SetParent(badge,false);g.transform.localPosition=pos;g.transform.localScale=size;var r=g.GetComponent<Renderer>();r.sharedMaterial=mat;r.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;r.receiveShadows=false;}
        void LateUpdate()
        {
            var race=NetworkRaceManager.Instance;bool visible=race!=null&&race.phase!=RacePhase.Lobby;
            badge.gameObject.SetActive(visible);if(!visible)return;
            int rank=Mathf.Clamp(player.liveRank,1,4);
            if(shown!=rank)
            {
                shown=rank;foreach(Transform t in badge)Destroy(t.gameObject);
                if(fill==null){fill=SoftwaritoModel.Material("Place_Fill",new Color(.78f,1,1));fill.EnableKeyword("_EMISSION");fill.SetColor("_EmissionColor",new Color(.35f,.7f,.7f));edge=SoftwaritoModel.Material("Place_Edge",new Color(.025f,.05f,.15f));}
                string bits=Digits[rank-1];for(int y=0;y<5;y++)for(int x=0;x<3;x++)if(bits[y*3+x]=='1')
                {
                    var pos=new Vector3((x-1)*.135f,(2-y)*.135f,0);
                    Pixel(pos,new Vector3(.155f,.155f,.025f),edge);
                    Pixel(pos-Vector3.forward*.024f,new Vector3(.115f,.115f,.025f),fill);
                }
            }
            badge.localScale=Vector3.one*.58f;
            HeadwearTop=transform.position.y+1.7f;
            foreach(var r in headwear)if(r!=null&&r.enabled&&r.gameObject.activeInHierarchy)HeadwearTop=Mathf.Max(HeadwearTop,r.bounds.max.y);
            float center=Mathf.Max(transform.position.y+2.18f,HeadwearTop+.40f);
            badge.position=new Vector3(transform.position.x,center,transform.position.z);
            if(Camera.main!=null)badge.rotation=Camera.main.transform.rotation;
        }
        void OnDestroy(){if(badge!=null)Destroy(badge.gameObject);}
    }
}
