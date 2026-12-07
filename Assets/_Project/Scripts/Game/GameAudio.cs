namespace EchoChamber
{
    /// <summary>Sound effect entry points; <see cref="ProceduralAudio"/> plays them. The phone bell lives in PhoneView.</summary>
    public static class GameAudio
    {
        public static bool Muted { get; set; }

        /// <summary>A post reached the tablet.</summary>
        public static void Post() => Play("post");
        /// <summary>The side button of the "Quem é quem" board.</summary>
        public static void Button() => Play("button");
        public static void Lever() => Play("lever");
        /// <summary>A neighbour card flipping up or down.</summary>
        public static void Flip() => Play("flip");
        public static void Blinds() => Play("blinds");
        /// <summary>Menu and dialogue buttons: no sound yet.</summary>
        public static void Click() => Play("click");

        public static System.Action<string> Hook;

        private static void Play(string id)
        {
            if (Muted) return;
            Hook?.Invoke(id);
        }
    }
}
