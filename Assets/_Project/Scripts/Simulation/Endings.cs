namespace EchoChamber
{
    /// <summary>Picks the ending and dresses the street to match it. Pure C#.</summary>
    public static class Endings
    {
        /// <param name="street">The street after the last day.</param>
        /// <param name="secondsLooked">Time spent looking out of the window after the blinds opened.</param>
        public static Ending Evaluate(FeedSystem system, StreetState street, int warnings, float secondsLooked, FeedTuning t)
        {
            if (warnings >= t.warningsToBeFired) return Ending.Fired;
            int torn = 0, quiet = 0, well = 0;
            foreach (var p in system.People)
            {
                switch (system.Signal(p))
                {
                    case FeedSignal.ArguesInSquare:
                    case FeedSignal.AvoidsNeighbour: torn++; break;
                    case FeedSignal.StaysHome:
                    case FeedSignal.HeadDown: quiet++; break;
                    default: well++; break;
                }
            }
            if (torn >= t.finalPeople || street.Protest && street.MerceariaShut) return Ending.Locked;
            if (quiet >= t.finalPeople) return Ending.Asleep;
            if (well >= t.finalPeople && !street.BookshopClosed)
            {
                if (warnings > 0) return Ending.Alive;
                // meeting every goal without ever looking out is not balance, it is luck nobody saw
                if (secondsLooked >= t.finalLookSeconds) return Ending.Balance;
            }
            return Ending.Gentry;
        }

        /// <summary>Makes the last view of the street say the same as the ending's text.</summary>
        public static void Dress(Ending ending, StreetState street)
        {
            switch (ending)
            {
                case Ending.Locked:
                    street.Police = true;
                    street.SquareFull = false;
                    break;
                case Ending.Asleep:
                    street.FundPoster = true;
                    street.SquareFull = false;
                    break;
                case Ending.Balance:
                case Ending.Alive:
                    // the petition won: the fund's billboard is gone
                    street.FundPoster = false;
                    street.BookshopClosed = false;
                    street.BookshopResists = true;
                    street.SquareFull = true;
                    break;
                case Ending.Gentry:
                    street.FundPoster = true;
                    street.SquareFull = false;
                    break;
            }
        }
    }
}
