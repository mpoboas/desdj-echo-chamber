using Unity.Behavior;
using System.Linq;
using System.Collections.Generic;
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
    /// <summary>Builds Game.unity (v2): the basement desk (monitor, "Quem é quem" board, cork board, phone) and the street.</summary>
    public static class GameSceneBuilder
    {
        public const string ScenePath = "Assets/_Project/Scenes/Game.unity";
        private const string Gen = "Assets/_Project/Art/Generated";
        private const string UiDir = "Assets/_Project/UI";
        private const string UiPrefabDir = "Assets/_Project/Prefabs/UI";
        private static readonly string[] UiPrefabs = { "Tooltip", "MainMenu", "PauseMenu" };
        private const string LogoPath = "Assets/_Project/UI/Logo/echo-chamber-logo.png";
        private const string CharactersDir = "Assets/_Project/Art/Characters";

        [MenuItem("Echo Chamber/Build Game Scene (v2)")]
        public static void Build()
        {
            ResetCache();
            FeedContentImporter.ImportAll();
            FeedClipImporter.ImportAll();
            TextureGen.GenerateAll();
            Directory.CreateDirectory(Gen);
            Directory.CreateDirectory(UiDir);

            var monitorRt = EnsureRenderTexture("Monitor", 1440, 1080);
            var tabletRt = EnsureRenderTexture("Tablet", 960, 640);
            var tabletClipRt = EnsureRenderTexture("TabletClip", 540, 1140);
            var corkRt = EnsureRenderTexture("Cork", 1456, 1000);
            var monitorPanel = EnsurePanelSettings("FeedPanelSettings", monitorRt, new Vector2Int(1440, 1080), 0);
            var tabletPanel = EnsurePanelSettings("TabletPanelSettings", tabletRt, new Vector2Int(960, 640), 0);
            var corkPanel = EnsurePanelSettings("CorkPanelSettings", corkRt, new Vector2Int(1456, 1000), 0);
            // screen-space overlay for calls and day cards: above the room, below the uGUI menus
            var hudPanel = EnsurePanelSettings("FeedHudPanelSettings", null, new Vector2Int(1600, 900), 10);
            var sheet = AssetDatabase.LoadAssetAtPath<StyleSheet>(UiDir + "/CentralFeeds.uss");
            var content = AssetDatabase.LoadAssetAtPath<FeedContentAsset>(FeedContentImporter.AssetPath);
            var clips = AssetDatabase.LoadAssetAtPath<FeedClipCatalog>(FeedClipImporter.AssetPath);

            var faces = new List<Texture2D>();
            var faceMats = new List<Material>();
            foreach (var prof in content.content.profiles)
            {
                var face = TextureGen.Face(prof.key, Hex(prof.color));
                faces.Add(face);
                faceMats.Add(EnsureScreenMaterial("Face_" + prof.key, face, 0.92f));
            }

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var camGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var cam = camGo.AddComponent<Camera>();
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = Hex("#B9D2E6"); // the sky seen through the window
            cam.fieldOfView = 50f;
            cam.nearClipPlane = 0.05f;
            cam.farClipPlane = 40f;
            camGo.AddComponent<AudioListener>();
            camGo.AddComponent<UniversalAdditionalCameraData>().renderPostProcessing = true;

            RenderSettings.ambientMode = AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.34f, 0.31f, 0.33f);
            RenderSettings.fog = false;
            BuildPostProcessing();

            var room = RoomV2Builder.Build(new RoomV2Builder.Materials
            {
                monitorScreen = EnsureScreenMaterial("Monitor", monitorRt, 1f),
                tabletScreen = EnsureScreenMaterial("Tablet", tabletRt, 0.95f),
                profiles = content.content.profiles,
                faces = faceMats
            }, null);
            var streetPeople = BuildStreet(content.content);
            room.pendantLight.intensity = 0.9f;
            room.deskLamp.intensity = 1.3f;

            var rigGo = new GameObject("CameraRig");
            var rig = rigGo.AddComponent<CameraRig>();
            rig.mainCamera = cam;
            // the monitor close-up looks straight into its (turned) screen
            Vector3 screenPos = room.monitorScreen.parent.TransformPoint(room.monitorScreen.localPosition);
            Vector3 screenOut = room.monitorScreen.parent.forward;
            var monitorFrom = screenPos + screenOut * 0.58f;
            var viewDefs = new (ViewId id, Vector3 p, Vector3 l)[]
            {
                (ViewId.Home, new Vector3(0f, 1.9f, 2.25f), new Vector3(0f, 1.0f, -1.0f)),
                // P mirrors X, so these two are given mirrored and come out in world space
                (ViewId.Crt, P(monitorFrom.x, monitorFrom.y, monitorFrom.z), P(screenPos.x, screenPos.y, screenPos.z)),
                (ViewId.Board, new Vector3(-0.78f, 1.6f, -0.25f), new Vector3(-1.75f, 1.5f, -0.25f)),
                (ViewId.Window, new Vector3(0f, 1.75f, 1.0f), new Vector3(0f, 1.45f, -1.6f)),
                // past the glass, over the square
                (ViewId.Street, new Vector3(0f, 2.1f, -5.2f), new Vector3(0f, -0.9f, -11.6f)),
                (ViewId.Station, new Vector3(0.03f, 1.54f, 1.09f), new Vector3(0.03f, 0.93f, 0.23f)),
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
            var ctl = gameGo.AddComponent<FeedGameController>();
            ctl.content = content;
            ctl.clips = clips;
            ctl.streetPeople = streetPeople;
            ctl.document = Document("MonitorUI", gameGo.transform, monitorPanel);
            ctl.tabletDocument = Document("TabletUI", gameGo.transform, tabletPanel);
            ctl.corkDocument = Document("CorkUI", gameGo.transform, corkPanel);
            ctl.overlayDocument = Document("OverlayUI", gameGo.transform, hudPanel);
            ctl.tabletClipTexture = tabletClipRt;
            ctl.corkTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(Gen + "/tex_cork.png");
            ctl.faces = faces;
            ctl.sheet = sheet;
            ctl.panelSettings = monitorPanel;
            ctl.screenTexture = monitorRt;
            ctl.cam = cam;
            ctl.screenCollider = room.monitorCollider;
            ctl.blinds = room.blinds;
            ctl.board = room.board;
            ctl.clock = room.clock;
            ctl.calendar = room.calendar;

            ctl.logo = AssetDatabase.LoadAssetAtPath<Sprite>(LogoPath);
            ctl.portraits = BuildPortraits();

            // full-screen menus (uGUI + TextMeshPro) are authored prefabs; the day flow UI lives inside the LCD
            var uiRoot = new GameObject("ScreenUI");
            foreach (var name in UiPrefabs) InstantiatePrefab(UiPrefabDir + "/" + name + ".prefab", uiRoot.transform);

            BuildCorkBoard(room.root, EnsureScreenMaterial("Cork", corkRt, 0.85f));

            EditorSceneManager.SaveScene(scene, ScenePath);
            EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
            AssetDatabase.SaveAssets();
            EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);
            Debug.Log("[EchoChamber] Built " + ScenePath);
        }

        /// <summary>
        /// The neighbourhood outside the window, in the same scene as the room (the street lies behind the back wall).
        /// Neighbours live on their own (free run of the simulation, driven by their behaviour graphs).
        /// </summary>
        private static StreetPeople BuildStreet(FeedContent feed)
        {
            var content = AssetDatabase.LoadAssetAtPath<GameContent>(ContentImporter.ContentAssetPath);
            var tuning = AssetDatabase.LoadAssetAtPath<TuningConfig>(ContentImporter.TuningAssetPath);
            if (content == null || tuning == null)
            {
                Debug.LogError("[EchoChamber] Missing GameContent or TuningConfig; run Import Content first. The street was not built.");
                return null;
            }
            var host = new GameObject("GameManager");
            var gm = host.AddComponent<GameManager>();
            gm.content = content;
            gm.tuning = tuning;
            gm.freeRun = true;
            var street = StreetBuilder.Build(content.content, tuning.data);
            var people = SetUpNeighbours(street.agents, content.content, feed, host);

            // daylight from the street side, towards the window; the ceiling casts shadows so it stays out of the room
            var sunGo = new GameObject("Sun");
            var sun = sunGo.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = Hex("#FFF1D6");
            sun.intensity = 1.1f;
            sun.shadows = LightShadows.Soft;
            sunGo.transform.rotation = Quaternion.Euler(55f, 160f, 0f);
            return people;
        }

        private const string GraphPath = "Assets/_Project/Data/AI/NeighbourBehavior.asset";

        /// <summary>
        /// Gives each body its behaviour graph, takes away the v1 icons and clicks, and keeps a coloured circle
        /// only under the neighbours of the app.
        /// </summary>
        private static StreetPeople SetUpNeighbours(List<NeighbourAgent> bodies, ContentSet content, FeedContent feed, GameObject host)
        {
            var graph = AssetDatabase.LoadAllAssetsAtPath(GraphPath).OfType<BehaviorGraph>().FirstOrDefault();
            if (graph == null) Debug.LogWarning("[EchoChamber] No behaviour graph; the simulation moves the neighbours by itself.");
            else host.AddComponent<NeighbourBehaviorDriver>().sourceGraph = graph;

            var people = host.AddComponent<StreetPeople>();
            foreach (var body in bodies)
            {
                if (graph != null)
                {
                    var agent = body.gameObject.AddComponent<BehaviorGraphAgent>();
                    agent.Graph = graph;
                }
                if (body.iconDisc != null) Object.DestroyImmediate(body.iconDisc.gameObject);
                body.iconDisc = null;
                body.iconGlyph = null;
                var click = body.GetComponent<RoomClickable>();
                if (click != null) Object.DestroyImmediate(click);
                var hit = body.GetComponent<CapsuleCollider>();
                if (hit != null) Object.DestroyImmediate(hit);

                var ring = body.visual.Find("Ring");
                if (ring == null) continue;
                string name = content.neighbours[body.index].name;
                var profile = feed.profiles.Find(p => p.name == name);
                if (profile == null)
                {
                    Object.DestroyImmediate(ring.gameObject);
                    continue;
                }
                // a thicker disc, lifted so the paving does not cover it, readable from the window
                ring.localScale = Vector3.Scale(ring.localScale, new Vector3(1.7f, 5f, 1.7f));
                ring.localPosition = new Vector3(0f, 0.05f, 0f);
                people.known.Add(new StreetPeople.Known { key = profile.key, ring = ring.gameObject });
            }
            return people;
        }

        private static UIDocument Document(string name, Transform parent, PanelSettings panel)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            var doc = go.AddComponent<UIDocument>();
            doc.panelSettings = panel;
            return doc;
        }

        private static RenderTexture EnsureRenderTexture(string name, int width, int height)
        {
            string path = Gen + "/" + name + ".renderTexture";
            var rt = AssetDatabase.LoadAssetAtPath<RenderTexture>(path);
            if (rt != null && (rt.depth < 24 || rt.width != width || rt.height != height))
            {
                AssetDatabase.DeleteAsset(path);
                rt = null;
            }
            if (rt == null)
            {
                // depth/stencil is required: UI Toolkit masks (overflow hidden, rounded corners) use the stencil buffer
                rt = new RenderTexture(width, height, 24, RenderTextureFormat.ARGB32) { name = name, useMipMap = false, antiAliasing = 1, filterMode = FilterMode.Bilinear };
                AssetDatabase.CreateAsset(rt, path);
            }
            return rt;
        }

        private static Material EnsureScreenMaterial(string name, Texture texture, float brightness)
        {
            string path = Gen + "/" + name + "_Mat.mat";
            var m = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (m == null)
            {
                m = new Material(Shader.Find("Universal Render Pipeline/Unlit"));
                AssetDatabase.CreateAsset(m, path);
            }
            m.SetTexture("_BaseMap", texture);
            m.SetColor("_BaseColor", new Color(brightness, brightness, brightness, 1f));
            EditorUtility.SetDirty(m);
            return m;
        }

        private static PanelSettings EnsurePanelSettings(string name, RenderTexture rt, Vector2Int reference, int order)
        {
            string tss = UiDir + "/FeedTheme.tss";
            if (!File.Exists(tss))
            {
                File.WriteAllText(tss, "@import url(\"unity-theme://default\");\n");
                AssetDatabase.ImportAsset(tss);
            }
            var theme = AssetDatabase.LoadAssetAtPath<ThemeStyleSheet>(tss);
            string path = UiDir + "/" + name + ".asset";
            var ps = AssetDatabase.LoadAssetAtPath<PanelSettings>(path);
            if (ps == null)
            {
                ps = ScriptableObject.CreateInstance<PanelSettings>();
                AssetDatabase.CreateAsset(ps, path);
            }
            ps.themeStyleSheet = theme;
            ps.targetTexture = rt;
            ps.scaleMode = PanelScaleMode.ScaleWithScreenSize;
            ps.referenceResolution = reference;
            ps.screenMatchMode = PanelScreenMatchMode.MatchWidthOrHeight;
            ps.match = 0.5f;
            ps.sortingOrder = order;
            ps.clearColor = rt != null;
            ps.colorClearValue = new Color(0.04f, 0.05f, 0.08f, 1f);
            EditorUtility.SetDirty(ps);
            return ps;
        }

        /// <summary>
        /// Cork board on the left wall, there from day 1. Frame and surface are built here; the paper cards are drawn
        /// by CorkView into the surface's render texture.
        /// </summary>
        private static void BuildCorkBoard(Transform roomRoot, Material surfaceMaterial)
        {
            var root = new GameObject("CorkBoard");
            root.transform.SetParent(roomRoot, false);
            var t = root.transform;
            Box("BoardFrame", new Vector3(0.06f, 0.9f, 1.26f), TextureGen.TexMat("tex_deskdark", Vector2.one, 0.7f), P(-1.77f, 1.5f, -0.25f), t);
            var anchor = new GameObject("BoardAnchor");
            anchor.transform.SetParent(t, false);
            anchor.transform.localPosition = P(-1.735f, 1.5f, -0.25f);
            anchor.transform.localRotation = Quaternion.Euler(0f, -90f, 0f);
            var surface = Quad("BoardSurface", new Vector2(1.12f, 0.77f), surfaceMaterial, Vector3.zero, anchor.transform);
            surface.AddComponent<BoxCollider>().size = new Vector3(1f, 1f, 0.1f);
            var rc = surface.AddComponent<RoomClickable>();
            rc.action = ClickAction.Zoom;
            rc.view = ViewId.Board;
            rc.tooltip = "Quadro de cortiça (clica para ver)";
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
