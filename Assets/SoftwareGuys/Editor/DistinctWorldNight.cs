using System.Linq;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Editor
{
    public static partial class DistinctWorldUpgrade
    {
        static void UpgradeNight()
        {
            string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level02.prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                if(root.transform.Find("DistinctNight_V2")!=null)return;
                var oldMood=root.GetComponentInChildren<LevelMood>(true);var sky=oldMood.skybox;
                var trophy=Object.Instantiate(root.GetComponentInChildren<VictoryComputer>(true).gameObject);trophy.name="Victory_Computer";
                foreach(Transform child in root.transform.Cast<Transform>().ToArray())Object.DestroyImmediate(child.gameObject);
                root.name="Fábrica Lunar";
                Group(root.transform,"PartyParkour_V1",Vector3.zero);Group(Group(root.transform,"PortalParty_V1",Vector3.zero),"Revision2",Vector3.zero);
                Group(root.transform,"SeparatedParkour_V1",Vector3.zero);
                var world=Group(root.transform,"DistinctNight_V2",Vector3.zero);var mood=world.gameObject.AddComponent<LevelMood>();mood.night=true;mood.skybox=sky;
                var hazards=Group(world,"V2_ArtAndHazards",Vector3.zero);
                Deck(world,"StartArea",new Vector3(0,-.5f,4),new Vector3(13,1,12));Label(world,"FÁBRICA LUNAR · ¡TÚ PUEDES!",new Vector3(0,4,-6));
                string[] titles={"Escalones de neón","Pinchos laterales","Puente pulsante","Rodillos eléctricos","Luces y saltos","Prensas de pinchos","Escaleras digitales","Ascensores flotantes","Doble prensa","Último circuito"};
                float previousX=0;
                for(int s=0;s<10;s++)
                {
                    float z=12+s*52,x=Mathf.Sin(s*.9f)*8;var section=Group(world,"Factory_Section_"+s,Vector3.zero);
                    if(s>0)Deck(section,"Safe_Connector_"+s,new Vector3((previousX+x)*.5f,-.5f,z-1),new Vector3(12+Mathf.Abs(x-previousX),1,5));
                    Deck(section,"Night_Entry_"+s,new Vector3(x,-.5f,z+2),new Vector3(10,1,4));
                    int count=(s==0||s==2||s==6)?8:6;float spacing=count==8?5:7;
                    for(int j=0;j<count;j++)
                    {
                        float side=(s==0||s==4||s==6)?Mathf.Sin(j*1.1f)*1.5f:0;
                        float top=s==6?(j<4?j:7-j)*.22f:0;
                        var pos=new Vector3(x+side,top-.45f,z+7+j*spacing);
                        var pad=Deck(section,"Night_Pad_"+s+"_"+j,pos,new Vector3(s==0||s==6?5.3f:8,.9f,count==8?3.8f:5.1f));
                        if(s==2)
                        {var m=pad.AddComponent<PulseBridgePlatform>();m.offset=j*.55f;}
                        if(s==7)
                        {var b=pad.AddComponent<Rigidbody>();b.isKinematic=true;b.useGravity=false;var m=pad.AddComponent<NetworkObstacleController>();m.kind=ObstacleKind.Moving;m.axis=Vector3.up;m.distance=.28f;m.speed=.65f;m.offset=j*.4f;}
                        var ground=pos+Vector3.up*.45f;
                        if(s==1&&(j==1||j==3||j==5))SideGate(hazards,ground,(j/2)%2==0?1:-1,j*.9f+s);
                        if(s==3&&(j==1||j==3||j==5))Drum(hazards,ground,j*.8f);
                        if(s==4&&(j==0||j==2||j==4))Laser(hazards,ground,j*.8f);
                        if(s==5&&(j==1||j==3||j==5))Press(hazards,ground,j*1.1f);
                        if(s==8&&(j==1||j==3)){SideGate(hazards,ground,j==1?1:-1,j);Press(hazards,ground,j+2.3f);}
                        if(s==9&&j%2==0)Laser(hazards,ground,j*1.3f+3);
                    }
                    var cp=new Vector3(x,0,z+47);Deck(section,"CheckpointLanding_"+s,cp-Vector3.up*.5f,new Vector3(12,1,6));
                    Trigger(world,"Checkpoint_"+s,cp+Vector3.up,new Vector3(12,4,1.6f),TriggerKind.Checkpoint,s);
                    for(int side=-1;side<=1;side+=2){Box(section,"Flag_Post",cp+new Vector3(side*5.5f,2.5f,0),new Vector3(.16f,5,.16f),edge);Box(section,"Flag_Panel",cp+new Vector3(side*4.8f,4.2f,0),new Vector3(1.3f,.8f,.12f),pink);}
                    Label(section,GameRules.Rank(s)+" · BANDERA "+(s+1),cp+Vector3.up*5.6f,2.7f);
                    if(s==2)Label(section,"SI PARPADEA, ESPERA",new Vector3(x,3.7f,z+3),2.4f);
                    Label(section,titles[s],new Vector3(x-7,3,z+6),2.5f);previousX=x;
                }
                // Eighteen square stepping blocks on a broad zigzag, distinct from the day ending.
                for(int i=0;i<18;i++)
                {
                    float mix=(float)i/17,x=Mathf.Lerp(previousX,0,mix)+Mathf.Sin(i*.6f)*4.4f;
                    float top=(i%6<3?i%6:5-i%6)*.15f;
                    Deck(world,"Final_Pad_"+i.ToString("00"),new Vector3(x,top-.45f,534+i*4.2f),new Vector3(4.8f,.9f,3.5f));
                }
                Deck(world,"FinishArea",new Vector3(0,-.5f,618),new Vector3(14,1,16));
                trophy.transform.SetParent(world,false);trophy.transform.localPosition=new Vector3(0,0,618);
                Trigger(world,"CloudFallZone",new Vector3(0,-5.5f,300),new Vector3(300,1,800),TriggerKind.Death);
                for(int i=0;i<40;i++)
                {
                    float x=(i%2==0?-1:1)*(25+i%3*7),z=i*16-15,h=4+i%5*1.3f;
                    Box(world,"Data_Tower",new Vector3(x,-4,z),new Vector3(6,h,6),floor);
                    for(int band=0;band<3;band++)Box(world,"Tower_Circuit",new Vector3(x,-4+h*.5f-band*.6f,z),new Vector3(6.1f,.13f,6.1f),i%2==0?edge:pink);
                }
                HazardGeometry.Piece(world,"Digital_Moon",HazardGeometry.Sphere,new Vector3(38,45,550),Vector3.one*23,white);
                CloudLayer.Create(root.transform,true);SaveMeshes(root);PrefabUtility.SaveAsPrefabAsset(root,path);
                Debug.Log("[Worlds] Night completely rebuilt: factory route=618m, no day traps or trees");
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
    }
}
