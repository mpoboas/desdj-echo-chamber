using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>Check: succeeds when the time at the current place is over.</summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Wait Over?", description: "Succeeds when the time at the current place is over.",
        story: "Time at this place is over", category: "Echo Chamber/Neighbour", id: "c72dbde255694859888c67d457b4f7b2")]
    public partial class IsWaitOverAction : NeighbourAction
    {
        protected override Status OnStart()
        {
            return TryGetNeighbour(out var n, out var r) ? Check(r.IsWaitOver(n)) : Status.Failure;
        }
    }
}
