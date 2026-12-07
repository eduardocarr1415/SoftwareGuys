using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Linq;
namespace SoftwareGuys.Tests
{
    public class PartyUpgradeTests
    {
        [Test]public void NewAppearanceBoundsAndColorsAreValidated()
        {
            Assert.IsTrue(GameRules.ValidAppearance(3,6,11));Assert.IsFalse(GameRules.ValidAppearance(0,7,0));Assert.IsFalse(GameRules.ValidAppearance(0,0,12));
            Assert.IsTrue(GameRules.ValidStyle(11,3));Assert.IsFalse(GameRules.ValidStyle(-1,0));Assert.IsFalse(GameRules.ValidStyle(12,0));Assert.IsFalse(GameRules.ValidStyle(0,4));
        }
        [TestCase(-1,"NOVATO")][TestCase(3,"JUNIOR")][TestCase(6,"PRO")][TestCase(9,"SENIOR")]
        public void PlayersAdvanceThroughFriendlyRanks(int flag,string rank)=>Assert.AreEqual(rank,GameRules.Rank(flag));
        [Test]public void TwelveEmotesValidateStateAndIndex()
        {
            Assert.IsFalse(GameRules.EmoteAllowed(-1,false,false,false,false));Assert.IsFalse(GameRules.EmoteAllowed(12,false,false,false,false));
            for(int i=0;i<12;i++)Assert.IsTrue(GameRules.EmoteAllowed(i,false,false,false,false));
            Assert.IsFalse(GameRules.EmoteAllowed(0,true,false,false,false));Assert.IsFalse(GameRules.EmoteAllowed(0,false,true,false,false));
            Assert.IsFalse(GameRules.EmoteAllowed(0,false,false,true,false));Assert.IsFalse(GameRules.EmoteAllowed(0,false,false,false,true));
        }
        [Test]public void AllCosmeticsExistInNetworkAndPreviewPrefabs()
        {
            foreach(string file in new[]{"PF_Player_NetworkSoftwarito","PF_Softwarito_Preview"})
            {
                string path=AssetDatabase.FindAssets(file+" t:Prefab").Select(AssetDatabase.GUIDToAssetPath).First(p=>p.EndsWith(file+".prefab"));var root=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                Assert.AreEqual(1,root.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="PartyHats"),"Cosmetic groups must not be duplicated by prefab inheritance");
                for(int i=4;i<12;i++)Assert.NotNull(root.transform.Find("AccessorySockets/PartyHats/Hat_"+i));
                foreach(string name in new[]{"Sport","Hero","Ninja","Rainbow"}){Assert.NotNull(root.transform.Find("Clothing/"+name));Assert.AreEqual(1,root.GetComponentsInChildren<Transform>(true).Count(t=>t.name==name));}
            }
        }
        [Test]public void SelectingAHatDisablesAllOtherHats()
        {
            string path="Assets/SoftwareGuys/Generated/Prefabs/PF_Softwarito_Preview.prefab";var root=PrefabUtility.LoadPrefabContents(path);
            try
            {
                var appearance=root.GetComponent<PlayerAppearance>();typeof(PlayerAppearance).GetMethod("Awake",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(appearance,null);appearance.previewAccessory=7;appearance.previewOutfit=0;typeof(PlayerAppearance).GetMethod("Update",System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).Invoke(appearance,null);
                foreach(var t in root.GetComponentsInChildren<Transform>(true).Where(t=>t.name.StartsWith("Hat_")))Assert.AreEqual(t.name=="Hat_7",t.gameObject.activeSelf,t.name);
            }
            finally{PrefabUtility.UnloadPrefabContents(root);}
        }
        [TestCase(1)][TestCase(2)]public void LongCoursesHaveClearCheckpointZonesAndSharks(int level)
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab");
            Assert.NotNull(root.transform.Find("PartyParkour_V1"));Assert.AreEqual(level==1?12:0,root.GetComponentsInChildren<SharkPatrol>(true).Length);
            var cps=root.GetComponentsInChildren<CourseTrigger>(true).Where(t=>t.kind==TriggerKind.Checkpoint).OrderBy(t=>t.checkpointIndex).ToArray();
            Assert.Greater(cps.Last().transform.position.z,420);for(int i=1;i<cps.Length;i++)Assert.Greater(cps[i].transform.position.z-cps[i-1].transform.position.z,40);
            foreach(var trap in root.GetComponentsInChildren<TimedSpikeTrap>(true))foreach(var cp in cps)Assert.Greater(Mathf.Abs(trap.transform.position.z-cp.transform.position.z),5,"Spike overlaps a saved landing");
            Assert.IsFalse(root.GetComponentsInChildren<MeshFilter>(true).Any(t=>t.name=="Checkpoint_Halo"));
        }
        [Test]public void GameplayHintsUseSimpleLanguage()
        {
            Assert.GreaterOrEqual(PartyTips.All.Distinct().Count(),25);
            foreach(var tip in PartyTips.All)foreach(string word in new[]{"latencia","rigidbody","collider","servidor","prefab","script","sincronización"})StringAssert.DoesNotContain(word,tip.ToLowerInvariant());
        }
    }
}

