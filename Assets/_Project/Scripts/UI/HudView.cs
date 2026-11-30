using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Drives the HUD prefab (Prefabs/UI/HUD.prefab): turn, revenue, cohesion, tension and perceived neighbourhood
    /// readouts, key legend and the back/mute buttons. Layout and style live in the prefab, not in code.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        public static HudView Instance { get; private set; }

        [Header("Readouts")]
        [SerializeField] private HudGauge day;
        [SerializeField] private HudGauge revenue;
        [SerializeField] private HudGauge cohesion;
        [SerializeField] private HudGauge tension;
        [SerializeField] private HudGauge perceived;

        [Header("Buttons")]
        [SerializeField] private GameObject backButton;
        [SerializeField] private TMP_Text muteLabel;

        [Header("Style")]
        [SerializeField] private GameObject content;
        [SerializeField] private Color valueColor = new Color(0.945f, 0.925f, 0.878f);
        [SerializeField] private Color tensionAlertColor = new Color(1f, 0.31f, 0.545f);
        [SerializeField, Range(0f, 1f)] private float tensionAlertAt = 0.6f;
        [SerializeField] private float refreshInterval = 0.05f;

        private float timer;

        private void Awake()
        {
            Instance = this;
            if (backButton != null) backButton.SetActive(false);
            RefreshMuteLabel();
        }

        private void OnEnable()
        {
            RoomEvents.ViewChanged += OnView;
        }

        private void OnDisable()
        {
            RoomEvents.ViewChanged -= OnView;
        }

        private void OnView(ViewId v)
        {
            if (backButton != null) backButton.SetActive(v != ViewId.Home);
        }

        /// <summary>Wired to the back button in the prefab.</summary>
        public void GoBackToDesk()
        {
            RoomEvents.RaiseViewRequested(ViewId.Home);
        }

        /// <summary>Wired to the mute button in the prefab.</summary>
        public void ToggleMute()
        {
            GameAudio.Muted = !GameAudio.Muted;
            AudioListener.volume = GameAudio.Muted ? 0f : 1f;
            RefreshMuteLabel();
        }

        private void RefreshMuteLabel()
        {
            if (muteLabel != null) muteLabel.text = "Som: " + (GameAudio.Muted ? "desligado" : "ligado");
        }

        public void SetVisible(bool v)
        {
            if (content != null) content.SetActive(v);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = refreshInterval;
            var gm = GameManager.Instance;
            if (gm == null || gm.Sim == null) return;
            var sim = gm.Sim;
            int di = Mathf.Clamp(sim.Day, 0, sim.Content.days.Count - 1);
            var d = sim.Content.days[di];

            day.SetLabel((d.name + " · " + Texts.TurnNames[Mathf.Clamp(sim.Turn, 0, 2)]).ToUpperInvariant());
            day.SetValue(TurnManager.Instance != null ? TurnManager.Instance.PhaseText : "-");

            revenue.SetValue($"{sim.RevenueDay} / {d.target} €");
            revenue.SetFill((float)sim.RevenueDay / d.target);

            cohesion.SetValue(Mathf.RoundToInt(sim.Metrics.Cohesion * 100f) + "%");
            cohesion.SetFill(sim.Metrics.Cohesion);

            tension.SetValue(Mathf.RoundToInt(sim.Metrics.Tension * 100f) + "%");
            tension.SetValueColor(sim.Metrics.Tension > tensionAlertAt ? tensionAlertColor : valueColor);
            tension.SetFill(sim.Metrics.Tension);

            float u = sim.Understanding;
            perceived.SetValue(Mathf.RoundToInt(u * 100f) + "%");
            perceived.SetFill(u);
        }
    }
}
