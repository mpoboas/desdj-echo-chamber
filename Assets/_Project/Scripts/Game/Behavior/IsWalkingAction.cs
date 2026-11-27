using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>Check: succeeds while the neighbour is on the way to a place.</summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Is Walking?", description: "Succeeds while the neighbour is on the way to a place.",
        story: "Neighbour is on the way", category: "Echo Chamber/Neighbour", id: "d94cd37026104fe992856bb0e56808af")]
    public partial class IsWalkingAction : NeighbourAction
    {
        protected override Status OnStart()
        {
            return TryGetNeighbour(out var n, out var r) ? Check(r.IsWalking(n)) : Status.Failure;
        }
    }
}
