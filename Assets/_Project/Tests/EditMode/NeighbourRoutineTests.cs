using System.Collections.Generic;
using NUnit.Framework;

namespace EchoChamber.Tests
{
    public class NeighbourRoutineTests
    {
        private const float Dt = 0.05f;

        private static GameSimulation StartedSim(int seed, bool external)
        {
            var sim = TestContent.Sim(seed);
            sim.Routine.ExternalControl = external;
            sim.StartGame();
            return sim;
        }

        /// <summary>Everyone stands still at a place with a long wait, no pending post.</summary>
        private static void MakeEveryoneWait(GameSimulation sim, float dwell)
        {
            foreach (var n in sim.Neighbours)
            {
                n.Path.Clear();
                n.Dwell = dwell;
                n.PendingPostDwell = null;
            }
        }

        private static void Publish(GameSimulation sim)
        {
            var decisions = new List<KeyValuePair<PostData, DecisionMode>>();
            foreach (var p in sim.TurnPosts) decisions.Add(new KeyValuePair<PostData, DecisionMode>(p, DecisionMode.Normal));
            sim.Publish(decisions);
        }

        /// <summary>Mirrors the behaviour graph: walk is left to the simulation, the rest is triggered here.</summary>
        private static void Orchestrate(GameSimulation sim)
        {
            var r = sim.Routine;
            foreach (var n in sim.Neighbours)
            {
                if (r.IsWalking(n)) continue;
                if (r.HasPendingPost(n)) r.ReactToPost(n);
                else if (r.IsWaitOver(n)) r.Decide(n);
            }
        }

        // ------------------------------------------------------------------ ReactToPost

        [Test]
        public void ReactToPostCutsDwellToPendingValue()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.Dwell = 5f;
            n.PendingPostDwell = 0.8f;
            int before = sim.Routine.PostReactionCount;

            bool reacted = sim.Routine.ReactToPost(n);

            Assert.IsTrue(reacted);
            Assert.AreEqual(0.8f, n.Dwell, 0.0001f);
            Assert.IsFalse(n.PendingPostDwell.HasValue);
            Assert.AreEqual(before + 1, sim.Routine.PostReactionCount);
        }

        [Test]
        public void ReactToPostKeepsDwellWhenPendingValueIsLarger()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.Dwell = 0.5f;
            n.PendingPostDwell = 1.2f;

            bool reacted = sim.Routine.ReactToPost(n);

