using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace EchoChamber
{
    /// <summary>
    /// Screen-space flow UI for the v2 day (uGUI): ringing phone, phone calls with portraits, day card and
    /// end-of-day summary. Calls use the Subtitles prefab (<see cref="SubtitleView"/>); the day card and the
    /// summary are paper cards from the Overlay prefab (<see cref="OverlayView"/>). Replaces the old UI Toolkit HUD.
    /// </summary>
    public class ScreenHud : MonoBehaviour
    {
        public static ScreenHud Instance { get; private set; }

        [SerializeField] private float dayCardWidth = 720f;
        [SerializeField] private float summaryWidth = 760f;
        [SerializeField] private string ringSpeaker = "Telefone";
        [SerializeField] private string ringText = "O telefone está a tocar.";
        [SerializeField] private string ringFooter = "clica para atender";
        [SerializeField] private string lineFooter = "clica para continuar";

        public bool Ringing { get; private set; }
        /// <summary>True while a call, the day card or the summary is up (room clicks are blocked).</summary>
        public bool Modal { get; private set; }
        /// <summary>True on the frame a click answered the phone or advanced a line, so the LCD ignores it.</summary>
        public bool ClickConsumedThisFrame => consumedFrame == Time.frameCount;

        private Action onAnswered, onDialogueDone, onSummary, cardDone;
        private List<FeedLine> lines;
        private int lineIndex;
        private string goalText = "";
        private float cardUntil = -1f;
        private int consumedFrame = -1;
        private int shownFrame = -1;

        private void Awake()
        {
            Instance = this;
        }

        private void Update()
        {
            if (PauseMenuView.Instance != null && PauseMenuView.Instance.IsOpen) return;
            if (cardDone != null && Time.time >= cardUntil) FinishCard();

            var m = Mouse.current;
            if (m == null || !m.leftButton.wasPressedThisFrame || Time.frameCount == shownFrame) return;
            if (DevMenu.Blocking) return;
            if (Ringing) { consumedFrame = Time.frameCount; AnswerRing(); }
            else if (lines != null) { consumedFrame = Time.frameCount; NextLine(); }
        }

        public void ShowDayCard(string title, string subtitle, float seconds, Action done)
        {
            Modal = true;
            cardDone = done;
            cardUntil = Time.time + seconds;
            var overlay = OverlayView.Instance;
            if (overlay == null) return;
            var card = overlay.Open(dayCardWidth);
            card.Logo();
            card.Title(title);
            if (!string.IsNullOrEmpty(subtitle)) card.Para(subtitle);
            card.Done();
        }

        private void FinishCard()
        {
            if (OverlayView.Instance != null) OverlayView.Instance.Close();
            Modal = false;
            var cb = cardDone;
            cardDone = null;
            cb?.Invoke();
        }

        public void ShowRing(Action answered)
        {
            Ringing = true;
            onAnswered = answered;
            shownFrame = Time.frameCount;
            if (SubtitleView.Instance != null) SubtitleView.Instance.ShowLine(ringSpeaker, ringText, null, ringFooter);
        }

        public void AnswerRing()
        {
            if (!Ringing) return;
            Ringing = false;
            if (SubtitleView.Instance != null) SubtitleView.Instance.Clear();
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
            shownFrame = Time.frameCount;
            NextLine();
        }

        private void NextLine()
        {
            if (lines == null) return;
            var sv = SubtitleView.Instance;
            if (lineIndex >= lines.Count)
            {
                if (sv != null) sv.Clear();
                lines = null;
                Modal = false;
                var cb = onDialogueDone;
                onDialogueDone = null;
                cb?.Invoke();
                return;
            }
            var l = lines[lineIndex++];
            if (sv != null) sv.ShowLine(l.speaker, l.text.Replace("{goal}", goalText), l.mood, lineFooter);
        }

        public void ShowSummary(string title, string body, int warnings, int maxWarnings, string button, Action done)
        {
            Modal = true;
            onSummary = done;
            var overlay = OverlayView.Instance;
            if (overlay == null) return;
            var card = overlay.Open(summaryWidth);
            card.Eyebrow("Fim do dia");
            card.Title(title);
            card.Para(body);
            card.Rule();
            card.Stat("Avisos do chefe", warnings + " de " + maxWarnings, warnings > 0 ? overlay.bad : overlay.good);
            card.Button(button, CloseSummary);
            card.Done();
        }

        private void CloseSummary()
        {
            if (onSummary == null) return;
            if (OverlayView.Instance != null) OverlayView.Instance.Close();
            Modal = false;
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
            cardDone = null;
            onAnswered = null;
            onDialogueDone = null;
            onSummary = null;
            lines = null;
            Ringing = false;
            Modal = false;
            if (SubtitleView.Instance != null) SubtitleView.Instance.Clear();
            if (OverlayView.Instance != null) OverlayView.Instance.Close();
        }
    }
}
