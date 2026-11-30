using System.Collections.Generic;
using Unity.Behavior;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Hands the neighbours' life cycle to their Unity Behavior graphs.
    ///
    /// While enabled, the simulation stops reacting and deciding on its own (NeighbourRoutine.ExternalControl)
    /// and every frame, right after GameManager ticks the simulation, this ticks each BehaviorGraphAgent in
    /// neighbour order. The fixed order keeps the seeded random draws of the decisions in a stable order.
    /// When disabled, or when there is no graph, the simulation runs the same cycle by itself.
    /// </summary>
    [DefaultExecutionOrder(-40)]
    public class NeighbourBehaviorDriver : MonoBehaviour
    {
        private readonly List<BehaviorGraphAgent> agents = new List<BehaviorGraphAgent>();

        public int AgentCount => agents.Count;

        private void OnEnable()
        {
            GameManager.SimulationCreated += Claim;
            Collect();
            Claim();
        }

        private void OnDisable()
        {
            GameManager.SimulationCreated -= Claim;
            var sim = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            // The simulation takes the cycle back. The agents stay disabled so the graphs never run alongside it.
            if (sim != null) sim.Routine.ExternalControl = false;
            agents.Clear();
        }

        /// <summary>Finds the graph agents of the neighbours, sorted by neighbour index, and ticks them by hand.</summary>
        private void Collect()
        {
            agents.Clear();
            var bodies = FindObjectsByType<NeighbourAgent>(FindObjectsInactive.Exclude);
            System.Array.Sort(bodies, (x, y) => x.index.CompareTo(y.index));
            foreach (var body in bodies)
            {
                var agent = body.GetComponent<BehaviorGraphAgent>();
                if (agent == null || agent.Graph == null) continue;
                agent.enabled = false; // no automatic Update: ticked in order below
                agents.Add(agent);
            }
        }

        private void Claim()
        {
            var sim = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            if (sim != null) sim.Routine.ExternalControl = agents.Count > 0;
        }

        private void Update()
        {
            for (int i = 0; i < agents.Count; i++)
                if (agents[i] != null) agents[i].Update();
        }
    }
}
