using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// The old monitor (1440x1080 panel, 4:3): neighbour tiles, one focused phone, the day goal, the activity log
    /// and, once the blinds are open, the shops and tension indicators. Pure view; the controller feeds it.
    /// </summary>
    public class CentralFeedsView
    {
        public VisualElement Root;
        public FeedPhoneView Phone;
        public readonly List<TileView> Tiles = new List<TileView>();

        public Action<int> OnFocus;
        public Action<float> OnSpeed;

        private static readonly string[] ShopNames = { "Café", "Mercearia", "Livraria" };

        private VisualElement rail, log, street, barFill, tensionFill, glow;
        private readonly List<VisualElement> shopFills = new List<VisualElement>();
        private Label dayLabel, warnLabel;
        private readonly List<Label> speedButtons = new List<Label>();
        private readonly List<float> speedValues = new List<float>();
        private int hoverTile = -1;

        public void Build(VisualElement parent)
        {
            Root = new VisualElement();
            Root.AddToClassList("cf-root");
            parent.Add(Root);

            var top = Add(Root, "cf-top");
            var brandBox = Add(top, "cf-brand-box");
            brandBox.Add(Text("CENTRAL DE FEEDS", "cf-brand"));
            dayLabel = Text("Dia 1", "cf-day");
            brandBox.Add(dayLabel);

            var warnBox = Add(top, "cf-stat");
            warnBox.Add(Text("AVISOS", "cf-stat-label"));
            warnLabel = Text("-", "cf-stat-value");
            warnBox.Add(warnLabel);

            var speed = Add(top, "cf-speed");
            foreach (float s in new[] { 1f, 2f, 4f })
            {
                var b = Text(s + "x", "cf-speed-btn");
                speedButtons.Add(b);
                speedValues.Add(s);
                speed.Add(b);
            }
            SetSpeedHighlight(1f);

            var goal = Add(Root, "cf-goal");
            goal.Add(Text("TEMPO NA APP HOJE", "cf-goal-label"));
            barFill = Add(Add(goal, "cf-bar"), "cf-bar-fill");

            var body = Add(Root, "cf-body");
            rail = Add(body, "cf-rail");
            var center = Add(body, "cf-center");
            Phone = new FeedPhoneView();
            center.Add(Phone.Root);
            var right = Add(body, "cf-right");

            log = Add(right, "cf-log");
            log.Add(Text("O QUE ESTÁ A ACONTECER", "cf-log-title"));

            street = Add(right, "cf-street");
            street.Add(Text("NEGÓCIOS DO BAIRRO", "cf-street-title"));
            foreach (var name in ShopNames) shopFills.Add(Gauge(street, name));
            street.Add(Text("TENSÃO", "cf-street-title"));
            tensionFill = Gauge(street, "Rua");
            tensionFill.AddToClassList("cf-gauge-fill--tension");
            SetStreet(false, null, 0f);

            glow = Add(Root, "cf-glow");
            glow.pickingMode = PickingMode.Ignore;
        }

        private static VisualElement Gauge(VisualElement parent, string name)
        {
            var row = Add(parent, "cf-gauge-row");
            row.Add(Text(name, "cf-gauge-name"));
            return Add(Add(row, "cf-gauge"), "cf-gauge-fill");
        }

        private static VisualElement Add(VisualElement parent, string cls)
        {
            var e = new VisualElement();
            e.AddToClassList(cls);
            parent.Add(e);
            return e;
        }

        private static Label Text(string text, string cls)
        {
            var l = new Label(text);
            l.AddToClassList(cls);
            return l;
        }

        /// <summary>Boss warnings in the top bar.</summary>
        public void SetStatus(int warnings, int maxWarnings)
        {
            string w = warnings + " / " + maxWarnings;
            if (warnLabel.text != w) warnLabel.text = w;
            warnLabel.EnableInClassList("cf-stat-value--bad", warnings > 0);
        }

        public void SetSpeedHighlight(float s)
        {
            for (int i = 0; i < speedButtons.Count; i++)
                speedButtons[i].EnableInClassList("cf-speed-btn--on", Mathf.Approximately(speedValues[i], s));
        }

        public TileView AddTile(string name, Color color)
        {
            var tile = new TileView(name, color);
            Tiles.Add(tile);
            rail.Add(tile.Root);
            return tile;
        }

        public void SetDay(int day)
        {
            dayLabel.text = "Dia " + day;
        }

        public void SetTotal(float minutes, float goal)
        {
            barFill.style.width = Length.Percent(Mathf.Clamp01(minutes / Mathf.Max(0.01f, goal)) * 100f);
            barFill.EnableInClassList("cf-bar-fill--met", minutes >= goal);
        }

        /// <summary>Shops and tension bars (0..1), only visible once the street can be seen.</summary>
        public void SetStreet(bool visible, float[] shops, float tension)
        {
            street.EnableInClassList("cf-street--on", visible);
            for (int i = 0; i < shopFills.Count; i++)
                shopFills[i].style.width = Length.Percent(shops != null && i < shops.Length ? Mathf.Clamp01(shops[i]) * 100f : 0f);
            tensionFill.style.width = Length.Percent(Mathf.Clamp01(tension) * 100f);
        }

        public void ClearLog()
        {
            for (int i = log.childCount - 1; i >= 1; i--) log.RemoveAt(i);
        }

        public void AddLog(Color who, string name, string text, string time)
        {
            var ev = new VisualElement();
            ev.AddToClassList("cf-ev");
            var dot = Add(ev, "cf-ev-dot");
            dot.style.backgroundColor = who;
            ev.Add(Text(name + " " + text, "cf-ev-text"));
            ev.Add(Text(time, "cf-ev-time"));
            log.Add(ev);
            while (log.childCount > 9) log.RemoveAt(1);
        }

        // ---- polled pointer API (the controller maps the real mouse to panel space) ----

        /// <summary>
        /// Frames one part of the monitor for the tutorial: "card" (that neighbour's card), "goal" (the time bar) or
        /// "shops" (null: none).
        /// </summary>
        public void Highlight(string part, float time, int card = 0)
        {
            var target = part == "card" && card >= 0 && card < Tiles.Count ? Tiles[card].Root
                : part == "goal" ? barFill.parent : part == "shops" ? street : null;
            bool on = target != null && target.worldBound.width > 0f;
            glow.EnableInClassList("cf-glow--on", on);
            if (!on) return;
            var r = Root.WorldToLocal(target.worldBound);
            // the frame sits around the part, not over it
            const float pad = 6f;
            glow.style.left = r.x - pad;
            glow.style.top = r.y - pad;
            glow.style.width = r.width + pad * 2f;
            glow.style.height = r.height + pad * 2f;
            glow.style.opacity = 0.65f + 0.35f * Mathf.Sin(time * 5f);
        }

        public int TileAt(Vector2 world)
        {
            for (int i = 0; i < Tiles.Count; i++)
                if (!Tiles[i].Root.ClassListContains("cf-tile--hidden") && Tiles[i].Root.worldBound.Contains(world)) return i;
            return -1;
        }

        public int SpeedAt(Vector2 world)
        {
            for (int i = 0; i < speedButtons.Count; i++)
                if (speedButtons[i].worldBound.Contains(world)) return i;
            return -1;
        }

        public void ClickSpeed(int i)
        {
            SetSpeedHighlight(speedValues[i]);
            if (OnSpeed != null) OnSpeed(speedValues[i]);
        }

        public void Hover(Vector2 world, bool valid)
        {
            int t = valid ? TileAt(world) : -1;
            if (t == hoverTile) return;
            if (hoverTile >= 0 && hoverTile < Tiles.Count) Tiles[hoverTile].Root.RemoveFromClassList("cf-tile--hover");
            hoverTile = t;
            if (t >= 0) Tiles[t].Root.AddToClassList("cf-tile--hover");
        }
    }
}
