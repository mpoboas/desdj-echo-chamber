namespace EchoChamber
{
    public enum GamePhase
    {
        Intro,
        Decide,
        Simulate,
        Report,
        DayEnd,
        End,
        /// <summary>v2: the street lives on its own, with no turns, posts or crisis rings.</summary>
        Free
    }
}
