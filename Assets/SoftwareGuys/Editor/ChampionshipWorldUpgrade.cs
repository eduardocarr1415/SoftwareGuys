using System.Linq;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Editor
{
    public static partial class DistinctWorldUpgrade
    {
        public static void UpgradeChampionship()
        {
            for(int level=1;level<=2;level++)
            {
                string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if(root.transform.Find("Championship_V1")!=null)continue;
                    var additions=Group(root.transform,"Championship_V1",Vector3.zero);
                    var old=root.GetComponentInChildren<VictoryComputer>(true);
                    Vector3 finish=old!=null?old.transform.position:new Vector3(0,0,level==1?537:618);
                    var trigger=root.GetComponentsInChildren<CourseTrigger>(true).Single(t=>t.kind==TriggerKind.Finish);
                    var gate=Group(additions,"Finish_Line",finish);gate.gameObject.AddComponent<RaceFinishGate>();
                    trigger.transform.SetParent(gate,true);trigger.transform.localPosition=new Vector3(0,1.5f,0);trigger.transform.localRotation=Quaternion.identity;trigger.transform.localScale=Vector3.one;
                    var volume=trigger.GetComponent<BoxCollider>();volume.center=Vector3.zero;volume.size=new Vector3(11,3,1.2f);
                    if(old!=null)Object.DestroyImmediate(old.gameObject);
                    var trim=level==1?gold:edge;
                    for(int side=-1;side<=1;side+=2){Box(gate,"Finish_Post",new Vector3(side*5.6f,2.7f,0),new Vector3(.6f,5.4f,.7f),trim);Box(gate,"Finish_Flag",new Vector3(side*4.7f,4.4f,0),new Vector3(1.4f,1.1f,.1f),pink);}
                    Box(gate,"Finish_Header",new Vector3(0,5.4f,0),new Vector3(11.8f,.85f,.8f),trim);Label(gate,"¡META!",new Vector3(0,5.4f,-.45f),4);
                    for(int x=0;x<20;x++)for(int z=0;z<2;z++)Box(gate,"Finish_Checker",new Vector3(-4.75f+x*.5f,.035f,(z-.5f)*.5f),new Vector3(.5f,.045f,.5f),(x+z)%2==0?white:dark);
                    if(level==2)
                    {
                        var pads=root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Night_Pad_")).ToArray();
                        foreach(var pad in pads)
                        {
                            var pieces=pad.name.Split('_');int s=int.Parse(pieces[2]),j=int.Parse(pieces[3]);var ground=pad.position+Vector3.up*.45f;
                            if(s==1&&j%2==0)SideGate(additions,ground,j%4==0?1:-1,j*.9f+2);
                            if(s==5&&j%2==0)Press(additions,ground,j*1.1f+1);
                            if(s==9&&j%2==1)Laser(additions,ground,j*1.3f+1);
                            if(s==8&&(j==0||j==4))SideGate(additions,ground,j==0?1:-1,j+1);
                            if(s==3&&(j==2||j==4))Drum(additions,ground,j*.8f);
                            if((s==4&&(j==1||j==3))||(s==9&&j==1))Patrol(additions,ground,true,s+j);
                            if((s==0&&j==5)||(s==6&&j==3)||(s==7&&j==4))Patrol(additions,ground,false,s+j);
                        }
                        var bridges=root.GetComponentsInChildren<PulseBridgePlatform>(true).OrderBy(t=>t.transform.position.z).ToArray();
                        for(int j=0;j<bridges.Length;j++){bridges[j].offset=j*.85f;bridges[j].cycle=14.5f;bridges[j].solidTime=10.5f;bridges[j].alwaysSolid=j==0||j==3||j==7;}
                    }
                    SaveMeshes(root);PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();Debug.Log("[Tournament] Finish arches, forward bridge, 13 extra traps, 3 viruses and 3 robots saved.");
        }
        static void Patrol(Transform p,Vector3 ground,bool virus,int index)
        {
            var root=Group(p,virus?"Cyber_Virus":"Cyber_Robot",ground+Vector3.up*(virus?1.1f:.05f));Body(root);
            var h=Impact(root,new Vector3(virus?1.7f:1.5f,virus?1.7f:2,1.5f),38);h.direction=HazardDirection.Fixed;
            if(!virus)root.GetComponent<BoxCollider>().center=Vector3.up;
            var patrol=root.gameObject.AddComponent<CyberPatrol>();patrol.virus=virus;patrol.phase=index*2.1f;patrol.speed=virus?4.2f:3.7f;
            var visual=Group(root,"PatrolVisual",Vector3.zero);
            if(virus)
            {
                var green=Mat("Cyber_Virus_Lime",new Color(.25f,1,.12f),true);
                HazardGeometry.Piece(visual,"Virus_Core",HazardGeometry.Sphere,Vector3.zero,Vector3.one*1.25f,green);
                for(int i=0;i<12;i++){float a=i*Mathf.PI/6;var d=new Vector3(Mathf.Cos(a),i%3==0?.55f:0,Mathf.Sin(a)).normalized;HazardGeometry.Piece(visual,"Virus_Antenna",HazardGeometry.Sphere,d*.85f,Vector3.one*.28f,pink);Spike(visual,d*.5f,d,.38f);}
                for(int side=-1;side<=1;side+=2)Box(visual,"Virus_Eye",new Vector3(side*.23f,.12f,-.59f),new Vector3(.16f,.18f,.1f),dark);
            }
            else
            {
                Box(visual,"Robot_Body",new Vector3(0,.9f,0),new Vector3(.9f,.75f,.65f),pink);
                Box(visual,"Robot_Head",new Vector3(0,1.6f,0),new Vector3(1.15f,.7f,.85f),floor);
                Box(visual,"Robot_Visor",new Vector3(0,1.62f,.44f),new Vector3(.9f,.39f,.06f),dark);
                for(int side=-1;side<=1;side+=2){Box(visual,"Robot_Eye",new Vector3(side*.22f,1.65f,.48f),new Vector3(.13f,.2f,.04f),edge);Box(visual,"Robot_Arm",new Vector3(side*.64f,.95f,0),new Vector3(.3f,.6f,.35f),gold);Box(visual,"Robot_Leg",new Vector3(side*.25f,.3f,0),new Vector3(.35f,.5f,.45f),floor);}
                Box(visual,"Antenna",new Vector3(0,2.13f,0),new Vector3(.12f,.4f,.12f),edge);
            }
        }
    }
}
