using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>
    /// Explanations that wait for the player: each one shows when they first go to its view, until dismissed.
    /// Pure C#.
    /// </summary>
    public class TutorialTips
    {
        private readonly List<FeedTutorialStep> pending = new List<FeedTutorialStep>();
        private bool armed;

        public int Count { get { return pending.Count; } }

        /// <summary>Makes the tips available once their day comes; arming again does not bring seen ones back.</summary>
        public void Arm(FeedTutorialDay tips, int day)
        {
            if (armed || tips == null || day < tips.day) return;
            armed = true;
            pending.AddRange(tips.steps);
        }

        public FeedTutorialStep For(string view)
        {
            foreach (var t in pending)
                if (t.view == view) return t;
            return null;
        }

        public void Seen(FeedTutorialStep tip)
        {
            pending.Remove(tip);
        }
    }
}
