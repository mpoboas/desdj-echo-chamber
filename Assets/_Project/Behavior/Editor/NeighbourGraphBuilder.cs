using System;
using System.Linq;
using Unity.Behavior;
using Unity.Behavior.GraphFramework;
using UnityEditor;
using UnityEngine;

namespace EchoChamber.AiEditor
{
    /// <summary>
    /// Builds the neighbour behaviour graph asset from code, so it can be rebuilt and reviewed like the scenes.
    /// Lives outside any asmdef (Assembly-CSharp-Editor) because the Unity Behavior authoring API is internal
    /// and only exposed to that assembly.
    ///
    /// On Start (repeat, once per frame)
    ///   Try In Order
    ///     Sequence: Is Walking?  -> Follow Route
    ///     Sequence: Got a Post?  -> React to Post
    ///     Sequence: Wait Over?   -> Choose Next Place (UtilityBrain)
    ///     Wait at Place
    /// </summary>
    public static class NeighbourGraphBuilder
    {
        public const string Folder = "Assets/_Project/Data/AI";
        public const string GraphPath = Folder + "/NeighbourBehavior.asset";

        [MenuItem("Echo Chamber/AI/Build Neighbour Behavior Graph")]
        public static void BuildMenu()
        {
            Build();
        }

        public static BehaviorGraph Build()
        {
            System.IO.Directory.CreateDirectory(Folder);
            AssetDatabase.DeleteAsset(GraphPath);

            var graph = ScriptableObject.CreateInstance<BehaviorAuthoringGraph>();
            graph.name = "NeighbourBehavior";
            AssetDatabase.CreateAsset(graph, GraphPath);
            graph.ValidateAsset(); // creates the blackboard and the On Start root

            var start = graph.Roots.OfType<StartNodeModel>().First();
            start.Repeat = true;
            start.Position = new Vector2(0f, 0f);

            // Children run left to right (the package sorts them by X).
            NodeModel tryInOrder = Add(graph, typeof(SelectorComposite), new Vector2(0f, 140f), start);

            NodeModel walking = Add(graph, typeof(SequenceComposite), new Vector2(-1000f, 300f), tryInOrder);
            Add(graph, typeof(IsWalkingAction), new Vector2(-1180f, 480f), walking);
            Add(graph, typeof(FollowRouteAction), new Vector2(-820f, 480f), walking);

            NodeModel post = Add(graph, typeof(SequenceComposite), new Vector2(-250f, 300f), tryInOrder);
            Add(graph, typeof(HasNewPostAction), new Vector2(-430f, 480f), post);
            Add(graph, typeof(ReactToPostAction), new Vector2(-70f, 480f), post);

            NodeModel decide = Add(graph, typeof(SequenceComposite), new Vector2(500f, 300f), tryInOrder);
            Add(graph, typeof(IsWaitOverAction), new Vector2(320f, 480f), decide);
            Add(graph, typeof(ChooseNextPlaceAction), new Vector2(680f, 480f), decide);

            Add(graph, typeof(WaitAtPlaceAction), new Vector2(1100f, 300f), tryInOrder);

            BehaviorGraph runtime = graph.BuildRuntimeGraph(true);
            graph.SaveAsset();
            AssetDatabase.SaveAssets();
            if (runtime == null) Debug.LogError("[EchoChamber] Neighbour behaviour graph did not build.");
            else Debug.Log("[EchoChamber] Built " + GraphPath);
            return runtime;
        }

        public static BehaviorGraph Load()
        {
            return AssetDatabase.LoadAllAssetsAtPath(GraphPath).OfType<BehaviorGraph>().FirstOrDefault();
        }

        private static NodeModel Add(BehaviorAuthoringGraph graph, Type runtimeType, Vector2 position, NodeModel parent)
        {
            NodeInfo info = Unity.Behavior.NodeRegistry.GetInfo(runtimeType);
            if (info == null) throw new InvalidOperationException("Node type not registered: " + runtimeType.Name);
            PortModel port = parent.OutputPortModels.First();
            return graph.CreateNode(info.ModelType, position, port, new object[] { info });
        }
    }
}
