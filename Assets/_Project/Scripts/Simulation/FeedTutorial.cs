using System;
using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>The guided steps of the first day, the post used to try them out and the later tips.</summary>
    [Serializable]
    public class FeedTutorial
    {
        public string speaker;
        public FeedPost practice = new FeedPost();
        public List<FeedTutorialDay> days = new List<FeedTutorialDay>();

        public FeedTutorialDay tips = new FeedTutorialDay();

        public FeedTutorialDay Day(int day)
        {
            foreach (var d in days)
                if (d.day == day) return d;
            return null;
        }
    }
}
