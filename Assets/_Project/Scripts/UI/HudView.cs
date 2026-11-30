using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

namespace EchoChamber
{
    /// <summary>
    /// Drives the HUD prefab (Prefabs/UI/HUD.prefab) for v2: day and clock, boss warnings, and the back/mute buttons.
    /// Layout and style live in the prefab, not in code. The day goal stays on the LCD (Central de Feeds).
    /// Hidden neighbour states are never shown (pillar "see only what is done"), so the v1 cohesion, tension
    /// and perceived gauges of the prefab are switched off.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        public static HudView Instance { get; private set; }

        [Header("Readouts")]
        [SerializeField] private HudGauge day;
        [FormerlySerializedAs("revenue")]
        [SerializeField] private HudGauge warnings;

        [Header("v1 gauges, hidden in v2")]
        [SerializeField] private HudGauge cohesion;
        [SerializeField] private HudGauge tension;
        [SerializeField] private HudGauge perceived;

        [Header("Buttons")]
        [SerializeField] private GameObject backButton;
        [SerializeField] private TMP_Text muteLabel;

        [Header("Style")]
        [SerializeField] private GameObject content;
        [SerializeField] private Color valueColor = new Color(0.945f, 0.925f, 0.878f);
        [SerializeField] private Color warningColor = new Color(1f, 0.31f, 0.545f);
        [SerializeField] private float refreshInterval = 0.1f;

        private float timer;

        private void Awake()
        {
            Instance = this;
            if (backButton != null) backButton.SetActive(false);
            foreach (var g in new[] { cohesion, tension, perceived })
                if (g != null) g.gameObject.SetActive(false);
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
            timer -= Time.unscaledDeltaTime;
            if (timer > 0f) return;
            timer = refreshInterval;
            var game = FeedGameController.Instance;
            if (game == null || game.Career == null) return;
            var career = game.Career;

            if (day != null)
            {
                day.SetLabel("DIA " + career.Day);
                day.SetValue(career.Current.Running ? game.ClockText() : "-");
            }
            if (warnings != null)
            {
                int max = Mathf.Max(1, game.tuning.warningsToBeFired);
                warnings.SetLabel("AVISOS");
                warnings.SetValue(career.Warnings + " / " + max);
                warnings.SetValueColor(career.Warnings > 0 ? warningColor : valueColor);
                warnings.SetFill((float)career.Warnings / max);
            }
        }
    }
}
