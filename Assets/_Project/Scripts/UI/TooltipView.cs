using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>Paper-coloured tooltip that follows the cursor. Authored in Prefabs/UI/Tooltip.prefab.</summary>
    public class TooltipView : MonoBehaviour
    {
        public static TooltipView Instance { get; private set; }

        [SerializeField] private Canvas canvas;
        [SerializeField] private RectTransform box;
        [SerializeField] private TMP_Text label;
        [SerializeField] private Vector2 cursorOffset = new Vector2(16f, -16f);

        private void Awake()
        {
            Instance = this;
            Hide();
        }

        public void Show(string text, Vector2 screenPos)
        {
            if (label.text != text) label.text = text;
            box.gameObject.SetActive(true);
            float s = canvas.scaleFactor;
            var canvasSize = ((RectTransform)canvas.transform).rect.size;
            var pos = new Vector2(screenPos.x / s + cursorOffset.x, screenPos.y / s + cursorOffset.y);
            // keep inside the screen (box pivot is top-left)
            pos.x = Mathf.Min(pos.x, canvasSize.x - box.rect.width - 8f);
            pos.y = Mathf.Max(pos.y, box.rect.height + 8f);
            box.anchoredPosition = pos;
        }

        public void Hide()
        {
            if (box != null) box.gameObject.SetActive(false);
        }
    }
}
