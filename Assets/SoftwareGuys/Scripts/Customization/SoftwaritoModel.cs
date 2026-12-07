using System.Collections.Generic;
using UnityEngine;

namespace SoftwareGuys
{
    // Malla de superelipsoide: volúmenes suaves con caras amplias, sin primitivas de personaje.
    public static class SoftwaritoModel
    {
        static readonly Dictionary<string, Material> Materials = new Dictionary<string, Material>();
        static Mesh rounded;
        public static Mesh RoundedMesh
        {
            get
            {
                if (rounded != null) return rounded;
                const int rings=16, sides=24;
                var vertices=new List<Vector3>(); var uv=new List<Vector2>(); var triangles=new List<int>();
                float Power(float x) => Mathf.Sign(x)*Mathf.Pow(Mathf.Abs(x),.48f);
                for(int r=0;r<=rings;r++)
                {
                    float v=(float)r/rings, phi=(v-.5f)*Mathf.PI;
                    for(int s=0;s<=sides;s++)
                    {
                        float u=(float)s/sides, theta=u*Mathf.PI*2;
                        vertices.Add(new Vector3(Power(Mathf.Cos(phi))*Power(Mathf.Cos(theta)),Power(Mathf.Sin(phi)),Power(Mathf.Cos(phi))*Power(Mathf.Sin(theta)))*.5f);
                        uv.Add(new Vector2(u,v));
                        if(r<rings && s<sides) { int a=r*(sides+1)+s,b=a+sides+1; triangles.AddRange(new[]{a,b,a+1,a+1,b,b+1}); }
                    }
                }
                rounded=new Mesh {name="MDL_Softwarito_RoundedShell"};
                rounded.SetVertices(vertices); rounded.SetUVs(0,uv); rounded.SetTriangles(triangles,0); rounded.RecalculateNormals(); rounded.RecalculateBounds();
                return rounded;
            }
        }

