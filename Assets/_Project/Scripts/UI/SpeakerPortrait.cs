// Parked: built on v1 UI (HudView, SubtitleView, OverlayView) removed in v2. Port pending, see PLAN.md.
#if ECHO_V1_UI_PENDING_PORT
using System;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>Portrait shown next to a subtitle when the speaker name contains <see cref="speakerContains"/>.</summary>
    [Serializable]
    public class SpeakerPortrait
    {
        public string speakerContains;
        public Sprite normal;
        [Tooltip("Used for Hint-style lines; falls back to Normal.")]
        public Sprite hint;
        [Tooltip("Used for Alarm-style lines; falls back to Normal.")]
        public Sprite alarm;

        public bool Matches(string who)
        {
            return !string.IsNullOrEmpty(speakerContains) && who != null
                && who.IndexOf(speakerContains, StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public Sprite For(SubtitleView.Style style)
        {
            if (style == SubtitleView.Style.Alarm && alarm != null) return alarm;
            if (style == SubtitleView.Style.Hint && hint != null) return hint;
            return normal;
        }
    }
}

#endif
