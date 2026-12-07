using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Linq;
namespace SoftwareGuys.Tests
{
    public class DangerUpdateTests
    {
        [TestCase(0,false)][TestCase(2.8,false)][TestCase(3.94,false)][TestCase(3.96,true)][TestCase(5.39,true)][TestCase(5.41,false)]
        public void SpikesHaveSafeAndActiveWindows(double time,bool expected)
        {Assert.AreEqual(expected,TimedSpikeTrap.IsActive(time,5.4f,1.1f,1.45f,0));}
        [Test] public void SpikeMeshPointsUpAndHasVisibleSides()
        {Assert.AreEqual(1,HazardGeometry.Spike.bounds.max.y,.001);Assert.Greater(HazardGeometry.Spike.triangles.Length,30);Assert.Greater(Vector3.Dot(HazardGeometry.Spike.normals[0],Vector3.right),0);}
        [TestCase(1)][TestCase(2)] public void BothMapsContainPersistedDangerAndAllCheckpoints(int level)
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab");
            Assert.IsTrue(root.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="V2_ArtAndHazards"));
            Assert.GreaterOrEqual(root.GetComponentsInChildren<ImpactHazard>(true).Length,16);
            if(level==1)Assert.GreaterOrEqual(root.GetComponentsInChildren<TimedSpikeTrap>(true).Length,24);else Assert.GreaterOrEqual(root.GetComponentsInChildren<NightLaserGate>(true).Length,6);
            Assert.AreEqual(10,root.GetComponentsInChildren<CourseTrigger>(true).Count(t=>t.name.StartsWith("Checkpoint_")));
            foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))Assert.IsTrue(AssetDatabase.Contains(f.sharedMesh),f.name);
            foreach(var h in root.GetComponentsInChildren<ImpactHazard>(true)){Assert.GreaterOrEqual(h.launchForce,30);Assert.NotNull(h.GetComponentInParent<Rigidbody>(true));}
        }
    }
}

