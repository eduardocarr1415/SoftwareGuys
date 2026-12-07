using System.Collections.Generic;
using Mirror;
using UnityEngine;

namespace SoftwareGuys
{
    public class CourseBuilder : MonoBehaviour
    {
        public static CourseBuilder Instance;
        public readonly List<Vector3> Checkpoints=new List<Vector3>();
        public readonly List<Vector3> Route=new List<Vector3>();
        [Header("DiseÃ±o de los circuitos")]
        [Range(14,32)] public float sectionLength=24;
        [Range(6,14)] public float trackWidth=10;
        public int previewLevel;
        [Tooltip("Prefabs editables del recorrido. Si falta alguno, se construye desde los parÃ¡metros.")]
        public GameObject[] levelTemplates=new GameObject[2];
        Transform course;
        int current=-99;
        public Vector3 FinishPosition {get;private set;}
        bool wardrobeView;
        int[] podiumAppearances={-2,-2,-2,-2};
        Material cyan,purple,pink,gold,white,dark;
        public static Vector3 LobbyPosition(int index)=>new Vector3(-.5f+(index%4)*2.8f,.55f,-5);
        public static Vector3 WardrobePosition=>new Vector3(3.7f,.52f,-5);
        public static Vector3 PodiumPosition(int index)=>new Vector3(index==0?-4:index==1?-7:index==2?-1:2,index==0?2:index==1?1.2f:index==2?.7f:.2f,-7);
        public Vector3 StartPosition(int slot)=>new Vector3(-3+(slot%4)*2,1.2f,7);

