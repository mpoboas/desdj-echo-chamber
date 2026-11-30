using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// Day flow UI drawn inside the LCD panel (on top of the Central de Feeds): ringing phone, phone calls with
    /// portraits, day card and end-of-day summary. Style lives in CentralFeeds.uss (lcd-* classes).
    /// The LCD gets no pointer events, so the controller passes mapped clicks to <see cref="TryClick"/>.
    /// </summary>
    public class LcdOverlay
    {
        public VisualElement Root;
        public Func<string, string, Sprite> PortraitFor;

        private VisualElement ring, ringBtn, call, portrait, dim, card, cardLogo, summary, summaryBtn, warns;
        private Label callWho, callText, cardTitle, cardSub, sumTitle, sumBody, sumBtnText, sumStat;
        private Action onAnswered, onDialogueDone, onSummary, cardDone;
        private List<FeedLine> lines;
        private int lineIndex;
        private string goalText = "";
        private float cardUntil = -1f;

        public bool Ringing { get; private set; }
        /// <summary>True while a call, the day card or the summary is up (room clicks and the feed are blocked).</summary>
        public bool Modal { get; private set; }

        public void Build(VisualElement parent, Sprite logo)
        {
            Root = new VisualElement { pickingMode = PickingMode.Ignore };
            Root.AddToClassList("lcd-layer");
            parent.Add(Root);

            dim = Add(Root, "lcd-dim");

            ring = Add(Root, "lcd-ring");
            Add(ring, "lcd-ring-dot");
            var rt = new Label("O telefone está a tocar");
            rt.AddToClassList("lcd-ring-text");
            ring.Add(rt);
            ringBtn = Add(ring, "lcd-btn");
            ringBtn.Add(Text("Atender", "lcd-btn-text"));

            call = Add(Root, "lcd-call");
            portrait = Add(call, "lcd-portrait");
            var cb = Add(call, "lcd-call-body");
            callWho = Text("", "lcd-call-who");
            callText = Text("", "lcd-call-text");
            cb.Add(callWho);
            cb.Add(callText);
            cb.Add(Text("clica para continuar", "lcd-call-hint"));

            card = Add(Root, "lcd-paper");
            card.AddToClassList("lcd-card");
            cardLogo = Add(card, "lcd-logo");
            if (logo != null) cardLogo.style.backgroundImage = new StyleBackground(logo);
            cardTitle = Text("", "lcd-title");
            cardSub = Text("", "lcd-para");
            card.Add(cardTitle);
            card.Add(cardSub);

            summary = Add(Root, "lcd-paper");
            summary.AddToClassList("lcd-summary");
            summary.Add(Text("FIM DO DIA", "lcd-eyebrow"));
            sumTitle = Text("", "lcd-title");
            sumBody = Text("", "lcd-para");
            summary.Add(sumTitle);
            summary.Add(sumBody);
            Add(summary, "lcd-rule");
            var stat = Add(summary, "lcd-stat");
            stat.Add(Text("Avisos do chefe", "lcd-stat-label"));
            warns = Add(stat, "lcd-warns");
            sumStat = Text("", "lcd-stat-value");
            stat.Add(sumStat);
            summaryBtn = Add(summary, "lcd-paper-btn");
            sumBtnText = Text("", "lcd-paper-btn-text");
            summaryBtn.Add(sumBtnText);
        }

        private static VisualElement Add(VisualElement parent, string cls)
        {
            var e = new VisualElement { pickingMode = PickingMode.Ignore };
            e.AddToClassList(cls);
            parent.Add(e);
            return e;
        }

        private static Label Text(string text, string cls)
        {
            var l = new Label(text) { pickingMode = PickingMode.Ignore };
            l.AddToClassList(cls);
            return l;
        }

        private static void Show(VisualElement e, bool on) => e.EnableInClassList("lcd--on", on);

        /// <summary>Called every frame by the controller (game time, so the card freezes while paused).</summary>
        public void Tick(float time)
        {
            if (cardDone != null && time >= cardUntil) FinishCard();
        }

        /// <summary>Mouse press mapped to LCD panel space. Returns true when the overlay used it.</summary>
        public bool TryClick(Vector2 p)
        {
            if (Ringing)
            {
                if (ringBtn.worldBound.Contains(p)) { AnswerRing(); return true; }
                return false;
            }
            if (lines != null) { NextLine(); return true; }
            if (onSummary != null)
            {
                if (summaryBtn.worldBound.Contains(p)) CloseSummary();
                return true;
            }
            return Modal;
        }

        /// <summary>Hover feedback for the LCD buttons.</summary>
        public void Hover(Vector2 p, bool valid)
        {
            ringBtn.EnableInClassList("lcd-btn--hover", valid && Ringing && ringBtn.worldBound.Contains(p));
            summaryBtn.EnableInClassList("lcd-paper-btn--hover", valid && onSummary != null && summaryBtn.worldBound.Contains(p));
        }

        public void ShowDayCard(string title, string subtitle, float time, float seconds, Action done)
        {
            Modal = true;
            cardDone = done;
            cardUntil = time + seconds;
            cardTitle.text = title;
            cardSub.text = subtitle ?? "";
            Show(dim, true);
            Show(card, true);
        }

        private void FinishCard()
        {
            Show(card, false);
            Show(dim, false);
            Modal = false;
            var cb = cardDone;
            cardDone = null;
            cb?.Invoke();
        }

        public void ShowRing(Action answered)
        {
            Ringing = true;
            onAnswered = answered;
            Show(ring, true);
        }

        public void AnswerRing()
        {
            if (!Ringing) return;
            Ringing = false;
            Show(ring, false);
            var cb = onAnswered;
            onAnswered = null;
            cb?.Invoke();
        }

        public void ShowDialogue(List<FeedLine> list, string goal, Action done)
        {
            if (list == null || list.Count == 0) { done?.Invoke(); return; }
            Modal = true;
            lines = list;
            lineIndex = 0;
            goalText = goal;
            onDialogueDone = done;
            Show(call, true);
            NextLine();
        }

        private void NextLine()
        {
            if (lines == null) return;
            if (lineIndex >= lines.Count)
            {
                Show(call, false);
                lines = null;
                Modal = false;
                var cb = onDialogueDone;
                onDialogueDone = null;
                cb?.Invoke();
                return;
            }
            var l = lines[lineIndex++];
            callWho.text = l.speaker.ToUpperInvariant();
            callText.text = l.text.Replace("{goal}", goalText);
            var face = PortraitFor != null ? PortraitFor(l.speaker, l.mood) : null;
            portrait.style.backgroundImage = face != null ? new StyleBackground(face) : new StyleBackground(StyleKeyword.None);
            portrait.style.display = face != null ? DisplayStyle.Flex : DisplayStyle.None;
        }

        public void ShowSummary(string title, string body, int warnings, int maxWarnings, string button, Action done)
        {
            Modal = true;
            onSummary = done;
            sumTitle.text = title;
            sumBody.text = body;
            sumStat.text = warnings + " de " + maxWarnings;
            sumStat.EnableInClassList("lcd-stat-value--bad", warnings > 0);
            warns.Clear();
            for (int i = 0; i < maxWarnings; i++)
            {
                var w = Add(warns, "lcd-warn");
                w.EnableInClassList("lcd-warn--on", i < warnings);
            }
            sumBtnText.text = button;
            Show(dim, true);
            Show(summary, true);
        }

        private void CloseSummary()
        {
            if (onSummary == null) return;
            Show(summary, false);
            Show(dim, false);
            Modal = false;
            GameAudio.Click();
            var cb = onSummary;
            onSummary = null;
            cb?.Invoke();
        }

        /// <summary>Dev helper: finishes whatever is on screen as if the player had clicked through it. Returns false when nothing was open.</summary>
        public bool DevSkip()
        {
            if (cardDone != null) { FinishCard(); return true; }
            if (Ringing) { AnswerRing(); return true; }
            if (lines != null) { lineIndex = lines.Count; NextLine(); return true; }
            if (onSummary != null) { CloseSummary(); return true; }
            return false;
        }

        /// <summary>Dev helper: drops every pending callback and hides all overlays, so the day flow can be restarted cleanly.</summary>
        public void DevReset()
        {
            cardDone = onAnswered = onDialogueDone = onSummary = null;
            lines = null;
            Ringing = false;
            Modal = false;
            foreach (var e in new[] { ring, call, card, summary, dim }) Show(e, false);
        }
    }
}
