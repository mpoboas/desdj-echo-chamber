// Parked: built on v1 UI (HudView, SubtitleView, OverlayView) removed in v2. Port pending, see PLAN.md.
#if ECHO_V1_UI_PENDING_PORT
using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// Fluent builder for the contents of a paper card. Every element is a clone of a template authored in the
    /// Overlay prefab, so fonts, sizes, colours and spacing are edited there. Optional size/colour arguments override.
    /// </summary>
    public class PaperCard
    {
        private readonly OverlayView view;
        private readonly Transform parent;
        public Transform Root => parent;
        public OverlayView View => view;

        public PaperCard(OverlayView v, Transform p)
        {
            view = v;
            parent = p;
        }

        private GameObject Make(GameObject template, Transform into)
        {
            var go = UnityEngine.Object.Instantiate(template, into ?? parent, false);
            go.name = template.name;
            go.SetActive(true);
            return go;
        }

        private TMP_Text MakeText(GameObject template, string text, Transform into, int size = 0, Color? color = null)
        {
            var t = Make(template, into).GetComponent<TMP_Text>();
            t.text = text;
            if (size > 0) t.fontSize = size;
            if (color.HasValue) t.color = color.Value;
            return t;
        }

        private static TMP_Text Child(GameObject go, string name)
        {
            return go.transform.Find(name).GetComponent<TMP_Text>();
        }

        public TMP_Text Eyebrow(string text, Transform into = null) => MakeText(view.eyebrow, text.ToUpperInvariant(), into);

        public TMP_Text Title(string text, int size = 0, Transform into = null) => MakeText(view.title, text, into, size);

        /// <summary>Newspaper headline (serif).</summary>
        public TMP_Text Headline(string text, Transform into = null) => MakeText(view.headline, text, into);

        public TMP_Text Para(string text, int size = 0, Transform into = null, Color? color = null) => MakeText(view.para, text, into, size, color);

        public TMP_Text Small(string text, Transform into = null) => MakeText(view.small, text, into);

        public TMP_Text Key(string text, Transform into = null) => MakeText(view.key, text.ToUpperInvariant(), into);

        public void Rule(Transform into = null) => Make(view.rule, into);

        public void Logo(Transform into = null) => Make(view.logo, into);

        public Transform Space(float h, Transform into = null)
        {
            var go = new GameObject("Space", typeof(RectTransform), typeof(LayoutElement));
            go.transform.SetParent(into ?? parent, false);
            var le = go.GetComponent<LayoutElement>();
            le.minHeight = h;
            le.preferredHeight = h;
            return go.transform;
        }

        public void Stat(string label, string value, Color? valueColor = null, Transform into = null)
        {
            var row = Make(view.stat, into);
            Child(row, "Label").text = label;
            var v = Child(row, "Value");
            v.text = value;
            if (valueColor.HasValue) v.color = valueColor.Value;
        }

        public Transform Panel(Color color, RectOffset padding, Transform into = null)
        {
            var go = Make(view.panel, into);
            var bg = go.transform.Find("Background");
            if (bg != null) bg.GetComponent<Image>().color = color;
            if (padding != null) go.GetComponent<VerticalLayoutGroup>().padding = padding;
            return go.transform;
        }

        public Transform Columns(float leftWeight, float rightWeight, out Transform left, out Transform right)
        {
            var go = Make(view.columns, null);
            left = go.transform.Find("Left");
            right = go.transform.Find("Right");
            left.GetComponent<LayoutElement>().flexibleWidth = leftWeight;
            right.GetComponent<LayoutElement>().flexibleWidth = rightWeight;
            return go.transform;
        }

        /// <summary>Newspaper masthead: paper name on the left, edition on the right.</summary>
        public void Masthead(string title, string edition)
        {
            var go = Make(view.masthead, null);
            Child(go, "Mast").text = title;
            Child(go, "Edition").text = edition.ToUpperInvariant();
        }

        /// <summary>One "what you published and what happened" entry of the newspaper.</summary>
        public void Chain(string line, string who, Transform into = null)
        {
            var go = Make(view.chain, into);
            Child(go, "Line").text = line;
            Child(go, "Who").text = who;
        }

        /// <summary>Free-positioned label (for charts). Caller sets the RectTransform.</summary>
        public TMP_Text Label(Transform into, string text, Color? color = null, TextAlignmentOptions align = TextAlignmentOptions.MidlineLeft)
        {
            var t = MakeText(view.label, text, into, 0, color);
            t.alignment = align;
            t.GetComponent<LayoutElement>().ignoreLayout = true;
            return t;
        }

        public Button Button(string label, Action onClick, bool primaryAction = true)
        {
            var go = Make(primaryAction ? view.buttonPrimary : view.buttonSecondary, null);
            Child(go, "Label").text = label;
            var b = go.GetComponent<Button>();
            b.onClick.AddListener(() =>
            {
                GameAudio.Click();
                onClick?.Invoke();
            });
            if (primaryAction) view.SetPrimary(() => onClick?.Invoke());
            return b;
        }

        public void Done()
        {
            view.Fit();
        }
    }
}

#endif
