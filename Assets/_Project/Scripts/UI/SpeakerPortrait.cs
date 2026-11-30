using System;
using System.Collections.Generic;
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
        [Tooltip("Named expressions (e.g. satisfied, annoyed, pointing) picked by FeedLine.mood.")]
        public List<PortraitMood> moods = new List<PortraitMood>();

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

        /// <summary>Sprite for a named mood; falls back to Normal when the mood is empty or unknown.</summary>
        public Sprite For(string mood)
        {
            if (!string.IsNullOrEmpty(mood))
                foreach (var m in moods)
                    if (string.Equals(m.name, mood, StringComparison.OrdinalIgnoreCase) && m.sprite != null) return m.sprite;
            return normal;
        }
    }
}
