using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>Check: succeeds when a post reached the neighbour and they have not reacted yet.</summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Got a Post?", description: "Succeeds when a post reached the neighbour and they have not reacted yet.",
        story: "Neighbour just got a post", category: "Echo Chamber/Neighbour", id: "268a6ac377394872965cd0a1386e25bd")]
    public partial class HasNewPostAction : NeighbourAction
    {
        protected override Status OnStart()
        {
            return TryGetNeighbour(out var n, out var r) ? Check(r.HasPendingPost(n)) : Status.Failure;
        }
    }
}