        void Awake() { Instance=this; InitMaterials(); }
        void Start() => Show(-1,false);
        void Update()
        {
            var race=NetworkRaceManager.Instance;
            int value=race!=null && race.phase is RacePhase.Countdown or RacePhase.Racing or RacePhase.RoundResults?race.level:race!=null && race.phase==RacePhase.Results?-2:-1;
            Show(value,value>=0);
            UpdatePodiumColors(race);
        }
        void InitMaterials()
        {
            cyan=SoftwaritoModel.Material("Track_Cyan",new Color(.12f,.63f,.85f));
            purple=SoftwaritoModel.Material("Track_Purple",new Color(.38f,.23f,.68f));
            pink=SoftwaritoModel.Material("Obstacle_Pink",new Color(.92f,.19f,.48f));
            gold=SoftwaritoModel.Material("Rail_Yellow",new Color(1,.72f,.08f));
            white=SoftwaritoModel.Material("Pearl",new Color(.9f,.95f,1));
            dark=SoftwaritoModel.Material("NightStructure",new Color(.06f,.09f,.18f));
        }
        public void Show(int level,bool racing)
        {
            if(current==level && course!=null) return;
            current=level;
            if(course!=null){ course.gameObject.SetActive(false); if(Application.isPlaying)Destroy(course.gameObject);else DestroyImmediate(course.gameObject); }
            InitMaterials();
            course=new GameObject(level<0?"Lobby_World":GameRules.LevelNames[level]).transform;
            Checkpoints.Clear();Route.Clear();
            RenderSettings.fog=true;RenderSettings.fogMode=FogMode.ExponentialSquared;RenderSettings.fogDensity=.0035f;
            RenderSettings.fogColor=level==1?new Color(.025f,.045f,.11f):new Color(.45f,.73f,.91f);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight=level==1?new Color(.36f,.42f,.57f):new Color(.72f,.78f,.85f);
            Camera.main.backgroundColor=RenderSettings.fogColor;
            Camera.main.clearFlags=CameraClearFlags.SolidColor;
            var sun=GameObject.Find("Sun").GetComponent<Light>();sun.intensity=level==1?.5f:1.1f;sun.color=level==1?new Color(.5f,.65f,1):new Color(1,.95f,.87f);
            if(level==-2){BuildPodium();return;}
            if(level<0){BuildLobby();return;}
            if(levelTemplates!=null && levelTemplates.Length>level && levelTemplates[level]!=null)
            {
                if(Application.isPlaying)Destroy(course.gameObject);else DestroyImmediate(course.gameObject);
                course=Instantiate(levelTemplates[level]).transform;
                foreach(var checkpoint in course.GetComponentsInChildren<CourseTrigger>().WhereCheckpointOrder())Checkpoints.Add(checkpoint.transform.position-Vector3.up);
                CourseTrigger goal=null;foreach(var candidate in course.GetComponentsInChildren<CourseTrigger>())if(candidate.kind==TriggerKind.Finish){goal=candidate;break;}var gate=goal!=null?goal.GetComponentInParent<RaceFinishGate>():null;FinishPosition=gate!=null?gate.transform.position:goal!=null?goal.transform.position-Vector3.up:Checkpoints[Checkpoints.Count-1]+Vector3.forward*9;
                Route.Add(StartPosition(0));Route.AddRange(Checkpoints);
                return;
            }
            Platform("StartArea",new Vector3(0,-.5f,4),new Vector3(13,1,12),purple,true);
            Arch("StartArch",new Vector3(0,0,0),"SALIDA");
            Route.Add(new Vector3(0,0,0));
            for(int section=0;section<10;section++)
            {
                var group=SoftwaritoModel.Group(course,$"Section{section+1:00}_{SectionName(level,section)}",Vector3.zero);
                float z=12+section*sectionLength;
                float x=level==0?Mathf.Sin(section*.9f)*4:(section%2==0?-3:3);
                float y=level==1 && section>=8?(section-7)*2:0;
                if(section>0)
                {
                    Vector3 previous=Route[Route.Count-1],next=new Vector3(x,y,z);
                    // Puente de llegada, ancho suficiente para conectar los ejes de secciones vecinas.
                    Platform("Connector_"+section,(previous+next)*.5f-Vector3.up*.5f,new Vector3(Mathf.Abs(next.x-previous.x)+trackWidth,1,8),purple,false);
                }
                Route.Add(new Vector3(x,y,z));
                BuildSection(group,level,section,x,y,z);
                Route.Add(new Vector3(x,y,z+sectionLength-4));
                Vector3 cp=new Vector3(x,y,z+sectionLength-3);
                Checkpoints.Add(cp);
                Platform("CheckpointLanding_"+section,cp-Vector3.up*.5f,new Vector3(trackWidth,1,6),purple,true);
                var trigger=Trigger("Checkpoint_"+section,cp+Vector3.up,new Vector3(trackWidth,4,1.5f),TriggerKind.Checkpoint);
                trigger.checkpointIndex=section;
                Arch("CheckpointArch_"+section,cp,"CP "+(section+1));
                Sign(group,"SectionSign",new Vector3(x-6,y+2,z+2),(section+1).ToString("00")+" / "+SectionName(level,section));
            }
            Vector3 final=Checkpoints[Checkpoints.Count-1]+Vector3.forward*9;FinishPosition=final;
            Platform("FinishArea",final-Vector3.up*.5f,new Vector3(15,1,17),purple,true);
            Arch("FinishArch",final,"META");
            Trigger("FinishLine_Trigger",final+Vector3.up,new Vector3(10,4,1),TriggerKind.Finish);
            Route.Add(final);
            CloudLayer.Create(course,level==1);
            Trigger("CloudFallZone",new Vector3(0,-5.5f,130),new Vector3(260,1,400),TriggerKind.Death);
            Decorate(level);
        }
        static string SectionName(int level,int s)
        {
            string[] day={"Rodillos","Martillos","Puentes mÃ³viles","Puertas","Trampolines","Discos","Rampa","Ruta alternativa","Giros finales","Sprint"};
            string[] night={"Puente inestable","Plataformas intermitentes","Equilibrio","Martillos dobles","PrecisiÃ³n","Paredes mÃ³viles","CaÃ±ones","Rodillos aÃ©reos","Torre ascendente","DesafÃ­o final"};
            return (level==0?day:night)[s];
        }
        void BuildSection(Transform group,int level,int section,float x,float y,float z)
        {
            int type=level==0?section:new[]{7,8,9,1,2,3,10,0,6,5}[section];
            bool gaps=type is 2 or 4 or 5 or 8;
            if(!gaps) Platform("Track_"+section,new Vector3(x,y-.5f,z+10),new Vector3(type==9?3:trackWidth,1,20),level==1?dark:cyan,type!=9);
            if(type==0)
            {
                for(int i=0;i<4;i++)
                {
                    var root=SoftwaritoModel.Group(group,"RotatingRoller_"+i,new Vector3(x,y+.35f,z+3+i*4));
                    var roller=SoftwaritoModel.Part(root,"PaddedRoller",Vector3.zero,new Vector3(trackWidth-.4f,.75f,.75f),pink);
                    roller.AddComponent<BoxCollider>(); var rb=root.gameObject.AddComponent<Rigidbody>();rb.isKinematic=true;
                    var motion=root.gameObject.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Rotator;motion.axis=Vector3.right;motion.speed=1+i*.15f;
                }
            }
            else if(type==1)
            {
                for(int i=0;i<3;i++)
                {
                    var pivot=SoftwaritoModel.Group(group,"SwingingHammer_"+i,new Vector3(x+(i%2==0?-2.5f:2.5f),y+4.2f,z+4+i*5));
                    SoftwaritoModel.Part(pivot,"Arm",new Vector3(0,-1.7f,0),new Vector3(.28f,3.4f,.28f),gold);
                    SoftwaritoModel.Part(pivot,"PaddedHead",new Vector3(0,-3.5f,0),new Vector3(3,1.2f,1.1f),pink).AddComponent<BoxCollider>();
                    pivot.gameObject.AddComponent<Rigidbody>().isKinematic=true;
                    var motion=pivot.gameObject.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Hammer;motion.axis=Vector3.forward;motion.speed=1.4f;motion.offset=i*1.3f;
                }
            }
            else if(type is 2 or 8)
            {
                for(int i=0;i<5;i++)
                {
                    var tile=Platform("MovingPlatform_"+section+"_"+i,new Vector3(x,y-.4f,z+1.5f+i*4),new Vector3(6,.8f,3.2f),cyan,false);
                    tile.AddComponent<Rigidbody>().isKinematic=true;
                    var motion=tile.AddComponent<NetworkObstacleController>();motion.kind=type==8?ObstacleKind.Disappearing:ObstacleKind.Moving;motion.axis=Vector3.right;motion.distance=1.6f;motion.speed=1;motion.offset=i*1.1f;
                }
            }
            else if(type==3)
            {
                for(int i=0;i<3;i++)
                {
                    var gate=Platform("MovingGate_"+i,new Vector3(x,y+1,z+5+i*5),new Vector3(7,2,1),pink,false);
                    gate.AddComponent<Rigidbody>().isKinematic=true;
                    var motion=gate.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Gate;motion.axis=Vector3.right;motion.distance=4;motion.offset=i*2;motion.speed=1.1f;
                }
            }
            else if(type==4)
            {
                for(int i=0;i<4;i++)
                {
                    var pad=Platform("BouncePlatform_"+i,new Vector3(x,y-.3f,z+2+i*5),new Vector3(6,.6f,4),pink,false);
                    pad.AddComponent<Rigidbody>().isKinematic=true;pad.AddComponent<NetworkObstacleController>().kind=ObstacleKind.Bounce;
                    Sign(group,"BounceArrow"+i,new Vector3(x,y+.08f,z+2+i*5),"â†‘");
                }
            }
            else if(type==5)
            {
                for(int i=0;i<4;i++)
                {
                    var disk=Platform("RotatingDisc_"+i,new Vector3(x+(i%2==0?-1:1),y-.4f,z+2+i*5),new Vector3(6,.8f,5),purple,false);
                    disk.AddComponent<Rigidbody>().isKinematic=true;
                    var pivot=SoftwaritoModel.Group(disk.transform,"RotatingBar",new Vector3(0,1,0));
                    SoftwaritoModel.Part(pivot,"PaddedArm",Vector3.zero,new Vector3(1,.25f,.2f),pink).AddComponent<BoxCollider>();
                    var motion=pivot.gameObject.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Rotator;motion.speed=1.2f;motion.impact=5;
                }
            }
            else if(type==6)
            {
                for(int i=0;i<5;i++)
                    Platform("AscendingStep_"+i,new Vector3(x,y+i*.28f,z+3+i*3.5f),new Vector3(8,.6f,4),i%2==0?cyan:purple,false);
                // Descenso ancho hasta el checkpoint para no crear un escalÃ³n inalcanzable.
            }
            else if(type==7)
            {
                for(int i=0;i<5;i++)
                {
                    var bridge=Platform("TiltingBridge_"+i,new Vector3(x,y+.1f,z+2+i*4),new Vector3(7,.35f,3.6f),purple,false);
                    bridge.AddComponent<Rigidbody>().isKinematic=true;
                    var motion=bridge.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Tilting;motion.axis=Vector3.forward;motion.offset=i;
                }
            }
            else if(type==10)
            {
                for(int i=0;i<3;i++)
                {
                    var cannon=SoftwaritoModel.Group(group,"Cannon_"+i,new Vector3(x+(i%2==0?-7:7),y,z+4+i*6));
                    SoftwaritoModel.Part(cannon,"CannonBody",Vector3.up,new Vector3(2,1.3f,1.1f),pink);
                    var motion=cannon.gameObject.AddComponent<NetworkObstacleController>();motion.kind=ObstacleKind.Cannon;motion.axis=i%2==0?Vector3.right:Vector3.left;motion.offset=i;
                }
            }
            else if(type==9)
                for(int i=0;i<5;i++) Platform("BalanceMarker_"+i,new Vector3(x,y+.15f,z+2+i*4),new Vector3(3,.2f,.3f),gold,false);
            // Ruta secundaria visible, sin saltarse checkpoints.
            if(level==0 && section==7)
            {
                Platform("AlternativeRoute",new Vector3(x+7,y+.3f,z+10),new Vector3(3,.6f,19),purple,true);
                Platform("AlternativeEntry",new Vector3(x+3.5f,y,z+1),new Vector3(10,.6f,3),cyan,false);
                Platform("AlternativeExit",new Vector3(x+3.5f,y,z+19),new Vector3(10,.6f,3),cyan,false);
            }
        }
        GameObject Platform(string name,Vector3 position,Vector3 size,Material mat,bool rails)
        {
            var tile=SoftwaritoModel.Part(course,name,position,size,mat);tile.AddComponent<BoxCollider>();
            if(rails)
            {
                for(int side=-1;side<=1;side+=2)
                {
                    SoftwaritoModel.Part(course,name+"_Rail_"+side,position+new Vector3(side*(size.x*.5f-.1f),size.y*.5f+.7f,0),new Vector3(.2f,.2f,Mathf.Max(1,size.z-1)),gold).AddComponent<BoxCollider>();
                    for(int end=-1;end<=1;end+=2)SoftwaritoModel.Part(course,name+"_Post_"+side+end,position+new Vector3(side*(size.x*.5f-.1f),size.y*.5f+.4f,end*(size.z*.5f-.5f)),new Vector3(.35f,1,.35f),purple);
                }
            }
            return tile;
        }
        CourseTrigger Trigger(string name,Vector3 position,Vector3 scale,TriggerKind kind)
        {
            var go=new GameObject(name);go.transform.SetParent(course,false);go.transform.position=position;
            go.AddComponent<BoxCollider>().size=scale;go.GetComponent<BoxCollider>().isTrigger=true;
            var trigger=go.AddComponent<CourseTrigger>();trigger.kind=kind;return trigger;
        }
        void Arch(string name,Vector3 pos,string text)
        {
            var arch=SoftwaritoModel.Group(course,name,pos);
            for(int side=-1;side<=1;side+=2)SoftwaritoModel.Part(arch,"Pillar_"+side,new Vector3(side*4.5f,2,0),new Vector3(.65f,4,.8f),gold);
            SoftwaritoModel.Part(arch,"Header",new Vector3(0,4.1f,0),new Vector3(9.5f,.75f,.8f),gold);
            Sign(arch,"Label",new Vector3(0,4.1f,-.48f),text);
        }
        void Sign(Transform parent,string name,Vector3 position,string text)
        {
            var go=new GameObject(name);go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localRotation=Quaternion.identity;
            var label=go.AddComponent<TMPro.TextMeshPro>();label.text=text;label.fontSize=3;label.alignment=TMPro.TextAlignmentOptions.Center;label.color=Color.white;label.rectTransform.sizeDelta=new Vector2(8,2);
        }
        void BuildLobby()
        {
            for(int i=0;i<4;i++)podiumAppearances[i]=-2;
            Platform("LobbyIsland",new Vector3(2,-.85f,-4),new Vector3(26,1.7f,18),purple,false);
            Platform("Lobby_CyanTrim",new Vector3(2,-.33f,-4),new Vector3(25,.2f,17),cyan,false);
            Platform("Lobby_Stage",new Vector3(2,-.15f,-4),new Vector3(24,.3f,16),SoftwaritoModel.Material("LobbyStage",new Color(.24f,.25f,.51f)),false);
            var podiums=SoftwaritoModel.Group(course,"SelectionPodiums",Vector3.zero);
            for(int i=0;i<4;i++)
            {
                Vector3 position=LobbyPosition(i);
                var color=SoftwaritoModel.Material("Podium"+i,GameRules.CharacterColors[i]);
                var plinth=Platform("Podium_"+GameRules.CharacterNames[i],new Vector3(position.x,.25f,position.z),new Vector3(2.45f,.5f,2.2f),color,false);plinth.transform.SetParent(podiums,true);
                var rim=Platform("Podium_Rim_"+i,new Vector3(position.x,.55f,position.z),new Vector3(2.4f,.1f,2.15f),white,false);rim.transform.SetParent(podiums,true);
                var top=Platform("Podium_Top_"+i,new Vector3(position.x,.58f,position.z),new Vector3(2.22f,.06f,2),color,false);top.transform.SetParent(podiums,true);
            }
            var wardrobe=SoftwaritoModel.Group(course,"WardrobeStage",Vector3.zero);
            var stage=Platform("Wardrobe_Base",new Vector3(WardrobePosition.x,.25f,-5),new Vector3(4.8f,.5f,4.2f),purple,false);stage.transform.SetParent(wardrobe,true);
            var stageRim=Platform("Wardrobe_LightRing",new Vector3(WardrobePosition.x,.55f,-5),new Vector3(4.6f,.1f,4),cyan,false);stageRim.transform.SetParent(wardrobe,true);
            SetWardrobeView(wardrobeView);
            Decorate(0);
        }
        public void SetWardrobeView(bool active)
        {
            wardrobeView=active;
            if(course==null || current!=-1)return;
            var lineup=course.Find("SelectionPodiums");var wardrobe=course.Find("WardrobeStage");
            if(lineup!=null)lineup.gameObject.SetActive(!active);
            if(wardrobe!=null)wardrobe.gameObject.SetActive(active);
        }
        void UpdatePodiumColors(NetworkRaceManager race)
        {
            if(current!=-1 || course==null)return;
            var group=course.Find("SelectionPodiums");if(group==null)return;
            var players=race!=null?race.Players:null;
            for(int slot=0;slot<4;slot++)
            {
                int appearance=race==null?slot:-1;
                if(players!=null)foreach(var player in players)if(player.slot==slot)appearance=player.character;
                if(podiumAppearances[slot]==appearance)continue;podiumAppearances[slot]=appearance;
                Material color=appearance<0?SoftwaritoModel.Material("Lobby_Empty",new Color(.17f,.22f,.34f)):SoftwaritoModel.Material("LobbyPlatform_"+GameRules.CharacterNames[appearance],GameRules.CharacterColors[appearance]);
                group.Find("Podium_"+GameRules.CharacterNames[slot]).GetComponent<MeshRenderer>().sharedMaterial=color;
                group.Find("Podium_Top_"+slot).GetComponent<MeshRenderer>().sharedMaterial=color;
            }
        }
        void BuildPodium()
        {
            Platform("ResultsStage",new Vector3(0,-.5f,-6),new Vector3(24,1,15),purple,true);
            int count=NetworkRaceManager.Instance!=null?NetworkRaceManager.Instance.Players.Length:4;
            for(int i=0;i<count;i++)
            {
                Vector3 top=PodiumPosition(i);float height=top.y;
                Platform("PodiumPlace_"+(i+1),new Vector3(top.x,height*.5f,-7),new Vector3(2.5f,height,2.5f),i==0?gold:i==1?white:cyan,false);
                Sign(course,"PlaceLabel_"+i,new Vector3(top.x,height*.5f,-8.3f),(i+1).ToString());
            }
            Decorate(0);
        }
        void Decorate(int level)
        {
            for(int i=0;i<20;i++)
            {
                float x=(i%2==0?-1:1)*(20+i%3*8),z=i*16-20;
                var island=SoftwaritoModel.Group(course,"FloatingIsland_"+i,new Vector3(x,-3,z));
                SoftwaritoModel.Part(island,"Rock",Vector3.down*2,new Vector3(10,6,8),purple);
                SoftwaritoModel.Part(island,"Grass",Vector3.zero,new Vector3(11,1,9),level==1?dark:SoftwaritoModel.Material("Grass",new Color(.4f,.65f,.22f)));
                SoftwaritoModel.Part(island,"Trunk",Vector3.up*2,new Vector3(.8f,4,.8f),SoftwaritoModel.Material("Bark",new Color(.32f,.23f,.19f)));
                SoftwaritoModel.Part(island,"Crown",Vector3.up*4,new Vector3(4,3,3.5f),SoftwaritoModel.Material("Leaves",new Color(.3f,.61f,.2f)));
                if(level==1)
                {
                    var lamp=SoftwaritoModel.Group(island,"NeonBeacon",Vector3.up*5).gameObject.AddComponent<Light>();lamp.type=LightType.Point;lamp.color=i%2==0?new Color(.2f,.8f,1):new Color(.7f,.3f,1);lamp.range=15;lamp.intensity=2;lamp.shadows=LightShadows.None;
                }

            }
        }
        public float Progress(PlayerNetworkController p)
        {
            if(Route.Count<2)return 0;
            if(Checkpoints.Count==0)return 0;
            Vector3 a=p.checkpoint<0?Vector3.zero:Checkpoints[Mathf.Clamp(p.checkpoint,0,Checkpoints.Count-1)];
            Vector3 b=p.checkpoint+1<Checkpoints.Count?Checkpoints[p.checkpoint+1]:FinishPosition;
            Vector3 segment=b-a;
            float fraction=Mathf.Clamp01(Vector3.Dot(p.transform.position-a,segment)/Mathf.Max(1,segment.sqrMagnitude));
            return p.checkpoint+fraction;
        }
    }
}
