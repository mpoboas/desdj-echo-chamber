using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>
    /// Runs until the neighbour reaches the place. The simulation moves the logical position along the route
    /// and the NeighbourAgent follows it on the NavMesh with its NavMeshAgent.
    /// </summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Follow Route", description: "Runs until the neighbour reaches the place (NavMeshAgent follows the route).",
        story: "Walk to the chosen place on the NavMesh", category: "Echo Chamber/Neighbour", id: "a05718cc9704497f82b563d8318eaca3")]
    public partial class FollowRouteAction : NeighbourAction
    {
        protected override Status OnStart() => OnUpdate();

        protected override Status OnUpdate()
        {
            if (!TryGetNeighbour(out var n, out var r)) return Status.Failure;
            return r.IsWalking(n) ? Status.Running : Status.Success;
        }
    }
}
