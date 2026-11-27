using System;

namespace EchoChamber
{
    /// <summary>
    /// The life cycle of one neighbour: walk to a place, wait there, react to a post (shorter wait),
    /// then ask the UtilityBrain where to go next.
    ///
    /// The simulation always advances the continuous part (walking along the path, counting down the wait)
    /// on its own clock. Who triggers the discrete steps (reacting to a post, deciding) depends on
    /// <see cref="ExternalControl"/>:
    /// - false (headless runs, tests, balancing): <see cref="Step"/> does everything, exactly as before.
    /// - true (Play Mode with a Unity Behavior graph): the graph calls <see cref="ReactToPost"/> and
    ///   <see cref="Decide"/>; <see cref="Step"/> only walks and counts down.
    /// Every decision and every random draw stays here, in pure C#, through the seeded SimRandom.
    /// </summary>
    public class NeighbourRoutine
    {
        private readonly GameSimulation sim;

        /// <summary>True when an outside orchestrator (the behaviour graph) triggers reactions and decisions.</summary>
        public bool ExternalControl { get; set; }

        /// <summary>Decisions taken since the simulation started (debugging and tests).</summary>
        public int DecisionCount { get; private set; }

        /// <summary>Waits cut short by a post since the simulation started (debugging and tests).</summary>
        public int PostReactionCount { get; private set; }

        /// <summary>Raised after every decision (for debugging and tests).</summary>
        public event Action<Neighbour, ActionKind> Decided;

        public NeighbourRoutine(GameSimulation sim)
        {
            this.sim = sim;
        }

        // ------------------------------------------------------------------ queries (read by the graph)

        /// <summary>The neighbour is on the way to a place (or waiting at a crossing).</summary>
        public bool IsWalking(Neighbour n) => n.Path.Count > 0;

        /// <summary>A post reached this neighbour and its wait has not been shortened yet.</summary>
        public bool HasPendingPost(Neighbour n) => n.PendingPostDwell.HasValue;

        /// <summary>The neighbour is at a place and the time there is over: time to decide.</summary>
        public bool IsWaitOver(Neighbour n) => !IsWalking(n) && n.Dwell <= 0f;

        // ------------------------------------------------------------------ actions (called by the graph)

        /// <summary>A post makes the neighbour leave sooner: the wait is cut to the time rolled on delivery.</summary>
        /// <returns>True if there was a post to react to.</returns>
        public bool ReactToPost(Neighbour n)
        {
            if (!n.PendingPostDwell.HasValue) return false;
            n.Dwell = Math.Min(n.Dwell, n.PendingPostDwell.Value);
            n.PendingPostDwell = null;
            PostReactionCount++;
            return true;
        }

        /// <summary>Asks the UtilityBrain for the next action and starts the route to its place.</summary>
        public ActionKind Decide(Neighbour n)
        {
            ActionKind a = sim.Brain.Choose(n, sim.MakeBrainContext());
            n.Action = a;
            if (a == ActionKind.Ecra)
            {
                n.Dwell = sim.Rng.Range(sim.Tuning.dwellEcra);
            }
            else
            {
                PlaceId key = a == ActionKind.Casa ? n.Home : PlaceOf(a).Value;
                if (n.Place.HasValue && n.Place.Value == key)
                {
                    n.Path.Clear();
                    n.Path.Add(sim.Router.ZonePoint(key));
                    n.Target = key;
                    n.Place = null;
                }
                else
                {
                    sim.Router.RouteTo(n, key);
                }
            }
            DecisionCount++;
            Decided?.Invoke(n, a);
            return a;
        }

        // ------------------------------------------------------------------ simulation clock

        /// <summary>One simulation step for one neighbour (walk or wait). Called by GameSimulation.</summary>
        public void Step(Neighbour n, float dt)
        {
            if (IsWalking(n))
            {
                StepWalk(n, dt);
                return;
            }
            // The order matters: react before counting down, so the result is the same as cutting the
            // wait at the moment of delivery.
            if (!ExternalControl) ReactToPost(n);
            n.Dwell -= dt;
            if (!ExternalControl && n.Dwell <= 0f) Decide(n);
        }

        private void StepWalk(Neighbour n, float dt)
        {
            TuningData t = sim.Tuning;
            PathPoint p = n.Path[0];
            float dx = p.X - n.X, dy = p.Y - n.Y;
            float d = (float)Math.Sqrt(dx * dx + dy * dy);
            float sp = t.walkSpeed * dt * (n.Stress > t.fastStressThreshold ? t.fastSpeedMultiplier : 1f);
            if (p.Cross && !n.Crossing)
            {
                if (!sim.Traffic.PedGreen)
                {
                    n.Waiting = true;
                    return;
                }
                n.Crossing = true;
                n.Waiting = false;
            }
            if (d <= sp)
            {
                n.X = p.X;
                n.Y = p.Y;
                n.Path.RemoveAt(0);
                n.Crossing = false;
                if (n.Path.Count == 0) Arrive(n);
            }
            else
            {
                n.X += dx / d * sp;
                n.Y += dy / d * sp;
            }
        }

        private void Arrive(Neighbour n)
        {
            TuningData t = sim.Tuning;
            n.Place = n.Target;
            n.Dwell = n.Action == ActionKind.Casa ? sim.Rng.Range(t.dwellHome) : sim.Rng.Range(t.dwellOther);
            if (n.Action == ActionKind.Mercearia) n.Compra = Math.Max(0f, n.Compra - t.mercCompraDrop);
            if (n.Action == ActionKind.Livraria && sim.Day >= 1 && sim.Phase == GamePhase.Simulate)
            {
                sim.Rings.Livraria = Math.Min(1f, sim.Rings.Livraria + t.livVisitRing);
                n.Pert = SimMath.Clamp01(n.Pert + t.livVisitPert);
            }
        }

        public static PlaceId? PlaceOf(ActionKind a)
        {
            switch (a)
            {
                case ActionKind.Cafe: return PlaceId.Cafe;
                case ActionKind.Mercearia: return PlaceId.Mercearia;
                case ActionKind.Livraria: return PlaceId.Livraria;
                case ActionKind.Junta: return PlaceId.Junta;
                case ActionKind.Praca: return PlaceId.Praca;
                default: return null;
            }
        }
    }
}
