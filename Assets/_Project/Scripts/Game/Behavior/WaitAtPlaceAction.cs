using System;
using Unity.Behavior;
using Unity.Properties;

namespace EchoChamber
{
    /// <summary>
    /// Stays at the place while the simulation counts the wait down (on the simulation clock, so time scale
    /// and phases are respected). Ends as soon as there is something to do: a post arrived or the wait is over.
    /// </summary>
    [Serializable, GeneratePropertyBag]
    [NodeDescription(name: "Wait at Place", description: "Stays at the place until a post arrives or the wait is over.",
        story: "Stay at the place", category: "Echo Chamber/Neighbour", id: "ad0f3a8a90224dfa9f2c7251895cc6ea")]
    public partial class WaitAtPlaceAction : NeighbourAction
    {
        protected override Status OnStart() => OnUpdate();

        protected override Status OnUpdate()
        {
            if (!TryGetNeighbour(out var n, out var r)) return Status.Failure;
            bool somethingToDo = r.IsWalking(n) || r.HasPendingPost(n) || r.IsWaitOver(n);
            return somethingToDo ? Status.Success : Status.Running;
        }
    }
}
