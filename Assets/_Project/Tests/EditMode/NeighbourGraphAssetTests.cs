using System.IO;
using NUnit.Framework;
using UnityEditor;

namespace EchoChamber.Tests
{
    public class NeighbourGraphAssetTests
    {
        private const string AssetPath = "Assets/_Project/Data/AI/NeighbourBehavior.asset";

        /// <summary>The runtime graph section: from the runtime Start node up to the editor debug info.</summary>
        private static string RuntimeSection()
        {
            string text = File.ReadAllText(AssetPath);
            int start = text.IndexOf("class: Start,");
            Assert.GreaterOrEqual(start, 0, "runtime Start node not found");
            int end = text.IndexOf("BehaviorGraphDebugInfo", start);
            if (end < 0) end = text.Length;
            return text.Substring(start, end - start);
        }

        [Test]
        public void AssetExistsAndHoldsABehaviorGraph()
        {
            Assert.IsTrue(File.Exists(AssetPath), "missing " + AssetPath);
            bool found = false;
            foreach (var o in AssetDatabase.LoadAllAssetsAtPath(AssetPath))
            {
                if (o != null && o.GetType().Name == "BehaviorGraph") found = true;
            }
            Assert.IsTrue(found, "no BehaviorGraph sub-asset in " + AssetPath);
        }

        [Test]
        public void RuntimeSectionContainsTheNodesInOrder()
        {
            string section = RuntimeSection();
            string[] ordered =
            {
                "class: Start,",
                "class: SelectorComposite,",
                "class: IsWalkingAction,",
                "class: FollowRouteAction,",
                "class: HasNewPostAction,",
                "class: ReactToPostAction,",
                "class: IsWaitOverAction,",
                "class: ChooseNextPlaceAction,"
            };
            int last = -1;
            foreach (string token in ordered)
            {
                int at = section.IndexOf(token);
                Assert.GreaterOrEqual(at, 0, token + " missing from the runtime section");
                Assert.Greater(at, last, token + " is out of order");
                last = at;
            }
            StringAssert.Contains("class: WaitAtPlaceAction,", section);
        }

        [Test]
        public void StartNodeRepeats()
        {
            string section = RuntimeSection();
            int start = section.IndexOf("class: Start,");
            int next = section.IndexOf("- rid:", start);
            string startNode = next < 0 ? section.Substring(start) : section.Substring(start, next - start);
            StringAssert.Contains("Repeat: 1", startNode);
        }
    }
}
