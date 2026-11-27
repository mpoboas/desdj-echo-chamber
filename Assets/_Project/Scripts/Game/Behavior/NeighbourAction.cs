using System;
using Unity.Behavior;

namespace EchoChamber
{
    /// <summary>
    /// Base of the neighbour nodes of the behaviour graph. A thin presentation layer: it finds the neighbour of
    /// the GameObject that runs the graph and calls the pure C# simulation (NeighbourRoutine, UtilityBrain).
    /// It never decides anything by itself and never draws random numbers.
    /// </summary>
    [Serializable]
    public abstract class NeighbourAction : Unity.Behavior.Action
    {
        /// <summary>Neighbour and routine of this graph, or false if the simulation is not running.</summary>
        protected bool TryGetNeighbour(out Neighbour neighbour, out NeighbourRoutine routine)
        {
            neighbour = null;
            routine = null;
            if (GameObject == null) return false;
            var agent = GameObject.GetComponent<NeighbourAgent>();
            if (agent == null) return false;
            neighbour = agent.State;
            routine = GameManager.Instance != null && GameManager.Instance.Sim != null ? GameManager.Instance.Sim.Routine : null;
            // Only act when a NeighbourBehaviorDriver handed the cycle to the graphs; otherwise the simulation
            // runs it by itself and the graph must not decide a second time.
            return neighbour != null && routine != null && routine.ExternalControl;
        }

        protected static Node.Status Check(bool condition) => condition ? Node.Status.Success : Node.Status.Failure;
    }
}
