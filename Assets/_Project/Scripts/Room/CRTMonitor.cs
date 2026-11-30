using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// The CRT monitor (Prefabs/Room/CRTScreen.prefab): an orthographic camera renders a uGUI map of the
    /// neighbourhood into a RenderTexture asset shown on the monitor. Shows places, crisis rings, neighbours as
    /// neutral dots, who received which post, cohesion and tension. Never shows hidden neighbour states
    /// (pillar: see only what people do). Static parts are authored in the prefab; places are spawned from
    /// the place template at their data positions.
    /// </summary>
    public class CRTMonitor : MonoBehaviour
    {
        [Header("Layers and templates")]
        [SerializeField] private RectTransform placeLayer;
        [SerializeField] private RectTransform linkLayer;
        [SerializeField] private RectTransform lineLayer;
        [SerializeField] private RectTransform dotLayer;
        [SerializeField] private CrtPlace placeTemplate;
        [SerializeField] private Image linkTemplate;
        [SerializeField] private Image lineTemplate;
        [SerializeField] private Image dotTemplate;
        [SerializeField] private RectTransform antennaPulse;

        [Header("Header")]
        [SerializeField] private TMP_Text title;
        [SerializeField] private TMP_Text phase;
        [SerializeField] private TMP_Text metrics;

        [Header("Places")]
        [SerializeField] private List<CrtPlaceStyle> placeStyles = new List<CrtPlaceStyle>();

        [Header("Map (world 1000 x 640 to screen pixels)")]
        [SerializeField] private Vector2 mapOrigin = new Vector2(30f, 70f);
        [SerializeField] private Vector2 mapSize = new Vector2(580f, 380f);
        [SerializeField] private Vector2 antennaWorld = new Vector2(505f, 318f);
        [SerializeField] private int linkPoolSize = 40;
        [SerializeField] private int linePoolSize = 160;
        [SerializeField] private float refreshRate = 20f;

        [Header("Colours")]
        [SerializeField] private Color iconColor = new Color(0.945f, 0.925f, 0.878f);
        [SerializeField] private Color closedIconColor = new Color(0.227f, 0.271f, 0.376f);
        [SerializeField] private Color labelColor = new Color(0.788f, 0.808f, 0.867f);
        [SerializeField] private Color closedLabelColor = new Color(1f, 0.31f, 0.545f);
        [SerializeField] private Color dotColor = new Color(0.851f, 0.871f, 0.918f);
        [SerializeField] private Color linkColor = new Color(0.945f, 0.925f, 0.878f, 0.25f);
        [SerializeField] private Color simulateColor = new Color(0.239f, 1f, 0.541f);
        [SerializeField] private Color idleColor = new Color(0.549f, 0.576f, 0.671f);

        private readonly Dictionary<PlaceId, CrtPlace> places = new Dictionary<PlaceId, CrtPlace>();
        private readonly List<Image> dots = new List<Image>();
        private readonly List<Image> linkPool = new List<Image>();
        private readonly List<Image> linePool = new List<Image>();
        private bool built;
        private float timer;

        private float Mx(float lx) => mapOrigin.x + lx / 1000f * mapSize.x;
        private float My(float ly) => mapOrigin.y + ly / 640f * mapSize.y;

        private static readonly string[] TurnNames = { "MANHÃ", "TARDE", "NOITE" };

        private void Start()
        {
            Build();
        }

        private CrtPlaceStyle StyleFor(PlaceId id)
        {
            foreach (var s in placeStyles)
                if (s.place == id) return s;
            return new CrtPlaceStyle { place = id, shortName = id.ToString().ToUpperInvariant(), shape = null };
        }

        private static T Spawn<T>(T template, RectTransform parent) where T : Component
        {
            var c = Instantiate(template, parent, false);
            c.gameObject.SetActive(true);
            return c;
        }

        private void Build()
        {
            var gm = GameManager.Instance;
            if (gm == null) return;
            var content = gm.Content;
            placeTemplate.gameObject.SetActive(false);
            linkTemplate.gameObject.SetActive(false);
            lineTemplate.gameObject.SetActive(false);
            dotTemplate.gameObject.SetActive(false);

            for (int i = 0; i < linkPoolSize; i++)
            {
                var l = Spawn(linkTemplate, linkLayer);
                l.gameObject.SetActive(false);
                linkPool.Add(l);
            }

            foreach (var p in content.places)
            {
                var style = StyleFor(p.id);
                var marker = Spawn(placeTemplate, placeLayer);
                marker.name = "Place_" + p.id;
                var r = (RectTransform)marker.transform;
                r.anchoredPosition = new Vector2(Mx(p.rect[0] + p.rect[2] / 2f), -My(p.rect[1] + p.rect[3] / 2f));
                marker.Setup(style);
                places[p.id] = marker;
            }

            for (int i = 0; i < linePoolSize; i++)
            {
                var l = Spawn(lineTemplate, lineLayer);
                l.gameObject.SetActive(false);
                linePool.Add(l);
            }

            for (int i = 0; i < content.neighbours.Count; i++)
            {
                var d = Spawn(dotTemplate, dotLayer);
                d.name = "Dot_" + i;
                dots.Add(d);
            }
            built = true;
        }

        private static void SetLine(Image img, Vector2 a, Vector2 b, float width, Color c)
        {
            var r = img.rectTransform;
            Vector2 d = b - a;
            float len = d.magnitude;
            img.gameObject.SetActive(len > 0.5f);
            r.anchoredPosition = new Vector2((a.x + b.x) / 2f, -(a.y + b.y) / 2f);
            r.sizeDelta = new Vector2(len, width);
            r.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            img.color = c;
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f || !built) return;
            timer = 1f / refreshRate;
            Redraw();
        }

        private void Redraw()
        {
            var gm = GameManager.Instance;
            if (gm == null || gm.Sim == null) return;
            var sim = gm.Sim;
            var content = gm.Content;

            string phaseTxt = sim.Phase == GamePhase.Simulate ? $"SIMULAÇÃO · {Mathf.Max(0, Mathf.CeilToInt(sim.Tuning.simLength - sim.SimTime))}s"
                : sim.Phase == GamePhase.Decide ? "A AGUARDAR DECISÕES" : "EM PAUSA";
            string dayName = content.days[Mathf.Clamp(sim.Day, 0, content.days.Count - 1)].name;
            int dot = dayName.IndexOf('·');
            string dayShort = (dot > 0 ? dayName.Substring(0, dot).Trim() : dayName).ToUpperInvariant();
            title.text = $"{dayShort} · {TurnNames[Mathf.Clamp(sim.Turn, 0, 2)]}";
            phase.text = phaseTxt;
            phase.color = sim.Phase == GamePhase.Simulate ? simulateColor : idleColor;
            metrics.text = $"COESÃO {Mathf.RoundToInt(sim.Metrics.Cohesion * 100f)}%  TENSÃO {Mathf.RoundToInt(sim.Metrics.Tension * 100f)}%";

            // places and rings
            foreach (var p in content.places)
            {
                var m = places[p.id];
                bool closed = (p.id == PlaceId.Mercearia && !sim.Rings.MerceariaOpen) || (p.id == PlaceId.Livraria && !sim.Rings.LivrariaOpen);
                m.icon.color = closed ? closedIconColor : iconColor;
                m.label.text = closed ? "FECHADO" : m.style.shortName;
                m.label.color = closed ? closedLabelColor : labelColor;

                if (!m.style.hasRing) continue;
                bool visible = !(p.id == PlaceId.Livraria && sim.Day < 1);
                m.ring.SetActive(visible);
                if (!visible) continue;
                float v = p.id == PlaceId.Mercearia ? sim.Rings.Mercearia : p.id == PlaceId.Junta ? sim.Rings.Junta
                    : p.id == PlaceId.Livraria ? sim.Rings.Livraria : sim.Rings.Praca;
                bool warn = m.style.inverse ? v < 0.25f : (!m.style.good && v > 0.75f);
                bool blink = Mathf.FloorToInt(Time.time * 1000f / 220f) % 2 == 1;
                m.ringFill.fillAmount = v;
                m.ringFill.color = warn && blink ? Color.white : m.style.ringColor;
            }

            // contagion links between neighbours that are close at the same place
            int li = 0;
            var ns = sim.Neighbours;
            for (int i = 0; i < ns.Count; i++)
                for (int j = i + 1; j < ns.Count; j++)
                {
                    var a = ns[i];
                    var b = ns[j];
                    if (!sim.Contagion.CanInteract(a, b)) continue;
                    if (li >= linkPool.Count) break;
                    SetLine(linkPool[li++], new Vector2(Mx(a.X), My(a.Y)), new Vector2(Mx(b.X), My(b.Y)), 1.5f, linkColor);
                }
            for (; li < linkPool.Count; li++) linkPool[li].gameObject.SetActive(false);

            // antenna pulse
            float pulse = 14f + (Time.time * 1000f / 40f) % 16f;
            antennaPulse.sizeDelta = new Vector2(pulse * 2f, pulse * 2f);

            // deliveries (Mini Metro style lines)
            int ci = 0;
            float ax = Mx(antennaWorld.x), ay = My(antennaWorld.y);
            foreach (var d in sim.Deliveries)
            {
                if (!d.Started) continue;
                float k = Mathf.Clamp01(d.Time / 0.8f);
                float alpha = Mathf.Clamp01(2.4f - d.Time);
                if (alpha <= 0f) continue;
                Color col = ReactionStyle.CategoryColor(d.Entry.Post.category);
                col.a = alpha;
                float w = d.Entry.Mode == DecisionMode.Amplify ? 6f : 3.5f;
                foreach (var n in d.Viewers)
                {
                    if (ci + 1 >= linePool.Count) break;
                    float tx = Mx(n.X), ty = My(n.Y);
                    float ex = ax + (tx - ax) * k, ey = ay + (ty - ay) * k;
                    SetLine(linePool[ci++], new Vector2(ax, ay), new Vector2(ex, ay), w, col);
                    SetLine(linePool[ci++], new Vector2(ex, ay), new Vector2(ex, ey), w, col);
                }
            }
            for (; ci < linePool.Count; ci++) linePool[ci].gameObject.SetActive(false);

            // neighbours as neutral dots
            for (int i = 0; i < ns.Count && i < dots.Count; i++)
            {
                var n = ns[i];
                bool inside = !n.IsMoving && n.Place.HasValue && content.FindPlace(n.Place.Value).indoor;
                float r = inside ? 10f : 14f;
                dots[i].rectTransform.anchoredPosition = new Vector2(Mx(n.X), -My(n.Y));
                dots[i].rectTransform.sizeDelta = new Vector2(r, r);
                var c = dotColor;
                c.a = inside ? 0.45f : 1f;
                dots[i].color = c;
            }
        }
    }
}
