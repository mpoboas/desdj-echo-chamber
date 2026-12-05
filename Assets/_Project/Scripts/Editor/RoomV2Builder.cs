using System.Collections.Generic;
using UnityEngine;
using static EchoChamber.Editor.SceneBuilderUtil;

namespace EchoChamber.Editor
{
    /// <summary>Builds the control room (basement) with the interactive desk objects, from the prototype layout.</summary>
    public static class RoomV2Builder
    {
        public const float DeskY = 0.8f;
        public const float MonitorWidth = 0.6f, MonitorHeight = 0.45f;
        public const float TabletWidth = 0.42f, TabletHeight = 0.28f;

        /// <summary>Screen materials and per neighbour data, prepared by the scene builder.</summary>
        public class Materials
        {
            public Material monitorScreen;
            public Material tabletScreen;
            public List<FeedProfile> profiles;
            public List<Material> faces;
        }

        public class Result
        {
            public Transform root;
            public Light pendantLight;
            public Light deskLamp;
            public Light monitorGlow;
            public BoxCollider monitorCollider;
            public Transform monitorScreen;
            public GuessBoardView board;
            public Transform tabletScreen;
            public DeskClockView clock;
            public DeskCalendarView calendar;
            public WindowBlinds blinds;
        }

        private static Transform G(string name, Transform parent, Vector3 protoPos, float rotY = 0f)
        {
            var g = new GameObject(name);
            g.transform.SetParent(parent, false);
            g.transform.localPosition = P(protoPos.x, protoPos.y, protoPos.z);
            g.transform.localRotation = Quaternion.Euler(0f, -rotY * Mathf.Rad2Deg, 0f);
            return g.transform;
        }

        private static GameObject B(string name, Transform parent, Vector3 size, Vector3 pos, Material m, bool shadow = true)
        {
            return Box(name, size, m, P(pos.x, pos.y, pos.z), parent, shadow);
        }

        private static GameObject Hit(GameObject host, Vector3 size, Vector3 center, ClickAction action, string tip, ViewId view = ViewId.Home, PostCategory cat = PostCategory.Sens)
        {
            var col = host.AddComponent<BoxCollider>();
            col.size = size;
            col.center = center;
            var rc = host.AddComponent<RoomClickable>();
            rc.action = action;
            rc.tooltip = tip;
            rc.view = view;
            rc.category = cat;
            return host;
        }

        private static GameObject FlatText(string name, string text, Transform parent, Vector3 localPos, float charSize, string colHex,
                                           TextAnchor anchor = TextAnchor.MiddleCenter, float yaw = 0f)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            // lying on a horizontal surface, readable from the player seat (+Z side looking towards -Z)
            go.transform.localRotation = Quaternion.Euler(90f, 180f + yaw, 0f);
            var tm = go.AddComponent<TextMesh>();
            tm.font = DefaultFont();
            go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = charSize;
            tm.anchor = anchor;
            tm.alignment = TextAlignment.Center;
            tm.color = Hex(colHex);
            return go;
        }

