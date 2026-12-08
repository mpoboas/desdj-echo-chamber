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
        [Tooltip("Graph asset the neighbours run; used to repair broken graph instances in builds (see BehaviorGraphRepair).")]
        public BehaviorGraph sourceGraph;

        private readonly List<BehaviorGraphAgent> agents = new List<BehaviorGraphAgent>();
        private bool checkedGraphs;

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
            checkedGraphs = false;
        }

        /// <summary>Runs once before the first tick, when every agent has cloned its graph (their Awake has run).</summary>
        private void RepairGraphs()
        {
            checkedGraphs = true;
            int repaired = 0;
            foreach (var agent in agents)
                if (BehaviorGraphRepair.RepairIfBroken(agent, Source())) repaired++;
            if (repaired > 0) Debug.Log($"[NeighbourBehaviorDriver] Repaired {repaired} graph instances from the source asset.");
        }

        /// <summary>The graph asset the agents were given: the serialized one, or the loaded graph that is not broken.</summary>
        private BehaviorGraph Source()
        {
            if (sourceGraph != null) return sourceGraph;
            foreach (var g in Resources.FindObjectsOfTypeAll<BehaviorGraph>())
                if (!g.name.EndsWith("(Clone)") && !BehaviorGraphRepair.IsBroken(g)) return sourceGraph = g;
            return null;
        }

        private void Claim()
        {
            var sim = GameManager.Instance != null ? GameManager.Instance.Sim : null;
            if (sim != null) sim.Routine.ExternalControl = agents.Count > 0;
        }

        private void Update()
        {
            if (!checkedGraphs) RepairGraphs();
            for (int i = 0; i < agents.Count; i++)
                if (agents[i] != null) agents[i].Update();
        }
    }
}
