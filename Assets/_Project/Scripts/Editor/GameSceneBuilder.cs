using System.IO;
using Unity.Cinemachine;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UIElements;
using static EchoChamber.Editor.SceneBuilderUtil;

namespace EchoChamber.Editor
{
    /// <summary>Builds Game.unity (v2): the control room with the LCD that shows the Central de Feeds.</summary>
    public static class GameSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Game.unity";
        private const string Gen = "Assets/_Project/Art/Generated";
        private const string UiDir = "Assets/_Project/UI";
        private const string UiPrefabDir = "Assets/_Project/Prefabs/UI";
        private static readonly string[] UiPrefabs = { "Tooltip", "MainMenu", "PauseMenu" };
        private const string LogoPath = "Assets/_Project/UI/Logo/echo-chamber-logo.png";
        private const string CharactersDir = "Assets/_Project/Art/Characters";
        private const string CorkBoardPrefab = "Assets/_Project/Prefabs/Room/CorkBoard.prefab";

        [MenuItem("Echo Chamber/Build Game Scene (v2)")]
        public static void Build()
        {
            ResetCache();
            FeedContentImporter.ImportAll();
            FeedClipImporter.ImportAll();
            TextureGen.GenerateAll();
            Directory.CreateDirectory(Gen);
            Directory.CreateDirectory(UiDir);

            var rt = EnsureRenderTexture();
            var mat = EnsureLcdMaterial(rt);
            var panel = EnsurePanelSettings(rt);
            var sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(UiDir + "/CentralFeeds.uss");
            var content = AssetDatabase.LoadAssetAtPath<FeedContentAsset>(FeedContentImporter.AssetPath);
            var clips = AssetDatabase.LoadAssetAtPath<FeedClipCatalog>(FeedClipImporter.AssetPath);

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#1A1310");
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 40f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.34f, 0.31f, 0.33f);
            RenderSettings.fog = false;
            BuildPostProcessing();

            var room = RoomV2Builder.Build(mat, null);
            room.pendantLight.intensity = 0.9f;
            room.deskLamp.intensity = 1.3f;

            var rigGo = new GameObject("CameraRig");
            var rig = rigGo.AddComponent<CameraRig>();
            rig.mainCamera = cam;
            float cy = RoomV2Builder.DeskY + 0.11f + 0.225f + 0.03f;
            var viewDefs = new (ViewId id, Vector3 p, Vector3 l)[]
            {
                (ViewId.Home, new Vector3(0f, 1.9f, 2.25f), new Vector3(0f, 1.0f, -1.0f)),
                (ViewId.Crt, new Vector3(0f, cy, 0.3f), new Vector3(0f, cy, -0.2f)),
                (ViewId.Board, new Vector3(-0.7f, 1.52f, -0.25f), new Vector3(-1.75f, 1.5f, -0.25f)),
            };
            foreach (var vd in viewDefs)
            {
                var vgo = new GameObject("VCam_" + vd.id);
                vgo.transform.SetParent(rigGo.transform, false);
                var vcam = vgo.AddComponent<CinemachineCamera>();
                rig.views.Add(new CameraRig.View { id = vd.id, position = P(vd.p.x, vd.p.y, vd.p.z), lookAt = P(vd.l.x, vd.l.y, vd.l.z), vcam = vcam });
            }
            rig.Setup();
            foreach (var v in rig.views) v.vcam.Priority.Value = v.id == ViewId.Home ? 20 : 0;
            camGo.transform.position = rig.views[0].position;
            camGo.transform.rotation = Quaternion.LookRotation((rig.views[0].lookAt - rig.views[0].position).normalized);

            var inputGo = new GameObject("RoomInput");
            inputGo.AddComponent<RoomInput>().cam = cam;
            UiFactoryEditor.EnsureEventSystem();

            var gameGo = new GameObject("FeedGame");
            var doc = gameGo.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            var ctl = gameGo.AddComponent<FeedGameController>();
            ctl.content = content;
            ctl.clips = clips;
            ctl.document = doc;
            ctl.sheet = sheet;
            ctl.panelSettings = panel;
            ctl.screenTexture = rt;
            ctl.cam = cam;
            ctl.screenCollider = room.lcdCollider;

            ctl.logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            ctl.portraits = BuildPortraits();

            // full-screen menus (uGUI + TextMeshPro) are authored prefabs; the day flow UI lives inside the LCD
            var uiRoot = new GameObject("ScreenUI");
            foreach (var name in UiPrefabs) InstantiatePrefab(UiPrefabDir + "/" + name + ".prefab", uiRoot.transform);

