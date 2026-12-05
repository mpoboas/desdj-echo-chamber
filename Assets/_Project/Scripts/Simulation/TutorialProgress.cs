using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>
    /// Which tutorial step is on and what moves it forward: most steps wait for the player to do the thing they
    /// explain. Pure C#.
    /// </summary>
    public class TutorialProgress
    {
        private readonly IReadOnlyList<FeedTutorialStep> steps;
        private bool visited;

        public int Index { get; private set; }
        public bool Done { get { return Index >= steps.Count; } }
        public FeedTutorialStep Current { get { return Done ? null : steps[Index]; } }

        public TutorialProgress(IReadOnlyList<FeedTutorialStep> steps)
        {
            this.steps = steps;
        }

        public bool Has(string wait)
        {
            foreach (var s in steps)
                if (s.wait == wait) return true;
            return false;
        }

        /// <summary>True when the step needs no particular view, or the player is in it.</summary>
        public bool InView(string view)
        {
            return !Done && (string.IsNullOrEmpty(Current.view) || Current.view == view);
        }

        /// <summary>The player did something: answer, toggle, all, send, focus or button.</summary>
        public void Did(string action)
        {
            if (!Done && Current.wait == action) Next();
        }

        /// <summary>
        /// Call with the camera view. A "view" step ends on arriving there; a "visit" step ends on leaving, so
        /// there is time to look.
        /// </summary>
        public void Look(string view)
        {
            if (Done) return;
            bool there = Current.view == view;
            if (Current.wait == "view" && there) Next();
            else if (Current.wait == "visit")
            {
                if (there) visited = true;
                else if (visited) Next();
            }
        }

        public void Skip()
        {
            Index = steps.Count;
        }

        private void Next()
        {
            Index++;
            visited = false;
        }
    }
}
