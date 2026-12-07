using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Editor
{
    public static class CloudFlightUpgrade
    {
        const string Folder="Assets/SoftwareGuys/Generated/CloudFlight/";
        static void PrepareCloudAssets()
        {
            const string textures="Assets/ThirdParty/WickedInsignia/Clouds/";
            foreach(string guid in AssetDatabase.FindAssets("t:Texture2D",new[]{textures.TrimEnd('/')}))
            {
                var importer=(TextureImporter)AssetImporter.GetAtPath(AssetDatabase.GUIDToAssetPath(guid));
                if(importer.alphaIsTransparency&&importer.maxTextureSize==2048&&importer.mipmapEnabled)continue;
                importer.textureType=TextureImporterType.Default;importer.alphaSource=TextureImporterAlphaSource.FromInput;
                importer.alphaIsTransparency=true;importer.mipmapEnabled=true;importer.maxTextureSize=2048;importer.wrapMode=TextureWrapMode.Clamp;
                importer.textureCompression=TextureImporterCompression.CompressedHQ;importer.SaveAndReimport();
            }
            foreach(bool night in new[]{false,true})
            {
                string folder="Assets/SoftwareGuys/Resources/RealClouds/"+(night?"Night":"Day")+"/";Directory.CreateDirectory(folder);AssetDatabase.Refresh();
                foreach(int number in new[]{1,3,4,5,6,8,9,10})
                {
                    string path=folder+"Cloud_"+number.ToString("00")+".mat";var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                    if(mat==null){mat=new Material(Shader.Find("SoftwareGuys/SoftCloud"));AssetDatabase.CreateAsset(mat,path);}
                    mat.shader=Shader.Find("SoftwareGuys/SoftCloud");mat.mainTexture=AssetDatabase.LoadAssetAtPath<Texture2D>(textures+"FX_CloudAlpha"+number.ToString("00")+".png");
                    mat.color=night?new Color(.62f,.7f,.9f,.9f):new Color(1,1,1,.93f);mat.SetFloat("_Density",2.1f);EditorUtility.SetDirty(mat);
                }
            }
            AssetDatabase.SaveAssets();
        }
        public static void Upgrade()
        {
            Directory.CreateDirectory(Folder);AssetDatabase.Refresh();
            PrepareCloudAssets();
            for(int level=0;level<2;level++)
            {
                string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+(level+1)+".prefab";
                var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    foreach(var portal in root.GetComponentsInChildren<CoursePortal>(true))Object.DestroyImmediate(portal.gameObject);
                    foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Water_Surface"||t.name=="Fluffy_Cloud").ToArray())Object.DestroyImmediate(t.gameObject);
                    foreach(var death in root.GetComponentsInChildren<CourseTrigger>(true).Where(t=>t.kind==TriggerKind.Death))
                    {death.name="CloudFallZone";var pos=death.transform.position;pos.y=-5.5f;death.transform.position=pos;}
                    var sharks=root.GetComponentsInChildren<SharkPatrol>(true).OrderBy(t=>t.transform.position.z).ToArray();
                    for(int i=0;i<sharks.Length;i++)
                    {
                        var shark=sharks[i];float z=28+i*34;
                        for(int cp=0;cp<10;cp++){float flag=53+cp*42;if(Mathf.Abs(z-flag)<8)z=flag+(z>=flag?9:-9);}
                        int section=Mathf.Clamp(Mathf.FloorToInt((z-14)/42),0,9);
                        shark.name="Flying_Shark_"+i;shark.transform.position=new Vector3(Mathf.Sin(section*.7f)*2.5f,1.25f,z);
                        shark.transform.rotation=Quaternion.Euler(0,i%2==0?90:-90,0);
                        shark.phase=i*2.7f;shark.speed=4.5f+i%3*.65f;shark.halfWidth=8;shark.side=i%2==0?1:-1;
                        var hazard=shark.GetComponent<ImpactHazard>();hazard.direction=HazardDirection.Fixed;hazard.launchForce=34;hazard.lift=15;hazard.knockdownSeconds=1.7f;
                    }
                    var oldClouds=root.transform.Find("CloudLayer_BelowCourse");
                    if(oldClouds!=null&&oldClouds.Find("DownloadedClouds_V6")==null)Object.DestroyImmediate(oldClouds.gameObject);
                    if(root.transform.Find("CloudLayer_BelowCourse")==null)
                    {
                        var clouds=CloudLayer.Create(root.transform,level==1);
                        foreach(var renderer in clouds.GetComponentsInChildren<Renderer>())
                        {
                            var mat=renderer.sharedMaterial;if(AssetDatabase.Contains(mat))continue;string asset=Folder+mat.name+".mat";
                            var stored=AssetDatabase.LoadAssetAtPath<Material>(asset);
                            if(stored==null){AssetDatabase.CreateAsset(mat,asset);stored=mat;}else if(stored!=mat){EditorUtility.CopySerialized(mat,stored);}renderer.sharedMaterial=stored;
                        }
                        foreach(var filter in clouds.GetComponentsInChildren<MeshFilter>())
                        {
                            if(AssetDatabase.Contains(filter.sharedMesh))continue;
                            string asset=Folder+filter.sharedMesh.name+".asset";var stored=AssetDatabase.LoadAssetAtPath<Mesh>(asset);
                            if(stored==null){AssetDatabase.CreateAsset(filter.sharedMesh,asset);stored=filter.sharedMesh;}filter.sharedMesh=stored;
                        }
                    }
                    PrefabUtility.SaveAsPrefabAsset(root,path);
                    Debug.Log("[CloudFlight] level="+level+" sharks="+sharks.Length+" portals=0 water=0");
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();
        }
    }
}
