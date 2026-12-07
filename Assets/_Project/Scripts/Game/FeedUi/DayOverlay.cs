using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// Day flow UI drawn over the room (screen space): ringing notice, phone calls with portraits, day card,
    /// end-of-day summary and newspaper, and the hint to leave a close-up. Style lives in CentralFeeds.uss (lcd-* classes).
    /// The controller passes clicks, mapped to panel space, to <see cref="TryClick"/>.
    /// </summary>
    public class DayOverlay
    {
        public VisualElement Root;
        public Func<string, string, Sprite> PortraitFor;
        /// <summary>Raised when a dialogue line that carries an action appears (e.g. "openBlinds").</summary>
        public event Action<string> LineAction;

        private VisualElement ring, call, portrait, dim, card, cardLogo, summary, summaryBtn, warns;
        private Label backHint, callWho, callText, cardTitle, cardSub, sumTitle, sumBody, sumBtnText, sumStat;
        private Action onAnswered, onDialogueDone, onSummary, cardDone;
        private List<FeedLine> lines;
        private int lineIndex;
        private string goalText = "";
        private float cardUntil = -1f;
        private int openedFrame = -1;

        private VisualElement guide, guideBubble, guideFace, guideNext, guideSkip, marker;
        private Label guideWho, guideText;
        private Action onGuideNext, onGuideSkip;

        // between days: the screen fades to dark, the newspaper comes up, a click, and the next day starts
        private const float FadeSeconds = 0.8f, PaperSeconds = 0.5f, ReadSeconds = 1f;
        private enum News { Off, FadeIn, Reading, FadeOut }
        private News newsState;
        private VisualElement black, paper;
        private Label paperHeadline, paperArticle;
        private float newsStart = -1f, newsClock;
        private Action onNewsDone;

        public bool Ringing { get; private set; }
        /// <summary>True while a call, the day card, the newspaper or the summary is up (room clicks and the feed are blocked).</summary>
        public bool Modal { get; private set; }

        public void Build(VisualElement parent, Sprite logo)
        {
            Root = new VisualElement { pickingMode = PickingMode.Ignore };
            Root.AddToClassList("lcd-layer");
            parent.Add(Root);

            dim = Add(Root, "lcd-dim");

            ring = Add(Root, "lcd-ring");
            Add(ring, "lcd-ring-dot");
            ring.Add(Text("O telefone está a tocar", "lcd-ring-text"));

            backHint = Text("Esc: voltar à mesa", "lcd-back");
            Root.Add(backHint);

            call = Add(Root, "lcd-call");
            portrait = Add(call, "lcd-portrait");
            var cb = Add(call, "lcd-call-body");
            callWho = Text("", "lcd-call-who");
            callText = Text("", "lcd-call-text");
            cb.Add(callWho);
            cb.Add(callText);
            cb.Add(Text("clica para continuar", "lcd-call-hint"));

            marker = Add(Root, "lcd-marker");
            guide = Add(Root, "lcd-guide");
            guideBubble = Add(guide, "lcd-guide-bubble");
            guideFace = Add(guideBubble, "lcd-guide-face");
            var gb = Add(guideBubble, "lcd-guide-body");
            guideWho = Text("", "lcd-call-who");
            guideText = Text("", "lcd-guide-text");
            gb.Add(guideWho);
            gb.Add(guideText);
            guideNext = Add(gb, "lcd-guide-next");
            guideNext.Add(Text("Continuar", "lcd-btn-text"));
            guideSkip = Add(guide, "lcd-guide-skip");
            guideSkip.Add(Text("Saltar tutorial", "lcd-guide-skip-text"));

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
            var eyebrow = Text("FIM DO DIA", "lcd-eyebrow");
            eyebrow.AddToClassList("lcd-day-only");
            summary.Add(eyebrow);
            sumTitle = Text("", "lcd-title");
            sumBody = Text("", "lcd-para");
            summary.Add(sumTitle);
            summary.Add(sumBody);
            Add(summary, "lcd-rule").AddToClassList("lcd-day-only");
            var stat = Add(summary, "lcd-stat");
            stat.AddToClassList("lcd-day-only");
            stat.Add(Text("Avisos do chefe", "lcd-stat-label"));
            warns = Add(stat, "lcd-warns");
            sumStat = Text("", "lcd-stat-value");
            stat.Add(sumStat);
            summaryBtn = Add(summary, "lcd-paper-btn");
            sumBtnText = Text("", "lcd-paper-btn-text");
            summaryBtn.Add(sumBtnText);

            BuildNewspaper();
        }

        /// <summary>A folded newspaper over a dark screen: only the headline and a short text can be read.</summary>
        private void BuildNewspaper()
        {
            // added last, so it covers everything else on the overlay
            black = Add(Root, "lcd-black");
            paper = Add(black, "lcd-np");
            Add(paper, "lcd-np-under");
            var sheet = Add(paper, "lcd-np-sheet");
            sheet.Add(Text("JORNAL DO BAIRRO", "lcd-np-masthead"));
            Add(sheet, "lcd-np-rule");
            paperHeadline = Text("", "lcd-np-headline");
            sheet.Add(paperHeadline);
            var row = Add(sheet, "lcd-np-row");
            var photo = Add(row, "lcd-np-photo");
            Add(photo, "lcd-np-photo-sun");
            Add(photo, "lcd-np-photo-block");
            paperArticle = Text("", "lcd-np-article");
            row.Add(paperArticle);
            var columns = Add(sheet, "lcd-np-columns");
            for (int c = 0; c < 3; c++)
            {
                var column = Add(columns, "lcd-np-column");
                for (int i = 0; i < 6; i++)
                    Add(column, "lcd-np-line").style.width = Length.Percent(i == 5 ? 55f : 100f - (i + c) % 3 * 6f);
            }
            black.Add(Text("clica para continuar", "lcd-np-hint"));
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
            if (newsState != News.Off) TickNewspaper(time);
        }

        public void ShowNewspaper(string headline, string article, Action done)
        {
            Modal = true;
            onNewsDone = done;
            paperHeadline.text = headline;
            paperArticle.text = article ?? "";
            newsState = News.FadeIn;
            newsStart = -1f;
            newsClock = 0f;
            black.style.opacity = 0f;
            paper.style.opacity = 0f;
            Show(black, true);
        }

        private void TickNewspaper(float time)
        {
            if (newsStart < 0f) newsStart = time;
            newsClock = time - newsStart;
            if (newsState == News.FadeOut)
            {
                black.style.opacity = 1f - Mathf.Clamp01(newsClock / FadeSeconds);
                if (newsClock >= FadeSeconds) FinishNewspaper();
                return;
            }
            black.style.opacity = Mathf.Clamp01(newsClock / FadeSeconds);
            float k = Mathf.SmoothStep(0f, 1f, (newsClock - FadeSeconds) / PaperSeconds);
            paper.style.opacity = k;
            paper.style.scale = new Scale(Vector3.one * Mathf.Lerp(0.94f, 1f, k));
            if (newsState == News.FadeIn && newsClock >= FadeSeconds + PaperSeconds) newsState = News.Reading;
        }

        /// <summary>The click that closes the newspaper only counts once it has been on screen for a moment.</summary>
        private void CloseNewspaper()
        {
            if (newsState != News.Reading || newsClock < FadeSeconds + ReadSeconds) return;
            GameAudio.Click();
            newsState = News.FadeOut;
            newsStart = -1f;
            paper.style.opacity = 0f;
        }

        private void FinishNewspaper()
        {
            newsState = News.Off;
            Show(black, false);
            Modal = false;
            var cb = onNewsDone;
            onNewsDone = null;
            cb?.Invoke();
        }

        /// <summary>Mouse press mapped to panel space. Returns true when the overlay used it.</summary>
        public bool TryClick(Vector2 p)
        {
            // the click that answered the phone must not also skip the first line
            if (Time.frameCount == openedFrame) return true;
            if (newsState != News.Off) { CloseNewspaper(); return true; }
            if (lines != null) { NextLine(); return true; }
            if (onSummary != null)
            {
                if (summaryBtn.worldBound.Contains(p)) CloseSummary();
                return true;
            }
            return Modal;
        }

        /// <summary>Hover feedback for the buttons.</summary>
        public void Hover(Vector2 p, bool valid)
        {
            summaryBtn.EnableInClassList("lcd-paper-btn--hover", valid && onSummary != null && summaryBtn.worldBound.Contains(p));
        }

        // ---- tutorial guide: a bubble that does not block the room, and a ring over the tool ----

        public void ShowGuide(string speaker, string text, string place, Action skip)
        {
            onGuideSkip = skip;
            onGuideNext = null;
            guideWho.text = speaker.ToUpperInvariant();
            guideText.text = text ?? "";
            var face = PortraitFor != null ? PortraitFor(speaker, null) : null;
            guideFace.style.backgroundImage = face != null ? new StyleBackground(face) : new StyleBackground(StyleKeyword.None);
            guideBubble.style.display = string.IsNullOrEmpty(text) ? DisplayStyle.None : DisplayStyle.Flex;
            guideSkip.style.display = skip != null ? DisplayStyle.Flex : DisplayStyle.None;
            guide.EnableInClassList("lcd-guide--left", place == "left");
            guide.EnableInClassList("lcd-guide--corner", place == "corner");
            Show(guideNext, false);
            Show(guide, true);
        }

        /// <summary>Adds the "Continuar" button to the bubble on screen (does nothing if it is already there).</summary>
        public void OfferContinue(Action next)
        {
            if (onGuideNext != null) return;
            onGuideNext = next;
            Show(guideNext, true);
        }

        /// <summary>Puts the pulsing ring at a panel position, or hides it.</summary>
        public void SetMarker(Vector2? at, float time)
        {
            Show(marker, at.HasValue);
            if (!at.HasValue) return;
            float k = 1f + 0.14f * Mathf.Sin(time * 5f);
            marker.style.left = at.Value.x - 45f;
            marker.style.top = at.Value.y - 45f;
            marker.style.scale = new Scale(new Vector3(k, k, 1f));
        }

        public void HideGuide()
        {
            onGuideNext = onGuideSkip = null;
            Show(guide, false);
            Show(marker, false);
        }

        public bool GuideShown => guide.ClassListContains("lcd--on");

        /// <summary>True when the mouse is over the guide, so the room must not take that click.</summary>
        public bool OverGuide(Vector2 p)
        {
            if (!GuideShown) return false;
            return guideBubble.resolvedStyle.display == DisplayStyle.Flex && guideBubble.worldBound.Contains(p)
                   || onGuideSkip != null && guideSkip.worldBound.Contains(p);
        }

        public void ClickGuide(Vector2 p)
        {
            guideNext.EnableInClassList("lcd-btn--hover", false);
            if (onGuideNext != null && guideNext.worldBound.Contains(p))
            {
                GameAudio.Click();
                onGuideNext();
            }
            else if (onGuideSkip != null && guideSkip.worldBound.Contains(p))
            {
                GameAudio.Click();
                onGuideSkip();
            }
        }

        /// <summary>Shows how to leave a close-up view.</summary>
        public void SetBackHint(bool on, bool clickOutside)
        {
            backHint.text = clickOutside ? "Esc ou clica fora: voltar à mesa" : "Esc: voltar à mesa";
            Show(backHint, on);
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
            openedFrame = Time.frameCount;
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
            if (!string.IsNullOrEmpty(l.action)) LineAction?.Invoke(l.action);
        }

        public void ShowSummary(string title, string body, int warnings, int maxWarnings, string button, Action done)
        {
            Modal = true;
            onSummary = done;
            summary.RemoveFromClassList("lcd-summary--final");
            sumTitle.text = title;
            sumBody.text = body ?? "";
            sumBody.style.display = string.IsNullOrEmpty(body) ? DisplayStyle.None : DisplayStyle.Flex;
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

        /// <summary>The last card of the week: only the ending, its text and a button.</summary>
        public void ShowEnding(string title, string text, string button, Action done)
        {
            ShowSummary(title, text, 0, 0, button, done);
            summary.AddToClassList("lcd-summary--final");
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
            if (newsState != News.Off) { FinishNewspaper(); return true; }
            if (Ringing) { AnswerRing(); return true; }
            if (lines != null) { lineIndex = lines.Count; NextLine(); return true; }
            if (onSummary != null) { CloseSummary(); return true; }
            return false;
        }

        /// <summary>Dev helper: drops every pending callback and hides all overlays, so the day flow can be restarted cleanly.</summary>
        public void DevReset()
        {
            cardDone = onAnswered = onDialogueDone = onSummary = onNewsDone = null;
            newsState = News.Off;
            lines = null;
            Ringing = false;
            Modal = false;
            foreach (var e in new[] { ring, call, card, summary, dim, black }) Show(e, false);
            HideGuide();
        }
    }
}
