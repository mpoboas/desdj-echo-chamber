using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>Call portrait used when the speaker name contains <see cref="speakerContains"/>; the line's mood picks the expression.</summary>
    [Serializable]
    public class SpeakerPortrait
    {
        public string speakerContains;
        public Sprite normal;
        [Tooltip("Named expressions (e.g. satisfied, annoyed, pointing) picked by FeedLine.mood.")]
        public List<PortraitMood> moods = new List<PortraitMood>();

        public bool Matches(string who)
        {
            return !string.IsNullOrEmpty(speakerContains) && who != null
                && who.IndexOf(speakerContains, StringComparison.OrdinalIgnoreCase) >= 0;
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
