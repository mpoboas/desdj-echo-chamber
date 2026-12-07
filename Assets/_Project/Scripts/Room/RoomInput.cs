using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace EchoChamber
{
    /// <summary>Mouse picking, hover tooltips and keyboard shortcuts for the control room and the street.</summary>
    public class RoomInput : MonoBehaviour
    {
        public Camera cam;
        public LayerMask mask = ~0;
        [Tooltip("Margin around a tool, as a share of the screen height, that still counts as the tool.")]
        public float toolMargin = 0.03f;

        public static RoomInput Instance { get; private set; }
        public RoomClickable Hovered { get; private set; }
        public bool InputBlocked { get; set; }

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            if (cam == null) cam = Camera.main;
            if (cam == null || Mouse.current == null) return;
            Vector2 pos = Mouse.current.position.ReadValue();

            Hovered = InputBlocked ? null : Pick(pos);
            var tip = TooltipView.Instance;
            if (tip != null)
            {
                string text = Hovered != null ? Hovered.tooltip : PersonAt(pos);
                if (!string.IsNullOrEmpty(text)) tip.Show(text, pos);
                else tip.Hide();
            }

            if (InputBlocked) return;
            if (Mouse.current.leftButton.wasPressedThisFrame && !PointerOverUi())
            {
                // up close on a tool, a click on nothing goes back to the desk; another tool is taken straight away
                if (ClickedAway(pos)) RoomEvents.RaiseViewRequested(ViewId.Home);
                else if (Hovered != null) Dispatch(Hovered);
            }

            var kb = Keyboard.current;
            if (kb == null) return;
            if (kb.escapeKey.wasPressedThisFrame)
            {
                // Esc first returns to the desk view; at the desk it opens the pause menu.
                var pause = PauseMenuView.Instance;
                bool atHome = CameraRig.Instance == null || CameraRig.Instance.Current == ViewId.Home;
                if (atHome && pause != null && !pause.ClosedThisFrame) pause.Show(FeedGameController.BackToMenu);
                else RoomEvents.RaiseViewRequested(ViewId.Home);
            }
        }

        /// <summary>Out in the street, the name of the app neighbour under the mouse.</summary>
        private string PersonAt(Vector2 screenPos)
        {
            if (InputBlocked || CameraRig.Instance == null || CameraRig.Instance.Current != ViewId.Street) return null;
            var game = FeedGameController.Instance;
            return game != null && game.streetPeople != null ? game.streetPeople.NameAt(cam, screenPos) : null;
        }

        /// <summary>
        /// True when the camera is on a tool (monitor, cork, board and tablet, window) and the click is on neither
        /// it nor another tool. The street has no outside.
        /// </summary>
        public bool ClickedAway(Vector2 screenPos)
        {
            var view = CameraRig.Instance != null ? CameraRig.Instance.Current : ViewId.Home;
            if (view == ViewId.Home || view == ViewId.Street) return false;
            // between the parts of a tool (the mat between cards and lever, the monitor's case) is still the tool
            return Pick(screenPos) == null && !ToolArea(view).Contains(screenPos);
        }

        /// <summary>Screen rectangle around everything clickable that belongs to a view.</summary>
        private Rect ToolArea(ViewId view)
        {
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            foreach (var c in FindObjectsByType<RoomClickable>(FindObjectsSortMode.None))
            {
                if (c.view != view) continue;
                var col = c.GetComponent<Collider>();
                if (col == null) continue;
                var b = col.bounds;
                for (int i = 0; i < 8; i++)
                {
                    var corner = b.center + Vector3.Scale(b.extents,
                        new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
                    var p = cam.WorldToScreenPoint(corner);
                    if (p.z <= 0f) continue;
                    min = Vector2.Min(min, p);
                    max = Vector2.Max(max, p);
                }
            }
            if (min.x > max.x) return Rect.zero;
            float pad = Screen.height * toolMargin;
            return Rect.MinMaxRect(min.x - pad, min.y - pad, max.x + pad, max.y + pad);
        }

        private static bool PointerOverUi()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private RoomClickable Pick(Vector2 screenPos)
        {
            if (PointerOverUi()) return null;
            Ray ray = cam.ScreenPointToRay(screenPos);
            var hits = Physics.RaycastAll(ray, 60f, mask, QueryTriggerInteraction.Collide);
            if (hits.Length == 0) return null;
            System.Array.Sort(hits, (a, b) => a.distance.CompareTo(b.distance));
            foreach (var h in hits)
            {
                var c = h.collider.GetComponentInParent<RoomClickable>();
                if (c != null) return c;
                // opaque non-interactive geometry blocks what is behind it
                if (!h.collider.isTrigger) return null;
            }
            return null;
        }

        private void Dispatch(RoomClickable c)
        {
            if (c.zoomFirst && CameraRig.Instance != null && CameraRig.Instance.Current != c.view)
            {
                RoomEvents.RaiseViewRequested(c.view);
                return;
            }
            switch (c.action)
            {
                case ClickAction.Zoom:
                    RoomEvents.RaiseViewRequested(c.view);
                    break;
                default:
                    RoomEvents.RaiseClicked(c.action, c);
                    break;
            }
        }
    }
}
