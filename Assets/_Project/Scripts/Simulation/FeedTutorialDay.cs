using System;
using System.Collections.Generic;

namespace EchoChamber
{
    [Serializable]
    public class FeedTutorialDay
    {
        public int day;
        /// <summary>Who answers when the tutorial rings the phone.</summary>
        public List<FeedLine> call = new List<FeedLine>();
        public List<FeedTutorialStep> steps = new List<FeedTutorialStep>();
    }
}
