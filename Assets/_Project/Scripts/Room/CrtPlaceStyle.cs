using System;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>How one place is drawn on the CRT map (shape, short name, optional crisis ring).</summary>
    [Serializable]
    public class CrtPlaceStyle
    {
        public PlaceId place;
        public string shortName = "PRAÇA";
        public Sprite shape;
        public float iconSize = 36f;
        [Header("Crisis ring")]
        public bool hasRing;
        public string ringLabel;
        public Color ringColor = Color.white;
        [Tooltip("Ring warns when LOW (e.g. bookshop life) instead of when high.")]
        public bool inverse;
        [Tooltip("Ring never warns when full (e.g. community).")]
        public bool good;
    }
}
