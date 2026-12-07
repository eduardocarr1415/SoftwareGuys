using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;
namespace SoftwareGuys.Editor
{
    public static class DownloadedAssetsUpgrade
    {
        const string Models="Assets/ThirdParty/Kenney/platformer-kit/Models/";
        const string Folder="Assets/SoftwareGuys/Generated/PortalParty/";
        static Material atlas,cyan,pink;
        static Transform Group(Transform p,string n,Vector3 position)
        {var g=new GameObject(n);g.transform.SetParent(p,false);g.transform.localPosition=position;return g.transform;}
        static Material Material(string n,Color color,bool glow=false)
        {
            string p=Folder+n+".mat";var m=AssetDatabase.LoadAssetAtPath<Material>(p);if(m==null){m=new Material(Shader.Find("Standard")){name=n};AssetDatabase.CreateAsset(m,p);}
            m.color=color;m.SetFloat("_Glossiness",.28f);if(glow){m.EnableKeyword("_EMISSION");m.SetColor("_EmissionColor",color*.9f);}return m;
        }
        static GameObject Model(Transform p,string file,Vector3 position,float size,bool ground=true)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Models+file+".fbx");if(asset==null)throw new System.Exception("Missing downloaded model: "+file);
            var wrapper=Group(p,"Kenney_"+file,position);var model=Object.Instantiate(asset,wrapper,false);model.name=file;
            var renderers=model.GetComponentsInChildren<Renderer>(true);var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            float biggest=Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z);model.transform.localScale*=size/Mathf.Max(.001f,biggest);
            bounds=renderers[0].bounds;foreach(var r in renderers){bounds.Encapsulate(r.bounds);r.sharedMaterials=Enumerable.Repeat(atlas,r.sharedMaterials.Length).ToArray();}
            model.transform.position+=wrapper.position-bounds.center+(ground?Vector3.up*bounds.extents.y:Vector3.zero);
            foreach(var c in model.GetComponentsInChildren<Collider>(true))Object.DestroyImmediate(c);
            return wrapper.gameObject;
        }
        static void UpgradeLevel(int level)
        {
            string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+(level+1)+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                bool clearanceChanged=false;
                foreach(var t in root.GetComponentsInChildren<Transform>(true))
                {
                    bool startSign=t.name=="Flag_Pole"||t.name=="Flag"||t.name=="Flag_Top"||t.name=="Banner"||t.name.StartsWith("Sign_");
                    if(startSign&&t.position.z>.65f&&t.position.z<1.2f){t.position-=Vector3.forward*7;clearanceChanged=true;}
                }
                foreach(var portal in root.GetComponentsInChildren<CoursePortal>(true))
                {Object.DestroyImmediate(portal.gameObject);clearanceChanged=true;}
                var previous=root.transform.Find("PortalParty_V1");
                if(previous!=null&&previous.Find("Revision2")!=null){if(clearanceChanged)PrefabUtility.SaveAsPrefabAsset(root,path);return;}
                if(previous!=null)Object.DestroyImmediate(previous.gameObject);
                var group=Group(root.transform,"PortalParty_V1",Vector3.zero);Group(group,"Revision2",Vector3.zero);
                foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Tree_Trunk"||t.name=="Tree_Leaves"))t.gameObject.SetActive(false);
                // Replace dark overhead signs with bright rounded color panels.
                foreach(var r in root.GetComponentsInChildren<Renderer>(true).Where(r=>r.name=="Banner"))r.sharedMaterial=level==0?cyan:pink;
                foreach(var t in root.GetComponentsInChildren<TextMeshPro>(true).Where(t=>t.name.StartsWith("Sign_")&&t.transform.localPosition.y>4))t.color=new Color(.09f,.12f,.28f);
                foreach(var track in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Track_")&&t.GetComponent<Collider>()!=null).ToArray())
                {
                    Vector3 pos=track.position+new Vector3(0,1.35f,-14);
                    var saw=Group(group,"Downloaded_Saw_Trap",pos);var body=saw.gameObject.AddComponent<Rigidbody>();body.isKinematic=true;body.useGravity=false;
                    var motion=saw.gameObject.AddComponent<HazardMotion>();motion.kind=HazardMotionKind.Piston;motion.axis=Vector3.right;motion.travel=2;motion.speed=.6f;motion.phase=pos.z*.3f;
                    var art=Model(saw,"saw",Vector3.zero,1.7f,false);art.AddComponent<CoursePropMotion>().spin=true;
                    var collider=saw.gameObject.AddComponent<SphereCollider>();collider.isTrigger=true;collider.radius=.8f;
                    var impact=saw.gameObject.AddComponent<ImpactHazard>();impact.launchForce=32;impact.lift=14;impact.knockdownSeconds=1.5f;
                }
                int index=0;
                foreach(var island in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Island_Top").ToArray())
                {
                    Vector3 position=island.position+Vector3.up*.4f;
                    Model(group,level==0?"tree":"tree-pine",position,3.2f);
                    if(index%2==0){Model(group,"flowers",position+new Vector3(-2.2f,0,-1),1.1f);Model(group,"rocks",position+new Vector3(2.4f,0,1.3f),1.4f);}
                    index++;
                }
                foreach(var checkpoint in root.GetComponentsInChildren<CourseTrigger>(true).Where(t=>t.kind==TriggerKind.Checkpoint))
                {
                    Model(group,"flag",checkpoint.transform.position+new Vector3(5.3f,-1,0),3);
                    Model(group,"star",checkpoint.transform.position+new Vector3(-5.4f,1.8f,0),.75f,false).AddComponent<CoursePropMotion>();
                }
                foreach(var f in group.GetComponentsInChildren<MeshFilter>(true))
                {
                    if(f.sharedMesh==null||AssetDatabase.Contains(f.sharedMesh))continue;
                    string p=Folder+f.sharedMesh.name+".asset";var existing=AssetDatabase.LoadAssetAtPath<Mesh>(p);if(existing==null){AssetDatabase.CreateAsset(f.sharedMesh,p);existing=f.sharedMesh;}f.sharedMesh=existing;
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);Debug.Log("[AssetsUpgrade] Level "+level+": removed portals="+root.GetComponentsInChildren<CoursePortal>(true).Length+", downloaded saws="+root.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="Downloaded_Saw_Trap"));
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        [MenuItem("Software Guys/Upgrade Downloaded Assets")]
        public static void Upgrade()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{"Assets/SoftwareGuys/Resources/KenneyUI"}))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                if(importer.textureType==TextureImporterType.Sprite&&importer.spriteBorder.x>0)continue;
                importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.textureCompression=TextureImporterCompression.Uncompressed;
                importer.spritePixelsPerUnit=100;importer.spriteBorder=importer.assetPath.Contains("button_")?new Vector4(15,15,15,15):Vector4.zero;importer.SaveAndReimport();
            }
            atlas=Material("Kenney_Platformer_Atlas",Color.white);atlas.enableInstancing=true;atlas.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(Models+"Textures/colormap.png");
            cyan=Material("Portal_Cyan",new Color(.08f,.75f,.95f),true);pink=Material("Portal_Pink",new Color(.9f,.18f,.58f),true);
            UpgradeLevel(0);UpgradeLevel(1);AssetDatabase.SaveAssets();
        }
    }
}