        public static Material Material(string name,Color color,float smoothness=.22f)
        {
            if(Materials.TryGetValue(name,out Material existing) && existing != null) return existing;
            var mat=new Material(Shader.Find("Standard")) {name="MAT_"+name,color=color};
            mat.SetFloat("_Glossiness",smoothness); Materials[name]=mat; return mat;
        }
        public static Transform Group(Transform parent,string name,Vector3 position)
        { var go=new GameObject(name); go.transform.SetParent(parent,false); go.transform.localPosition=position; return go.transform; }
        public static GameObject Part(Transform parent,string name,Vector3 position,Vector3 scale,Material material)
        {
            var go=new GameObject(name,typeof(MeshFilter),typeof(MeshRenderer)); go.transform.SetParent(parent,false);
            go.transform.localPosition=position; go.transform.localScale=scale;
            go.GetComponent<MeshFilter>().sharedMesh=RoundedMesh; go.GetComponent<MeshRenderer>().sharedMaterial=material;
            return go;
        }
        public static void Create(Transform root)
        {
            Material color=Material("Nova_Cyan",GameRules.CharacterColors[0]), white=Material("Helmet_Pearl",new Color(.87f,.92f,.96f)),dark=Material("FaceDisplay",new Color(.025f,.045f,.09f),.65f),eye=Material("DigitalEyes",new Color(.2f,1,1),.4f);
            eye.EnableKeyword("_EMISSION"); eye.SetColor("_EmissionColor",new Color(.1f,.7f,.8f));
            var model=Group(root,"Model",Vector3.zero);
            Part(model,"Body",new Vector3(0,.83f,0),new Vector3(.77f,.85f,.55f),color);
            var head=Group(model,"Head",new Vector3(0,1.55f,0));
            Part(head,"HelmetShell",Vector3.zero,new Vector3(1.18f,.93f,.85f),white);
            Part(head,"HelmetCrown",new Vector3(0,.12f,-.1f),new Vector3(1.06f,.78f,.72f),color);
            Part(head,"FaceRim",new Vector3(0,-.01f,.36f),new Vector3(1.04f,.73f,.15f),color);
            Part(head,"FaceDisplay",new Vector3(0,0,.445f),new Vector3(.9f,.59f,.08f),dark);
            Part(head,"LeftEye",new Vector3(-.22f,.02f,.497f),new Vector3(.115f,.22f,.025f),eye);
            Part(head,"RightEye",new Vector3(.22f,.02f,.497f),new Vector3(.115f,.22f,.025f),eye);
            for(int side=-1;side<=1;side+=2)
            {
                Part(head,side<0?"LeftEar":"RightEar",new Vector3(side*.61f,0,0),new Vector3(.12f,.39f,.43f),white);
                var arm=Group(model,side<0?"LeftArm":"RightArm",new Vector3(side*.46f,1.02f,0));
                Part(arm,"Sleeve",new Vector3(side*.1f,-.15f,0),new Vector3(.29f,.42f,.31f),color);
                Part(arm,"Glove",new Vector3(side*.14f,-.38f,.025f),new Vector3(.28f,.28f,.3f),dark);
                var leg=Group(model,side<0?"LeftLeg":"RightLeg",new Vector3(side*.22f,.48f,0));
                Part(leg,"Leg",new Vector3(0,-.1f,0),new Vector3(.29f,.3f,.31f),color);
                Part(leg,"BootCuff",new Vector3(0,-.22f,0),new Vector3(.32f,.17f,.34f),white);
                Part(leg,"Boot",new Vector3(0,-.34f,.07f),new Vector3(.34f,.19f,.44f),dark);
            }
            var sockets=Group(root,"AccessorySockets",Vector3.zero);
            var hat=Group(sockets,"HeadSocket",new Vector3(0,2.06f,0));
            Part(hat,"HeadphonesBand",new Vector3(0,0,0),new Vector3(.91f,.12f,.21f),dark);
            for(int side=-1;side<=1;side+=2) Part(hat,"HeadphonesCup"+side,new Vector3(side*.64f,-.4f,0),new Vector3(.15f,.42f,.47f),color);
            var crown=Group(sockets,"Crown",new Vector3(0,2.06f,0));
            var gold=Material("Crown_Gold",new Color(1,.69f,.09f));
            Part(crown,"CrownBand",Vector3.zero,new Vector3(.73f,.16f,.54f),gold);
            for(int i=-1;i<=1;i++) Part(crown,"CrownPoint"+i,new Vector3(i*.27f,.17f,0),new Vector3(.13f,.37f,.45f),gold).transform.localRotation=Quaternion.Euler(0,0,-i*18);
            var backpack=Group(sockets,"BackSocket",new Vector3(0,.9f,-.4f));
            Part(backpack,"TechBackpack",Vector3.zero,new Vector3(.59f,.65f,.28f),dark);
            Part(backpack,"BackpackPanel",new Vector3(0,0,-.16f),new Vector3(.43f,.35f,.06f),color);
            var clothes=Group(root,"Clothing",Vector3.zero);
            Part(clothes,"EngineerVest",new Vector3(0,.84f,0),new Vector3(.8f,.64f,.59f),Material("Vest",new Color(.97f,.67f,.16f)));
            Part(clothes,"ProgrammerHoodie",new Vector3(0,.83f,0),new Vector3(.81f,.74f,.59f),Material("Hoodie",new Color(.16f,.2f,.31f)));
            var symbol=Group(root,"ChestSymbol",new Vector3(0,.91f,.322f));
            for(int variant=0;variant<4;variant++)
            {
                var emblem=Group(symbol,"Symbol_"+GameRules.CharacterNames[variant],Vector3.zero);
                if(variant==0)
                {
                    for(int side=-1;side<=1;side+=2) for(int line=-1;line<=1;line+=2)
                        Part(emblem,"Bracket"+side+line,new Vector3(side*.13f,line*.045f,0),new Vector3(.035f,.125f,.025f),white).transform.localRotation=Quaternion.Euler(0,0,side*line*45);
                    Part(emblem,"Slash",Vector3.zero,new Vector3(.035f,.22f,.025f),white).transform.localRotation=Quaternion.Euler(0,0,-22);
                }
                else if(variant==1)
                {
                    for(int i=0;i<8;i++){ float a=i*Mathf.PI/4; var tooth=Part(emblem,"GearTooth"+i,new Vector3(Mathf.Cos(a)*.12f,Mathf.Sin(a)*.12f,0),new Vector3(.08f,.08f,.025f),white); tooth.transform.localRotation=Quaternion.Euler(0,0,i*45); }
                    Part(emblem,"GearCenter",Vector3.zero,new Vector3(.18f,.18f,.028f),white);
                    Part(emblem,"GearHole",new Vector3(0,0,.018f),new Vector3(.065f,.065f,.025f),dark);
                }
                else if(variant==2)
                {
                    Part(emblem,"Chip",Vector3.zero,new Vector3(.22f,.22f,.025f),white);
                    for(int side=-1;side<=1;side+=2) for(int i=-1;i<=1;i++)
                    { Part(emblem,"PinX"+side+i,new Vector3(side*.145f,i*.07f,0),new Vector3(.07f,.025f,.025f),white); Part(emblem,"PinY"+side+i,new Vector3(i*.07f,side*.145f,0),new Vector3(.025f,.07f,.025f),white); }
                }
                else
                {
                    Part(emblem,"CloudBase",new Vector3(0,-.045f,0),new Vector3(.31f,.1f,.025f),white);
                    Part(emblem,"CloudLeft",new Vector3(-.08f,.01f,0),new Vector3(.15f,.14f,.025f),white);
                    Part(emblem,"CloudTop",new Vector3(.02f,.055f,0),new Vector3(.18f,.18f,.025f),white);
                    Part(emblem,"CloudRight",new Vector3(.1f,-.005f,0),new Vector3(.13f,.13f,.025f),white);
                }
            }
        }
    }
}
