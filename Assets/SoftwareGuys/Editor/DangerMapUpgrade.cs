using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

namespace SoftwareGuys.Editor
{
    public static class DangerMapUpgrade
    {
        const string Folder="Assets/SoftwareGuys/Generated/DangerUpdate/";
        static Material steel,gold,dark,cyan,green,white,rock;
        static Material Mat(string name,Color color,bool glow=false)
        {
            var m=new Material(Shader.Find("Standard")){name="MAT_Danger_"+name,color=color};m.SetFloat("_Glossiness",.36f);
            if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.55f);}return m;
        }
        static Transform Group(Transform parent,string name,Vector3 position)
        {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=position;return g.transform;}
        static GameObject Box(Transform parent,string name,Vector3 pos,Vector3 scale,Material mat)
        {var g=GameObject.CreatePrimitive(PrimitiveType.Cube);g.name=name;g.transform.SetParent(parent,false);g.transform.localPosition=pos;g.transform.localScale=scale;g.GetComponent<Renderer>().sharedMaterial=mat;Object.DestroyImmediate(g.GetComponent<Collider>());return g;}
        static GameObject Sphere(Transform p,string n,Vector3 v,Vector3 s,Material m)=>HazardGeometry.Piece(p,n,HazardGeometry.Sphere,v,s,m);
        static GameObject Spike(Transform p,Vector3 pos,Vector3 direction,float size)
        {var g=HazardGeometry.Piece(p,"Spike",HazardGeometry.Spike,pos,new Vector3(size*.55f,size,size*.55f),steel);g.transform.localRotation=Quaternion.FromToRotation(Vector3.up,direction);return g;}
        static void PhysicsRoot(Transform t){var b=t.gameObject.AddComponent<Rigidbody>();b.isKinematic=true;b.useGravity=false;}
        static ImpactHazard Impact(GameObject go,float force=32,float lift=14)
        {var h=go.AddComponent<ImpactHazard>();h.launchForce=force;h.lift=lift;h.knockdownSeconds=1.7f;return h;}
        public static void Pad(Transform parent,Vector3 position,float phase)
        {
            var root=Group(parent,"Retractable_Spikes",position);PhysicsRoot(root);
            var panel=Box(root,"Warning_Panel",Vector3.zero,new Vector3(3,.1f,3),dark);
            for(int j=0;j<6;j++)Box(root,"Warning_Stripe",new Vector3(-1.25f+j*.5f,.065f,-1.35f),new Vector3(.24f,.025f,.22f),gold);
            var spikes=Group(root,"Rising_Spikes",Vector3.up*.05f);
            for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)Spike(spikes,new Vector3(x*.85f,0,z*.85f),Vector3.up,.95f);
            var zone=root.gameObject.AddComponent<BoxCollider>();zone.isTrigger=true;zone.center=Vector3.up*.5f;zone.size=new Vector3(2.9f,1,2.9f);
            var timer=root.gameObject.AddComponent<TimedSpikeTrap>();timer.spikes=spikes;timer.warningPanel=panel.GetComponent<Renderer>();timer.dangerZone=zone;timer.phaseOffset=phase;
            var impact=Impact(root.gameObject,31,16);impact.timer=timer;
        }
        public static void Sweeper(Transform parent,Vector3 position,float phase)
        {
            var root=Group(parent,"Spiked_Sweeper",position);PhysicsRoot(root);
            var motion=root.gameObject.AddComponent<HazardMotion>();motion.kind=HazardMotionKind.Sweeper;motion.axis=Vector3.up;motion.speed=.9f;motion.phase=phase;
            Box(root,"Arm",Vector3.zero,new Vector3(7.4f,.32f,.38f),gold);
            Sphere(root,"Hub",Vector3.zero,Vector3.one*.8f,cyan);
            for(int x=-3;x<=3;x++)if(x!=0){Spike(root,new Vector3(x,.12f,0),Vector3.up,.48f);Spike(root,new Vector3(x,0,.18f),Vector3.forward,.55f);Spike(root,new Vector3(x,0,-.18f),Vector3.back,.55f);}
            var zone=root.gameObject.AddComponent<BoxCollider>();zone.size=new Vector3(7.7f,.7f,1.25f);zone.isTrigger=true;Impact(root.gameObject).direction=HazardDirection.Tangential;
        }
        public static void Mace(Transform parent,Vector3 position,float phase)
        {
            var root=Group(parent,"Pendulum_Spiked_Mace",position+Vector3.up*5.6f);PhysicsRoot(root);
            var motion=root.gameObject.AddComponent<HazardMotion>();motion.kind=HazardMotionKind.Pendulum;motion.axis=Vector3.forward;motion.phase=phase;motion.speed=1.15f;
            Box(root,"Shaft",new Vector3(0,-2,0),new Vector3(.17f,4,.17f),steel);
            var head=Sphere(root,"Mace_Head",new Vector3(0,-4.15f,0),Vector3.one*1.65f,dark);
            // Spikes belong to the pivot (not the scaled sphere), keeping physical and visual sizes equal.
            for(int i=0;i<10;i++){float a=i*Mathf.PI/5;var d=new Vector3(Mathf.Cos(a),Mathf.Sin(a),0);Spike(root,new Vector3(0,-4.15f,0)+d*.78f,d,.65f);}
            Spike(root,new Vector3(0,-4.15f,.78f),Vector3.forward,.65f);Spike(root,new Vector3(0,-4.15f,-.78f),Vector3.back,.65f);
            var zone=Group(root,"Impact_Head",new Vector3(0,-4.15f,0));var collider=zone.gameObject.AddComponent<SphereCollider>();collider.radius=1.38f;collider.isTrigger=true;
            var impact=Impact(zone.gameObject,42,18);impact.impactOrigin=zone;
            Box(parent,"Mace_Support",position+new Vector3(0,5.7f,0),new Vector3(12,.3f,.4f),gold);
        }
        public static void Piston(Transform parent,Vector3 position,int side,float phase)
        {
            var root=Group(parent,"Side_Spike_Piston",position+Vector3.right*side*5.7f+Vector3.up*.8f);PhysicsRoot(root);
            var motion=root.gameObject.AddComponent<HazardMotion>();motion.kind=HazardMotionKind.Piston;motion.axis=Vector3.left*side;motion.travel=4;motion.phase=phase;motion.speed=.8f;
            Box(root,"Piston_Face",Vector3.zero,new Vector3(.3f,1.3f,2),gold);
            for(int j=-1;j<=1;j++)Spike(root,new Vector3(-side*.15f,0,j*.65f),Vector3.left*side,.8f);
            var c=root.gameObject.AddComponent<BoxCollider>();c.size=new Vector3(1.5f,1.5f,2.2f);c.isTrigger=true;var h=Impact(root.gameObject,36,14);h.direction=HazardDirection.Fixed;h.fixedDirection=Vector3.left*side;
        }
        public static void PrepareMaterials(){steel=Mat("Silver",new Color(.78f,.87f,.94f));gold=Mat("Amber",new Color(1,.65f,.08f));dark=Mat("Graphite",new Color(.08f,.13f,.21f));cyan=Mat("Cyan",new Color(.05f,.85f,1),true);green=Mat("Leaf",new Color(.25f,.68f,.28f));white=Mat("Cloud",new Color(.94f,.98f,1));rock=Mat("Rock",new Color(.31f,.32f,.51f));}
        [MenuItem("Software Guys/Upgrade Traps And Maps")]
        public static void Upgrade()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            PrepareMaterials();
            for(int level=0;level<2;level++)
            {
                string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+(level+1)+".prefab";
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if(root.transform.Find("PartyParkour_V1")!=null)continue;
                    var previous=root.transform.Find("V2_ArtAndHazards");
                    if(previous!=null && previous.Find("Upgrade_Revision_3")!=null)continue;
                    if(previous!=null)Object.DestroyImmediate(previous.gameObject);
                    bool night=level==1;var art=Group(root.transform,"V2_ArtAndHazards",Vector3.zero);
                    Group(art,"Upgrade_Revision_3",Vector3.zero);
                    var mood=art.gameObject.AddComponent<LevelMood>();mood.night=night;
                    var sky=new Material(Shader.Find("SoftwareGuys/GradientSky")){name="MAT_Sky_"+level};sky.SetColor("_Top",night?new Color(.015f,.025f,.09f):new Color(.08f,.43f,.85f));sky.SetColor("_Horizon",night?new Color(.17f,.14f,.35f):new Color(.68f,.88f,1));sky.SetFloat("_Stars",night?1:0);sky=Persist(sky);mood.skybox=sky;
                    foreach(var t in root.GetComponentsInChildren<Transform>(true).ToArray())
                    {
                        if(t.name.StartsWith("Cloud_"))t.gameObject.SetActive(false);
                        if(t.name=="Water_Surface")
                        {var water=new Material(Shader.Find("SoftwareGuys/StylizedWater")){name="MAT_NewWater_"+level};water.SetColor("_Color",night?new Color(.025f,.12f,.24f):new Color(.04f,.52f,.72f));water=Persist(water);t.GetComponent<Renderer>().sharedMaterial=water;}
                        if(t.name.StartsWith("FloatingIsland_"))
                        {
                            var r=t.Find("Rock");if(r!=null){r.GetComponent<MeshFilter>().sharedMesh=HazardGeometry.Island;r.GetComponent<Renderer>().sharedMaterial=rock;r.localPosition=new Vector3(0,-.25f,0);}
                            var crown=t.Find("Crown");if(crown!=null){crown.gameObject.SetActive(false);for(int k=0;k<3;k++)Sphere(art,"Round_Treetop",crown.position+new Vector3((k-1)*.6f,k==1?.4f:0,0),new Vector3(2.2f,1.8f,2),night?cyan:green);}
                        }
                    }
                    for(int s=0;s<10;s++)
                    {
                        var track=root.transform.Find("Track_"+s);if(track==null)continue;
                        Vector3 center=track.localPosition+Vector3.up*.52f;float width=track.localScale.x;float front=center.z-10;
                        for(int side=-1;side<=1;side+=2)Box(art,"Track_Edge_Trim",center+new Vector3(side*(width*.5f-.15f),.025f,0),new Vector3(.12f,.06f,19.5f),night?cyan:gold);
                        for(int j=0;j<3;j++)HazardGeometry.Piece(art,"Direction_Arrow",HazardGeometry.Arrow,new Vector3(center.x,center.y+.015f,front+2+j*6),Vector3.one*1.2f,night?cyan:white);
                        if(width>=8)
                        {
                            Pad(art,new Vector3(center.x+2,center.y+.04f,front+18),s*1.3f);
                            if(s==1||s==7)Mace(art,new Vector3(center.x,center.y,front+13),s+.3f);
                            if(s==0||s==6)Piston(art,new Vector3(center.x,center.y,front+10),1,s+.5f);
                            if(s%3==0){Pad(art,new Vector3(center.x-2,center.y+.04f,front+5),s*.7f);Pad(art,new Vector3(center.x+2,center.y+.04f,front+12),s*.7f+2);}
                            else if(s%3==1){Sweeper(art,new Vector3(center.x,center.y+.65f,front+8),s);Pad(art,new Vector3(center.x-2,center.y+.04f,front+15),s);}
                            else {Mace(art,new Vector3(center.x,center.y,front+8),s);Piston(art,new Vector3(center.x,center.y,front+15),s%2==0?1:-1,s);}
                        }
                    }
                    foreach(var checkpoint in root.GetComponentsInChildren<CourseTrigger>(true).Where(t=>t.name.StartsWith("Checkpoint_")))
                    {
                        Vector3 p=checkpoint.transform.position;
                        HazardGeometry.Piece(art,"Checkpoint_Halo",HazardGeometry.Ring,p+Vector3.up*1.8f,new Vector3(4,4,4),cyan);
                        for(int side=-1;side<=1;side+=2){Box(art,"Checkpoint_Beacon",p+new Vector3(side*4,.7f,0),new Vector3(.18f,1.8f,.18f),cyan);}
                    }
                    for(int i=0;i<30;i++)
                    {
                        float side=i%2==0?-1:1;Vector3 p=new Vector3(side*(18+i%4*5),7+i%5*2,i*10-15);
                        if(!night)for(int j=0;j<4;j++)Sphere(art,"Cloud_Lobe",p+new Vector3(j*2,j==1?1:0,0),new Vector3(5,2.5f,3.5f),white);
                        else {var ring=HazardGeometry.Piece(art,"Neon_Orbit",HazardGeometry.Ring,p,new Vector3(7,7,7),i%2==0?cyan:gold);ring.transform.localRotation=Quaternion.Euler(0,15,25);Box(art,"Neon_Pylon",p-Vector3.up*4,new Vector3(.35f,8,.35f),dark);}
                    }
                    SaveGeometry(root);PrefabUtility.SaveAsPrefabAsset(root,path);
                    Debug.Log("[DangerUpgrade] Level "+level+": "+root.GetComponentsInChildren<ImpactHazard>(true).Length+" new impact traps.");
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();
        }
        static T Persist<T>(T asset) where T:Object
        {
            if(asset==null||AssetDatabase.Contains(asset))return asset;
            string path=Folder+asset.name+".asset";var existing=AssetDatabase.LoadAssetAtPath<Object>(path);
            if(existing==null){AssetDatabase.CreateAsset(asset,path);return asset;}return (T)existing;
        }
        static void SaveGeometry(GameObject root)
        {
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))
            {var m=f.sharedMesh;if(m==null||AssetDatabase.Contains(m))continue;string p=Folder+m.name+".asset";var old=AssetDatabase.LoadAssetAtPath<Mesh>(p);if(old==null){AssetDatabase.CreateAsset(m,p);old=m;}f.sharedMesh=old;}
            foreach(var r in root.GetComponentsInChildren<Renderer>(true))
            {var materials=r.sharedMaterials;for(int i=0;i<materials.Length;i++){var m=materials[i];if(m==null||AssetDatabase.Contains(m))continue;string p=Folder+m.name+".asset";var old=AssetDatabase.LoadAssetAtPath<Material>(p);if(old==null){AssetDatabase.CreateAsset(m,p);old=m;}materials[i]=old;}r.sharedMaterials=materials;}
        }
    }
}

