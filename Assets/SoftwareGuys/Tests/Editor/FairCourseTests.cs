using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Tests
{
    public class FairCourseTests
    {
        static Bounds BoundsOf(BoxCollider c)
        {var b=new Bounds(c.transform.TransformPoint(c.center),Vector3.zero);for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)b.Encapsulate(c.transform.TransformPoint(c.center+Vector3.Scale(c.size,new Vector3(x,y,z))*.5f));return b;}
        [TestCase(1)][TestCase(2)] public void EveryPlacedTrapHasSupportedFloorAndOpenLane(int level)
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab");var traps=root.GetComponentsInChildren<FairTrapPlacement>(true);Assert.GreaterOrEqual(traps.Length,40);
            foreach(var trap in traps)
            {
                var floor=BoundsOf(trap.platform);Vector3 safe=trap.SafePoint;Assert.GreaterOrEqual(safe.x-trap.safeHalfWidth,floor.min.x+.2f,trap.name);Assert.LessOrEqual(safe.x+trap.safeHalfWidth,floor.max.x-.2f,trap.name);
                var danger=BoundsOf(trap.GetComponent<BoxCollider>());var motion=trap.GetComponent<HazardMotion>();
                if(motion!=null&&motion.kind==HazardMotionKind.Piston){danger.Encapsulate(danger.min+motion.axis*motion.travel);danger.Encapsulate(danger.max+motion.axis*motion.travel);}
                Assert.IsTrue(safe.x+trap.safeHalfWidth<danger.min.x||safe.x-trap.safeHalfWidth>danger.max.x,"Blocked side lane: "+trap.name);
                if(trap.GetComponent<TimedSpikeTrap>()!=null||trap.GetComponent<DigitalSpikeTile>()!=null)
                {
                    Assert.Greater(danger.min.x,floor.min.x);Assert.Less(danger.max.x,floor.max.x);Assert.Greater(danger.min.z,floor.min.z);Assert.Less(danger.max.z,floor.max.z);
                    Assert.Less(Mathf.Abs(danger.min.y-floor.max.y),.12f,"Trap floats above deck");
                }
            }
        }
        [Test]public void RollersAreLowAndLeaveAFullSideLane()
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level02.prefab");
            foreach(var t in root.GetComponentsInChildren<FairTrapPlacement>(true).Where(t=>t.name=="Night_Spike_Drum"))
            {var b=BoundsOf(t.GetComponent<BoxCollider>());var floor=BoundsOf(t.platform);Assert.Less(b.max.y-floor.max.y,1);Assert.Less(b.size.x,3.2f);Assert.Greater(t.SafePoint.x,b.max.x+1);}
        }
        [Test]public void ComputerVirusesUsePixelsAndRobotsHaveAnimatedJoints()
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level02.prefab");
            foreach(var p in root.GetComponentsInChildren<CyberPatrol>(true))
            {Assert.IsNull(p.transform.Find("PatrolVisual/Virus_Core"));if(p.virus)Assert.Greater(p.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="Malware_Pixel"),25);else{Assert.NotNull(p.transform.Find("PatrolVisual/Robot_Arm_Left"));Assert.NotNull(p.transform.Find("PatrolVisual/Robot_Leg_Right"));Assert.AreNotEqual(p.AnimationStride(0),p.AnimationStride(.2));}}
        }
        [Test]public void DigitalSpikesHaveLongSafeWindowAndBriefDanger()
        {Assert.IsFalse(DigitalSpikeTile.ActiveAt(0,7,1.2f,0));Assert.IsFalse(DigitalSpikeTile.ActiveAt(5.7,7,1.2f,0));Assert.IsTrue(DigitalSpikeTile.ActiveAt(5.9,7,1.2f,0));Assert.IsTrue(DigitalSpikeTile.ActiveAt(6.99,7,1.2f,0));Assert.IsFalse(DigitalSpikeTile.ActiveAt(7.1,7,1.2f,0));}
        [Test]public void AllBitLessonsAreShortDistinctAndUseNoCommas()
        {Assert.AreEqual(64,BitLessons.All.Length);Assert.AreEqual(64,BitLessons.All.Select(l=>l.Text).Distinct().Count());foreach(var l in BitLessons.All){StringAssert.DoesNotContain(",",l.Text);Assert.Less(l.Text.Length,110);}StringAssert.DoesNotContain(",",BitLessons.Greeting);Assert.IsTrue(BitLessons.All.Any(l=>l.Title=="Mirror"));Assert.IsTrue(BitLessons.All.Any(l=>l.Title=="KCP"));}
    }
}
