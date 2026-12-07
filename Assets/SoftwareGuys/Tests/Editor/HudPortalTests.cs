using NUnit.Framework;
using UnityEngine;
using UnityEditor;
using System.Linq;
using System.Collections;
using UnityEngine.TestTools;
using UnityEditor.TestTools;
using UnityEngine.UI;
namespace SoftwareGuys.Tests
{
    public class HudPortalTests
    {
        [TestCase(-3,false,true)][TestCase(0,false,true)][TestCase(4.9,false,true)][TestCase(5,false,false)][TestCase(12,false,false)][TestCase(1,true,false)]
        public void ControlsOnlyAppearAtTheStart(double elapsed,bool dismissed,bool expected)=>Assert.AreEqual(expected,RaceHudPolicy.Controls(elapsed,dismissed));
        [TestCase(0,false)][TestCase(14.9,false)][TestCase(15,true)][TestCase(20.4,true)][TestCase(24.9,true)][TestCase(25,false)][TestCase(40,false)][TestCase(53,true)]
        public void GuideIsOccasionalAndHasNoEmptyPersistentPanel(double elapsed,bool expected)=>Assert.AreEqual(expected,RaceHudPolicy.Tip(elapsed,true,false));
        [Test]public void GuideCanBeDisabledAndHidesWhenFalling()
        {Assert.IsFalse(RaceHudPolicy.Tip(16,false,false));Assert.IsFalse(RaceHudPolicy.Tip(16,true,true));StringAssert.Contains("Unity",RaceHudPolicy.Tips[0]);StringAssert.DoesNotContain("Hola",RaceHudPolicy.Tips[0]);Assert.AreEqual(40,BitLessons.All.Length);Assert.AreEqual(40,BitLessons.All.Select(l=>l.Text).Distinct().Count());StringAssert.Contains("HOLA, INGENIERO",BitLessons.Heading(0));for(int n=1;n<=80;n++)StringAssert.DoesNotContain("HOLA",BitLessons.Heading(n));Assert.IsFalse(RaceHudPolicy.Tips.Any(t=>t.Contains("Â")||t.Contains("Ã")));Assert.IsTrue(RaceHudPolicy.Tips.All(t=>t.Length<110));}
        [Test]public void SharksMoveOnlyAcrossTheLaneAtConstantHeightAndCanReverse()
        {
            var go=new GameObject("SharkTest");
            try
            {
                var shark=go.AddComponent<SharkPatrol>();shark.speed=4;shark.phase=0;shark.halfWidth=8;
                var center=new Vector3(2,1.25f,28);
                for(int i=0;i<200;i++)
                {var point=shark.PositionAt(center,i*.1);Assert.AreEqual(center.y,point.y);Assert.AreEqual(center.z,point.z);Assert.LessOrEqual(Mathf.Abs(point.x-center.x),8);}
                Assert.Greater(shark.PositionAt(center,1).x,shark.PositionAt(center,0).x);
                Assert.Less(shark.PositionAt(center,5).x,shark.PositionAt(center,4).x);
                Assert.AreEqual(1,shark.PositionAt(center,.25).x-shark.PositionAt(center,0).x,.001f);
            }
            finally{Object.DestroyImmediate(go);}
        }
        [TestCase(1)][TestCase(2)]public void CoursesHaveCloudsFlyingSharksAndNoSeaOrPortals(int level)
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab");
            Assert.IsFalse(root.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Banner"&&t.position.z>0&&t.position.z<2),"Wide camera must not sit behind the starting banner");
            Assert.AreEqual(0,root.GetComponentsInChildren<CoursePortal>(true).Length);
            Assert.IsFalse(root.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="Water_Surface"));
            var clouds=root.transform.Find("CloudLayer_BelowCourse");Assert.NotNull(clouds);
            Assert.Greater(clouds.GetComponentsInChildren<Renderer>().Length,200);
            foreach(var r in clouds.GetComponentsInChildren<Renderer>())
            {
                Assert.Less(r.bounds.max.y,-4,"Clouds must remain below the course");Assert.NotNull(r.sharedMaterial.mainTexture);
                StringAssert.StartsWith("Assets/ThirdParty/WickedInsignia/Clouds/",AssetDatabase.GetAssetPath(r.sharedMaterial.mainTexture));
                Assert.NotNull(r.GetComponent<CloudBillboard>());
            }
            Assert.NotNull(clouds.Find("DownloadedClouds_V6"));
            var sharks=root.GetComponentsInChildren<SharkPatrol>(true);Assert.AreEqual(level==1?12:0,sharks.Length);
            foreach(var shark in sharks){Assert.AreEqual(1.25f,shark.transform.position.y);Assert.GreaterOrEqual(shark.speed,4);foreach(var flag in root.GetComponentsInChildren<CourseTrigger>(true).Where(c=>c.kind==TriggerKind.Checkpoint))Assert.GreaterOrEqual(Mathf.Abs(shark.transform.position.z-flag.transform.position.z),8);Assert.NotNull(shark.GetComponent<ImpactHazard>());}
            Assert.GreaterOrEqual(root.GetComponentsInChildren<MeshFilter>(true).Count(f=>AssetDatabase.GetAssetPath(f.sharedMesh).StartsWith("Assets/ThirdParty/Kenney/")),level==1?20:3);
            Assert.AreEqual(0,root.GetComponentsInChildren<Transform>(true).Count(t=>t.name=="Downloaded_Saw_Trap"));
        }
        [Test]public void RealKenneySpritesAreImportedAndLicensed()
        {
            foreach(string color in new[]{"Grey","Blue","Green","Yellow"})Assert.NotNull(Resources.Load<Sprite>("KenneyUI/"+color+"_button_rectangle_depth_gloss"));
            Assert.IsTrue(System.IO.File.Exists("Assets/ThirdParty/Kenney/ui-pack/License.txt"));Assert.IsTrue(System.IO.File.Exists("Assets/ThirdParty/Kenney/platformer-kit/License.txt"));
        }
        [UnityTest]public IEnumerator DecorativeHudDoesNotInterceptMouseAndStartsWithGuideHidden()
        {
            yield return new EnterPlayMode();
            var canvas=new GameObject("HUD_Test",typeof(RectTransform),typeof(Canvas));var hudRoot=new GameObject("HUD_Root",typeof(RectTransform));hudRoot.transform.SetParent(canvas.transform,false);
            try
            {
                var hud=hudRoot.AddComponent<PlayfulRaceHud>();hud.Setup(AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Softwarito_Preview.prefab"));
                StringAssert.Contains("INGENIERO",hudRoot.GetComponentsInChildren<TMPro.TMP_Text>(true).First(t=>t.name=="GuideName").text);
                Assert.IsFalse(hud.GuideVisible);foreach(var graphic in hudRoot.GetComponentsInChildren<Graphic>(true))Assert.IsFalse(graphic.raycastTarget,graphic.name);
            }
            finally{Object.DestroyImmediate(canvas);}
            yield return new ExitPlayMode();
        }
    }
}
