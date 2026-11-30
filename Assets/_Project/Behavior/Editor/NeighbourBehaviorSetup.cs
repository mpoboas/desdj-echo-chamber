using System.Collections.Generic;
using Unity.Behavior;
using UnityEditor;

namespace EchoChamber.AiEditor
{
    /// <summary>
    /// Gives each neighbour body a BehaviorGraphAgent running the neighbour graph. A scene also needs one
    /// NeighbourBehaviorDriver (on the GameManager) to hand the cycle to the graphs.
    /// Meant to be called by any scene builder that creates the street (one line).
    /// </summary>
    public static class NeighbourBehaviorSetup
    {
        public static void Attach(IEnumerable<NeighbourAgent> bodies, BehaviorGraph graph)
        {
            foreach (var body in bodies)
            {
                var agent = body.GetComponent<BehaviorGraphAgent>();
                if (agent == null) agent = body.gameObject.AddComponent<BehaviorGraphAgent>();
                agent.Graph = graph;
                EditorUtility.SetDirty(agent);
            }
        }
    }
}