            Assert.IsTrue(reacted);
            Assert.AreEqual(0.5f, n.Dwell, 0.0001f);
            Assert.IsFalse(n.PendingPostDwell.HasValue);
            Assert.AreEqual(1, sim.Routine.PostReactionCount);
        }

        [Test]
        public void ReactToPostWithoutPendingPostChangesNothing()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.Dwell = 3f;
            n.PendingPostDwell = null;

            bool reacted = sim.Routine.ReactToPost(n);

            Assert.IsFalse(reacted);
            Assert.AreEqual(3f, n.Dwell, 0.0001f);
            Assert.IsFalse(n.PendingPostDwell.HasValue);
            Assert.AreEqual(0, sim.Routine.PostReactionCount);
        }

        // ------------------------------------------------------------------ queries

        [Test]
        public void IsWalkingFollowsThePath()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.Path.Clear();
            Assert.IsFalse(sim.Routine.IsWalking(n));
            n.Path.Add(sim.Router.ZonePoint(n.Home));
            Assert.IsTrue(sim.Routine.IsWalking(n));
        }

        [Test]
        public void IsWaitOverOnlyWhenNotWalkingAndDwellIsOver()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.Path.Clear();
            n.Dwell = 1f;
            Assert.IsFalse(sim.Routine.IsWaitOver(n));
            n.Dwell = 0f;
            Assert.IsTrue(sim.Routine.IsWaitOver(n));
            n.Dwell = -0.3f;
            Assert.IsTrue(sim.Routine.IsWaitOver(n));
            n.Path.Add(sim.Router.ZonePoint(n.Home));
            Assert.IsFalse(sim.Routine.IsWaitOver(n));
        }

        [Test]
        public void HasPendingPostReflectsThePendingValue()
        {
            var sim = TestContent.Sim();
            var n = sim.Neighbours[0];
            n.PendingPostDwell = null;
            Assert.IsFalse(sim.Routine.HasPendingPost(n));
            n.PendingPostDwell = 0.7f;
            Assert.IsTrue(sim.Routine.HasPendingPost(n));
        }

        // ------------------------------------------------------------------ control modes

        [Test]
        public void ExternalControlNeverDecidesOnItsOwn()
        {
            var sim = StartedSim(1, true);
            Assert.AreEqual(GamePhase.Decide, sim.Phase);
            MakeEveryoneWait(sim, 0f);

            for (int i = 0; i < 10; i++) sim.Tick(Dt);

            Assert.AreEqual(0, sim.Routine.DecisionCount);
            foreach (var n in sim.Neighbours) Assert.AreEqual(0, n.Path.Count);
        }

        [Test]
        public void ExternalControlDoesNotApplyPendingPostInStep()
        {
            var sim = StartedSim(1, true);
            MakeEveryoneWait(sim, 5f);
            foreach (var n in sim.Neighbours) n.PendingPostDwell = 0.1f;

            for (int i = 0; i < 5; i++) sim.Tick(Dt);

            Assert.AreEqual(0, sim.Routine.PostReactionCount);
            foreach (var n in sim.Neighbours) Assert.IsTrue(n.PendingPostDwell.HasValue);
        }

        [Test]
        public void InternalControlDecidesWhenTheWaitIsOver()
        {
            var sim = StartedSim(1, false);
            MakeEveryoneWait(sim, 0f);

            sim.Tick(Dt);

            Assert.Greater(sim.Routine.DecisionCount, 0);
        }

        [Test]
        public void InternalControlAppliesPendingPostInStep()
        {
            var sim = StartedSim(1, false);
            MakeEveryoneWait(sim, 5f);
            var n = sim.Neighbours[0];
            n.PendingPostDwell = 0.1f;

            sim.Tick(Dt);

            Assert.IsFalse(n.PendingPostDwell.HasValue);
            Assert.AreEqual(1, sim.Routine.PostReactionCount);
            Assert.Less(n.Dwell, 1f);
        }

        // ------------------------------------------------------------------ Decide

        [Test]
        public void DecideSetsActionAndStartsTheRoute()
        {
            int nonEcra = 0;
            for (int seed = 1; seed <= 6; seed++)
            {
                var sim = TestContent.Sim(seed);
                sim.Routine.ExternalControl = true;
                Neighbour firedFor = null;
                ActionKind firedAction = ActionKind.Casa;
                sim.Routine.Decided += (n, a) => { firedFor = n; firedAction = a; };

                foreach (var n in sim.Neighbours)
                {
                    n.Path.Clear();
                    n.Dwell = 0f;
                    firedFor = null;
                    int before = sim.Routine.DecisionCount;

                    ActionKind a = sim.Routine.Decide(n);

                    Assert.AreEqual(a, n.Action);
                    Assert.AreEqual(before + 1, sim.Routine.DecisionCount);
                    Assert.AreSame(n, firedFor);
                    Assert.AreEqual(a, firedAction);
                    if (a == ActionKind.Ecra)
                    {
                        Assert.Greater(n.Dwell, 0f);
                        Assert.AreEqual(0, n.Path.Count);
                    }
                    else
                    {
                        nonEcra++;
                        Assert.Greater(n.Path.Count, 0);
                    }
                }
            }
            Assert.Greater(nonEcra, 0);
        }

        // ------------------------------------------------------------------ PostDelivery integration

        [Test]
        public void DeliveryLeavesAPendingPostForNeighboursThatWereNotMoving()
        {
            int checkedViewers = 0;
            for (int seed = 1; seed <= 5; seed++)
            {
                var sim = StartedSim(seed, false);
                Publish(sim);

                // Tick until the first delivery has happened (it runs after the neighbours step in the same tick).
                int guard = 0;
                while (sim.Phase == GamePhase.Simulate && !AnyStarted(sim) && guard++ < 2000) sim.Tick(Dt);
                Assert.IsTrue(AnyStarted(sim), "no post was delivered, seed " + seed);

                var idle = new List<Neighbour>();
                foreach (var d in sim.Deliveries)
                {
                    if (!d.Started) continue;
                    foreach (var v in d.Viewers)
                    {
                        if (v.IsMoving) continue;
                        Assert.IsTrue(sim.Routine.HasPendingPost(v), v.Name + " should have a pending post, seed " + seed);
                        idle.Add(v);
                    }
                }
                checkedViewers += idle.Count;

                int reactionsBefore = sim.Routine.PostReactionCount;
                sim.Tick(Dt);

                // Internal mode applies the pending post on the next step.
                foreach (var v in idle) Assert.IsFalse(sim.Routine.HasPendingPost(v));
                if (idle.Count > 0) Assert.Greater(sim.Routine.PostReactionCount, reactionsBefore);
            }
            Assert.Greater(checkedViewers, 0);
        }

        private static bool AnyStarted(GameSimulation sim)
        {
            foreach (var d in sim.Deliveries)
                if (d.Started) return true;
            return false;
        }

        // ------------------------------------------------------------------ external orchestrator

        private struct Snapshot
        {
            public List<float> Xs;
            public List<float> Ys;
            public int Decisions;
            public int Reactions;
        }

        private static Snapshot RunWithOrchestrator(int seed, int ticks, out int movedCount)
        {
            var sim = StartedSim(seed, true);
            Publish(sim);
            var startX = new List<float>();
            var startY = new List<float>();
            foreach (var n in sim.Neighbours) { startX.Add(n.X); startY.Add(n.Y); }

            for (int i = 0; i < ticks; i++)
            {
                sim.Tick(Dt);
                Orchestrate(sim);
            }

            var snap = new Snapshot
            {
                Xs = new List<float>(),
                Ys = new List<float>(),
                Decisions = sim.Routine.DecisionCount,
                Reactions = sim.Routine.PostReactionCount
            };
            movedCount = 0;
            for (int i = 0; i < sim.Neighbours.Count; i++)
            {
                var n = sim.Neighbours[i];
                snap.Xs.Add(n.X);
                snap.Ys.Add(n.Y);
                if (n.X != startX[i] || n.Y != startY[i]) movedCount++;
            }
            return snap;
        }

        [Test]
        public void ExternalOrchestratorProducesDecisionsAndMovement()
        {
            var snap = RunWithOrchestrator(3, 400, out int moved);
            Assert.Greater(snap.Decisions, 0);
            Assert.Greater(moved, 0);
        }

        [Test]
        public void ExternalOrchestratorIsDeterministicForTheSameSeed()
        {
            var a = RunWithOrchestrator(7, 400, out _);
            var b = RunWithOrchestrator(7, 400, out _);
            Assert.AreEqual(a.Decisions, b.Decisions);
            Assert.AreEqual(a.Reactions, b.Reactions);
            Assert.AreEqual(a.Xs.Count, b.Xs.Count);
            for (int i = 0; i < a.Xs.Count; i++)
            {
                Assert.AreEqual(a.Xs[i], b.Xs[i], 0f);
                Assert.AreEqual(a.Ys[i], b.Ys[i], 0f);
            }
        }
    }
}
