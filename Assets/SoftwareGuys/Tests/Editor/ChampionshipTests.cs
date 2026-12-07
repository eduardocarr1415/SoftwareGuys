using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
namespace SoftwareGuys.Tests
{
    public class ChampionshipTests
    {
        [Test]public void FasterTimeEarnsMorePointsAndInvalidTimeEarnsNothing()
        {Assert.Greater(TournamentRules.Points(80),TournamentRules.Points(120));Assert.AreEqual(1250,TournamentRules.Points(80));Assert.AreEqual(0,TournamentRules.Points(0));Assert.AreEqual(0,TournamentRules.Points(double.NaN));Assert.AreEqual(0,TournamentRules.Points(double.PositiveInfinity));}
        [Test]public void AggregatePointsWinBeforeTimeAndTieUsesTimeThenSlot()
        {Assert.Less(TournamentRules.Compare(2000,200,1,1900,150,0),0);Assert.Less(TournamentRules.Compare(2000,190,1,2000,200,0),0);Assert.Less(TournamentRules.Compare(2000,190,0,2000,190,1),0);}
        [Test]public void FiveSlotLoadoutSwapsDuplicatesAndRejectsCorruption()
        {Assert.IsTrue(EmoteLoadout.Valid(EmoteLoadout.Default));uint p=EmoteLoadout.Equip(EmoteLoadout.Default,0,4);Assert.AreEqual(4,EmoteLoadout.At(p,0));Assert.AreEqual(0,EmoteLoadout.At(p,4));p=EmoteLoadout.Equip(p,3,11);Assert.AreEqual(11,EmoteLoadout.At(p,3));Assert.IsTrue(EmoteLoadout.Valid(p));Assert.IsFalse(EmoteLoadout.Valid(0));Assert.IsFalse(EmoteLoadout.Valid(0xF3210));Assert.IsFalse(EmoteLoadout.Valid(0x143210));}
        [Test]public void BridgeWaveTravelsForwardWithLongerSafeWindow()
        {
            var g=new GameObject();try{var a=g.AddComponent<PulseBridgePlatform>();a.offset=0;Assert.IsFalse(a.SolidAt(10.7));a.offset=.85f;Assert.IsTrue(a.SolidAt(10.7));Assert.IsTrue(a.SolidAt(0));Assert.IsFalse(a.SolidAt(11.5));a.alwaysSolid=true;for(int i=0;i<60;i++)Assert.IsTrue(a.SolidAt(i));}finally{Object.DestroyImmediate(g);}
        }
        [Test]public void NightHasExtraCyberTrapsAndSafeBridgeAnchors()
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level02.prefab");
            var patrols=root.GetComponentsInChildren<CyberPatrol>(true);Assert.AreEqual(3,patrols.Count(p=>p.virus));Assert.AreEqual(3,patrols.Count(p=>!p.virus));
            Assert.GreaterOrEqual(root.GetComponentsInChildren<ImpactHazard>(true).Length,38);
            Assert.AreEqual(3,root.GetComponentsInChildren<PulseBridgePlatform>(true).Count(p=>p.alwaysSolid));
            foreach(var p in patrols){Vector3 origin=p.transform.position;var a=p.PositionAt(origin,2);var b=p.PositionAt(origin,3);Assert.AreEqual(a.y,b.y);Assert.AreEqual(a.z,b.z);Assert.AreNotEqual(a.x,b.x);Assert.Greater(p.GetComponent<ImpactHazard>().launchForce,30);}
        }
    }
}
