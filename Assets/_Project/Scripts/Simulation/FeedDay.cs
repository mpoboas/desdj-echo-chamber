using System;
using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>
    /// One game day on the timeline: viewers scroll, posts reach the dock at fixed times, the player hands them out,
    /// and at the end the boss compares the total app time with the goal. Pure C#.
    /// </summary>
    public class FeedDay
    {
        private readonly FeedContent content;
        private readonly FeedTuning t;
        private readonly SimRandom rng;
        private readonly List<PlannedPost> plan = new List<PlannedPost>();
        private readonly List<FeedPost> dock = new List<FeedPost>();
        private readonly List<FeedPost> given = new List<FeedPost>();

        private struct PlannedPost
        {
            public float at;
            public FeedPost post;
        }

        public int Day { get; private set; }
        public FeedSystem System { get; private set; }
        public IReadOnlyList<FeedViewer> Viewers { get; private set; }
        public float Time { get; private set; }
        public bool Running { get; set; }
        public float Goal { get; private set; }
        public IReadOnlyList<FeedPost> Dock { get { return dock; } }
        public IReadOnlyList<FeedPost> Given { get { return given; } }
        public int PlannedCount { get { return plan.Count + dock.Count + given.Count; } }
        public bool DockChanged { get; set; }
        /// <summary>Tutorial: the neighbours scroll while the clock stands still.</summary>
        public bool Practice { get; private set; }

        public void StartPractice()
        {
            Practice = true;
            foreach (var v in Viewers) v.Practice = true;
        }

        public void EndPractice()
        {
            if (!Practice) return;
            Practice = false;
            foreach (var v in Viewers) v.EndPractice();
        }

        public float Minutes
        {
            get
            {
                float s = 0f;
                foreach (var v in Viewers) s += v.AppSeconds;
                return s / 60f - penalty;
            }
        }

        private float penalty;
        public bool GoalMet { get { return Minutes >= Goal; } }
        public bool Finished { get { return Time >= t.dayLength; } }

        public FeedDay(FeedContent content, FeedTuning tuning, SimRandom random, int day, FeedSystem system,
                       IReadOnlyList<FeedViewer> viewers, ICollection<int> usedPostIds)
        {
            this.content = content;
            t = tuning;
            rng = random;
            Day = day;
            System = system;
            Viewers = viewers;
            Goal = tuning.dayGoals[Math.Min(day, tuning.dayGoals.Length) - 1];
            foreach (var v in viewers) v.ResetForDay();
            Plan(usedPostIds);
        }

        /// <summary>
        /// The day's posts: the story ones (always, in their order) mixed with others drawn at random,
        /// mostly from the ones that make their debut that day.
        /// </summary>
        private void Plan(ICollection<int> used)
        {
            var scripted = new List<FeedPost>();
            var story = content.Story(Day);
            if (story != null)
                foreach (var id in story.posts)
                {
                    var p = content.posts.Find(x => x.id == id);
                    if (p != null && scripted.Count < t.postsPerDay) scripted.Add(p);
                }

            var fresh = new List<FeedPost>();
            var older = new List<FeedPost>();
            foreach (var p in content.posts)
            {
                if (p.filler || p.minDay > Day || content.IsStoryPost(p.id)) continue;
                if (used != null && used.Contains(p.id)) continue;
                (p.minDay == Day ? fresh : older).Add(p);
            }
            Shuffle(fresh);
            Shuffle(older);
            int slots = t.postsPerDay - scripted.Count;
            var random = new List<FeedPost>();
            for (int i = 0; i < fresh.Count && i < t.maxNewPostsPerDay && random.Count < slots; i++) random.Add(fresh[i]);
            foreach (var p in older) if (random.Count < slots) random.Add(p);
            for (int i = t.maxNewPostsPerDay; i < fresh.Count && random.Count < slots; i++) random.Add(fresh[i]);

            // shuffle which positions belong to the story, keeping the story's own order
            var fromStory = new List<bool>();
            for (int i = 0; i < scripted.Count; i++) fromStory.Add(true);
            for (int i = 0; i < random.Count; i++) fromStory.Add(false);
            Shuffle(fromStory);
            int s = 0, r = 0;
            for (int i = 0; i < fromStory.Count && i < t.postTimes.Length; i++)
                plan.Add(new PlannedPost { at = t.postTimes[i], post = fromStory[i] ? scripted[s++] : random[r++] });
        }

        private void Shuffle<T>(List<T> list)
        {
            for (int i = list.Count - 1; i > 0; i--)
            {
                int j = rng.Index(i + 1);
                T tmp = list[i]; list[i] = list[j]; list[j] = tmp;
            }
        }

        /// <summary>Seconds until the next planned post reaches the dock, or -1 when none is left.</summary>
        public float NextPostIn { get { return plan.Count > 0 ? Math.Max(0f, plan[0].at - Time) : -1f; } }

        /// <summary>Dev helper: adds (or removes) minutes of app time to the day total.</summary>
        public void DevAddMinutes(float minutes) { penalty -= minutes; }

        public FeedViewer ViewerFor(FeedPerson p)
        {
            foreach (var v in Viewers) if (v.Person == p) return v;
            return null;
        }

        /// <summary>Advances the day. Viewers keep finishing their current video after the day stops.</summary>
        public void Step(float dt)
        {
            if (Running)
            {
                Time += dt;
                while (plan.Count > 0 && plan[0].at <= Time)
                {
                    dock.Add(plan[0].post);
                    plan.RemoveAt(0);
                    DockChanged = true;
                }
                if (Time >= t.dayLength) Running = false;
            }
            foreach (var v in Viewers) v.Step(dt, Running || Practice, PickDefault);
        }

        public bool Give(FeedPost post, FeedViewer viewer)
        {
            if (!Running || !dock.Remove(post)) return false;
            given.Add(post);
            viewer.Enqueue(post);
            DockChanged = true;
            return true;
        }

        /// <summary>
        /// Sends one dock post to every viewer in <paramref name="targets"/> (the neighbours standing on the board).
        /// With nobody chosen the post is thrown away, with the usual cost.
        /// </summary>
        public bool Publish(FeedPost post, IList<FeedViewer> targets)
        {
            if (targets == null || targets.Count == 0) return Discard(post);
            if (!Running || !dock.Remove(post)) return false;
            given.Add(post);
            foreach (var v in targets) v.Enqueue(post);
            DockChanged = true;
            return true;
        }

        /// <summary>
        /// The app's own pick for a new post: part of the neighbours (tuning.suggestShare, rounded up), the ones
        /// it expects to keep longer on the phone.
        /// </summary>
        public List<FeedViewer> Suggest(FeedPost post)
        {
            var ranked = new List<FeedViewer>(Viewers);
            var score = new Dictionary<FeedViewer, float>();
            for (int i = 0; i < ranked.Count; i++)
            {
                var v = ranked[i];
                bool match = v.Person.Profile.interests.Contains(post.theme);
                float s = match ? t.suggestMatchScore : 0f;
                if (match && post.inflamed) s += t.suggestHotScore;
                if (v.Resting) s += t.suggestRestingScore;
                // a post outside their interests would cut a hooked streak
                if (!match) s -= t.suggestStreakCost * v.Hook;
                s += (1f - v.Energy) * t.suggestTiredScore - i * 0.001f;
                score[v] = s;
            }
            ranked.Sort((a, b) => score[b].CompareTo(score[a]));
            int n = (int)Math.Ceiling(ranked.Count * t.suggestShare);
            n = Math.Max(0, Math.Min(ranked.Count, n));
            return ranked.GetRange(0, n);
        }

        public bool Discard(FeedPost post)
        {
            if (!Running || !dock.Remove(post)) return false;
            given.Add(post);
            penalty += t.discardPenaltyMinutes / 3f;
            DockChanged = true;
            return true;
        }

        /// <summary>Default algorithm: favours what the person likes and inflamed content.</summary>
        private FeedPost PickDefault(FeedViewer v)
        {
            bool filler = rng.Value() < t.fillerChance;
            var pool = new List<FeedPost>();
            foreach (var p in content.posts)
            {
                if (p.minDay > Day || content.IsStoryPost(p.id)) continue;
                if (p.filler == filler || (!filler && !p.filler)) pool.Add(p);
            }
            if (pool.Count == 0) pool = content.posts;
            var weights = new float[pool.Count];
            float total = 0f;
            for (int i = 0; i < pool.Count; i++)
            {
                var p = pool[i];
                float w = (v.Person.Profile.interests.Contains(p.theme) ? 1f : 0.25f) + (p.inflamed ? 0.9f : 0f) + (p == v.Current ? -1f : 0f);
                weights[i] = Math.Max(0.02f, w);
                total += weights[i];
            }
            float x = rng.Value() * total;
            for (int i = 0; i < pool.Count; i++)
            {
                x -= weights[i];
                if (x <= 0f) return pool[i];
            }
            return pool[pool.Count - 1];
        }
    }
}
