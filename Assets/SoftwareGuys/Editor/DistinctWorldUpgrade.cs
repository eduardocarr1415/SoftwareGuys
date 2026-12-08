using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;
namespace SoftwareGuys.Editor
{
    public static partial class DistinctWorldUpgrade
    {
        const string Store="Assets/SoftwareGuys/Generated/DistinctWorlds/";
        static Material floor,edge,pink,dark,white,spike,gold;
        static Mesh cube;
        static Material Mat(string name,Color color,bool glow=false)
        {
            string path=Store+name+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){m=new Material(Shader.Find("Standard")){name=name};AssetDatabase.CreateAsset(m,path);}
            m.color=color;m.SetFloat("_Glossiness",.32f);m.enableInstancing=true;
            if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.7f);}return m;
        }
        static Transform Group(Transform p,string name,Vector3 pos)
        {var g=new GameObject(name);g.transform.SetParent(p,false);g.transform.localPosition=pos;return g.transform;}
        static Mesh Cube()
        {
            if(cube!=null)return cube;
            var g=GameObject.CreatePrimitive(PrimitiveType.Cube);cube=Object.Instantiate(g.GetComponent<MeshFilter>().sharedMesh);cube.name="MDL_Night_Square";Object.DestroyImmediate(g);return cube;
        }
        static GameObject Box(Transform p,string name,Vector3 pos,Vector3 size,Material mat,bool solid=false)
        {var g=HazardGeometry.Piece(p,name,Cube(),pos,size,mat);if(solid)g.AddComponent<BoxCollider>().size=Vector3.one;return g;}
        static GameObject Deck(Transform p,string name,Vector3 pos,Vector3 size)
        {
            var g=Group(p,name,pos).gameObject;g.AddComponent<BoxCollider>().size=size;
            Box(g.transform,"Metal_Base",Vector3.zero,size,floor);
            Box(g.transform,"Neon_Trim",Vector3.up*(size.y*.5f-.02f),new Vector3(size.x,.05f,size.z),edge);
            Box(g.transform,"Deck_Surface",Vector3.up*(size.y*.5f-.018f),new Vector3(size.x-.18f,.05f,size.z-.18f),dark);
            HazardGeometry.Piece(g.transform,"Night_Direction",HazardGeometry.Arrow,Vector3.up*(size.y*.5f+.014f),Vector3.one*.85f,white);
            return g;
        }
        static void Label(Transform p,string text,Vector3 pos,float size=3)
        {var t=Group(p,"Sign_"+text,pos).gameObject.AddComponent<TextMeshPro>();t.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");t.text=text;t.fontSize=size;t.color=Color.white;t.alignment=TextAlignmentOptions.Center;t.fontStyle=FontStyles.Bold;t.textWrappingMode=TextWrappingModes.NoWrap;t.GetComponent<RectTransform>().sizeDelta=new Vector2(16,2);}
        static Transform Trigger(Transform p,string name,Vector3 pos,Vector3 size,TriggerKind kind,int checkpoint=0)
        {var g=Group(p,name,pos);var c=g.gameObject.AddComponent<BoxCollider>();c.size=size;c.isTrigger=true;var t=g.gameObject.AddComponent<CourseTrigger>();t.kind=kind;t.checkpointIndex=checkpoint;return g;}
        static void Body(Transform p){var b=p.gameObject.AddComponent<Rigidbody>();b.isKinematic=true;b.useGravity=false;}
        static ImpactHazard Impact(Transform p,Vector3 size,float force=35)
        {var c=p.gameObject.AddComponent<BoxCollider>();c.isTrigger=true;c.size=size;var h=p.gameObject.AddComponent<ImpactHazard>();h.launchForce=force;h.lift=14;h.knockdownSeconds=1.6f;return h;}
        static void Spike(Transform p,Vector3 pos,Vector3 direction,float height=.8f)
        {var g=HazardGeometry.Piece(p,"Night_Spike",HazardGeometry.Spike,pos,new Vector3(.45f,height,.45f),spike);g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,direction);}
        static void SideGate(Transform p,Vector3 pos,int side,float phase)
        {
            var root=Group(p,"Night_Spike_Gate",pos+new Vector3(side*5,.9f,0));Body(root);
            var m=root.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Piston;m.axis=Vector3.left*side;m.travel=3.6f;m.speed=.8f;m.phase=phase;
            Box(root,"Spiked_Door",Vector3.zero,new Vector3(.4f,1.6f,2.6f),pink);
            for(int y=0;y<2;y++)for(int z=-1;z<=1;z++)Spike(root,new Vector3(-side*.2f,y*.7f-.35f,z*.8f),Vector3.left*side,.9f);
            var h=Impact(root,new Vector3(1.6f,1.9f,2.8f),38);h.direction=HazardDirection.Fixed;h.fixedDirection=Vector3.left*side;
        }
        static void Press(Transform p,Vector3 pos,float phase)
        {
            var root=Group(p,"Night_Ceiling_Press",pos+Vector3.up*4.4f);Body(root);
            var m=root.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Piston;m.axis=Vector3.down;m.travel=3.2f;m.speed=.65f;m.phase=phase;
            Box(root,"Press_Plate",Vector3.zero,new Vector3(3,.4f,2.6f),pink);
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)Spike(root,new Vector3(x*.85f,-.15f,z*.75f),Vector3.down,.85f);
            Impact(root,new Vector3(3,1.5f,2.7f),40);
            Box(p,"Press_Rail",pos+new Vector3(-5,3,0),new Vector3(.22f,6,.25f),edge);
            Box(p,"Press_Rail",pos+new Vector3(5,3,0),new Vector3(.22f,6,.25f),edge);
            Box(p,"Press_Crossbar",pos+Vector3.up*6,new Vector3(10,.25f,.3f),edge);
        }
        static void Drum(Transform p,Vector3 pos,float phase)
        {
            var root=Group(p,"Night_Spike_Drum",pos+Vector3.up*.7f);Body(root);
            var m=root.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Sweeper;m.axis=Vector3.right;m.speed=1.1f;m.phase=phase;
            HazardGeometry.Piece(root,"Electric_Roller",HazardGeometry.Sphere,Vector3.zero,new Vector3(6,.7f,.7f),edge);
            for(int x=-2;x<=2;x++)for(int j=0;j<6;j++){float a=j*Mathf.PI/3;var d=new Vector3(0,Mathf.Cos(a),Mathf.Sin(a));Spike(root,Vector3.right*x+d*.3f,d,.55f);}
            Impact(root,new Vector3(6,1.6f,1.6f),36);
        }
        static void Laser(Transform p,Vector3 pos,float phase)
        {
            var root=Group(p,"Night_Laser_Gate",pos+Vector3.up*.95f);Body(root);
            var beam=Box(root,"Pulse_Beam",Vector3.zero,new Vector3(7,.26f,.28f),pink);
            for(int side=-1;side<=1;side+=2)Box(root,"Laser_Post",new Vector3(side*3.7f,.45f,0),new Vector3(.28f,2.8f,.35f),edge);
            var lamp=Box(root,"Laser_Warning",new Vector3(-3.7f,2,0),Vector3.one*.4f,gold);
            Impact(root,new Vector3(7,.45f,.45f),34);
            var timer=root.gameObject.AddComponent<NightLaserGate>();timer.beam=beam.transform;timer.zone=root.GetComponent<Collider>();timer.lamp=lamp.GetComponent<Renderer>();timer.offset=phase;
        }
        static void SaveMeshes(GameObject root)
        {
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))
            {if(f.sharedMesh==null||AssetDatabase.Contains(f.sharedMesh))continue;string path=Store+f.sharedMesh.name+".asset";var m=AssetDatabase.LoadAssetAtPath<Mesh>(path);if(m==null){m=Object.Instantiate(f.sharedMesh);m.name=f.sharedMesh.name;m.hideFlags=HideFlags.None;AssetDatabase.CreateAsset(m,path);}f.sharedMesh=m;}
            foreach(var r in root.GetComponentsInChildren<Renderer>(true))
            {var mats=r.sharedMaterials;for(int i=0;i<mats.Length;i++){var m=mats[i];if(m==null||AssetDatabase.Contains(m))continue;string path=Store+m.name+".mat";var stored=AssetDatabase.LoadAssetAtPath<Material>(path);if(stored==null){stored=Object.Instantiate(m);stored.name=m.name;stored.hideFlags=HideFlags.None;AssetDatabase.CreateAsset(stored,path);}mats[i]=stored;}r.sharedMaterials=mats;}
        }
        static void UpgradeDay()
        {
            string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level01.prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                if(root.transform.Find("Day_Spike_Islands_V1")!=null)return;
                foreach(var h in root.GetComponentsInChildren<ImpactHazard>(true).Where(h=>h.name=="Spiked_Sweeper"||h.name=="Side_Spike_Piston"||h.name=="Downloaded_Saw_Trap").ToArray())Object.DestroyImmediate(h.gameObject);
                var group=Group(root.transform,"Day_Spike_Islands_V1",Vector3.zero);DangerMapUpgrade.PrepareMaterials();int n=0;
                foreach(var pad in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Parkour_Pad_")).OrderBy(t=>t.position.z))
                {
                    int index=int.Parse(pad.name.Split('_').Last());if(index%2!=0)continue;
                    DangerMapUpgrade.Pad(group,pad.position+new Vector3(n%2==0?-1.7f:1.7f,.56f,0),n*1.37f);n++;
                }
                foreach(var trap in group.GetComponentsInChildren<TimedSpikeTrap>()){trap.cycle=6.2f;trap.warning=1.3f;trap.active=1.3f;}
                SaveMeshes(root);PrefabUtility.SaveAsPrefabAsset(root,path);Debug.Log("[Worlds] Day: extra retractable spike traps="+n);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        static void ResizeActors()
        {
            foreach(string path in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/SoftwareGuys/Generated/Prefabs"}).Select(AssetDatabase.GUIDToAssetPath).Where(p=>p.Contains("Softwarito")))
            {var root=PrefabUtility.LoadPrefabContents(path);try{root.transform.localScale=Vector3.one*.85f;PrefabUtility.SaveAsPrefabAsset(root,path);}finally{PrefabUtility.UnloadPrefabContents(root);}}
        }
        public static void Upgrade()
        {
            Directory.CreateDirectory(Store);AssetDatabase.Refresh();
            floor=Mat("Night_Metal",new Color(.16f,.2f,.36f));edge=Mat("Night_Cyan",new Color(.05f,.8f,1),true);pink=Mat("Night_Magenta",new Color(.94f,.12f,.55f),true);
            dark=Mat("Night_Deck",new Color(.08f,.1f,.23f));white=Mat("Night_Pearl",new Color(.8f,.9f,1));spike=Mat("Night_Spike_Silver",new Color(.75f,.86f,1));gold=Mat("Night_Amber",new Color(1,.65f,.08f),true);
            UpgradeDay();UpgradeNight();ResizeActors();AssetDatabase.SaveAssets();
        }
    }
}
