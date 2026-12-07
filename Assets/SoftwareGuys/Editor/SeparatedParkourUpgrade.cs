using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using TMPro;
namespace SoftwareGuys.Editor
{
    public static class SeparatedParkourUpgrade
    {
        const string Store="Assets/SoftwareGuys/Generated/SeparatedParkour/";
        const string Models="Assets/ThirdParty/Kenney/furniture-kit/Models/";
        static Material cyan,pink,purple,gold,white,dark;
        static Material Mat(string name,Color color,bool glow=false)
        {
            string path=Store+name+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(mat==null){mat=new Material(Shader.Find("Standard")){name=name};AssetDatabase.CreateAsset(mat,path);}
            mat.color=color;mat.SetFloat("_Glossiness",.3f);if(glow){mat.EnableKeyword("_EMISSION");mat.SetColor("_EmissionColor",color*.5f);}return mat;
        }
        static Transform Group(Transform parent,string name,Vector3 position)
        {var g=new GameObject(name);g.transform.SetParent(parent,false);g.transform.localPosition=position;return g.transform;}
        static GameObject Pad(Transform parent,string name,Vector3 position,Vector3 size,Material material)
        {var pad=SoftwaritoModel.Part(parent,name,position,size,material);pad.AddComponent<BoxCollider>();return pad;}
        static void Label(Transform parent,string name,string text,Vector3 pos,float fontSize,Color color)
        {
            var g=Group(parent,name,pos);var label=g.gameObject.AddComponent<TextMeshPro>();label.text=text;
            label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
            label.fontSize=fontSize;label.alignment=TextAlignmentOptions.Center;label.fontStyle=FontStyles.Bold;label.color=color;
            label.GetComponent<RectTransform>().sizeDelta=new Vector2(12,2);label.enableWordWrapping=false;
        }
        static void Imported(Transform parent,string name,Vector3 position,float size)
        {
            var asset=AssetDatabase.LoadAssetAtPath<GameObject>(Models+name+".fbx");if(asset==null)throw new System.Exception("Missing downloaded computer: "+name);
            var holder=Group(parent,"Kenney_"+name,position);var model=Object.Instantiate(asset,holder,false);model.transform.localRotation=Quaternion.Euler(0,180,0);
            var renderers=model.GetComponentsInChildren<Renderer>();var bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);
            model.transform.localScale*=size/Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z);
            bounds=renderers[0].bounds;foreach(var r in renderers)bounds.Encapsulate(r.bounds);model.transform.position+=holder.position-bounds.center;
            foreach(var r in renderers)r.sharedMaterials=r.sharedMaterials.Select(m=>m!=null&&m.name.Contains("Dark")?dark:gold).ToArray();
            foreach(var c in model.GetComponentsInChildren<Collider>())Object.DestroyImmediate(c);
        }
        static void UpgradeLevel(int level)
        {
            string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+(level+1)+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                if(root.transform.Find("SeparatedParkour_V1")!=null)return;
                var group=Group(root.transform,"SeparatedParkour_V1",Vector3.zero);
                foreach(var death in root.GetComponentsInChildren<CourseTrigger>(true).Where(t=>t.kind==TriggerKind.Death)){var box=death.GetComponent<BoxCollider>();var size=box.size;size.z=700;box.size=size;}
                foreach(var track in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Track_")&&t.GetComponent<Collider>()!=null).ToArray())
                {
                    int section=int.Parse(track.name.Substring(6));Vector3 center=track.position;float z=center.z-20;
                    foreach(var t in track.parent.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Bright_Path_Edge"||t.name=="Follow_Arrow"||t.name.StartsWith("Ninja_Steps_")).ToArray())Object.DestroyImmediate(t.gameObject);
                    float[] offsets={6,12,18,24,30,35};float[] depths={4.6f,4.4f,4.4f,4.4f,4.6f,3};
                    for(int i=0;i<offsets.Length;i++)
                    {
                        var pad=Pad(group,"Parkour_Pad_"+section+"_"+i,new Vector3(center.x,-.5f,z+offsets[i]),new Vector3(8,1,depths[i]),i%3==0?cyan:i%3==1?pink:purple);
                        HazardGeometry.Piece(group,"Pad_Arrow",HazardGeometry.Arrow,pad.transform.position+Vector3.up*.525f,Vector3.one*1.1f,white);
                    }
                    Object.DestroyImmediate(track.gameObject);
                }
                foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Balance_Path_")))
                {var scale=t.localScale;scale.z=3.2f;t.localScale=scale;}
                var finish=root.GetComponentsInChildren<CourseTrigger>(true).Single(t=>t.kind==TriggerKind.Finish);float oldZ=finish.transform.position.z;
                foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="FinishArea"||t.name=="Finish_Checker"||((t.name=="Flag_Pole"||t.name=="Flag"||t.name=="Flag_Top"||t.name=="Banner"||t.name.StartsWith("Sign_"))&&Mathf.Abs(t.position.z-oldZ)<.25f)).ToArray())t.position+=Vector3.forward*96;
                finish.transform.position+=Vector3.forward*96;float endX=finish.transform.position.x;
                for(int i=0;i<18;i++)
                {
                    float top=(i%9<5?i%9:8-i%9)*.25f;
                    var pad=Pad(group,"Final_Pad_"+i.ToString("00"),new Vector3(endX+Mathf.Sin(i*.9f)*2.8f,top-.45f,oldZ-4+i*5.15f),new Vector3(4.8f,.9f,3.7f),i%3==0?cyan:i%3==1?pink:gold);
                    HazardGeometry.Piece(group,"Final_Arrow",HazardGeometry.Arrow,pad.transform.position+Vector3.up*.475f,Vector3.one*.9f,white);
                }
                var pc=Group(group,"Victory_Computer",new Vector3(endX,0,oldZ+96));var art=Group(pc,"Computer_Art",Vector3.zero);
                Pad(pc,"Golden_Pedestal",new Vector3(0,.5f,0),new Vector3(5,1,3.4f),gold);
                Imported(art,"computerScreen",new Vector3(0,3.1f,0),4.4f);
                Imported(art,"computerKeyboard",new Vector3(-.15f,1.35f,-1.15f),3.4f);
                Imported(art,"computerMouse",new Vector3(1.95f,1.35f,-1.15f),.6f);
                Label(art,"Victory_Screen","VICTORIA",new Vector3(0,3.5f,-.28f),5.2f,cyan.color);
                Label(pc,"Computer_Goal_Label","¡TOCA LA COMPU PARA GANAR!",new Vector3(0,6.1f,0),3.5f,gold.color);
                pc.gameObject.AddComponent<VictoryComputer>().art=art;
                finish.transform.SetParent(pc,false);finish.transform.localPosition=new Vector3(0,2.1f,0);
                var trigger=finish.GetComponent<BoxCollider>();trigger.center=Vector3.zero;trigger.size=new Vector3(4.8f,4.2f,3.2f);
                foreach(var f in group.GetComponentsInChildren<MeshFilter>(true))
                {
                    if(f.sharedMesh==null||AssetDatabase.Contains(f.sharedMesh))continue;
                    string asset=Store+f.sharedMesh.name+".asset";var stored=AssetDatabase.LoadAssetAtPath<Mesh>(asset);if(stored==null){AssetDatabase.CreateAsset(f.sharedMesh,asset);stored=f.sharedMesh;}f.sharedMesh=stored;
                }
                PrefabUtility.SaveAsPrefabAsset(root,path);Debug.Log("[Parkour] level="+level+" separated pads=60 goal computer z="+(oldZ+96));
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        public static void Upgrade()
        {
            Directory.CreateDirectory(Store);AssetDatabase.Refresh();
            cyan=Mat("Parkour_Cyan",new Color(.05f,.75f,.93f));pink=Mat("Parkour_Pink",new Color(1,.2f,.5f));purple=Mat("Parkour_Purple",new Color(.48f,.25f,.9f));
            gold=Mat("Victory_Gold",new Color(1,.69f,.08f),true);white=Mat("Parkour_White",Color.white);dark=Mat("Computer_Dark",new Color(.025f,.06f,.1f));
            UpgradeLevel(0);UpgradeLevel(1);AssetDatabase.SaveAssets();
        }
    }
}
