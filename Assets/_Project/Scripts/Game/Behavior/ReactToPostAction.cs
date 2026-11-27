using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>The post makes the neighbour leave sooner: NeighbourRoutine.ReactToPost cuts the wait.</summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "React to Post", description: "The post makes the neighbour leave sooner (shorter wait).",
        story: "React to the post and shorten the wait", category: "Echo Chamber/Neighbour", id: "03d0a3fc092745e9be7037a02b1306c0")]
    public partial class ReactToPostAction : NeighbourAction
    {
        protected override Status OnStart()
        {
            if (!TryGetNeighbour(out var n, out var r)) return Status.Failure;
            r.ReactToPost(n);
            return Status.Success;
        }
    }
}
