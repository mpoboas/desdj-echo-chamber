using System;
using System.Collections.Generic;

namespace EchoChamber
{
    [Serializable]
    public class FeedLine
    {
        public string speaker;
        public string text;
        /// <summary>Optional portrait expression (e.g. "annoyed", "pointing"); empty means neutral.</summary>
        public string mood;
        /// <summary>Optional scene action fired when the line appears (e.g. "openBlinds"); empty means none.</summary>
        public string action;
        /// <summary>Optional "met" or "missed": the line is only said after a day that went that way.</summary>
        public string after;
    }

    [Serializable]
    public class FeedDialogueDay
    {
        public int day;
        public string title;
        public string subtitle;
        public List<FeedLine> pre = new List<FeedLine>();
        public List<FeedLine> call = new List<FeedLine>();

        /// <summary>The morning call as it is said, given how the day before went.</summary>
        public List<FeedLine> Call(bool lastMet)
        {
            string skip = lastMet ? "missed" : "met";
            return call.FindAll(l => l.after != skip);
        }
    }

    /// <summary>Phone calls and day cards. {goal} in a line is replaced by the day goal in minutes.</summary>
    [Serializable]
    public class FeedDialogue
    {
        public List<FeedDialogueDay> days = new List<FeedDialogueDay>();
        public List<FeedLine> met = new List<FeedLine>();
        public List<FeedLine> missed = new List<FeedLine>();
        public List<FeedLine> fired = new List<FeedLine>();

        public FeedDialogueDay Day(int day)
        {
            foreach (var d in days)
                if (d.day == day) return d;
            return null;
        }
    }
}
