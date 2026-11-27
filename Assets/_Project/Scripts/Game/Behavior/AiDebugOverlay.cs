using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// Demonstration panel for the AI (scene AiSandbox only, never in the game): it shows what the player must
    /// never see, to explain the AI to the professor.
    /// - Click a neighbour (or use the arrow keys / buttons) to select it. In the Editor the selection also
    ///   follows in the Hierarchy, so the Behavior Graph debugger shows that neighbour's graph live.
    /// - Panel (UI Toolkit, screen space): graph branch running now, hidden states, utility of every action
    ///   (UtilityBrain.Score), recent decisions, speed.
    /// - In the world: the logical route (yellow), the NavMesh path the NavMeshAgent follows (cyan) and a line
    ///   between every pair of neighbours exchanging contagion right now (magenta).
    /// H hides or shows everything.
    /// UI Toolkit instead of IMGUI: IMGUI draws washed out colours in Linear colour space (known Unity issue).
    /// </summary>
    public class AiDebugOverlay : MonoBehaviour
    {
        public UIDocument document;

        private static readonly string[] ActionNames = { "Casa", "Café", "Mercearia", "Livraria", "Junta", "Praça", "Ecrã" };
        private static readonly float[] Speeds = { 1f, 2f, 4f };
        private const int LogSize = 7;

        private static readonly Color PanelBg = new Color(0.07f, 0.08f, 0.11f, 0.94f);
        private static readonly Color TextMain = new Color(0.95f, 0.96f, 0.98f);
        private static readonly Color TextDim = new Color(0.68f, 0.72f, 0.8f);
        private static readonly Color Track = new Color(1f, 1f, 1f, 0.08f);
        private static readonly Color Best = new Color(0.3f, 0.9f, 0.45f);
        private static readonly Color Other = new Color(0.5f, 0.56f, 0.68f);

        private readonly List<NeighbourAgent> bodies = new List<NeighbourAgent>();
        private readonly List<LineRenderer> contagionLines = new List<LineRenderer>();
        private readonly List<string> log = new List<string>();
        private readonly float[] scores = new float[ActionNames.Length];
        private LineRenderer routeLine, navLine, ring;
        private Material lineMat;
        private NeighbourAgent selected;
        private NeighbourRoutine hooked;
        private bool visible = true;
        private Camera cam;

        // UI
        private VisualElement panel;
        private Label nameLabel, branchLabel, actionLabel, logLabel;
        private readonly List<Bar> stateBars = new List<Bar>();
        private readonly List<Bar> utilityBars = new List<Bar>();

        private class Bar
        {
            public Label Name, Value;
            public VisualElement Fill;
        }

        private GameSimulation Sim => GameManager.Instance != null ? GameManager.Instance.Sim : null;

        private void Start()
        {
            cam = Camera.main;
            bodies.AddRange(FindObjectsByType<NeighbourAgent>(FindObjectsInactive.Exclude));
            bodies.Sort((a, b) => a.index.CompareTo(b.index));
            lineMat = new Material(Shader.Find("Sprites/Default"));
            routeLine = MakeLine("AiDebug Route", new Color(1f, 0.85f, 0.1f), 0.035f);
            navLine = MakeLine("AiDebug NavMeshPath", new Color(0.2f, 0.9f, 1f), 0.025f);
            ring = MakeLine("AiDebug Selected", Color.white, 0.03f);
            ring.loop = true;
            BuildUi();
            if (bodies.Count > 0) Select(bodies[0]);
        }

        private void OnDestroy()
        {
            if (hooked != null) hooked.Decided -= OnDecided;
        }

        // ------------------------------------------------------------------ UI building

        private void BuildUi()
        {
            if (document == null) return;
            var root = document.rootVisualElement;
            root.style.flexDirection = FlexDirection.Row;

            panel = new VisualElement();
            var s = panel.style;
            s.width = 420;
            s.marginLeft = s.marginTop = s.marginBottom = 16;
            s.paddingLeft = s.paddingRight = 18;
            s.paddingTop = s.paddingBottom = 14;
            s.backgroundColor = PanelBg;
            s.borderTopLeftRadius = s.borderTopRightRadius = s.borderBottomLeftRadius = s.borderBottomRightRadius = 10;
            s.flexShrink = 0;
            root.Add(panel);

            panel.Add(Text("IA dos vizinhos (demonstração)", 22, TextMain, true));
            panel.Add(Text("Mostra valores que o jogador nunca vê. Clicar num vizinho ou usar as setas. H esconde.", 14, TextDim));

            var header = new VisualElement();
            header.style.flexDirection = FlexDirection.Row;
            header.style.alignItems = Align.Center;
            header.style.marginTop = 12;
            header.Add(SmallButton("<", () => Cycle(-1)));
            nameLabel = Text("-", 20, TextMain, true);
            nameLabel.style.flexGrow = 1;
            nameLabel.style.unityTextAlign = TextAnchor.MiddleCenter;
            header.Add(nameLabel);
            header.Add(SmallButton(">", () => Cycle(1)));
            panel.Add(header);

            branchLabel = Text("", 15, TextMain);
            actionLabel = Text("", 15, TextDim);
            panel.Add(branchLabel);
            panel.Add(actionLabel);

            panel.Add(Section("Estados escondidos"));
            string[] states = { "Stress", "Pertença", "Desconfiança", "Apatia", "Consumo", "Livraria" };
            Color[] colors =
            {
                new Color(1f, 0.45f, 0.35f), new Color(0.35f, 0.6f, 1f), new Color(0.85f, 0.4f, 0.95f),
                new Color(0.62f, 0.62f, 0.62f), new Color(0.95f, 0.8f, 0.2f), new Color(0.3f, 0.8f, 0.5f)
            };
            for (int i = 0; i < states.Length; i++) stateBars.Add(AddBar(states[i], colors[i]));

            panel.Add(Section("Utilidade de cada ação (UtilityBrain)"));
            foreach (string a in ActionNames) utilityBars.Add(AddBar(a, Other));
            panel.Add(Text("Sem o ruído aleatório; a ação atual já leva o desconto.", 13, TextDim));

            panel.Add(Section("Últimas decisões"));
            logLabel = Text("", 14, TextDim);
            panel.Add(logLabel);

            var spacer = new VisualElement();
            spacer.style.flexGrow = 1;
            panel.Add(spacer);
            panel.Add(Text("Amarelo: rota lógica (simulação)", 13, new Color(1f, 0.85f, 0.1f)));
            panel.Add(Text("Ciano: caminho no NavMesh (NavMeshAgent)", 13, new Color(0.2f, 0.9f, 1f)));
            panel.Add(Text("Magenta: contágio entre dois vizinhos", 13, new Color(1f, 0.3f, 0.9f)));
            var speeds = new VisualElement();
            speeds.style.flexDirection = FlexDirection.Row;
            speeds.style.marginTop = 8;
            foreach (float sp in Speeds)
            {
                float v = sp;
                var b = SmallButton(sp + "x", () => GameManager.Instance.timeScale = v);
                b.style.flexGrow = 1;
                speeds.Add(b);
            }
            panel.Add(speeds);
        }

        private static Label Text(string text, int size, Color color, bool bold = false)
        {
            var l = new Label(text);
            l.style.fontSize = size;
            l.style.color = color;
            l.style.whiteSpace = WhiteSpace.Normal;
            l.style.marginTop = 2;
            if (bold) l.style.unityFontStyleAndWeight = FontStyle.Bold;
            return l;
        }

        private static Label Section(string text)
        {
            var l = Text(text, 16, TextMain, true);
            l.style.marginTop = 14;
            l.style.marginBottom = 4;
            return l;
        }

        private static Button SmallButton(string text, System.Action onClick)
        {
            var b = new Button(onClick) { text = text };
            b.style.fontSize = 16;
            b.style.minWidth = 36;
            return b;
        }

        private Bar AddBar(string name, Color color)
        {
            var row = new VisualElement();
            row.style.flexDirection = FlexDirection.Row;
            row.style.alignItems = Align.Center;
            row.style.height = 22;

            var bar = new Bar { Name = Text(name, 14, TextMain) };
            bar.Name.style.width = 120;
            row.Add(bar.Name);

            var track = new VisualElement();
            track.style.flexGrow = 1;
            track.style.height = 10;
            track.style.backgroundColor = Track;
            track.style.borderTopLeftRadius = track.style.borderTopRightRadius = 5;
            track.style.borderBottomLeftRadius = track.style.borderBottomRightRadius = 5;
            bar.Fill = new VisualElement();
            bar.Fill.style.height = Length.Percent(100);
            bar.Fill.style.backgroundColor = color;
            bar.Fill.style.borderTopLeftRadius = bar.Fill.style.borderTopRightRadius = 5;
            bar.Fill.style.borderBottomLeftRadius = bar.Fill.style.borderBottomRightRadius = 5;
            track.Add(bar.Fill);
            row.Add(track);

            bar.Value = Text("", 14, TextDim);
            bar.Value.style.width = 52;
            bar.Value.style.unityTextAlign = TextAnchor.MiddleRight;
            row.Add(bar.Value);
            panel.Add(row);
            return bar;
        }

        private static void SetBar(Bar bar, float value01, string text)
        {
            bar.Fill.style.width = Length.Percent(Mathf.Clamp01(value01) * 100f);
            bar.Value.text = text;
        }

        // ------------------------------------------------------------------ selection and input

        private LineRenderer MakeLine(string name, Color color, float width)
        {
            var go = new GameObject(name);
            go.transform.SetParent(transform, false);
            var lr = go.AddComponent<LineRenderer>();
            lr.sharedMaterial = lineMat;
            lr.startColor = lr.endColor = color;
            lr.startWidth = lr.endWidth = width;
            lr.positionCount = 0;
            lr.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            lr.receiveShadows = false;
            return lr;
        }

        private void Select(NeighbourAgent body)
        {
            selected = body;
#if UNITY_EDITOR
            // The Behavior Graph editor debugs the selected GameObject's agent.
            if (body != null) UnityEditor.Selection.activeGameObject = body.gameObject;
#endif
        }

        private void Cycle(int step)
        {
            if (bodies.Count == 0) return;
            int i = Mathf.Max(0, bodies.IndexOf(selected));
            Select(bodies[(i + step + bodies.Count) % bodies.Count]);
        }

        private void OnDecided(Neighbour n, ActionKind a)
        {
            var sim = Sim;
            string when = sim != null ? $"D{sim.Day + 1} T{sim.Turn + 1}" : "";
            log.Insert(0, $"{when}  {n.Name} vai para {ActionNames[(int)a]}");
            if (log.Count > LogSize) log.RemoveAt(log.Count - 1);
        }

        private bool PointerOverPanel(Vector2 screen)
        {
            if (panel == null || panel.panel == null || !visible) return false;
            Vector2 p = RuntimePanelUtils.ScreenToPanel(panel.panel, new Vector2(screen.x, Screen.height - screen.y));
            return panel.worldBound.Contains(p);
        }

        private void Update()
        {
            var sim = Sim;
            if (sim != null && hooked != sim.Routine)
            {
                if (hooked != null) hooked.Decided -= OnDecided;
                hooked = sim.Routine;
                hooked.Decided += OnDecided;
                log.Clear();
            }

            var kb = Keyboard.current;
            if (kb != null)
            {
                if (kb.hKey.wasPressedThisFrame) visible = !visible;
                if (kb.rightArrowKey.wasPressedThisFrame) Cycle(1);
                if (kb.leftArrowKey.wasPressedThisFrame) Cycle(-1);
            }

            var mouse = Mouse.current;
            if (visible && mouse != null && mouse.leftButton.wasPressedThisFrame && cam != null)
            {
                Vector2 p = mouse.position.ReadValue();
                if (!PointerOverPanel(p) && Physics.Raycast(cam.ScreenPointToRay(p), out RaycastHit hit, 200f))
                {
                    var body = hit.collider.GetComponentInParent<NeighbourAgent>();
                    if (body != null) Select(body);
                }
            }

            if (panel != null) panel.style.display = visible && sim != null ? DisplayStyle.Flex : DisplayStyle.None;
            if (visible && sim != null) RefreshUi(sim);
        }

        // ------------------------------------------------------------------ UI refresh

        private void RefreshUi(GameSimulation sim)
        {
            if (panel == null) return;
            var n = selected != null ? selected.State : null;
            if (n == null) return;

            nameLabel.text = $"{n.Name} ({TraitName(n.Trait)})";
            branchLabel.text = "Graph agora: " + Branch(sim.Routine, n);
            string where = n.Place.HasValue ? n.Place.Value.ToString() : "a caminho de " + n.Target;
            actionLabel.text = $"Ação: {ActionNames[(int)n.Action]}    Local: {where}";

            float[] states = { n.Stress, n.Pert, n.Desc, n.Apat, n.Compra, n.LivAff };
            for (int i = 0; i < states.Length; i++) SetBar(stateBars[i], states[i], states[i].ToString("0.00"));

            BrainContext ctx = sim.MakeBrainContext();
            int best = 0;
            float min = float.MaxValue, max = float.MinValue;
            for (int i = 0; i < scores.Length; i++)
            {
                float u = sim.Brain.Score(n, (ActionKind)i, ctx);
                if ((ActionKind)i == n.Action) u -= sim.Tuning.currentActionPenalty;
                scores[i] = u;
                if (u > scores[best]) best = i;
                min = Mathf.Min(min, u);
                max = Mathf.Max(max, u);
            }
            float range = Mathf.Max(0.0001f, max - min);
            for (int i = 0; i < scores.Length; i++)
            {
                var bar = utilityBars[i];
                bar.Fill.style.backgroundColor = i == best ? Best : Other;
                bar.Name.style.color = i == best ? Best : TextMain;
                bar.Name.style.unityFontStyleAndWeight = i == best ? FontStyle.Bold : FontStyle.Normal;
                SetBar(bar, (scores[i] - min) / range, scores[i].ToString("0.00"));
            }

            logLabel.text = log.Count > 0 ? string.Join("\n", log) : "(ainda nenhuma)";
        }

        private static string Branch(NeighbourRoutine r, Neighbour n)
        {
            if (r.IsWalking(n)) return n.Waiting ? "Follow Route (à espera na passadeira)" : "Follow Route (a caminhar)";
            if (r.HasPendingPost(n)) return "React to Post";
            if (r.IsWaitOver(n)) return "Choose Next Place";
            return $"Wait at Place ({Mathf.Max(0f, n.Dwell):0.0} s)";
        }

        private static string TraitName(Trait t)
        {
            switch (t)
            {
                case Trait.Anxious: return "ansioso";
                case Trait.Sceptic: return "cético";
                case Trait.Addict: return "viciado";
                case Trait.Solidary: return "solidário";
                case Trait.Consumerist: return "consumista";
                default: return "leitor";
            }
        }

        // ------------------------------------------------------------------ world lines

        private void LateUpdate()
        {
            var sim = Sim;
            bool show = visible && sim != null;
            DrawSelection(show ? sim : null);
            DrawContagion(show ? sim : null);
        }

        private void DrawSelection(GameSimulation sim)
        {
            var n = selected != null ? selected.State : null;
            if (sim == null || n == null)
            {
                routeLine.positionCount = navLine.positionCount = ring.positionCount = 0;
                return;
            }
            const float lift = 0.06f;
            Vector3 here = selected.transform.position + Vector3.up * lift;

            routeLine.positionCount = n.Path.Count + 1;
            routeLine.SetPosition(0, WorldMap.ToWorld(n.X, n.Y, lift));
            for (int i = 0; i < n.Path.Count; i++) routeLine.SetPosition(i + 1, WorldMap.ToWorld(n.Path[i].X, n.Path[i].Y, lift));

            var nav = selected.GetComponent<UnityEngine.AI.NavMeshAgent>();
            if (nav != null && nav.enabled && nav.hasPath)
            {
                Vector3[] corners = nav.path.corners;
                navLine.positionCount = corners.Length;
                for (int i = 0; i < corners.Length; i++) navLine.SetPosition(i, corners[i] + Vector3.up * (lift + 0.02f));
            }
            else navLine.positionCount = 0;

            const int seg = 24;
            ring.positionCount = seg;
            for (int i = 0; i < seg; i++)
            {
                float a = i * Mathf.PI * 2f / seg;
                ring.SetPosition(i, here + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * 0.22f);
            }
        }

        private void DrawContagion(GameSimulation sim)
        {
            int used = 0;
            if (sim != null)
            {
                for (int i = 0; i < bodies.Count; i++)
                    for (int j = i + 1; j < bodies.Count; j++)
                    {
                        Neighbour a = bodies[i].State, b = bodies[j].State;
                        if (a == null || b == null || !sim.Contagion.CanInteract(a, b)) continue;
                        if (used == contagionLines.Count) contagionLines.Add(MakeLine("AiDebug Contagion", new Color(1f, 0.3f, 0.9f), 0.03f));
                        var lr = contagionLines[used++];
                        lr.positionCount = 2;
                        lr.SetPosition(0, bodies[i].transform.position + Vector3.up * 0.45f);
                        lr.SetPosition(1, bodies[j].transform.position + Vector3.up * 0.45f);
                    }
            }
            for (int k = used; k < contagionLines.Count; k++) contagionLines[k].positionCount = 0;
        }
    }
}