        public static Result Build(Materials mats, Transform parent)
        {
            var res = new Result();
            var root = new GameObject("Room");
            root.transform.SetParent(parent, false);
            res.root = root.transform;
            var t = root.transform;
            float dy = DeskY;

            var wallMat = TextureGen.TexMat("tex_wallpaper", new Vector2(6, 4), 0.9f);
            var wainMat = TextureGen.TexMat("tex_wainscot", new Vector2(5, 1), 0.7f);
            var floorMat = TextureGen.TexMat("tex_floor", new Vector2(3, 3), 0.6f);
            var ceilMat = TextureGen.TexMat("tex_ceiling", new Vector2(4, 4), 0.9f);
            var deskMat = TextureGen.TexMat("tex_desk", Vector2.one, 0.55f);
            var deskDark = TextureGen.TexMat("tex_deskdark", Vector2.one, 0.7f);
            var trim = Mat("#E6D6B8", 0.6f);
            var pipe = Mat("#8E97A6", 0.35f, 0.7f);
            var plasticDark = Mat("#24262E", 0.5f);
            var beige = Mat("#E0D6BD", 0.55f);
            var beigeDark = Mat("#BFB399", 0.6f);

            // structure
            B("Floor", t, new Vector3(5f, 0.05f, 4.6f), new Vector3(0f, -0.025f, 0.4f), floorMat, false);
            B("Ceiling", t, new Vector3(5f, 0.06f, 4.6f), new Vector3(0f, 3.03f, 0.4f), ceilMat);
            for (int i = 0; i < 4; i++) B("Beam", t, new Vector3(0.14f, 0.16f, 4.6f), new Vector3(-1.5f + i, 2.93f, 0.4f), deskDark);
            B("WainBack", t, new Vector3(5.7f, 0.75f, 0.12f), new Vector3(0f, 0.375f, -1.6f), wainMat);
            B("WallBackL", t, new Vector3(1.6f, 2.25f, 0.12f), new Vector3(-2.05f, 1.875f, -1.6f), wallMat);
            B("WallBackR", t, new Vector3(1.6f, 2.25f, 0.12f), new Vector3(2.05f, 1.875f, -1.6f), wallMat);
            B("WallBackTop", t, new Vector3(2.5f, 0.7f, 0.12f), new Vector3(0f, 2.65f, -1.6f), wallMat);
            B("TrimBack1", t, new Vector3(5.7f, 0.05f, 0.03f), new Vector3(0f, 0.77f, -1.53f), trim, false);
            B("TrimBack2", t, new Vector3(5.7f, 0.09f, 0.03f), new Vector3(0f, 0.045f, -1.53f), trim, false);
            foreach (float sx in new[] { -1.85f, 1.85f })
            {
                float s = Mathf.Sign(sx);
                B("WallSide", t, new Vector3(0.12f, 2.25f, 4.4f), new Vector3(sx, 1.875f, 0.6f), wallMat);
                B("WainSide", t, new Vector3(0.12f, 0.75f, 4.4f), new Vector3(sx, 0.375f, 0.6f), wainMat);
                B("TrimSide1", t, new Vector3(0.03f, 0.05f, 4.4f), new Vector3(sx - s * 0.07f, 0.77f, 0.6f), trim, false);
                B("TrimSide2", t, new Vector3(0.03f, 0.09f, 4.4f), new Vector3(sx - s * 0.07f, 0.045f, 0.6f), trim, false);
                B("TrimSide3", t, new Vector3(0.03f, 0.07f, 4.4f), new Vector3(sx - s * 0.07f, 2.88f, 0.6f), trim, false);
            }

            // window
            var frameMat = Mat("#9C4B32", 0.55f);
            B("Sill", t, new Vector3(2.66f, 0.07f, 0.36f), new Vector3(0f, 0.72f, -1.48f), trim);
            B("FrameTop", t, new Vector3(2.62f, 0.08f, 0.2f), new Vector3(0f, 2.31f, -1.58f), frameMat);
            B("FrameL", t, new Vector3(0.09f, 1.6f, 0.22f), new Vector3(-1.29f, 1.52f, -1.58f), frameMat);
            B("FrameR", t, new Vector3(0.09f, 1.6f, 0.22f), new Vector3(1.29f, 1.52f, -1.58f), frameMat);
            B("MullionV", t, new Vector3(0.035f, 1.56f, 0.05f), new Vector3(0f, 1.52f, -1.6f), frameMat);
            B("MullionH", t, new Vector3(2.5f, 0.03f, 0.05f), new Vector3(0f, 1.6f, -1.6f), frameMat);
            var glass = Quad("Glass", new Vector2(2.5f, 1.55f), Mat("#CFE3FF", 0.03f, 0f, null, 1f, 0.07f), P(0f, 1.52f, -1.62f), t);

            // clicking the window looks at the street up close
            var look = new GameObject("WindowHit");
            look.transform.SetParent(t, false);
            look.transform.position = P(0f, 1.52f, -1.5f);
            look.AddComponent<BoxCollider>().size = new Vector3(2.5f, 1.55f, 0.02f);
            var lookClick = look.AddComponent<RoomClickable>();
            lookClick.action = ClickAction.LookOutside;
            lookClick.view = ViewId.Window;
            lookClick.tooltip = "Janela (clica para ver a rua)";

            // blinds (closed on days 1 and 2): horizontal slats over the whole window, pulled up by WindowBlinds
            {
                var slatMat = Mat("#CDBF9E", 0.9f);
                var slatDark = Mat("#8C7F66", 0.9f);
                var blindsGo = new GameObject("Blinds");
                blindsGo.transform.SetParent(t, false);
                res.blinds = blindsGo.AddComponent<WindowBlinds>();
                for (int i = 0; i < 26; i++)
                {
                    float y = 0.79f + i * 0.0595f;
                    var slat = B("Slat", blindsGo.transform, new Vector3(2.5f, 0.05f, 0.012f), new Vector3(0f, y, -1.515f), i % 2 == 0 ? slatMat : slatDark, false);
                    res.blinds.slats.Add(slat.transform);
                }
                B("BlindsHeadrail", t, new Vector3(2.56f, 0.05f, 0.04f), new Vector3(0f, 2.31f, -1.5f), slatDark);
            }
            B("Blind", t, new Vector3(2.56f, 0.18f, 0.02f), new Vector3(0f, 2.2f, -1.47f), Mat("#E9DCC0", 0.95f));
            var rod = Cyl("BlindRod", 0.035f, 0.035f, 2.64f, Mat("#CDBE9E"), P(0f, 2.29f, -1.47f), t);
            rod.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            Cyl("BlindString", 0.006f, 0.006f, 0.25f, Mat("#7A6A55"), P(0.9f, 1.83f, -1.46f), t);
            Sphere("BlindPull", 0.014f, Mat("#7A6A55"), P(0.9f, 1.7f, -1.46f), t, false);

            // pendant lamp
            var pend = G("Pendant", t, new Vector3(0.15f, 3f, 0.25f));
            Cyl("Cord", 0.004f, 0.004f, 0.62f, Mat("#222222"), P(0f, -0.31f, 0f), pend);
            Cyl("Shade", 0.1f, 0.1f, 0.14f, Mat("#2E4A3F", 0.5f, 0.3f), P(0f, -0.66f, 0f), pend);
            Sphere("Bulb", 0.045f, Unlit("#FFE2B0"), P(0f, -0.71f, 0f), pend);
            var pl = new GameObject("PendantLight").AddComponent<Light>();
            pl.transform.SetParent(t, false);
            pl.transform.localPosition = P(0.15f, 2.25f, 0.25f);
            pl.type = LightType.Point;
            pl.color = Hex("#FFC98A");
            pl.range = 5f;
            pl.intensity = 0.55f;
            pl.shadows = LightShadows.None;
            res.pendantLight = pl;

            // pipes along the left wall
            var p1 = Cyl("Pipe1", 0.03f, 0.03f, 4.4f, pipe, P(-1.72f, 2.72f, 0.6f), t);
            p1.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            var p2 = Cyl("Pipe2", 0.02f, 0.02f, 4.4f, Mat("#B86B3E", 0.4f, 0.6f), P(-1.72f, 2.62f, 0.6f), t);
            p2.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            foreach (float z in new[] { -1.2f, -0.2f, 0.8f }) B("PipeClamp", t, new Vector3(0.08f, 0.12f, 0.03f), new Vector3(-1.75f, 2.68f, z), pipe);
            B("FuseBox", t, new Vector3(0.04f, 0.36f, 0.28f), new Vector3(1.77f, 2.25f, 1.15f), Mat("#B9BDB4", 0.5f, 0.3f));
            var fuseLab = Label("FuseLabel", "230V", new Vector2(0.12f, 0.05f), "#F2C230", "#1E2333", P(1.745f, 2.33f, 1.15f), t, 0.6f);
            fuseLab.transform.localRotation = Quaternion.Euler(0f, 90f, 0f);

            // desk
            B("DeskTop", t, new Vector3(2.95f, 0.07f, 1.45f), new Vector3(0f, 0.765f, 0.05f), deskMat);
            B("DeskFront", t, new Vector3(2.85f, 0.12f, 0.05f), new Vector3(0f, 0.67f, 0.74f), deskDark);
            foreach (float x in new[] { -1.1f, 1.1f })
            {
                B("Pedestal", t, new Vector3(0.6f, 0.66f, 1.3f), new Vector3(x, 0.33f, 0.05f), deskDark);
                for (int i = 0; i < 3; i++)
                {
                    B("Drawer", t, new Vector3(0.54f, 0.18f, 0.02f), new Vector3(x, 0.13f + i * 0.2f, 0.71f), deskMat);
                    B("Handle", t, new Vector3(0.12f, 0.015f, 0.02f), new Vector3(x, 0.16f + i * 0.2f, 0.73f), Mat("#C9A86A", 0.3f, 0.8f));
                }
            }
            Box("DeskMat", new Vector3(1.0f, 0.006f, 0.62f), TextureGen.TexMat("tex_mat", Vector2.one, 0.85f), P(0f, dy + 0.003f, 0.3f), t, false);


            BuildMonitor(res, t, mats.monitorScreen);
            BuildStation(res, t, mats);
            BuildClock(res, t);
            BuildCalendar(res, t);

            // phone
            var phone = G("Phone", t, new Vector3(0.7f, dy, -0.14f), -0.35f);
            phone.localScale = Vector3.one * 1.15f;
            var pbase = B("PhoneBase", phone, new Vector3(0.2f, 0.09f, 0.2f), new Vector3(0f, 0.045f, 0f), Mat("#B83227", 0.3f));
            Hit(pbase, Vector3.one, Vector3.zero, ClickAction.Phone, "Telefone");
            
            var dial = Cyl("Dial", 0.055f, 0.055f, 0.01f, Mat("#F1ECE0", 0.4f), P(0f, 0.095f, 0.03f), phone);
            dial.transform.localRotation = Quaternion.Euler(10f, 0f, 0f);
            var handset = G("Handset", phone, new Vector3(0f, 0.115f, -0.005f));
            
            var hmat = Mat("#B83227", 0.3f);
            var hb = Cyl("HandsetBar", 0.017f, 0.017f, 0.24f, hmat, Vector3.zero, handset);
            hb.transform.localRotation = Quaternion.Euler(0f, 0f, 90f);
            foreach (float x in new[] { -0.12f, 0.12f }) Cyl("HandsetCup", 0.03f, 0.024f, 0.035f, hmat, P(x, -0.005f, 0f), handset);
            Hit(handset.gameObject, new Vector3(0.3f, 0.08f, 0.08f), Vector3.zero, ClickAction.Phone, "Telefone");
            handset.gameObject.AddComponent<PhoneView>().handset = handset;

            // desk clutter
            Cyl("PenCup", 0.045f, 0.04f, 0.11f, Mat("#E8B53A", 0.5f), P(1.22f, dy + 0.055f, 0.3f), t);
            string[] penCols = { "#C0392B", "#2980B9", "#27AE60", "#8E44AD", "#1E2333" };
            for (int i = 0; i < 5; i++)
            {
                var pen = Cyl("Pen", 0.005f, 0.005f, 0.19f, Mat(penCols[i]), P(1.22f + (i - 2) * 0.01f, dy + 0.14f, 0.3f + (i % 2 - 0.5f) * 0.02f), t, false);
                pen.transform.localRotation = Quaternion.Euler((i - 2) * 6f, 0f, (i - 2) * 5f);
            }
            var nb = B("Notebook", t, new Vector3(0.2f, 0.016f, 0.26f), new Vector3(0.1f, dy + 0.008f, -0.45f), Mat("#2E4A3F", 0.7f));
            nb.transform.localRotation = Quaternion.Euler(0f, 0.3f * Mathf.Rad2Deg, 0f);
            var pg = B("NotebookPage", t, new Vector3(0.19f, 0.004f, 0.25f), new Vector3(0.1f, dy + 0.018f, -0.45f), Mat("#F4F0E6", 0.95f));
            pg.transform.localRotation = Quaternion.Euler(0f, 0.3f * Mathf.Rad2Deg, 0f);

            // KayKit furniture
            var cab = Inst("kk-cabinet_medium", t, new InstOptions { length = 0.84f, pos = new Vector3(1.57f, 0f, -1.12f), rotY = -Mathf.PI / 2f });
            float cabTop = 1.0f;
            if (cab != null)
            {
                cabTop = RendererTop(cab);
                
            }
            float ShelfTop(float y, float z)
            {
                var w = Inst("kk-shelf_A_small", t, new InstOptions { length = 0.6f, pos = new Vector3(1.66f, y, z), rotY = -Mathf.PI / 2f });
                return w != null ? RendererTop(w) : y + 0.03f;
            }
            float t1 = ShelfTop(1.36f, -1.05f), t2 = ShelfTop(1.84f, -1.05f);
            Inst("kk-book_set", t, new InstOptions { height = 0.15f, pos = new Vector3(1.68f, t1, -0.98f), rotY = -Mathf.PI / 2f });
            Inst("kk-cactus_small_A", t, new InstOptions { height = 0.12f, pos = new Vector3(1.68f, t1, -1.22f) });
            Inst("kk-jar_A_small", t, new InstOptions { height = 0.1f, pos = new Vector3(1.68f, t2, -1.2f) });
            Inst("kk-book_single", t, new InstOptions { height = 0.14f, pos = new Vector3(1.68f, t2, -1.05f), rotY = -Mathf.PI / 2f + 0.3f });
            Inst("plant", t, new InstOptions { height = 0.24f, pos = new Vector3(1.68f, t2, -0.9f) });
            Inst("kk-cabinet_small_decorated", t, new InstOptions { length = 0.55f, pos = new Vector3(-1.55f, 0f, 0.75f), rotY = Mathf.PI / 2f });
            var deskLampModel = Inst("kk-lamp_table", t, new InstOptions { height = 0.24f, pos = new Vector3(-1.4f, dy, -0.58f) });
            var lampLight = new GameObject("DeskLampLight").AddComponent<Light>();
            lampLight.transform.SetParent(t, false);
            lampLight.transform.localPosition = P(-1.33f, dy + 0.18f, -0.48f);
            lampLight.type = LightType.Point;
            lampLight.color = Hex("#FFB36B");
            lampLight.range = 4.5f;
            lampLight.intensity = 1.1f;
            lampLight.shadows = LightShadows.Soft;
            res.deskLamp = lampLight;
            Inst("kk-cactus_medium_A", t, new InstOptions { height = 0.2f, pos = new Vector3(-1.05f, 0.755f, -1.45f) });
            Inst("kk-pictureframe_standing_A", t, new InstOptions { height = 0.16f, pos = new Vector3(1.05f, 0.755f, -1.45f), rotY = -0.3f });
            Inst("kk-papertowel", t, new InstOptions { height = 0.2f, pos = new Vector3(1.62f, cabTop, -1.38f) });
            Inst("kk-cactus_small_A", t, new InstOptions { height = 0.12f, pos = new Vector3(1.64f, cabTop, -0.78f) });
            Inst("kk-rug_rectangle_stripes_A", t, new InstOptions { length = 2.6f, pos = new Vector3(0f, 0.002f, 0.9f) });
            Inst("mug-1", t, new InstOptions { height = 0.09f, pos = new Vector3(-1.27f, dy, 0.34f) });
            Inst("soda-can", t, new InstOptions { height = 0.1f, pos = new Vector3(0.45f, dy, -0.5f), rotY = 0.4f });
            Frame(t, "kk-pictureframe_medium", -1.79f, 1.95f, -1.12f, Mathf.PI / 2f, 0.62f, 0);
            Frame(t, "kk-pictureframe_medium", -1.79f, 2.0f, 0.75f, Mathf.PI / 2f, 0.56f, 1);
            Frame(t, "kk-pictureframe_medium", 1.79f, 1.7f, 0.5f, -Mathf.PI / 2f, 0.5f, 2);

            // window fill (soft key light from the window)
            return res;
        }

