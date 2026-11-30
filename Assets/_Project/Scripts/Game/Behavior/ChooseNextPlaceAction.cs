using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>
    /// Decision node: calls the UtilityBrain (through NeighbourRoutine.Decide) to score every action and pick the
    /// best one, then starts the route to that place. All the maths and randomness stay in the simulation.
    /// </summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Choose Next Place", description: "Asks the UtilityBrain for the best action and starts the route.",
        story: "Ask the UtilityBrain where to go next", category: "Echo Chamber/Neighbour", id: "61603db5d84248d3929b9075e1c96ddf")]
    public partial class ChooseNextPlaceAction : NeighbourAction
    {
        protected override Status OnStart()
        {
            if (!TryGetNeighbour(out var n, out var r)) return Status.Failure;
            r.Decide(n);
            return Status.Success;
        }
    }
}
