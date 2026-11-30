using System;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// Full-screen paper cards: intro, newspaper, end of day, final report, menu.
    /// The card shell and every content element are authored in Prefabs/UI/Overlay.prefab
    /// (element templates sit under the inactive "Templates" object); <see cref="PaperCard"/> clones them.
    /// </summary>
    public class OverlayView : MonoBehaviour
    {
        public static OverlayView Instance { get; private set; }
        public bool IsOpen { get; private set; }

        [Header("Shell")]
        [SerializeField] private GameObject dim;
        [SerializeField] private RectTransform paper;
        [SerializeField] private RectTransform content;
        [SerializeField] private ScrollRect scroll;
        [SerializeField] private float minHeight = 360f;
        [SerializeField] private float maxHeight = 960f;

        [Header("Element templates")]
        public GameObject eyebrow;
        public GameObject title;
        public GameObject headline;
        public GameObject para;
        public GameObject small;
        public GameObject key;
        public GameObject rule;
        public GameObject stat;
        public GameObject panel;
        public GameObject columns;
        public GameObject buttonPrimary;
        public GameObject buttonSecondary;
        public GameObject logo;
        public GameObject masthead;
        public GameObject chain;
        public GameObject label;

        [Header("Colours used by callers")]
        public Color good = new Color(0.11f, 0.48f, 0.33f);
        public Color bad = new Color(0.7f, 0.23f, 0.38f);

        private Action primary;

        private void Awake()
        {
            Instance = this;
            dim.SetActive(false);
        }

        /// <summary>Opens a fresh paper card and returns a builder for its content.</summary>
        public PaperCard Open(float width = 1180f)
        {
            // Deactivate before Destroy (which only happens at frame end) so Fit() ignores the old card.
            for (int i = content.childCount - 1; i >= 0; i--)
            {
                var old = content.GetChild(i).gameObject;
                old.SetActive(false);
                Destroy(old);
            }
            paper.sizeDelta = new Vector2(width, maxHeight);
            dim.SetActive(true);
            IsOpen = true;
            primary = null;
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = true;
            if (TooltipView.Instance != null) TooltipView.Instance.Hide();
            scroll.verticalNormalizedPosition = 1f;
            return new PaperCard(this, content);
        }

        public void InvokePrimary()
        {
            primary?.Invoke();
        }

        public void SetPrimary(Action a)
        {
            primary = a;
        }

        public void Close()
        {
            dim.SetActive(false);
            IsOpen = false;
            primary = null;
            if (RoomInput.Instance != null) RoomInput.Instance.InputBlocked = false;
        }

        /// <summary>Shrinks the paper to fit its content (between minHeight and maxHeight).</summary>
        public void Fit()
        {
            Canvas.ForceUpdateCanvases();
            LayoutRebuilder.ForceRebuildLayoutImmediate(content);
            float h = Mathf.Clamp(LayoutUtility.GetPreferredHeight(content), minHeight, maxHeight);
            paper.sizeDelta = new Vector2(paper.sizeDelta.x, h);
        }

        private void Update()
        {
            if (!IsOpen || Keyboard.current == null) return;
            if (Keyboard.current.enterKey.wasPressedThisFrame || Keyboard.current.numpadEnterKey.wasPressedThisFrame)
                primary?.Invoke();
        }
    }
}
