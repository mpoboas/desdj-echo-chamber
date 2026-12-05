using System;

namespace EchoChamber
{
    /// <summary>One thing the guide shows; see the note in feed_tutorial.json for the values.</summary>
    [Serializable]
    public class FeedTutorialStep
    {
        public string id;
        public string target;
        public string wait;
        public string view;
        public string place;
        public string text;
        /// <summary>Monitor "focus" step: which neighbour card (top is 0) has to be clicked.</summary>
        public int card;
    }
}