        /// <summary>The old beige monitor (as in v1) whose screen shows the Central de Feeds.</summary>
        private static void BuildMonitor(Result res, Transform t, Material screenMaterial)
        {
            float sw = MonitorWidth, sh = MonitorHeight;
            var beige = Mat("#E0D6BD", 0.55f);
            var beigeDark = Mat("#BFB399", 0.6f);
            var dark = Mat("#24262E", 0.5f);
            var crt = G("Monitor", t, new Vector3(-0.8f, DeskY, -0.14f), 0.36f);

            Cyl("CrtBase", 0.17f, 0.21f, 0.035f, beigeDark, P(0f, 0.018f, 0f), crt);
            B("CrtNeck", crt, new Vector3(0.18f, 0.05f, 0.16f), new Vector3(0f, 0.055f, 0f), beigeDark);
            float cy = 0.08f + (sh + 0.12f) / 2f;
            B("CrtFront", crt, new Vector3(sw + 0.1f, sh + 0.12f, 0.1f), new Vector3(0f, cy, 0.17f), beige);
            B("CrtBackA", crt, new Vector3(sw - 0.04f, sh, 0.16f), new Vector3(0f, cy - 0.01f, 0.04f), beige);
            B("CrtBackB", crt, new Vector3(sw * 0.62f, sh * 0.68f, 0.18f), new Vector3(0f, cy - 0.01f, -0.12f), beige);
            for (int i = 0; i < 6; i++) B("Vent", crt, new Vector3(0.26f, 0.004f, 0.012f), new Vector3(0f, cy + sh / 2f - 0.002f, -0.04f + i * 0.03f), dark, false);
            float scy = cy + 0.022f;
            B("CrtBezel", crt, new Vector3(sw + 0.035f, sh + 0.035f, 0.012f), new Vector3(0f, scy, 0.22f), dark, false);

            var screen = Quad("MonitorScreen", new Vector2(sw, sh), screenMaterial, P(0f, scy, 0.2275f), crt);
            var col = screen.AddComponent<BoxCollider>();
            col.size = new Vector3(1f, 1f, 0.002f);
            var rc = screen.AddComponent<RoomClickable>();
            rc.action = ClickAction.Zoom;
            rc.view = ViewId.Crt;
            rc.tooltip = "Monitor (clica para ver de perto)";
            res.monitorCollider = col;
            res.monitorScreen = screen.transform;

            Box("CrtLed", new Vector3(0.012f, 0.012f, 0.006f), Mat("#3DFF8A", 0.5f, 0f, "#3DFF8A", 2f), P(0.28f, 0.1f, 0.222f), crt, false);
            foreach (float x in new[] { 0.19f, 0.23f })
            {
                var k = Cyl("CrtKnob", 0.012f, 0.012f, 0.012f, dark, P(x, 0.1f, 0.222f), crt, false);
                k.transform.localRotation = Quaternion.Euler(90f, 0f, 0f);
            }
            FrontText("CrtBrand", "VZ-14 COLOR", crt, P(-0.2f, 0.1f, 0.2215f), 0.16f, "#6B6455");
            var kb = B("KeyboardBase", crt, new Vector3(0.5f, 0.028f, 0.17f), new Vector3(0f, 0.014f, 0.37f), beige);
            kb.transform.localRotation = Quaternion.Euler(0.05f * Mathf.Rad2Deg, 0f, 0f);
            for (int r = 0; r < 4; r++) B("Keys", crt, new Vector3(0.46f, 0.012f, 0.024f), new Vector3(0f, 0.036f + r * 0.0015f, 0.31f + r * 0.03f), Mat("#ECE5D3", 0.5f), false);

            var glow = new GameObject("MonitorGlow").AddComponent<Light>();
            glow.transform.SetParent(t, false);
            glow.transform.localPosition = P(-0.6f, DeskY + 0.3f, 0.55f);
            glow.type = LightType.Point;
            glow.color = Hex("#5FD0FF");
            glow.range = 1.8f;
            glow.intensity = 0.12f;
            glow.shadows = LightShadows.None;
            res.monitorGlow = glow;
        }

