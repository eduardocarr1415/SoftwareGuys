using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Tests
{
    public class DistinctWorldTests
    {
        static GameObject Level(int n)=>AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+n+".prefab");
        [Test]public void WorldsUseDifferentTrapsAndDifferentRoutes()
        {
            var day=Level(1);var night=Level(2);
            Assert.GreaterOrEqual(day.GetComponentsInChildren<TimedSpikeTrap>(true).Length,24);
            Assert.AreEqual(12,day.GetComponentsInChildren<SharkPatrol>(true).Length);
            Assert.AreEqual(0,day.GetComponentsInChildren<NightLaserGate>(true).Length);
            Assert.IsTrue(day.GetComponentsInChildren<HazardMotion>(true).All(m=>m.kind==HazardMotionKind.Pendulum));
            Assert.AreEqual(0,night.GetComponentsInChildren<TimedSpikeTrap>(true).Length);Assert.AreEqual(0,night.GetComponentsInChildren<SharkPatrol>(true).Length);
            Assert.GreaterOrEqual(night.GetComponentsInChildren<NightLaserGate>(true).Length,6);
            Assert.GreaterOrEqual(night.GetComponentsInChildren<PulseBridgePlatform>(true).Length,8);
            Assert.IsFalse(night.GetComponentsInChildren<HazardMotion>(true).Any(m=>m.kind==HazardMotionKind.Pendulum));
            Assert.IsFalse(night.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Island_Top"||t.name=="Moon_Orbit"||t.name.StartsWith("Kenney_tree")));
            var a=day.GetComponentsInChildren<CourseTrigger>(true).Where(c=>c.kind==TriggerKind.Checkpoint).OrderBy(c=>c.checkpointIndex).Select(c=>c.transform.position).ToArray();
            var b=night.GetComponentsInChildren<CourseTrigger>(true).Where(c=>c.kind==TriggerKind.Checkpoint).OrderBy(c=>c.checkpointIndex).Select(c=>c.transform.position).ToArray();
            Assert.AreEqual(10,b.Length);Assert.Greater(a.Zip(b,(x,y)=>Vector3.Distance(x,y)).Average(),25);
        }
        [Test]public void PlayerAndAccessoriesHaveUniformSmallerScale()
        {
            foreach(string name in new[]{"PF_Player_NetworkSoftwarito","PF_Softwarito_Preview"})
            {var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/"+name+".prefab");Assert.AreEqual(Vector3.one*.85f,root.transform.localScale);}
        }
        [Test]public void RaceMusicTracksAreDifferentAndLongEnoughToLoop()
        {
            var day=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SoftwareGuys/Audio/Music/MUS_CloudCode.wav");var night=AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/SoftwareGuys/Audio/Music/MUS_CyberNight.wav");
            Assert.NotNull(day);Assert.NotNull(night);Assert.AreNotSame(day,night);Assert.Greater(day.length,50);Assert.Greater(night.length,60);
        }
    }
}
