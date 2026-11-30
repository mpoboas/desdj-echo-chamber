using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// Slanted main-menu button: on hover the plate slides right and swaps colours. Authored in Prefabs/UI/MainMenu.prefab.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class MainMenuButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
    {
        [SerializeField] private RectTransform plate;
        [SerializeField] private Image fill;
        [SerializeField] private TMP_Text label;

        [Header("Colours")]
        [SerializeField] private Color fillNormal = new Color(0.17f, 0.09f, 0.07f);
        [SerializeField] private Color fillHover = new Color(0.88f, 0.29f, 0.17f);
        [SerializeField] private Color labelNormal = new Color(0.97f, 0.9f, 0.78f);
        [SerializeField] private Color labelHover = new Color(1f, 0.97f, 0.9f);
        [SerializeField, Range(0f, 1f)] private float disabledAlpha = 0.35f;

        [Header("Motion")]
        [SerializeField] private float hoverOffset = 18f;
        [SerializeField] private float speed = 14f;

        private Button button;
        private CanvasGroup group;
        private Vector2 restPos;
        private bool hover;

        public Button Button => button != null ? button : button = GetComponent<Button>();

        private void Awake()
        {
            button = GetComponent<Button>();
            group = GetComponent<CanvasGroup>();
            if (plate != null) restPos = plate.anchoredPosition;
            Apply(true);
        }

        private void OnDisable()
        {
            hover = false;
            Apply(true);
        }

        public void SetInteractable(bool on)
        {
            Button.interactable = on;
            if (!on) hover = false;
            if (group == null) group = GetComponent<CanvasGroup>();
            if (group != null) group.alpha = on ? 1f : disabledAlpha;
            Apply(true);
        }

        public void OnPointerEnter(PointerEventData e) => SetHover(true);
        public void OnPointerExit(PointerEventData e) => SetHover(false);
        public void OnSelect(BaseEventData e) => SetHover(true);
        public void OnDeselect(BaseEventData e) => SetHover(false);

        private void SetHover(bool on)
        {
            hover = on && Button.interactable;
        }

        private void Update() => Apply(false);

        private void Apply(bool instant)
        {
            float t = instant ? 1f : 1f - Mathf.Exp(-speed * Time.unscaledDeltaTime);
            if (plate != null)
            {
                var target = restPos + (hover ? new Vector2(hoverOffset, 0f) : Vector2.zero);
                plate.anchoredPosition = Vector2.Lerp(plate.anchoredPosition, target, t);
            }
            if (fill != null) fill.color = Color.Lerp(fill.color, hover ? fillHover : fillNormal, t);
            if (label != null) label.color = Color.Lerp(label.color, hover ? labelHover : labelNormal, t);
        }
    }
}
