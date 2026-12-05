using System.Collections.Generic;
using NUnit.Framework;
using EchoChamber.Editor;

namespace EchoChamber.Tests
{
    public class TutorialTests
    {
        private static TutorialProgress Progress(params (string wait, string view)[] steps)
        {
            var list = new List<FeedTutorialStep>();
            foreach (var s in steps) list.Add(new FeedTutorialStep { wait = s.wait, view = s.view });
            return new TutorialProgress(list);
        }

        [Test]
        public void StepOnlyMovesWithTheActionItWaitsFor()
        {
            var p = Progress(("toggle", "Station"), ("send", "Station"));
            p.Did("send");
            Assert.AreEqual(0, p.Index);
            p.Did("toggle");
            Assert.AreEqual(1, p.Index);
            p.Did("send");
            Assert.IsTrue(p.Done);
        }

        [Test]
        public void ViewStepEndsOnArrivingAndVisitStepOnLeaving()
        {
            var p = Progress(("view", "Station"), ("visit", "Board"));
            p.Look("Home");
            Assert.AreEqual(0, p.Index);
            p.Look("Station");
            Assert.AreEqual(1, p.Index);
            p.Look("Home");
            p.Look("Board");
            Assert.IsFalse(p.Done);
            p.Look("Home");
            Assert.IsTrue(p.Done);
        }

        [Test]
        public void PracticeLeavesNoTraceOnTheDayOrThePeople()
        {
            var content = FeedContentImporter.Build();
            var c = new FeedCareer(content, new FeedTuning(), new SimRandom(3));
            var day = c.Current;
            var before = new List<(float, float)>();
            foreach (var v in day.Viewers) before.Add((v.Person.Aggression, v.Person.Bubble));
            day.StartPractice();
            foreach (var v in day.Viewers) v.Enqueue(content.tutorial.practice);
            for (float t = 0f; t < 120f; t += 0.1f) day.Step(0.1f);
            Assert.AreEqual(0f, day.Time);
            Assert.AreEqual(0f, day.Minutes);
            Assert.AreEqual(0, day.Dock.Count);
            for (int i = 0; i < day.Viewers.Count; i++)
            {
                var v = day.Viewers[i];
                Assert.IsFalse(v.Resting);
                Assert.AreEqual(before[i], (v.Person.Aggression, v.Person.Bubble));
            }
            day.EndPractice();
            Assert.IsFalse(day.Practice);
            foreach (var v in day.Viewers) Assert.AreEqual(0, v.QueuedCount);
        }

        [Test]
        public void TipsWaitForTheirDayAndEachShowsOnce()
        {
            var day = new FeedTutorialDay { day = 3 };
            day.steps.Add(new FeedTutorialStep { view = "Street" });
            day.steps.Add(new FeedTutorialStep { view = "Board" });
            var tips = new TutorialTips();
            tips.Arm(day, 2);
            Assert.IsNull(tips.For("Street"));
            tips.Arm(day, 3);
            Assert.IsNull(tips.For("Home"));
            tips.Seen(tips.For("Board"));
            tips.Arm(day, 4);
            Assert.IsNull(tips.For("Board"));
            Assert.IsNotNull(tips.For("Street"));
        }

        [Test]
        public void EveryDayOfTheTutorialHasKnownSteps()
        {
            var guide = FeedContentImporter.Build().tutorial;
            var waits = new[] { "answer", "view", "visit", "toggle", "all", "send", "focus", "button" };
            Assert.IsNotNull(guide.Day(1));
            Assert.AreEqual("Sara", guide.Day(1).call[0].speaker);
            Assert.IsNull(guide.Day(3));
            Assert.AreEqual(3, guide.tips.day);
            Assert.AreEqual(3, guide.tips.steps.Count);
            Assert.IsFalse(string.IsNullOrEmpty(guide.practice.text));
            foreach (var d in guide.days)
                foreach (var s in d.steps)
                {
                    CollectionAssert.Contains(waits, s.wait, s.id);
                    if (s.wait == "view" || s.wait == "visit")
                        Assert.IsTrue(System.Enum.TryParse<ViewId>(s.view, out _), s.id);
                }
        }
    }
}
