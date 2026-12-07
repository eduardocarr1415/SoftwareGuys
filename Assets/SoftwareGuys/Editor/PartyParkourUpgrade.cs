using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;
namespace SoftwareGuys.Editor
{
    public static class PartyParkourUpgrade
    {
        const string AssetsRoot="Assets/SoftwareGuys/Generated/";
        const string Store=AssetsRoot+"PartyParkour/";
        static Material aqua,purple,cream,gold,coral,navy,grass,stone,white,glow;
        static Material Mat(string name,Color c,bool emission=false)
        {
            string path=Store+"MAT_Party_"+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){m=new Material(Shader.Find("Standard")){name="MAT_Party_"+name};AssetDatabase.CreateAsset(m,path);}
            m.color=c;m.SetFloat("_Glossiness",.24f);if(emission){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",c*.8f);}return m;
        }
        static Transform Group(Transform p,string name,Vector3 v){var g=new GameObject(name);g.transform.SetParent(p,false);g.transform.localPosition=v;return g.transform;}
        static GameObject Part(Transform p,string n,Vector3 v,Vector3 s,Material m)=>SoftwaritoModel.Part(p,n,v,s,m);
        static GameObject Ball(Transform p,string n,Vector3 v,Vector3 s,Material m)=>HazardGeometry.Piece(p,n,HazardGeometry.Sphere,v,s,m);
        static GameObject Deck(Transform p,string n,Vector3 pos,Vector3 size,Material m)
        {var g=Part(p,n,pos,size,m);g.AddComponent<BoxCollider>();return g;}
        static void Label(Transform p,string text,Vector3 position,float size=1)
        {
            var g=Group(p,"Sign_"+text,position);var label=g.gameObject.AddComponent<TextMeshPro>();label.text=text;label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");label.fontSize=size*3;label.alignment=TextAlignmentOptions.Center;label.color=Color.white;label.fontStyle=FontStyles.Bold;label.GetComponent<RectTransform>().sizeDelta=new Vector2(12,2);label.enableWordWrapping=false;
        }
        static void Arrow(Transform p,Vector3 v,Material m){HazardGeometry.Piece(p,"Follow_Arrow",HazardGeometry.Arrow,v,Vector3.one*1.6f,m);}
        static void Flag(Transform p,Vector3 position,string text,Material material)
        {
            for(int side=-1;side<=1;side+=2)
            {
                var post=position+new Vector3(side*5.7f,0,0);Part(p,"Flag_Pole",post+Vector3.up*2.3f,new Vector3(.16f,4.6f,.16f),white);
                Part(p,"Flag",post+new Vector3(-side*.7f,3.9f,0),new Vector3(1.4f,.85f,.08f),material);Ball(p,"Flag_Top",post+Vector3.up*4.8f,Vector3.one*.3f,gold);
            }
            // High, thin sign: no giant ring in the camera and no physical overhead collider.
            Part(p,"Banner",position+Vector3.up*5,new Vector3(11,.85f,.16f),navy);Label(p,text,position+new Vector3(0,5,-.13f),.85f);
        }
        static void Shark(Transform p,Vector3 position,int side,int index)
        {
            var root=Group(p,"Flying_Shark_"+index,position);var b=root.gameObject.AddComponent<Rigidbody>();b.isKinematic=true;b.useGravity=false;
            var swim=root.gameObject.AddComponent<SharkPatrol>();swim.side=side;swim.phase=index*1.7f;swim.speed=.55f+index%3*.08f;
            Ball(root,"Shark_Body",Vector3.zero,new Vector3(1.5f,1.25f,3.1f),aqua);Ball(root,"Shark_Belly",new Vector3(0,-.3f,.2f),new Vector3(1.3f,.75f,2.6f),cream);
            var tail=Group(root,"Tail",new Vector3(0,0,-1.45f));swim.tail=tail;Part(tail,"Tail_Fin",new Vector3(0,0,-.3f),new Vector3(.16f,1.5f,.9f),aqua);
            var fin=HazardGeometry.Piece(root,"Dorsal_Fin",HazardGeometry.Spike,new Vector3(0,.45f,-.25f),new Vector3(.35f,1.1f,1.4f),aqua);
            for(int sideEye=-1;sideEye<=1;sideEye+=2)
            {Ball(root,"Eye_White",new Vector3(sideEye*.61f,.25f,.8f),Vector3.one*.4f,white);Ball(root,"Eye_Pupil",new Vector3(sideEye*.77f,.25f,.9f),Vector3.one*.18f,navy);}
            Part(root,"Smile",new Vector3(0,-.14f,1.47f),new Vector3(.8f,.18f,.06f),navy);
            for(int i=-1;i<=1;i++){var tooth=HazardGeometry.Piece(root,"Tiny_Tooth",HazardGeometry.Spike,new Vector3(i*.2f,-.1f,1.51f),new Vector3(.15f,.16f,.13f),white);tooth.transform.localRotation=Quaternion.Euler(180,0,0);}
            var c=root.gameObject.AddComponent<SphereCollider>();c.isTrigger=true;c.radius=1.65f;var impact=root.gameObject.AddComponent<ImpactHazard>();impact.launchForce=32;impact.lift=17;impact.knockdownSeconds=1.5f;
        }
        static void Decorate(Transform p,bool night)
        {
            for(int i=0;i<36;i++)
            {
                float side=i%2==0?-1:1;Vector3 v=new Vector3(side*(18+i%3*5),-2,i*13-10);
                HazardGeometry.Piece(p,"Floating_Rock",HazardGeometry.Island,v,new Vector3(9,7,8),stone);
                Part(p,"Island_Top",v+Vector3.up*.3f,new Vector3(10,.8f,8.5f),night?purple:grass);
                if(!night)
                {
                    Part(p,"Tree_Trunk",v+Vector3.up*1.9f,new Vector3(.45f,3,.45f),stone);
                    for(int j=0;j<3;j++)Ball(p,"Tree_Leaves",v+new Vector3((j-1)*.65f,3.3f+(j==1?.45f:0),0),new Vector3(2.3f,2.1f,2.2f),grass);
                    if(i%2==0)for(int j=0;j<4;j++)Ball(p,"Fluffy_Cloud",v+new Vector3(j*1.8f-2,12+(j==1?1:0),3),new Vector3(4.8f,2.8f,3.8f),white);
                }
                else
                {
                    var ring=HazardGeometry.Piece(p,"Moon_Orbit",HazardGeometry.Ring,v+Vector3.up*6,Vector3.one*5,glow);ring.transform.localRotation=Quaternion.Euler(0,0,i*13);
                    Part(p,"Orbit_Pole",v+Vector3.up*3,new Vector3(.2f,6,.2f),white);
                    if(i%3==0){var lamp=Group(p,"Soft_Lantern",v+Vector3.up*5).gameObject.AddComponent<Light>();lamp.color=new Color(.4f,.8f,1);lamp.range=15;lamp.intensity=2;lamp.shadows=LightShadows.None;}
                }
            }
            for(int i=0;i<12;i++)Shark(p,new Vector3((i%2==0?-1:1)*8,-3.2f,28+i*34),i%2==0?-1:1,i);
        }
        static void MakeLevel(int level)
        {
            string path=AssetsRoot+"Prefabs/PF_Level0"+(level+1)+".prefab";
            var old=AssetDatabase.LoadAssetAtPath<GameObject>(path);if(old!=null&&old.transform.Find("PartyParkour_V1")!=null)
            {
                var editable=PrefabUtility.LoadPrefabContents(path);bool changed=false;
                foreach(var label in editable.GetComponentsInChildren<TextMeshPro>(true))if(label.fontSize<1.1f){label.fontSize*=3;changed=true;}
                if(changed)PrefabUtility.SaveAsPrefabAsset(editable,path);PrefabUtility.UnloadPrefabContents(editable);return;
            }
            bool night=level==1;var root=new GameObject(GameRules.LevelNames[level]);var world=Group(root.transform,"PartyParkour_V1",Vector3.zero);
            try
            {
                // Kept as an identifiable group for existing project tooling; contains separated traps only.
                var hazards=Group(world,"V2_ArtAndHazards",Vector3.zero);
                var mood=world.gameObject.AddComponent<LevelMood>();mood.night=night;
                string skyPath=Store+"Sky_"+level+".mat";var sky=AssetDatabase.LoadAssetAtPath<Material>(skyPath);if(sky==null){sky=new Material(Shader.Find("SoftwareGuys/GradientSky"));AssetDatabase.CreateAsset(sky,skyPath);}sky.SetColor("_Top",night?new Color(.035f,.055f,.2f):new Color(.1f,.48f,.9f));sky.SetColor("_Horizon",night?new Color(.24f,.29f,.5f):new Color(.7f,.88f,1));sky.SetFloat("_Stars",night?1:0);mood.skybox=sky;
                Trigger(world,"CloudFallZone",new Vector3(0,-5.5f,230),new Vector3(240,1,560),TriggerKind.Death);
                Deck(world,"StartArea",new Vector3(0,-.5f,4),new Vector3(14,1,18),purple);Flag(world,new Vector3(0,0,1),"NOVATO · ¡TÚ PUEDES!",gold);
                string[] titles={"Saltos suaves","Mazas traviesas","Salta la barra","Camino serpiente","Pinchos sorpresa","Islas bailarinas","Puertas veloces","Sube y baja","Gran desafío","Carrera final"};
                for(int s=0;s<10;s++)
                {
                    float z=14+s*42;float x=Mathf.Sin(s*.7f)*2.5f;var section=Group(world,"Section_"+s,Vector3.zero);
                    Deck(section,"Entry_"+s,new Vector3(x,-.5f,z+2),new Vector3(12,1,4),purple);
                    int type=night?new[]{0,4,1,3,5,2,6,7,8,9}[s]:s;
                    bool gaps=type==0||type==3||type==5;
                    if(!gaps)Deck(section,"Track_"+s,new Vector3(x,-.5f,z+20),new Vector3(10,1,34),night?cream:aqua);
                    if(type==0)
                    {
                        for(int j=0;j<7;j++)Deck(section,"Jump_Stone_"+j,new Vector3(x+(j%2==0?-1:1)*.7f,-.45f,z+6+j*4.6f),new Vector3(6,.9f,3.4f),j%2==0?aqua:coral);
                    }
                    if(type==1){DangerMapUpgrade.Mace(hazards,new Vector3(x,0,z+13),s);DangerMapUpgrade.Mace(hazards,new Vector3(x,0,z+29),s+2);}
                    if(type==2){DangerMapUpgrade.Sweeper(hazards,new Vector3(x,.65f,z+12),s);DangerMapUpgrade.Sweeper(hazards,new Vector3(x,.65f,z+28),s+1.6f);}
                    if(type==3)
                    {
                        for(int j=0;j<8;j++){float bx=x+Mathf.Sin(j*.9f)*1.6f;Deck(section,"Balance_Path_"+j,new Vector3(bx,-.25f,z+5+j*4.3f),new Vector3(3.4f,.5f,5),j%2==0?gold:coral);Arrow(section,new Vector3(bx,.02f,z+5+j*4.3f),white);}
                    }
                    if(type==4)
                    {for(int j=0;j<3;j++)DangerMapUpgrade.Pad(hazards,new Vector3(x+(j%2==0?-2:2),.06f,z+10+j*10),s+j*1.7f);}
                    if(type==5)
                    {
                        for(int j=0;j<7;j++){var tile=Deck(section,"Sway_Platform_"+j,new Vector3(x,-.4f,z+6+j*4.6f),new Vector3(6,.8f,3.5f),j%2==0?aqua:purple);var b=tile.AddComponent<Rigidbody>();b.isKinematic=true;var moving=tile.AddComponent<NetworkObstacleController>();moving.kind=ObstacleKind.Moving;moving.axis=Vector3.right;moving.distance=.8f;moving.speed=.65f;moving.offset=j*.6f;}
                    }
                    if(type==6){for(int j=0;j<3;j++)DangerMapUpgrade.Piston(hazards,new Vector3(x,0,z+9+j*10),j%2==0?1:-1,s+j*2);}
                    if(type==7)
                    {
                        for(int j=0;j<8;j++){float height=(j<4?j+1:8-j)*.3f;Deck(section,"Ninja_Steps_"+j,new Vector3(x,height*.5f,z+6+j*4),new Vector3(7,height,3.5f),j%2==0?coral:gold);}
                    }
                    if(type==8){DangerMapUpgrade.Mace(hazards,new Vector3(x,0,z+10),s);DangerMapUpgrade.Pad(hazards,new Vector3(x-2,.06f,z+21),s);DangerMapUpgrade.Sweeper(hazards,new Vector3(x,.65f,z+31),s);}
                    if(type==9){DangerMapUpgrade.Pad(hazards,new Vector3(x+2,.06f,z+9),s);DangerMapUpgrade.Pad(hazards,new Vector3(x-2,.06f,z+20),s+2);DangerMapUpgrade.Sweeper(hazards,new Vector3(x,.65f,z+31),s);}
                    if(!gaps)
                    {
                        for(int side=-1;side<=1;side+=2)Part(section,"Bright_Path_Edge",new Vector3(x+side*4.85f,.025f,z+20),new Vector3(.13f,.07f,33),night?glow:gold);
                        for(int j=0;j<4;j++)Arrow(section,new Vector3(x,.03f,z+5+j*9),night?navy:white);
                    }
                    Label(section,GameRules.Rank(s)+" / "+titles[type],new Vector3(x-7,2.4f,z+5),.72f);
                    // Clear landing zone: no hazard intersects the saved respawn or camera.
                    Vector3 cp=new Vector3(x,0,z+39);Deck(section,"CheckpointLanding_"+s,cp-Vector3.up*.5f,new Vector3(13,1,6),purple);
                    var trigger=Trigger(world,"Checkpoint_"+s,cp+Vector3.up,new Vector3(13,4,1.6f),TriggerKind.Checkpoint);trigger.checkpointIndex=s;
                    Flag(section,cp,GameRules.Rank(s)+" · BANDERA "+(s+1),night?glow:gold);
                    if(s<9){float nx=Mathf.Sin((s+1)*.7f)*2.5f;Deck(section,"Connector_"+s,new Vector3((x+nx)*.5f,-.5f,z+42),new Vector3(13+Mathf.Abs(nx-x),1,4),purple);}
                }
                float finishX=Mathf.Sin(9*.7f)*2.5f;Vector3 finish=new Vector3(finishX,0,14+9*42+49);
                Deck(world,"FinishArea",finish-Vector3.up*.5f,new Vector3(15,1,18),gold);Flag(world,finish,"SENIOR · ¡LO LOGRASTE!",coral);
                Trigger(world,"FinishLine_Trigger",finish+Vector3.up,new Vector3(14,4,1),TriggerKind.Finish);
                for(int x=-6;x<=6;x++)for(int z=0;z<3;z++)Part(world,"Finish_Checker",finish+new Vector3(x,.025f,z-1),new Vector3(.94f,.04f,.94f),(x+z)%2==0?white:navy);
                Decorate(world,night);Save(root);PrefabUtility.SaveAsPrefabAsset(root,path);
                Debug.Log("[PartyParkour] "+GameRules.LevelNames[level]+" rebuilt: length=441m; hazards="+root.GetComponentsInChildren<ImpactHazard>(true).Length);
            }
            finally{Object.DestroyImmediate(root);}
        }
        static CourseTrigger Trigger(Transform p,string n,Vector3 pos,Vector3 size,TriggerKind kind)
        {var g=Group(p,n,pos).gameObject;var c=g.AddComponent<BoxCollider>();c.size=size;c.isTrigger=true;var t=g.AddComponent<CourseTrigger>();t.kind=kind;return t;}
        static void Save(GameObject root)
        {
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true)){var mesh=f.sharedMesh;if(mesh==null||AssetDatabase.Contains(mesh))continue;string path=Store+mesh.name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(old==null){AssetDatabase.CreateAsset(mesh,path);old=mesh;}f.sharedMesh=old;}
            foreach(var r in root.GetComponentsInChildren<Renderer>(true)){var a=r.sharedMaterials;for(int i=0;i<a.Length;i++){var m=a[i];if(m==null||AssetDatabase.Contains(m))continue;string path=Store+m.name+".mat";var old=AssetDatabase.LoadAssetAtPath<Material>(path);if(old==null){AssetDatabase.CreateAsset(m,path);old=m;}a[i]=old;}r.sharedMaterials=a;}
        }
        static void UpgradeActors()
        {
            string paintPath=Store+"MAT_PlayerPaint.mat";var paint=AssetDatabase.LoadAssetAtPath<Material>(paintPath);if(paint==null){paint=new Material(Shader.Find("SoftwareGuys/PartyOutfit")){name="MAT_PlayerPaint"};paint.color=GameRules.CharacterColors[0];AssetDatabase.CreateAsset(paint,paintPath);}
            foreach(string guid in AssetDatabase.FindAssets("t:Prefab",new[]{AssetsRoot+"Prefabs"}).OrderBy(g=>AssetDatabase.GUIDToAssetPath(g).Contains("_Preview")?0:1))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);if(!Path.GetFileName(path).Contains("Softwarito"))continue;
                var root=PrefabUtility.LoadPrefabContents(path);
                try{
                    PartyCosmetics.Ensure(root.transform);
                    // A variant may have gained cosmetics before its base preview did. Remove only its duplicate added overrides.
                    foreach(string groupPath in new[]{"AccessorySockets","Clothing"})
                    {
                        var parent=root.transform.Find(groupPath);if(parent==null)continue;
                        foreach(string name in new[]{"PartyHats","Sport","Hero","Ninja","Rainbow"})
                        {
                            var copies=parent.Cast<Transform>().Where(t=>t.name==name).ToArray();
                            if(copies.Length>1)foreach(var copy in copies.Where(t=>PrefabUtility.IsAddedGameObjectOverride(t.gameObject)))Object.DestroyImmediate(copy.gameObject);
                        }
                    }
                    foreach(var r in root.GetComponentsInChildren<MeshRenderer>(true)){var m=r.sharedMaterial;if(m!=null&&(m.name.Contains("Nova_Cyan")||m.name is "MAT_NOVA" or "MAT_PIXEL" or "MAT_BYTE" or "MAT_ECHO"))r.sharedMaterial=paint;}Save(root);PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}
            }
        }
        [MenuItem("Software Guys/Upgrade Party Parkour")]
        public static void Upgrade()
        {
            Directory.CreateDirectory(Store);AssetDatabase.Refresh();
            aqua=Mat("Aqua",new Color(.08f,.69f,.84f));purple=Mat("Purple",new Color(.43f,.3f,.78f));cream=Mat("Cream",new Color(.66f,.84f,.97f));gold=Mat("Gold",new Color(1,.72f,.12f));coral=Mat("Coral",new Color(1,.28f,.47f));navy=Mat("Navy",new Color(.075f,.12f,.24f));grass=Mat("Grass",new Color(.38f,.75f,.22f));stone=Mat("Stone",new Color(.37f,.31f,.51f));white=Mat("White",new Color(.95f,.98f,1));glow=Mat("Glow",new Color(.08f,.94f,1),true);
            DangerMapUpgrade.PrepareMaterials();MakeLevel(0);MakeLevel(1);UpgradeActors();AssetDatabase.SaveAssets();
        }
    }
}

