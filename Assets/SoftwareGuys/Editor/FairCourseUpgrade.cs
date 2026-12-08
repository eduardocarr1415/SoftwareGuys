using System.Linq;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Editor
{
    public static partial class DistinctWorldUpgrade
    {
        static Bounds DeckBounds(BoxCollider c)
        {var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.zero);for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)b.Encapsulate(c.transform.TransformPoint(c.center+Vector3.Scale(c.size,new Vector3(x,y,z))*.5f));return b;}
        static void Lane(Transform hazard,BoxCollider pad,Vector3 safe)
        {var m=hazard.gameObject.AddComponent<FairTrapPlacement>();m.platform=pad;m.localSafePoint=pad.transform.InverseTransformPoint(safe);m.safeHalfWidth=pad.name.StartsWith("Final_")?.7f:pad.name.StartsWith("Night_Pad_0_")||pad.name.StartsWith("Night_Pad_6_")?.65f:1.1f;}
        public static void UpgradeFairCourses()
        {
            for(int level=1;level<=2;level++)
            {
                string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab";var root=PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if(root.transform.Find("FairCourses_V1")!=null){SaveMeshes(root);PrefabUtility.SaveAsPrefabAsset(root,path);continue;}
                    var group=Group(root.transform,"FairCourses_V1",Vector3.zero);
                    if(level==1)
                    {
                        foreach(var old in root.GetComponentsInChildren<TimedSpikeTrap>(true))Object.DestroyImmediate(old.gameObject);
                        DangerMapUpgrade.PrepareMaterials();int index=0;
                        var pads=root.GetComponentsInChildren<BoxCollider>(true).Where(c=>c.name.StartsWith("Parkour_Pad_")||(c.name.StartsWith("Final_Pad_")&&int.Parse(c.name.Split('_').Last())%2==0)).OrderBy(c=>c.transform.position.z);
                        foreach(var pad in pads)
                        {
                            var b=DeckBounds(pad);if(root.GetComponentsInChildren<CourseTrigger>(true).Any(c=>c.kind==TriggerKind.Checkpoint&&Mathf.Abs(c.transform.position.z-b.center.z)<=5))continue;bool final=pad.name.StartsWith("Final_");int side=index%2==0?-1:1;
                            Vector3 position=new Vector3(b.center.x+side*(final?.95f:1.5f),b.max.y+.035f,b.center.z);
                            DangerMapUpgrade.Pad(group,position,index*1.17f);var trap=group.GetChild(group.childCount-1);trap.localScale=final?new Vector3(.45f,.6f,.4f):new Vector3(.65f,.65f,.5f);
                            var timer=trap.GetComponent<TimedSpikeTrap>();timer.cycle=6.6f;timer.warning=1.4f;timer.active=1.2f;
                            Lane(trap,pad,new Vector3(b.center.x-side*(final?.9f:1.6f),b.max.y+.08f,b.center.z));index++;
                        }
                    }
                    else
                    {
                        foreach(var h in root.GetComponentsInChildren<ImpactHazard>(true).Where(h=>h.GetComponent<CyberPatrol>()==null).ToArray())Object.DestroyImmediate(h.gameObject);
                        foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name=="Press_Rail"||t.name=="Press_Crossbar").ToArray())Object.DestroyImmediate(t.gameObject);
                        foreach(var patrol in root.GetComponentsInChildren<CyberPatrol>(true))RebuildCyber(patrol);
                        foreach(var pad in root.GetComponentsInChildren<BoxCollider>(true).Where(c=>c.name.StartsWith("Night_Pad_")).OrderBy(c=>c.transform.position.z).ToArray())
                        {
                            var part=pad.name.Split('_');int s=int.Parse(part[2]),j=int.Parse(part[3]);
                            if(s==2||((s==0||s==6)&&j==0)||(s==0&&j==5)||(s==6&&j==3)||(s==7&&j==4)||(s==4&&(j==1||j==3))||(s==9&&j==1))continue;
                            var b=DeckBounds(pad);var ground=new Vector3(b.center.x,b.max.y,b.center.z);int side=(s+j)%2==0?-1:1;
                            if(s==3)side=-1;Transform trap;
                            if((s==1&&(j==1||j==4))||(s==8&&(j==1||j==4)))trap=FairGate(group,ground,side,j+s);
                            else if((s==5&&j%2==0)||(s==8&&(j==2||j==5)))trap=FairPress(group,ground,side,j+s);
                            else if(s==3&&j%2==1)trap=FairRoller(group,ground,j);
                            else if((s==4||s==9)&&j%2==0)trap=FairLaser(group,ground,side,j+s);
                            else trap=DigitalTile(group,ground,side,s+j,s==0||s==6);
                            float lane=(s==0||s==6)?1.15f:2.35f;
                            Lane(trap,pad,ground+new Vector3(-side*lane,.08f,0));
                            if(s==7)trap.SetParent(pad.transform,true);
                        }
                        foreach(var pad in root.GetComponentsInChildren<BoxCollider>(true).Where(c=>c.name.StartsWith("Final_Pad_")&&int.Parse(c.name.Split('_').Last())%2==0))
                        {
                            var b=DeckBounds(pad);var ground=new Vector3(b.center.x,b.max.y,b.center.z);var t=DigitalTile(group,ground,-1,30+int.Parse(pad.name.Split('_').Last()),true);
                            Lane(t,pad,ground+new Vector3(1.1f,.08f,0));
                        }
                    }
                    SaveMeshes(root);PrefabUtility.SaveAsPrefabAsset(root,path);
                }
                finally{PrefabUtility.UnloadPrefabContents(root);}
            }
            AssetDatabase.SaveAssets();Debug.Log("[FairCourses] Supported traps, clear side lanes and digital enemies saved.");
        }
        static Transform DigitalTile(Transform p,Vector3 ground,int side,int index,bool narrow)
        {
            float x=side*(narrow?.95f:1.65f),w=narrow?1.35f:2;var t=Group(p,"Digital_Spike_Tile",ground+new Vector3(x,.035f,0));Body(t);
            var panel=Box(t,"Circuit_Panel",Vector3.zero,new Vector3(w,.07f,1.45f),floor);
            for(int sign=-1;sign<=1;sign+=2)Box(t,"Circuit_Rim",new Vector3(sign*(w*.5f-.04f),.05f,0),new Vector3(.07f,.04f,1.45f),edge);
            var spikes=Group(t,"Digital_Rising_Spikes",Vector3.up*.055f);
            for(int x0=-1;x0<=1;x0++)for(int z=-1;z<=1;z++)Spike(spikes,new Vector3(x0*w*.3f,0,z*.43f),Vector3.up,.55f);
            var h=Impact(t,new Vector3(w,.7f,1.4f),32);var c=t.GetComponent<BoxCollider>();c.center=Vector3.up*.35f;
            var timer=t.gameObject.AddComponent<DigitalSpikeTile>();timer.spikes=spikes;timer.panel=panel.GetComponent<Renderer>();timer.zone=c;timer.offset=index*1.13f;return t;
        }
        static Transform FairRoller(Transform p,Vector3 ground,float phase)
        {
            var t=Group(p,"Night_Spike_Drum",ground+new Vector3(-1.85f,.32f,0));Body(t);var m=t.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Sweeper;m.axis=Vector3.right;m.speed=.65f;m.phase=phase;
            HazardGeometry.Piece(t,"Low_Roller",HazardGeometry.Sphere,Vector3.zero,new Vector3(2.8f,.42f,.42f),edge);
            for(int x=-1;x<=1;x++)for(int j=0;j<6;j++){float a=j*Mathf.PI/3;var dir=new Vector3(0,Mathf.Cos(a),Mathf.Sin(a));Spike(t,new Vector3(x*.85f,0,0)+dir*.2f,dir,.3f);}
            Impact(t,new Vector3(3,.95f,1.05f),32);return t;
        }
        static Transform FairGate(Transform p,Vector3 ground,int side,float phase)
        {
            var t=Group(p,"Night_Spike_Gate",ground+new Vector3(side*3.2f,.75f,0));Body(t);
            var m=t.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Piston;m.axis=Vector3.left*side;m.travel=1.2f;m.speed=.65f;m.phase=phase;
            Box(t,"Door",Vector3.zero,new Vector3(.3f,1.4f,1.8f),pink);for(int z=-1;z<=1;z++)Spike(t,new Vector3(-side*.18f,0,z*.52f),Vector3.left*side,.55f);
            var h=Impact(t,new Vector3(1.05f,1.4f,1.9f),36);h.direction=HazardDirection.Fixed;h.fixedDirection=Vector3.left*side;return t;
        }
        static Transform FairPress(Transform p,Vector3 ground,int side,float phase)
        {
            var t=Group(p,"Night_Ceiling_Press",ground+new Vector3(side*1.85f,4,0));Body(t);var m=t.gameObject.AddComponent<HazardMotion>();m.kind=HazardMotionKind.Piston;m.axis=Vector3.down;m.travel=3;m.speed=.5f;m.phase=phase;
            Box(t,"Press_Plate",Vector3.zero,new Vector3(2.3f,.3f,1.8f),pink);for(int x=-1;x<=1;x++)for(int z=-1;z<=1;z++)Spike(t,new Vector3(x*.65f,-.1f,z*.5f),Vector3.down,.6f);
            Impact(t,new Vector3(2.3f,1.3f,1.8f),36);
            for(int sign=-1;sign<=1;sign+=2)Box(p,"Fair_Press_Rail",ground+new Vector3(side*1.85f+sign*1.3f,2.4f,0),new Vector3(.12f,4.8f,.15f),edge);return t;
        }
        static Transform FairLaser(Transform p,Vector3 ground,int side,float phase)
        {
            var t=Group(p,"Night_Laser_Gate",ground+new Vector3(side*1.65f,.65f,0));Body(t);var beam=Box(t,"Pulse_Beam",Vector3.zero,new Vector3(3.7f,.22f,.22f),pink);
            for(int sign=-1;sign<=1;sign+=2)Box(t,"Laser_Post",new Vector3(sign*1.95f,.25f,0),new Vector3(.14f,1.8f,.2f),edge);
            var lamp=Box(t,"Laser_Warning",new Vector3(side*1.95f,1.3f,0),Vector3.one*.25f,gold);
            Impact(t,new Vector3(3.7f,.32f,.4f),33);var timer=t.gameObject.AddComponent<NightLaserGate>();timer.beam=beam.transform;timer.zone=t.GetComponent<Collider>();timer.lamp=lamp.GetComponent<Renderer>();timer.offset=phase;timer.cycle=6.8f;timer.active=1.2f;return t;
        }
        static void RebuildCyber(CyberPatrol patrol)
        {
            var old=patrol.transform.Find("PatrolVisual");if(old!=null)Object.DestroyImmediate(old.gameObject);
            var art=Group(patrol.transform,"PatrolVisual",Vector3.zero);
            if(patrol.virus)
            {
                var lime=Mat("Cyber_Pixel_Lime",new Color(.35f,1,.12f),true);
                string[] pixels={"00100100","00011000","00111100","01111110","11011011","11111111","10100101","00100100"};
                for(int y=0;y<8;y++)for(int x=0;x<8;x++)if(pixels[y][x]=='1')Box(art,"Malware_Pixel",new Vector3((x-3.5f)*.18f,(3.5f-y)*.18f,0),Vector3.one*.17f,lime);
                Box(art,"Corrupt_Data",new Vector3(.65f,.52f,0),new Vector3(.28f,.09f,.23f),pink);Box(art,"Corrupt_Data",new Vector3(-.65f,-.52f,0),new Vector3(.28f,.09f,.23f),pink);
                Label(art,"VIRUS",Vector3.up*1.1f,1.5f);
            }
            else
            {
                Box(art,"Robot_Body",new Vector3(0,.92f,0),new Vector3(.8f,.72f,.65f),pink);Box(art,"Robot_Head",new Vector3(0,1.6f,0),new Vector3(1,.65f,.8f),floor);
                Box(art,"Robot_Visor",new Vector3(0,1.6f,.41f),new Vector3(.82f,.35f,.05f),dark);
                for(int side=-1;side<=1;side+=2)
                {
                    Box(art,"Robot_Eye",new Vector3(side*.2f,1.63f,.45f),new Vector3(.16f,.12f,.04f),gold);
                    var arm=Group(art,side<0?"Robot_Arm_Left":"Robot_Arm_Right",new Vector3(side*.55f,1.15f,0));Box(arm,"Arm",new Vector3(0,-.2f,0),new Vector3(.28f,.55f,.3f),gold);
                    var leg=Group(art,side<0?"Robot_Leg_Left":"Robot_Leg_Right",new Vector3(side*.23f,.62f,0));Box(leg,"Boot",new Vector3(0,-.3f,.05f),new Vector3(.32f,.55f,.43f),floor);
                }
                Box(art,"Antenna",new Vector3(0,2.08f,0),new Vector3(.12f,.35f,.12f),edge);
            }
        }
    }
}
