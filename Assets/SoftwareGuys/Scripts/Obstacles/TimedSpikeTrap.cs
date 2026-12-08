using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public class TimedSpikeTrap : MonoBehaviour
    {
        [Header("Secuencia visible y compartida")]
        [Min(3)] public float cycle=5.4f;
        [Min(.5f)] public float warning=1.1f;
        [Min(.5f)] public float active=1.45f;
        public float phaseOffset;
        public Transform spikes;
        public Renderer warningPanel;
        public Collider dangerZone;
        MaterialPropertyBlock block;
        public bool Dangerous {get;private set;}
        public static bool IsActive(double time,float cycle,float warning,float active,float offset)
        {float phase=Mathf.Repeat((float)time+offset,cycle);return phase>=cycle-active && phase<cycle;}
        void Awake(){block=new MaterialPropertyBlock();}
        void FixedUpdate()
        {
            double time=NetworkServer.active||NetworkClient.active?NetworkTime.time:Time.timeAsDouble;
            float phase=Mathf.Repeat((float)time+phaseOffset,cycle);
            Dangerous=IsActive(time,cycle,warning,active,phaseOffset);
            bool preparing=phase>=cycle-active-warning;
            float height=Dangerous?Mathf.Clamp01((phase-(cycle-active))/.13f):0;
            if(spikes!=null)spikes.localScale=new Vector3(1,Mathf.Max(.025f,height),1);
            if(dangerZone!=null)dangerZone.enabled=Dangerous&&height>.25f;
            if(warningPanel!=null)
            {
                Color color=Dangerous?new Color(1,.19f,.16f):preparing?Color.Lerp(new Color(.3f,.15f,.05f),new Color(1,.65f,.1f),Mathf.PingPong(phase*7,1)):new Color(.12f,.24f,.29f);
                block.SetColor("_Color",color);block.SetColor("_EmissionColor",color*(preparing?.4f:.05f));warningPanel.SetPropertyBlock(block);
            }
        }
    }
}
