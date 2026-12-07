using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// Shows the tutorial and the later tips on screen: the colleague's line in a bubble and a pulsing ring over the
    /// tool. When the player is elsewhere, the ring points the way there; on the monitor itself a frame lights up the
    /// part in question instead.
    /// </summary>
    public class TutorialRunner
    {
        private readonly DayOverlay hud;
        private readonly Camera cam;
        private readonly GuessBoardView board;
        private readonly CentralFeedsView monitor;
        private RoomClickable phone, tablet, screen, cork;
        private TutorialTips tips = new TutorialTips();
        private FeedTutorialStep tip;
        private TutorialProgress progress;
        private string speaker;
        private int shown = -1;

        public bool Active { get { return progress != null && !progress.Done; } }

        public TutorialRunner(DayOverlay hud, Camera cam, GuessBoardView board, CentralFeedsView monitor)
        {
            this.hud = hud;
            this.cam = cam;
            this.board = board;
            this.monitor = monitor;
        }

        public void Begin(string who, FeedTutorialDay day)
        {
            Stop();
            if (day == null || day.steps.Count == 0) return;
            speaker = who;
            progress = new TutorialProgress(day.steps);
            FindTools();
        }

        public void Stop()
        {
            progress = null;
            tip = null;
            Hide();
        }

        /// <summary>From their day on, the tips wait for the player to go and look.</summary>
        public void ArmTips(string who, FeedTutorialDay day, int today)
        {
            speaker = who;
            tips.Arm(day, today);
            FindTools();
        }

        public void ForgetTips()
        {
            tips = new TutorialTips();
            tip = null;
        }

        public bool Has(string wait) { return progress != null && progress.Has(wait); }

        public void Did(string action)
        {
            if (Active) progress.Did(action);
        }

        /// <summary>A neighbour card was clicked on the monitor: only the one the step points at counts.</summary>
        public void ClickedCard(int index)
        {
            if (Active && index == progress.Current.card) progress.Did("focus");
        }

        /// <summary>The lever only works once the guide gets to it, so the practice post is not spent early.</summary>
        public bool AllowsSend { get { return !Active || progress.Current.wait == "send"; } }

        public void Skip()
        {
            if (progress != null) progress.Skip();
            Hide();
        }

        /// <summary>Call every frame. While not visible (a call, a camera shot, the pause menu) nothing moves on.</summary>
        public void Tick(ViewId view, bool visible, float time)
        {
            if (!Active || !visible)
            {
                if (tip == null) Hide();
                return;
            }
            string where = view.ToString();
            progress.Look(where);
            if (progress.Done)
            {
                Hide();
                return;
            }
            var step = progress.Current;
            if (shown != progress.Index || !hud.GuideShown)
            {
                shown = progress.Index;
                hud.ShowGuide(speaker, step.text, step.place, Skip);
            }
            if (step.wait == "button" && progress.InView(where)) hud.OfferContinue(() => progress.Did("button"));
            string part = MonitorPart(step, view);
            monitor.Highlight(part, time, step.card);
            hud.SetMarker(part == null ? MarkerAt(step, view) : null, time);
        }

        /// <summary>Call every frame outside the tutorial. True while a tip is up (the day clock waits).</summary>
        public bool TickTips(ViewId view, bool visible, float time)
        {
            if (Active) return false;
            var next = visible ? tips.For(view.ToString()) : null;
            if (next == null)
            {
                if (tip != null) Hide();
                tip = null;
                return false;
            }
            if (tip != next || !hud.GuideShown)
            {
                tip = next;
                hud.ShowGuide(speaker, next.text, next.place, null);
                hud.OfferContinue(() =>
                {
                    tips.Seen(next);
                    tip = null;
                    Hide();
                });
            }
            monitor.Highlight(MonitorPart(next, view), time, next.card);
            return true;
        }

        private void Hide()
        {
            shown = -1;
            monitor.Highlight(null, 0f);
            if (hud.GuideShown) hud.HideGuide();
        }

        /// <summary>The part of the monitor to frame, once the player is looking at it (null otherwise).</summary>
        private static string MonitorPart(FeedTutorialStep step, ViewId view)
        {
            if (view != ViewId.Crt) return null;
            if (step.target == "monitor") return "card";
            return step.target == "goal" || step.target == "shops" ? step.target : null;
        }

        private Vector2? MarkerAt(FeedTutorialStep step, ViewId view)
        {
            Vector3? world;
            // steps that are about moving somewhere point at the door; the others only once the player is there
            bool away = step.wait != "view" && step.wait != "visit" && !progress.InView(view.ToString());
            if (away) world = Centre(step.view == "Station" ? tablet : step.view == "Crt" ? screen : step.view == "Board" ? cork : null);
            else if (step.wait == "visit" && view.ToString() == step.view) world = null;
            else world = Target(step.target);
            if (world == null || cam == null || hud.Root.panel == null) return null;
            var sp = cam.WorldToScreenPoint(world.Value);
            if (sp.z <= 0f || sp.x < 0f || sp.y < 0f || sp.x > Screen.width || sp.y > Screen.height) return null;
            return RuntimePanelUtils.ScreenToPanel(hud.Root.panel, new Vector2(sp.x, Screen.height - sp.y));
        }

        private Vector3? Target(string target)
        {
            switch (target)
            {
                case "phone": return Centre(phone);
                case "tablet": return Centre(tablet);
                case "cork": return Centre(cork);
            }
            if (board == null) return null;
            switch (target)
            {
                case "board":
                    // the middle of the "Quem é quem" base
                    var middle = board.transform.Find("BoardBase");
                    return middle != null ? Middle(middle) : board.transform.position;
                case "all": return board.button != null ? board.button.position : (Vector3?)null;
                case "lever": return board.leverArm != null ? Top(board.leverArm) : (Vector3?)null;
                case "card":
                    // a card the app did not raise, so the first click raises someone
                    foreach (var s in board.slots) if (s.present && !s.raised) return Middle(s.pivot);
                    foreach (var s in board.slots) if (s.present) return Middle(s.pivot);
                    return null;
                case "lamp":
                    foreach (var s in board.slots) if (s.present && s.lamp != null) return s.lamp.bounds.center;
                    return null;
            }
            return null;
        }

        private void FindTools()
        {
            foreach (var c in Object.FindObjectsByType<RoomClickable>(FindObjectsSortMode.None))
            {
                if (c.action == ClickAction.Phone) phone = c;
                else if (c.action != ClickAction.Zoom) continue;
                else if (c.view == ViewId.Crt) screen = c;
                else if (c.view == ViewId.Board) cork = c;
                else if (c.view == ViewId.Station && c.name == "TabletBody") tablet = c;
            }
        }

        private static Vector3? Centre(RoomClickable c)
        {
            if (c == null) return null;
            var col = c.GetComponent<Collider>();
            return col != null ? col.bounds.center : c.transform.position;
        }

        private static Vector3 Middle(Transform t) { return BoundsOf(t).center; }

        /// <summary>The highest part of an object: the knob of the lever.</summary>
        private static Vector3 Top(Transform t)
        {
            var top = t.position;
            float best = float.MinValue;
            foreach (var r in t.GetComponentsInChildren<Renderer>())
            {
                if (r.bounds.max.y <= best) continue;
                best = r.bounds.max.y;
                top = r.bounds.center;
            }
            return top;
        }

        private static Bounds BoundsOf(Transform t)
        {
            var renderers = t.GetComponentsInChildren<Renderer>();
            var b = new Bounds(t.position, Vector3.zero);
            for (int i = 0; i < renderers.Length; i++)
                if (i == 0) b = renderers[i].bounds;
                else b.Encapsulate(renderers[i].bounds);
            return b;
        }
    }
}
