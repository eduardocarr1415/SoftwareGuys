using UnityEngine;
using UnityEngine.Rendering;
namespace SoftwareGuys
{
    public static class CloudLayer
    {
        static Mesh card;
        public static Transform Create(Transform parent,bool night)
        {
            var root=new GameObject("CloudLayer_BelowCourse").transform;root.SetParent(parent,false);
            var materials=Resources.LoadAll<Material>("RealClouds/"+(night?"Night":"Day"));
            if(materials.Length==0){Debug.LogError("Downloaded cloud materials missing");return root;}
            if(card==null)
            {
                card=new Mesh{name="MDL_Cloud_TextureCard"};card.vertices=new[]{new Vector3(-.5f,-.5f,0),new Vector3(.5f,-.5f,0),new Vector3(.5f,.5f,0),new Vector3(-.5f,.5f,0)};
                card.uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up};card.triangles=new[]{0,1,2,0,2,3};card.RecalculateNormals();card.RecalculateBounds();
            }
            for(int row=0;row<26;row++)for(int col=-5;col<=5;col++)
            {
                int i=row*11+col+5;float seed=i*2.37f;
                var cloud=HazardGeometry.Piece(root,"Downloaded_Cloud_"+i,card,
                    new Vector3(col*27+Mathf.Sin(seed)*6,-28+Mathf.Sin(seed*.7f)*2,row*28-30+Mathf.Cos(seed)*7),
                    new Vector3(51+Mathf.Sin(seed)*7,34+Mathf.Cos(seed)*4,1),materials[i%materials.Length]);
                cloud.AddComponent<CloudBillboard>();
                var renderer=cloud.GetComponent<Renderer>();renderer.shadowCastingMode=ShadowCastingMode.Off;renderer.receiveShadows=false;
            }
            var revision=new GameObject("DownloadedClouds_V6").transform;revision.SetParent(root,false);
            return root;
        }
    }
}