        /// <summary>
        /// The "Gerigonça Quem é quem": a tablet with the post about to be sent and, in front of it, a flip-card
        /// board with one card, lamp and name per neighbour, a button for everyone and the send lever.
        /// </summary>
        private static void BuildStation(Result res, Transform t, Materials mats)
        {
            const float cardW = 0.1f, cardH = 0.125f;
            var red = Mat("#C8322B", 0.35f);
            var redDark = Mat("#8F201C", 0.5f);
            var yellow = Mat("#F2C230", 0.4f);
            var white = Unlit("#E9E4D8");
            var dark = Mat("#15161C", 0.4f, 0.3f);
            var station = G("Station", t, new Vector3(-0.02f, DeskY, 0.36f));
            var view = station.gameObject.AddComponent<GuessBoardView>();
            res.board = view;
            view.lampOn = Unlit("#4DFF8E");
            view.lampOff = Unlit("#39201D");

            // red base: clicking it from anywhere moves the camera here
            var baseBox = B("BoardBase", station, new Vector3(0.58f, 0.026f, 0.4f), new Vector3(0f, 0.013f, 0f), red);
            Clickable(baseBox, Vector3.one, Vector3.zero, ClickAction.Zoom, "Quem é quem (clica para ver de perto)");
            B("BoardRim", station, new Vector3(0.58f, 0.012f, 0.012f), new Vector3(0f, 0.031f, 0.194f), redDark);

            // eight places in two rows; the neighbours fill the front row first
            var xs = new[] { -0.195f, -0.065f, 0.065f, 0.195f };
            var zs = new[] { 0.09f, -0.1f };
            // the back row stands on a step, as in the board game, so the front cards do not hide it
            const float step = 0.05f;
            B("BackStep", station, new Vector3(0.54f, step, 0.082f), new Vector3(0f, 0.026f + step / 2f, -0.082f), red);
            for (int place = 0; place < 8; place++)
            {
                float x = xs[place % 4], z = zs[place / 4];
                float y = place / 4 * step;
                B("Hinge", station, new Vector3(cardW + 0.012f, 0.008f, 0.014f), new Vector3(x, y + 0.029f, z), redDark, false);
                if (place >= mats.profiles.Count)
                {
                    B("EmptyPlace", station, new Vector3(cardW, 0.002f, 0.05f), new Vector3(x, y + 0.027f, z + 0.03f), redDark, false);
                    continue;
                }
                var prof = mats.profiles[place];
                var slot = new GuessBoardView.Slot { key = prof.key };

                var pivot = G("Card_" + prof.key, station, new Vector3(x, y + 0.033f, z));
                B("Frame", pivot, new Vector3(cardW, cardH, 0.01f), new Vector3(0f, cardH / 2f, 0f), yellow);
                var front = G("Front", pivot, Vector3.zero);
                Quad("CardPaper", new Vector2(cardW - 0.014f, cardH - 0.016f), white, P(0f, cardH / 2f, 0.0056f), front);
                float face = cardW - 0.022f;
                Quad("CardFace", new Vector2(face, face), mats.faces[place], P(0f, cardH / 2f + 0.008f, 0.0062f), front);
                slot.front = front.gameObject;
                Clickable(pivot.gameObject, new Vector3(cardW, cardH, 0.016f), new Vector3(0f, cardH / 2f, 0f), ClickAction.CardToggle,
                    prof.name + " (levanta para receber)", place);
                slot.pivot = pivot;

                var lamp = Sphere("Lamp_" + prof.key, 0.009f, view.lampOff, P(x - 0.045f, y + 0.031f, z + 0.026f), station);
                slot.lamp = lamp.GetComponent<Renderer>();

                var plate = B("NamePlate_" + prof.key, station, new Vector3(0.076f, 0.004f, 0.026f), new Vector3(x + 0.014f, y + 0.028f, z + 0.026f), Mat("#F1ECE0", 0.8f), false);
                Clickable(plate, new Vector3(1f, 4f, 1f), Vector3.zero, ClickAction.CardToggle, prof.name + " (levanta para receber)", place);
                slot.label = FlatLabel("Name_" + prof.key, prof.key, station, P(x + 0.014f, y + 0.0312f, z + 0.026f), 0.17f, "#1E2333");
                view.slots.Add(slot);
            }

            // side button: everyone up or down
            var buttonBase = Cyl("ButtonBase", 0.032f, 0.036f, 0.02f, dark, P(0.35f, 0.01f, 0.1f), station);
            var button = Cyl("Button", 0.024f, 0.024f, 0.022f, Mat("#F2C230", 0.3f), P(0.35f, 0.03f, 0.1f), station);
            Clickable(button, new Vector3(1.6f, 2.4f, 1.6f), Vector3.zero, ClickAction.ToggleAll, "Todos: levantar ou baixar");
            view.button = button.transform;
            FlatLabel("ButtonLabel", "TODOS", station, P(0.35f, 0.009f, 0.17f), 0.25f, "#FFE9C2");

            // send lever
            var lever = G("Lever", station, new Vector3(0.46f, 0f, -0.01f));
            B("LeverBase", lever, new Vector3(0.1f, 0.06f, 0.2f), new Vector3(0f, 0.03f, 0f), Mat("#2B2E38", 0.4f, 0.5f));
            B("LeverSlot", lever, new Vector3(0.022f, 0.004f, 0.14f), new Vector3(0f, 0.061f, 0f), Mat("#0B0C10"), false);
            var arm = G("LeverArm", lever, new Vector3(0f, 0.05f, 0f));
            arm.localRotation = Quaternion.Euler(view.leverRest, 0f, 0f);
            Cyl("LeverRod", 0.009f, 0.011f, 0.22f, Mat("#C9CED8", 0.2f, 0.9f), P(0f, 0.11f, 0f), arm);
            Sphere("LeverKnob", 0.032f, Mat("#E0473E", 0.25f), P(0f, 0.23f, 0f), arm, true);
            FrontText("LeverLabel", "ENVIAR", lever, P(0f, 0.03f, 0.102f), 0.2f, "#FFB547");
            var hit = G("LeverHit", lever, new Vector3(0f, 0.15f, 0f));
            Clickable(hit.gameObject, new Vector3(0.11f, 0.28f, 0.2f), Vector3.zero, ClickAction.Lever, "Alavanca: enviar o post");
            view.leverArm = arm;

            // tablet standing behind the board
            var tablet = G("Tablet", t, new Vector3(-0.02f, DeskY + 0.115f, 0.07f));
            tablet.localRotation = Quaternion.Euler(-12f, 0f, 0f);
            float tw = TabletWidth, th = TabletHeight;
            var body = B("TabletBody", tablet, new Vector3(tw + 0.03f, th + 0.03f, 0.018f), new Vector3(0f, th / 2f, -0.011f), dark);
            Clickable(body, Vector3.one, Vector3.zero, ClickAction.Zoom, "Tablet: o próximo post");
            var scr = Quad("TabletScreen", new Vector2(tw, th), mats.tabletScreen, P(0f, th / 2f, 0f), tablet);
            res.tabletScreen = scr.transform;
            B("TabletStand", t, new Vector3(0.18f, 0.13f, 0.05f), new Vector3(-0.02f, DeskY + 0.065f, 0.035f), dark);
        }

