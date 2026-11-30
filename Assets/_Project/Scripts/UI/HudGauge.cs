using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>One HUD readout (label, value and optional bar), authored in the HUD prefab.</summary>
    public class HudGauge : MonoBehaviour
    {
        [SerializeField] private TMP_Text label;
        [SerializeField] private TMP_Text value;
        [Tooltip("Bar fill; its right anchor is driven from 0 to 1. Leave empty for a gauge without bar.")]
        [SerializeField] private RectTransform fill;

        public void SetLabel(string text)
        {
            if (label != null && label.text != text) label.text = text;
        }

        public void SetValue(string text)
        {
            if (value != null && value.text != text) value.text = text;
        }

        public void SetValueColor(Color c)
        {
            if (value != null) value.color = c;
        }

        public void SetFill(float v)
        {
            if (fill == null) return;
            fill.anchorMax = new Vector2(Mathf.Clamp01(v), fill.anchorMax.y);
        }
    }
}
