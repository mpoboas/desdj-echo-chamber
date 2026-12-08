using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using Unity.Behavior;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Works around a player-only problem with Unity Behavior 1.0.16 on Unity 6000.6: BehaviorGraphAgent clones its
    /// graph with ScriptableObject.Instantiate, and in builds the clone's [SerializeReference] node tree comes out
    /// wrong (null children, children pointing back at the root). The source asset loads fine, and in the Editor
    /// the clone is fine too. When a clone is broken, its data is copied again from the source asset through
    /// JsonUtility (another serialization path, which keeps the references) and the instance is initialised again.
    /// </summary>
    public static class BehaviorGraphRepair
    {
        private const BindingFlags Any = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance;

        /// <summary>True if the agent's graph instance is broken and was repaired from the source asset.</summary>
        public static bool RepairIfBroken(BehaviorGraphAgent agent, BehaviorGraph source)
        {
            BehaviorGraph instance = agent != null ? agent.Graph : null;
            if (instance == null || source == null || instance == source || !IsBroken(instance)) return false;

            JsonUtility.FromJsonOverwrite(JsonUtility.ToJson(source), instance);
            typeof(BehaviorGraph).GetMethod("InitializeInstance", Any)?.Invoke(instance, new object[] { agent.gameObject });
            typeof(BehaviorGraphAgent).GetMethod("ApplyBlackboardOverrides", Any)?.Invoke(agent, null);
            return !IsBroken(instance);
        }

        /// <summary>A tree is broken when a node is missing or a node is reached twice (a child pointing back up).</summary>
        public static bool IsBroken(BehaviorGraph graph)
        {
            Node root = Root(graph);
            if (root == null) return true;
            var seen = new HashSet<Node>();
            var stack = new Stack<Node>();
            stack.Push(root);
            while (stack.Count > 0)
            {
                Node n = stack.Pop();
                if (n == null || !seen.Add(n)) return true;
                if (n is Composite c)
                {
                    if (c.Children == null) return true;
                    foreach (Node child in c.Children) stack.Push(child);
                }
                else if (n is Modifier m && m.Child != null) stack.Push(m.Child);
            }
            return false;
        }

        private static Node Root(BehaviorGraph graph)
        {
            var modules = typeof(BehaviorGraph).GetField("Graphs", Any)?.GetValue(graph) as IList;
            if (modules == null || modules.Count == 0 || modules[0] == null) return null;
            return modules[0].GetType().GetField("Root", Any)?.GetValue(modules[0]) as Node;
        }
    }
}