        private static void Clickable(GameObject host, Vector3 size, Vector3 center, ClickAction action, string tip, int index = 0)
        {
            var col = host.AddComponent<BoxCollider>();
            col.size = size;
            col.center = center;
            var rc = host.AddComponent<RoomClickable>();
            rc.action = action;
            rc.tooltip = tip;
            rc.view = ViewId.Station;
            rc.neighbourIndex = index;
            rc.zoomFirst = action != ClickAction.Zoom;
        }

        /// <summary>Text lying on a horizontal surface, readable from the player's side.</summary>
        private static TMPro.TextMeshPro FlatLabel(string name, string text, Transform parent, Vector3 localPos, float size, string hex)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(90f, 180f, 0f);
            return WorldText(go, text, size, TextAnchor.MiddleCenter, Hex(hex));
        }

        /// <summary>Text on a vertical face looking at +Z.</summary>
        private static TMPro.TextMeshPro FrontText(string name, string text, Transform parent, Vector3 localPos, float size, string hex, string font = "FamiljenGrotesk-Bold")
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            go.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
            return WorldText(go, text, size, TextAnchor.MiddleCenter, Hex(hex), font);
        }

        private static void BuildClock(Result res, Transform t)
        {
            var clock = G("DigitalClock", t, new Vector3(0.9f, DeskY, 0.16f), -0.35f);
            B("ClockBody", clock, new Vector3(0.22f, 0.09f, 0.07f), new Vector3(0f, 0.045f, 0f), Mat("#2B2E38", 0.4f, 0.3f));
            Quad("ClockFace", new Vector2(0.19f, 0.064f), Unlit("#0B0D12"), P(0f, 0.047f, 0.0356f), clock);
            var view = clock.gameObject.AddComponent<DeskClockView>();
            view.digits = FrontText("ClockDigits", "9:00", clock, P(0f, 0.047f, 0.0365f), 0.5f, "#FF6B4A", "JetBrainsMono-Bold");
            res.clock = view;
        }

        private static void BuildCalendar(Result res, Transform t)
        {
            var cal = G("DeskCalendar", t, new Vector3(1.08f, DeskY, -0.12f), -0.4f);
            B("CalFoot", cal, new Vector3(0.19f, 0.016f, 0.09f), new Vector3(0f, 0.008f, 0f), Mat("#5E3B28", 0.6f));
            B("CalBlock", cal, new Vector3(0.17f, 0.2f, 0.024f), new Vector3(0f, 0.116f, 0f), Mat("#F4F0E6", 0.9f));
            Quad("CalHeader", new Vector2(0.17f, 0.05f), Unlit("#C0392B"), P(0f, 0.19f, 0.0126f), cal);
            foreach (float x in new[] { -0.05f, 0.05f }) Cyl("CalRing", 0.006f, 0.006f, 0.035f, Mat("#C9CED8", 0.25f, 0.9f), P(x, 0.222f, 0f), cal, false);
            var view = cal.gameObject.AddComponent<DeskCalendarView>();
            view.weekday = FrontText("CalWeekday", "SEGUNDA", cal, P(0f, 0.19f, 0.0135f), 0.22f, "#FFF7E8");
            view.number = FrontText("CalNumber", "1", cal, P(0f, 0.105f, 0.0135f), 0.95f, "#1E2333");
            FrontText("CalCaption", "DIA", cal, P(0f, 0.04f, 0.0135f), 0.18f, "#7A6A55");
            res.calendar = view;
        }

        private static void Frame(Transform parent, string model, float x, float y, float z, float ry, float h, int poster)
        {
            var w = Inst(model, parent, new InstOptions { height = h, pos = new Vector3(x, y, z), rotY = ry });
            if (w == null) return;
            var posterObj = Quad("Poster" + poster, new Vector2(0.34f, 0.42f), PosterMat(poster), Vector3.zero, parent);
            posterObj.transform.localPosition = P(x + Mathf.Sin(ry) * 0.06f, y + h / 2f, z + Mathf.Cos(ry) * 0.06f);
            posterObj.transform.localRotation = Quaternion.Euler(0f, -ry * Mathf.Rad2Deg + 180f, 0f);
        }

        private static Material PosterMat(int i)
        {
            string[] cols = { "#FFB547", "#1E2333", "#F1ECE0" };
            return Unlit(cols[i % 3]);
        }

        private static float RendererTop(GameObject go)
        {
            float top = float.MinValue;
            foreach (var r in go.GetComponentsInChildren<Renderer>()) top = Mathf.Max(top, r.bounds.max.y);
            return top;
        }

        private static GameObject MakeText(string name, string text, Transform parent, Vector3 localPos, float charSize, string colHex)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = localPos;
            var tm = go.AddComponent<TextMesh>();
            tm.font = DefaultFont();
            go.GetComponent<MeshRenderer>().sharedMaterial = tm.font.material;
            tm.text = text;
            tm.fontSize = 64;
            tm.characterSize = charSize;
            tm.anchor = TextAnchor.MiddleCenter;
            tm.alignment = TextAlignment.Center;
            tm.color = Hex(colHex);
            return go;
        }

    }
}
