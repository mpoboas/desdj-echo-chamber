using UnityEngine;

namespace EchoChamber
{
    /// <summary>Volumes of the game sounds, editable on the FeedGameController.</summary>
    [System.Serializable]
    public class AudioMix
    {
        [Range(0f, 1f)] public float post = 0.5f;
        [Range(0f, 1f)] public float button = 0.6f;
        [Range(0f, 1f)] public float lever = 0.7f;
        [Range(0f, 1f)] public float flip = 0.5f;
        [Range(0f, 1f)] public float blinds = 0.55f;
        [Header("Street signals and events")]
        [Range(0f, 1f)] public float signals = 0.35f;
        [Range(0f, 1f)] public float events = 0.4f;
        [Tooltip("The full square is a background, quieter than the other events.")]
        [Range(0f, 1f)] public float square = 0.2f;
        [Tooltip("Share of the events volume that gets into the office (blinds open).")]
        [Range(0f, 1f)] public float eventsInside = 0.25f;
        [Header("Cars passing outside")]
        [Range(0f, 1f)] public float trafficInside = 0.12f;
        [Range(0f, 1f)] public float trafficAtWindow = 0.3f;
        [Tooltip("Low-pass cutoff in Hz inside the office: lower is more muffled.")]
        public float insideCutoff = 600f;
        public float windowCutoff = 12000f;
        [Tooltip("How fast the traffic opens up or muffles when the camera moves.")]
        public float blendSpeed = 4f;
    }
}
