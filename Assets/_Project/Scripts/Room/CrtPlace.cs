using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>One place marker on the CRT map (icon, name, optional crisis ring), a template in Prefabs/Room/CRTScreen.prefab.</summary>
    public class CrtPlace : MonoBehaviour
    {
        public Image icon;
        public TMP_Text label;
        public GameObject ring;
        public Image ringFill;
        public TMP_Text ringLabel;
        [Tooltip("Label offset below the icon, with and without a ring.")]
        public float labelOffsetRing = 50f;
        public float labelOffsetPlain = 30f;

        [HideInInspector] public CrtPlaceStyle style;

        public void Setup(CrtPlaceStyle s)
        {
            style = s;
            icon.sprite = s.shape;
            icon.rectTransform.sizeDelta = new Vector2(s.iconSize, s.iconSize);
            label.text = s.shortName;
            label.rectTransform.anchoredPosition = new Vector2(0f, -(s.hasRing ? labelOffsetRing : labelOffsetPlain));
            ring.SetActive(s.hasRing);
            if (s.hasRing)
            {
                ringFill.color = s.ringColor;
                ringLabel.text = s.ringLabel;
                ringLabel.color = s.ringColor;
            }
        }
    }
}
