namespace EchoChamber
{
    /// <summary>
    /// What the neighbourhood looks like this morning: story events and the real state behind the monitor bars.
    /// Computed from what has been watched so far. Pure C#.
    /// </summary>
    public class StreetState
    {
        public bool MerceariaShut;
        public bool Protest;
        public bool Police;
        public bool FundPoster;
        public bool BookshopClosed;
        public bool BookshopResists;
        public bool SquareFull;

        // monitor bars, 0..1
        public float Cafe = 1f;
        public float Mercearia = 1f;
        public float Bookshop = 1f;
        public float Tension;

        public static StreetState From(FeedSystem system, FeedTuning t, int day)
        {
            var s = new StreetState();
            float aggression = 0f, withdrawn = 0f;
            bool close = system.People.Count > 0;
            foreach (var p in system.People)
            {
                aggression += p.Aggression;
                withdrawn += p.Isolation > p.Aggression ? p.Isolation : p.Aggression;
                var signal = system.Signal(p);
                if (signal != FeedSignal.VisitsAndSmiles && signal != FeedSignal.GoesToCafe) close = false;
            }
            if (system.People.Count > 0)
            {
                aggression /= system.People.Count;
                withdrawn /= system.People.Count;
            }

            float support = Clamp01(system.BookshopSupport - t.bookshopDailyDecay * (day - 1));
            s.MerceariaShut = system.Fear >= t.fearToShut;
            s.Protest = system.Distrust >= t.distrustToProtest;
            s.Police = day == t.policeDay;
            s.FundPoster = day >= t.fundDay;
            s.BookshopClosed = day >= t.fundDay && support < t.supportToResist;
            s.BookshopResists = day >= t.fundDay && !s.BookshopClosed;
            s.SquareFull = day >= t.squareFromDay && close;

            s.Cafe = Clamp01(1f - withdrawn);
            s.Mercearia = s.MerceariaShut ? 0f : Clamp01(1f - system.Fear);
            s.Bookshop = s.BookshopClosed ? 0f : support;
            float unrest = (system.Fear + system.Distrust) * 0.5f;
            s.Tension = Clamp01(aggression > unrest ? aggression : unrest);
            return s;
        }

        private static float Clamp01(float v) => v < 0f ? 0f : v > 1f ? 1f : v;
    }
}
