using System.Linq;
using NUnit.Framework;
using EchoChamber.Editor;

namespace EchoChamber.Tests
{
    public class FeedDayTests
    {
        private FeedContent content;

        [SetUp]
        public void SetUp()
        {
            content = FeedContentImporter.Build();
        }

        private static void Run(FeedCareer c, float seconds, System.Action<FeedDay> each = null)
        {
            c.Current.Running = true;
            for (float t = 0f; t < seconds; t += 0.1f)
            {
                c.Current.Step(0.1f);
                if (each != null) each(c.Current);
            }
        }

        [Test]
        public void TheMorningCallFollowsHowTheDayBeforeWent()
        {
            var day = new FeedDialogueDay();
            day.call.Add(new FeedLine { text = "good", after = "met" });
            day.call.Add(new FeedLine { text = "bad", after = "missed" });
            day.call.Add(new FeedLine { text = "always" });
            CollectionAssert.AreEqual(new[] { "good", "always" }, day.Call(true).Select(l => l.text));
            CollectionAssert.AreEqual(new[] { "bad", "always" }, day.Call(false).Select(l => l.text));

            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 999f, 0f, 0f } }, new SimRandom(3));
            Assert.IsTrue(c.LastMet);
            c.EndDay();
            Assert.IsFalse(c.LastMet);
        }

        [Test]
        public void DayOneOnlyReleasesBasePosts()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(3));
            var seen = new System.Collections.Generic.List<FeedPost>();
            Run(c, 90f, d => { foreach (var p in d.Dock) if (!seen.Contains(p)) seen.Add(p); });
            Assert.AreEqual(5, seen.Count);
            Assert.IsTrue(seen.All(p => p.role == FeedRole.Base && !p.inflamed && !p.filler));
        }

        [Test]
        public void DayTwoBringsInflamedPosts()
        {
            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 0f, 0f, 0f } }, new SimRandom(3));
            Run(c, 95f);
            c.EndDay();
            var seen = new System.Collections.Generic.List<FeedPost>();
            Run(c, 90f, d => { foreach (var p in d.Dock) if (!seen.Contains(p)) seen.Add(p); });
            Assert.IsTrue(seen.Any(p => p.inflamed));
        }

        [Test]
        public void PostsAreReleasedAtTheirTimesAndNeverRepeat()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(5));
            var seen = new System.Collections.Generic.List<int>();
            Run(c, 95f, d => { foreach (var p in d.Dock) if (!seen.Contains(p.id)) seen.Add(p.id); });
            Assert.AreEqual(seen.Count, seen.Distinct().Count());
            Assert.IsTrue(c.Current.Finished);
        }

        [Test]
        public void StoryPostsAlwaysComeOutOnTheirDayAndInOrder()
        {
            for (int seed = 1; seed <= 20; seed++)
            {
                var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 0f, 0f, 0f, 0f, 0f } }, new SimRandom(seed));
                for (int day = 1; day <= 5; day++)
                {
                    var seen = new System.Collections.Generic.List<int>();
                    c.Current.Running = true;
                    // posts are taken off the desk as they arrive, so the dock limit never hides one
                    for (float t = 0f; t < 95f; t += 0.1f)
                    {
                        c.Current.Step(0.1f);
                        while (c.Current.Dock.Count > 0 && c.Current.Running)
                        {
                            seen.Add(c.Current.Dock[0].id);
                            c.Current.Discard(c.Current.Dock[0]);
                        }
                    }
                    var expected = content.Story(day).posts;
                    CollectionAssert.AreEqual(expected, seen.Where(content.IsStoryPost).ToList(), "day " + day + " seed " + seed);
                    Assert.AreEqual(5, seen.Count);
                    c.EndDay();
                }
            }
        }

        [Test]
        public void NobodyScrollsBeforeTheDayRuns()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(1));
            for (int i = 0; i < 100; i++) c.Current.Step(0.1f);
            Assert.AreEqual(0f, c.Current.Minutes, 0.0001f);
        }

        [Test]
        public void GivingAPostReachesTheViewer()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(1));
            Run(c, 5f);
            var post = c.Current.Dock[0];
            var rosa = c.Current.ViewerFor(c.System.Find("Rosa"));
            Assert.IsTrue(c.Current.Give(post, rosa));
            Assert.AreEqual(0, c.Current.Dock.Count);
            Assert.AreEqual(1, c.Current.Given.Count);
        }

        [Test]
        public void PublishingReachesEveryChosenViewer()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(1));
            Run(c, 5f);
            var targets = c.Viewers.Take(2).ToList();
            var before = targets.Select(v => v.QueuedCount).ToList();
            Assert.IsTrue(c.Current.Publish(c.Current.Dock[0], targets));
            Assert.AreEqual(0, c.Current.Dock.Count);
            Assert.AreEqual(1, c.Current.Given.Count);
            for (int i = 0; i < targets.Count; i++) Assert.AreEqual(before[i] + 1, targets[i].QueuedCount);
        }

        [Test]
        public void SuggestionRaisesHalfRoundedUpAndFavoursInterests()
        {
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(1));
            Run(c, 5f);
            var post = c.Current.Dock[0];
            var picked = c.Current.Suggest(post);
            Assert.AreEqual((c.Viewers.Count + 1) / 2, picked.Count);
            int fans = c.Viewers.Count(v => v.Person.Profile.interests.Contains(post.theme));
            int pickedFans = picked.Count(v => v.Person.Profile.interests.Contains(post.theme));
            Assert.AreEqual(System.Math.Min(fans, picked.Count), pickedFans);
        }

        [Test]
        public void FailingGoalGivesWarningAndThreeFire()
        {
            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 999f, 999f, 999f, 999f } }, new SimRandom(1));
            for (int i = 0; i < 3; i++)
            {
                Run(c, 95f);
                Assert.IsFalse(c.EndDay());
            }
            Assert.AreEqual(3, c.Warnings);
            Assert.IsTrue(c.Fired);
            Assert.IsTrue(c.Finished);
        }

        [Test]
        public void MetGoalGivesNoWarning()
        {
            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 0.1f, 0.1f } }, new SimRandom(1));
            Run(c, 95f);
            Assert.IsTrue(c.EndDay());
            Assert.AreEqual(0, c.Warnings);
        }

        [Test]
        public void CareerEndsAfterLastDay()
        {
            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 0f, 0f } }, new SimRandom(1));
            c.EndDay();
            Assert.IsFalse(c.Finished);
            c.EndDay();
            Assert.IsTrue(c.Finished);
        }

        [Test]
        public void HiddenStateSurvivesTheNightAndNewPeopleJoin()
        {
            var c = new FeedCareer(content, new FeedTuning { dayGoals = new[] { 0f, 0f } }, new SimRandom(2));
            var armando = c.System.Find("Armando");
            armando.Aggression = 0.9f;
            Run(c, 95f);
            c.EndDay();
            Assert.Greater(c.System.Find("Armando").Aggression, 0.6f);
            Assert.IsNotNull(c.System.Find("Leonor"));
            Assert.AreEqual(4, c.Viewers.Count);
        }
    }
}
