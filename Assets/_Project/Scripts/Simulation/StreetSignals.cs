using System;
using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>
    /// Turns the hidden state of the app's neighbours (FeedSystem.Signal) into what they do in the street:
    /// the utility brain favours the signal's place, and meetings and avoidance are arranged here.
    /// </summary>
    public class StreetSignals
    {
        private readonly GameSimulation sim;

        public StreetSignals(GameSimulation sim)
        {
            this.sim = sim;
        }

        /// <summary>Reads each app neighbour's signal and picks who it is about, from what they have in common.</summary>
        public void Assign(FeedSystem system)
        {
            foreach (var n in sim.Neighbours)
            {
                n.Signal = FeedSignal.None;
                n.SignalTarget = -1;
                n.With = -1;
            }
            foreach (var person in system.People)
            {
                var n = Find(person.Profile.name);
                if (n == null) continue;
                n.Signal = system.Signal(person);
                if (n.Signal == FeedSignal.ArguesInSquare || n.Signal == FeedSignal.AvoidsNeighbour)
                    n.SignalTarget = Pick(system, person, false);
                else if (n.Signal == FeedSignal.VisitsAndSmiles)
                    n.SignalTarget = Pick(system, person, true);
                // whatever they were doing, they think again with the new behaviour
                n.Dwell = Math.Min(n.Dwell, sim.Rng.Value() * sim.Tuning.signalRethink);
                Array.Clear(n.Habit, 0, n.Habit.Length);
            }
        }

        private const float StageHold = 30f;

        /// <summary>
        /// Dev menu only: sets up one signal right now, in the front of the square or at the cafe,
        /// so it can be looked at without waiting for the neighbours to get there.
        /// </summary>
        public void Stage(string name, string otherName, FeedSignal signal)
        {
            var n = Find(name);
            var o = Find(otherName);
            if (n == null || o == null || n == o) return;
            foreach (var x in sim.Neighbours)
            {
                x.Signal = FeedSignal.None;
                x.SignalTarget = -1;
                x.With = -1;
            }
            n.Signal = signal;
            float[] square = sim.Content.FindPlace(PlaceId.Praca).rect;
            float cx = square[0] + square[2] * 0.5f, y = square[1] + square[3] * 0.8f;
            switch (signal)
            {
                case FeedSignal.StaysHome:
                    float[] home = sim.Content.FindPlace(n.Home).rect;
                    Put(n, n.Home, ActionKind.Casa, home[0] + home[2] * 0.5f, home[1] + home[3] * 0.5f);
                    break;
                case FeedSignal.HeadDown:
                    Put(n, PlaceId.Praca, ActionKind.Praca, cx - 340f, y);
                    Walk(n, PlaceId.Praca, cx, y);
                    break;
                case FeedSignal.ArguesInSquare:
                    n.SignalTarget = sim.Neighbours.IndexOf(o);
                    Put(n, PlaceId.Praca, ActionKind.Praca, cx - sim.Tuning.meetOffset, y);
                    Put(o, PlaceId.Praca, ActionKind.Praca, cx, y);
                    n.With = sim.Neighbours.IndexOf(o);
                    o.With = sim.Neighbours.IndexOf(n);
                    break;
                case FeedSignal.VisitsAndSmiles:
                    n.SignalTarget = sim.Neighbours.IndexOf(o);
                    Put(o, PlaceId.Praca, ActionKind.Praca, cx, y);
                    Put(n, PlaceId.Praca, ActionKind.Praca, cx + 360f, y);
                    Meet(o, n);
                    o.Dwell = StageHold;
                    break;
                case FeedSignal.AvoidsNeighbour:
                    n.SignalTarget = sim.Neighbours.IndexOf(o);
                    Put(n, PlaceId.Praca, ActionKind.Praca, cx, y);
                    Put(o, PlaceId.Praca, ActionKind.Praca, cx + 370f, y);
                    Walk(o, PlaceId.Praca, cx + 30f, y);
                    break;
                case FeedSignal.GoesToCafe:
                    // wherever someone walking in would end up standing
                    sim.Router.RouteTo(n, PlaceId.Cafe);
                    PathPoint spot = n.Path[n.Path.Count - 1];
                    Put(n, PlaceId.Cafe, ActionKind.Cafe, spot.X, spot.Y);
                    break;
            }
        }

        private const float EndingHold = 600f;

        /// <summary>
        /// The last picture of the week: puts people straight where the ending's text says they are.
        /// Protesters are left where they are heading. Call after Assign.
        /// </summary>
        public void Gather(Ending ending)
        {
            if (ending == Ending.Fired || ending == Ending.Gentry) return;
            float[] square = sim.Content.FindPlace(PlaceId.Praca).rect;
            var pair = new List<Neighbour>();
            int placed = 0;
            foreach (var n in sim.Neighbours)
            {
                if (n.Protester) continue;
                n.With = -1;
                bool outside = ending == Ending.Balance || ending == Ending.Alive
                            || ending == Ending.Locked && n.Signal == FeedSignal.ArguesInSquare;
                if (!outside)
                {
                    float[] home = sim.Content.FindPlace(n.Home).rect;
                    Put(n, n.Home, ActionKind.Casa, home[0] + home[2] * 0.5f, home[1] + home[3] * 0.5f);
                    n.Dwell = EndingHold;
                }
                else pair.Add(n);
            }
            // someone angry always finds someone to shout at
            if (ending == Ending.Locked && pair.Count % 2 == 1)
                foreach (var n in sim.Neighbours)
                    if (!n.Protester && !pair.Contains(n)) { pair.Add(n); break; }

            // pairs facing each other, in two rows around the fountain
            for (int i = 0; i < pair.Count; i += 2)
            {
                int column = placed / 2, row = placed % 2;
                placed++;
                float x = square[0] + square[2] * (0.2f + 0.2f * (column % 4)) + (column >= 4 ? square[2] * 0.1f : 0f);
                float y = square[1] + square[3] * (row == 0 ? 0.35f : 0.8f);
                var a = pair[i];
                Put(a, PlaceId.Praca, ActionKind.Praca, x, y);
                a.Dwell = EndingHold;
                if (i + 1 >= pair.Count) break;
                var b = pair[i + 1];
                Put(b, PlaceId.Praca, ActionKind.Praca, x + sim.Tuning.meetOffset * 1.5f, y);
                b.Dwell = EndingHold;
                a.With = sim.Neighbours.IndexOf(b);
                b.With = sim.Neighbours.IndexOf(a);
            }
            // nobody wanders off looking for someone else
            foreach (var n in sim.Neighbours) n.SignalTarget = -1;
        }

        private static void Put(Neighbour n, PlaceId place, ActionKind action, float x, float y)
        {
            n.X = x;
            n.Y = y;
            n.Path.Clear();
            n.Place = place;
            n.Target = place;
            n.Action = action;
            n.Dwell = StageHold;
            n.PendingPostDwell = null;
            n.Waiting = false;
            n.Crossing = false;
        }

        private static void Walk(Neighbour n, PlaceId place, float x, float y)
        {
            n.Path.Add(new PathPoint(x, y));
            n.Target = place;
            n.Place = null;
        }

        private Neighbour Find(string name)
        {
            foreach (var n in sim.Neighbours)
                if (n.Name == name) return n;
            return null;
        }

        /// <summary>The app neighbour with the most (friend) or fewest shared interests.</summary>
        private int Pick(FeedSystem system, FeedPerson who, bool friend)
        {
            int best = -1;
            int bestScore = int.MinValue;
            foreach (var other in system.People)
            {
                if (other == who) continue;
                int shared = 0;
                foreach (var i in other.Profile.interests)
                    if (who.Profile.interests.Contains(i)) shared++;
                int score = friend ? shared : -shared;
                var n = Find(other.Profile.name);
                if (n == null || score <= bestScore) continue;
                bestScore = score;
                best = sim.Neighbours.IndexOf(n);
            }
            return best;
        }

        /// <summary>Utility added to an action because of the neighbour's signal.</summary>
        public static float Bonus(TuningData t, FeedSignal signal, ActionKind action)
        {
            switch (signal)
            {
                case FeedSignal.StaysHome: return action == ActionKind.Casa ? t.signalStayHome : 0f;
                case FeedSignal.HeadDown: return action == ActionKind.Ecra ? t.signalHeadDown : 0f;
                case FeedSignal.ArguesInSquare: return action == ActionKind.Praca ? t.signalSquare : 0f;
                case FeedSignal.VisitsAndSmiles: return action == ActionKind.Praca ? t.signalVisit : 0f;
                case FeedSignal.GoesToCafe: return action == ActionKind.Cafe ? t.signalCafe : 0f;
                default: return 0f;
            }
        }

        private static bool Open(PlaceId? p) => p == PlaceId.Praca || p == PlaceId.Cafe;

        private static float Distance(Neighbour a, Neighbour b)
        {
            float dx = a.X - b.X, dy = a.Y - b.Y;
            return (float)Math.Sqrt(dx * dx + dy * dy);
        }

        public void Step(float dt)
        {
            TuningData t = sim.Tuning;
            for (int i = 0; i < sim.Neighbours.Count; i++)
            {
                var n = sim.Neighbours[i];
                if (n.With >= 0)
                {
                    var o = sim.Neighbours[n.With];
                    // the talk is over once either of them walks somewhere else
                    bool leaving = n.Path.Count == 0 && o.Path.Count == 0 && Distance(n, o) > t.meetRadius;
                    if (o.With != i || leaving) n.With = -1;
                    // wait for whoever is on the way over
                    else if (n.Path.Count == 0 && n.Place.HasValue && o.Path.Count > 0 && o.Target == n.Place.Value)
                        n.Dwell = Math.Max(n.Dwell, 1f);
                }
                if (n.SignalTarget < 0 || n.Path.Count > 0) continue;
                var other = sim.Neighbours[n.SignalTarget];

                if (n.Signal == FeedSignal.AvoidsNeighbour)
                {
                    if (Open(n.Place) && Distance(n, other) < t.avoidRadius) Leave(n);
                }
                else if (n.Signal == FeedSignal.ArguesInSquare)
                {
                    // someone to argue with is drawn to them
                    if (n.Place == PlaceId.Praca && n.With < 0 && other.With < 0 && other.Path.Count == 0
                        && other.Signal != FeedSignal.StaysHome)
                        Meet(n, other);
                }
                else if (n.Signal == FeedSignal.VisitsAndSmiles)
                {
                    // they go to wherever the friend is standing outside
                    if (Open(other.Place) && other.Path.Count == 0 && n.With < 0 && other.With < 0)
                        Meet(other, n);
                }
            }
        }

        /// <summary>The visitor walks up to the host and both stay for a while.</summary>
        private void Meet(Neighbour host, Neighbour visitor)
        {
            TuningData t = sim.Tuning;
            PlaceId place = host.Place.Value;
            visitor.Action = place == PlaceId.Cafe ? ActionKind.Cafe : ActionKind.Praca;
            if (visitor.Place != place) sim.Router.RouteTo(visitor, place);
            else
            {
                visitor.Path.Clear();
                visitor.Path.Add(new PathPoint { X = visitor.X, Y = visitor.Y });
                visitor.Target = place;
                visitor.Place = null;
            }
            var end = visitor.Path[visitor.Path.Count - 1];
            end.X = host.X + (visitor.X < host.X ? -t.meetOffset : t.meetOffset);
            end.Y = host.Y;
            visitor.Path[visitor.Path.Count - 1] = end;
            host.With = sim.Neighbours.IndexOf(visitor);
            visitor.With = sim.Neighbours.IndexOf(host);
            host.Dwell = Math.Max(host.Dwell, t.meetSeconds);
        }

        private void Leave(Neighbour n)
        {
            n.With = -1;
            n.Action = ActionKind.Casa;
            sim.Router.RouteTo(n, n.Home);
        }
    }
}
