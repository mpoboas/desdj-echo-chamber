using System;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>A named portrait expression (e.g. "satisfied" to the boss-satisfied sprite).</summary>
    [Serializable]
    public class PortraitMood
    {
        public string name;
        public Sprite sprite;
    }
}