            BuildCorkBoard(room.root);

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[EchoChamber] Built " + ScenePath);
        }

        private static RenderTexture EnsureRenderTexture()
        {
            string path = Gen + "/LCD.renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt != null && (rt.depth < 24 || rt.width != 2560))
            {
                AssetDatabase.DeleteAsset(path);
                rt = null;
            }
            if (rt == null)
            {
                // depth/stencil is required: UI Toolkit masks (overflow hidden, rounded corners) use the stencil buffer
                rt = new RenderTexture(2560, 1440, 24, RenderTextureFormat.ARGB32) { name = "LCD", useMipMap = false, antiAliasing = 1, filterMode = FilterMode.Bilinear };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }

        private static Material EnsureLcdMaterial(RenderTexture rt)
        {
            string path = Gen + "/LCD_Mat.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetTexture("_BaseMap", rt);
            m.SetColor("_BaseColor", Color.white);
            EditorUtility.SetDirty(m);
            return m;
        }

        private static PanelSettings EnsurePanelSettings(RenderTexture rt)
        {
            string tss = UiDir + "/FeedTheme.tss";
            if (!File.Exists(tss))
            {
                File.WriteAllText(tss, "@import url(\"unity-theme://default\");\n");
                AssetDatabase.ImportAsset(tss);
            }
            var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(tss);
            string path = UiDir + "/FeedPanelSettings.asset";
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (ps == null)
            {
                ps = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ps, path);
            }
            ps.themeStyleSheet = theme;
            ps.targetTexture = rt;
            // layout is always 1600x900 logical px, scaled to whatever the LCD texture size is (the vw/vh idea)
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = new Vector2Int(1600, 900);
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.clearColor = true;
            ps.colorClearValue = new Color(0.04f, 0.05f, 0.08f, 1f);
            EditorUtility.SetDirty(ps);
            return ps;
        }

        /// <summary>
        /// Cork board on the left wall (same place as v1), hidden until day 3. Frame and cork surface are built here;
        /// the cards come from Prefabs/Room/CorkBoard.prefab. It stays empty until the notebook exists (Phase 2).
        /// </summary>
        private static void BuildCorkBoard(Transform roomRoot)
        {
            var root = new GameObject("CorkBoardDay3");
            root.transform.SetParent(roomRoot, false);
            root.AddComponent<UnlockFromDay>().day = 3;
            var t = root.transform;
            Box("BoardFrame", new Vector3(0.06f, 0.9f, 1.26f), TextureGen.TexMat("tex_deskdark", Vector2.one, 0.7f), P(-1.77f, 1.5f, -0.25f), t);
            var anchor = new GameObject("BoardAnchor");
            anchor.transform.SetParent(t, false);
            anchor.transform.localPosition = P(-1.735f, 1.5f, -0.25f);
            anchor.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            var surface = Quad("BoardSurface", new Vector2(1.12f, 0.77f), TextureGen.TexMat("tex_cork", Vector2.one, 0.95f), Vector3.zero, anchor.transform);
            surface.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, 0.1f);
            var rc = surface.AddComponent<RoomClickable>();
            rc.action = ClickAction.Zoom;
            rc.view = ViewId.Board;
            rc.tooltip = "Quadro de cortiça (clica para ver)";
            InstantiatePrefab(CorkBoardPrefab, anchor.transform);
        }

        /// <summary>Call portraits: Dr. Valente uses the boss sprites, Sara the coworker ones (Art/Characters, file name = mood).</summary>
        private static System.Collections.Generic.List<SpeakerPortrait> BuildPortraits()
        {
            var list = new System.Collections.Generic.List<SpeakerPortrait>();
            foreach (var (speaker, folder, prefix) in new[] { ("Valente", "Boss", "boss"), ("Sara", "Coworker", "coworker") })
            {
                var p = new SpeakerPortrait { speakerContains = speaker };
                foreach (var guid in AssetDatabase.FindAssets("t:Sprite " + prefix + "-", new[] { CharactersDir + "/" + folder }))
                {
                    var path = AssetDatabase.GUIDToAssetPath(guid);
                    var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
                    string mood = Path.GetFileNameWithoutExtension(path).Substring(prefix.Length + 1);
                    p.moods.Add(new PortraitMood { name = mood, sprite = sprite });
                    if (mood == "neutral") p.normal = sprite;
                }
                list.Add(p);
            }
            return list;
        }

        private static GameObject InstantiatePrefab(string path, Transform parent)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogError("[EchoChamber] Prefab missing at " + path);
                return null;
            }
            return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
        }

        private static void BuildPostProcessing()
        {
            string path = Gen + "/GameVolumeProfile.asset";
            var profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }
            profile.components.Clear();
            profile.Add<Tonemapping>(true).mode.Override(TonemappingMode.None);
            var vig = profile.Add<Vignette>(true);
            vig.intensity.Override(0.25f);
            vig.smoothness.Override(0.5f);
            EditorUtility.SetDirty(profile);
            var go = new GameObject("Global Volume");
            var vol = go.AddComponent<Volume>();
            vol.isGlobal = true;
            vol.sharedProfile = profile;
        }
    }
}
