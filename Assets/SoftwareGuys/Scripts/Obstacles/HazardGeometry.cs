using System.Collections.Generic;
using UnityEngine;

namespace SoftwareGuys
{
    public static class HazardGeometry
    {
        static readonly Dictionary<string,Mesh> cache=new Dictionary<string,Mesh>();
        public static GameObject Piece(Transform parent,string name,Mesh mesh,Vector3 position,Vector3 scale,Material material)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);go.transform.localPosition=position;go.transform.localScale=scale;
            go.GetComponent<MeshFilter>().sharedMesh=mesh;go.GetComponent<MeshRenderer>().sharedMaterial=material;return go;
        }
        static Mesh Save(string name,List<Vector3> vertices,List<int> triangles)
        {
            var mesh=new Mesh{name=name};mesh.SetVertices(vertices);mesh.SetTriangles(triangles,0);mesh.RecalculateNormals();mesh.RecalculateBounds();cache[name]=mesh;return mesh;
        }
        static void Triangle(List<Vector3> vertices,List<int> triangles,Vector3 a,Vector3 b,Vector3 c)
        {int i=vertices.Count;vertices.Add(a);vertices.Add(b);vertices.Add(c);triangles.Add(i);triangles.Add(i+1);triangles.Add(i+2);}
        public static Mesh Spike
        {
            get
            {
                const string name="MDL_Spike_8Sides";if(cache.TryGetValue(name,out var mesh)&&mesh!=null)return mesh;
                var v=new List<Vector3>();var t=new List<int>();
                for(int i=0;i<8;i++)
                {
                    float a=i*Mathf.PI/4,b=(i+1)*Mathf.PI/4;Vector3 p=new Vector3(Mathf.Cos(a)*.5f,0,Mathf.Sin(a)*.5f),q=new Vector3(Mathf.Cos(b)*.5f,0,Mathf.Sin(b)*.5f);
                    Triangle(v,t,p,Vector3.up,q);Triangle(v,t,Vector3.zero,p,q);
                }
                return Save(name,v,t);
            }
        }
        public static Mesh Sphere
        {
            get
            {
                const string name="MDL_Art_SoftSphere";if(cache.TryGetValue(name,out var mesh)&&mesh!=null)return mesh;
                var v=new List<Vector3>();var t=new List<int>();const int rings=12,sides=20;
                for(int r=0;r<=rings;r++)for(int s=0;s<=sides;s++)
                {
                    float p=((float)r/rings-.5f)*Mathf.PI,a=(float)s/sides*Mathf.PI*2;v.Add(new Vector3(Mathf.Cos(p)*Mathf.Cos(a),Mathf.Sin(p),Mathf.Cos(p)*Mathf.Sin(a))*.5f);
                    if(r<rings&&s<sides){int i=r*(sides+1)+s,j=i+sides+1;t.AddRange(new[]{i,j,i+1,i+1,j,j+1});}
                }
                return Save(name,v,t);
            }
        }
        public static Mesh Ring
        {
            get
            {
                const string name="MDL_Checkpoint_Ring";if(cache.TryGetValue(name,out var mesh)&&mesh!=null)return mesh;
                var v=new List<Vector3>();var t=new List<int>();const int segments=32,sides=6;
                for(int i=0;i<=segments;i++)for(int j=0;j<=sides;j++)
                {
                    float u=(float)i/segments*Mathf.PI*2,w=(float)j/sides*Mathf.PI*2,r=.5f+.035f*Mathf.Cos(w);
                    v.Add(new Vector3(Mathf.Cos(u)*r,Mathf.Sin(u)*r,Mathf.Sin(w)*.035f));
                    if(i<segments&&j<sides){int a=i*(sides+1)+j,b=a+sides+1;t.AddRange(new[]{a,b,a+1,a+1,b,b+1});}
                }
                return Save(name,v,t);
            }
        }
        public static Mesh Island
        {
            get
            {
                const string name="MDL_FloatingIsland_Faceted";if(cache.TryGetValue(name,out var mesh)&&mesh!=null)return mesh;
                var v=new List<Vector3>();var t=new List<int>();float[] radii={.5f,.43f,.18f,.035f},heights={0,-.25f,-.75f,-1};
                Vector3 Point(int ring,int side){float a=side*Mathf.PI/4+(ring%2)*.12f;return new Vector3(Mathf.Cos(a)*radii[ring],heights[ring],Mathf.Sin(a)*radii[ring]);}
                for(int ring=0;ring<3;ring++)for(int side=0;side<8;side++)
                {Vector3 a=Point(ring,side),b=Point(ring,side+1),c=Point(ring+1,side+1),d=Point(ring+1,side);Triangle(v,t,a,b,c);Triangle(v,t,a,c,d);}
                for(int side=0;side<8;side++)Triangle(v,t,Vector3.zero,Point(0,side+1),Point(0,side));
                return Save(name,v,t);
            }
        }
        public static Mesh Arrow
        {
            get
            {
                const string name="MDL_Track_DirectionArrow";if(cache.TryGetValue(name,out var mesh)&&mesh!=null)return mesh;
                var v=new List<Vector3>();var t=new List<int>();Vector3[] p={new Vector3(-.12f,0,-.4f),new Vector3(.12f,0,-.4f),new Vector3(.12f,0,.04f),new Vector3(.34f,0,.04f),new Vector3(0,0,.45f),new Vector3(-.34f,0,.04f),new Vector3(-.12f,0,.04f)};
                for(int i=0;i<p.Length;i++)Triangle(v,t,Vector3.zero,p[(i+1)%p.Length],p[i]);return Save(name,v,t);
            }
        }
    }
}
