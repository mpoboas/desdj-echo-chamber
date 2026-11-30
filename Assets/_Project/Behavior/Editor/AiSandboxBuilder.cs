using System.Collections.Generic;
using EchoChamber.Editor;
using Unity.Behavior;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;

namespace EchoChamber.AiEditor
{
    /// <summary>
    /// Builds Assets/_Project/Scenes/AiSandbox.unity: the street and its neighbours driven by the behaviour graph,
    /// without the control room or UI, to watch and test the AI. Not part of the build (the game scene stays Game.unity).
    /// </summary>
    public static class AiSandboxBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/AiSandbox.unity";

        public const string PanelSettingsPath = NeighbourGraphBuilder.Folder + "/AiDebugPanelSettings.asset";
        private const string ThemePath = "Assets/_Project/UI/FeedTheme.tss";

        /// <summary>Screen-space UI Toolkit panel for the AI demo overlay (own asset, the game's panels stay untouched).</summary>
        private static PanelSettings EnsureDebugPanelSettings()
        {
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(PanelSettingsPath);
            if (ps == null)
            {
                ps = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ps, PanelSettingsPath);
            }
            ps.themeStyleSheet = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(ThemePath);
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1920, 1080);
            ps.match = 1f;
            ps.sortingOrder = 20;
            EditorUtility.SetDirty(ps);
            return ps;
        }

        [MenuItem("Echo Chamber/AI/Build AI Sandbox Scene")]
        public static void Build()
        {
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentImporter.ContentAssetPath);
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(ContentImporter.TuningAssetPath);
            if (content == null || tuning == null)
            {
                Debug.LogError("[EchoChamber] Missing GameContent or TuningConfig; run Import Content first.");
                return;
            }
            BehaviorGraph graph = NeighbourGraphBuilder.Build();
            if (graph == null) return;

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var host = new GameObject("GameManager");
            var gm = host.AddComponent<GameManager>();
            gm.content = content;
            gm.tuning = tuning;
            host.AddComponent<NeighbourBehaviorDriver>();
            host.AddComponent<AiSandboxDirector>();
            var overlay = host.AddComponent<AiDebugOverlay>();
            var uiGo = new GameObject("AiDebugUI");
            uiGo.transform.SetParent(host.transform, false);
            var doc = uiGo.AddComponent<UIDocument>();
            doc.panelSettings = EnsureDebugPanelSettings();
            overlay.document = doc;

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = new Color(0.75f, 0.85f, 0.93f);
            cam.fieldOfView = 50f;
            camGo.AddComponent<UniversalAdditionalCameraData>();
            camGo.transform.position = new Vector3(0f, 4.2f, -6.5f);
            camGo.transform.LookAt(new Vector3(0f, -1f, -13.5f));

            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.intensity = 1.2f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            RenderSettings.ambientLight = new Color(0.52f, 0.56f, 0.64f);
            RenderSettings.skybox = null;

            StreetBuilder.Result street = StreetBuilder.Build(content.content, tuning.data);
            NeighbourBehaviorSetup.Attach(street.agents, graph);

            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene(), ScenePath);
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[EchoChamber] Built " + ScenePath + " with " + street.agents.Count + " neighbours");
        }
    }
}
