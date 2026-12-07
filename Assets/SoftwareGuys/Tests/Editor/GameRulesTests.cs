using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace SoftwareGuys.Tests
{
    public class GameRulesTests
    {
        [TestCase(-1,0,true)] [TestCase(-1,1,false)] [TestCase(0,0,false)] [TestCase(0,2,false)] [TestCase(8,9,true)] [TestCase(9,10,false)]
        public void CheckpointsMustBeSequential(int current,int next,bool expected)=>Assert.AreEqual(expected,GameRules.CanAdvanceCheckpoint(current,next,10));
        [TestCase("",false)] [TestCase("   ",false)] [TestCase("<b>Player</b>",false)] [TestCase("01234567890123456",false)] [TestCase("NOVA",true)] [TestCase("  Jugador  ",true)]
        public void NamesAreValidated(string name,bool valid)=>Assert.AreEqual(valid,GameRules.CleanName(name).Length>0);
        [TestCase("127.0.0.1","7777",true)] [TestCase("192.168.0.2","65535",true)] [TestCase("999.1.1.1","7777",false)] [TestCase("127.0.0.1","0",false)] [TestCase("127.0.0.1","65536",false)] [TestCase("127.0.0.1","abc",false)]
        public void ConnectionFieldsAreValidated(string ip,string port,bool valid)=>Assert.AreEqual(valid,GameRules.ValidAddress(ip,port,out _));
        [Test]public void MalformedInputIsRejected()
        { Assert.IsFalse(GameRules.ValidInput(new Vector2(float.NaN,0),0));Assert.IsFalse(GameRules.ValidInput(Vector2.one,0));Assert.IsFalse(GameRules.ValidInput(Vector2.zero,float.PositiveInfinity));Assert.IsTrue(GameRules.ValidInput(Vector2.right,45)); }
        [Test]public void UnknownAppearanceIsRejected()
        { Assert.IsFalse(GameRules.ValidAppearance(4,0,0));Assert.IsFalse(GameRules.ValidAppearance(0,-1,0));Assert.IsFalse(GameRules.ValidAppearance(0,0,GameRules.AccessoryCount));Assert.IsTrue(GameRules.ValidAppearance(3,2,3)); }
        [Test]public void BitContainsAtLeast25Concepts()
        {var tips=AssetDatabase.LoadAssetAtPath<EducationalTipDatabase>("Assets/SoftwareGuys/Settings/SO_EducationalTipDatabase.asset");Assert.NotNull(tips);Assert.GreaterOrEqual(tips.tips.Distinct().Count(),25);}
        [Test]public void NetworkPlayerHasAuthoritativeTransform()
        {var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Player_NetworkSoftwarito.prefab");Assert.NotNull(prefab);Assert.AreEqual(Mirror.SyncDirection.ServerToClient,prefab.GetComponent<Mirror.NetworkTransformReliable>().syncDirection);Assert.NotNull(prefab.GetComponent<Rigidbody>());Assert.NotNull(prefab.GetComponent<PlayerMovement>());}
        [TestCase(1)] [TestCase(2)]
        public void CoursesContainOrderedCheckpointsAndFinish(int level)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>($"Assets/SoftwareGuys/Generated/Prefabs/PF_Level0{level}.prefab");Assert.NotNull(prefab);
            var triggers=prefab.GetComponentsInChildren<CourseTrigger>();var checkpoints=triggers.WhereCheckpointOrder().ToArray();
            Assert.AreEqual(10,checkpoints.Length);CollectionAssert.AreEqual(Enumerable.Range(0,10),checkpoints.Select(c=>c.checkpointIndex));
            Assert.AreEqual(1,triggers.Count(t=>t.kind==TriggerKind.Finish));Assert.AreEqual(1,triggers.Count(t=>t.kind==TriggerKind.Death));
        }
        [Test]public void RoundedShellNormalsPointOutward()
        {var mesh=SoftwaritoModel.RoundedMesh;int i=8*25;Assert.Greater(Vector3.Dot(mesh.vertices[i],mesh.normals[i]),0);}
        [Test]public void TmpResourcesAreIncluded()
        {Assert.NotNull(AssetDatabase.LoadMainAssetAtPath("Assets/TextMesh Pro/Resources/TMP Settings.asset"));Assert.NotNull(AssetDatabase.LoadMainAssetAtPath("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset"));}
        [Test]public void ExpressiveActionsHaveEditableClips()
        {
            var animator=AssetDatabase.LoadAssetAtPath<RuntimeAnimatorController>("Assets/SoftwareGuys/Generated/Animations/AC_Softwarito.controller");Assert.NotNull(animator);
            foreach(SoftwaritoAnimationState action in System.Enum.GetValues(typeof(SoftwaritoAnimationState)))
            {if((int)action<3)continue;Assert.IsTrue(animator.animationClips.Any(c=>c.name=="ANIM_Softwarito_"+action),"Falta clip de "+action);}
        }
    }
}
