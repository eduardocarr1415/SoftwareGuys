using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using System.Linq;
namespace SoftwareGuys.Tests
{
    public class SeparatedParkourTests
    {
        static Bounds BoxBounds(BoxCollider box)
        {
            var bounds=new Bounds(box.transform.TransformPoint(box.center),Vector3.zero);
            for(int x=-1;x<=1;x+=2)for(int y=-1;y<=1;y+=2)for(int z=-1;z<=1;z+=2)
                bounds.Encapsulate(box.transform.TransformPoint(box.center+Vector3.Scale(box.size,new Vector3(x,y,z))*.5f));
            return bounds;
        }
        [TestCase(1)][TestCase(2)]public void NewParkourHasOpenGapsAndDownloadedComputerGoal(int level)
        {
            var root=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/SoftwareGuys/Generated/Prefabs/PF_Level0"+level+".prefab");
            var platforms=root.GetComponentsInChildren<Transform>(true);Assert.IsFalse(platforms.Any(t=>t.name.StartsWith("Track_")&&t.GetComponent<Collider>()!=null));
            Assert.AreEqual(level==1?42:0,platforms.Count(t=>t.name.StartsWith("Parkour_Pad_")));
            var pads=platforms.Where(t=>t.name.StartsWith("Final_Pad_")).OrderBy(t=>t.name).ToArray();Assert.AreEqual(18,pads.Length);
            for(int i=1;i<pads.Length;i++)
            {
                float gap=BoxBounds(pads[i].GetComponent<BoxCollider>()).min.z-BoxBounds(pads[i-1].GetComponent<BoxCollider>()).max.z;
                Assert.Greater(gap,level==1?1:.5f);Assert.Less(gap,2.1f);Assert.Less(Mathf.Abs(pads[i].position.y-pads[i-1].position.y),.3f);
                Vector3 middle=(pads[i].position+pads[i-1].position)*.5f;middle.y=-.4f;
                Assert.IsFalse(root.GetComponentsInChildren<BoxCollider>(true).Any(c=>!c.isTrigger&&BoxBounds(c).Contains(middle)),"A hidden floor bridges a final jump");
            }
            var goal=root.GetComponentsInChildren<CourseTrigger>(true).Single(t=>t.kind==TriggerKind.Finish);Assert.Greater(goal.transform.position.z,530);
            var computer=goal.GetComponentInParent<VictoryComputer>(true);Assert.NotNull(computer);Assert.IsTrue(goal.GetComponent<Collider>().isTrigger);
            Assert.GreaterOrEqual(computer.GetComponentsInChildren<MeshFilter>(true).Count(f=>AssetDatabase.GetAssetPath(f.sharedMesh).StartsWith("Assets/ThirdParty/Kenney/furniture-kit/Models/")),3);
        }
    }
}
