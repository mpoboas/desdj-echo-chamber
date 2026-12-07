using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// The window blinds of the control room. Closed, the slats cover the whole window; opening pulls them up
    /// into a stack under the head rail, so the street outside becomes visible.
    /// </summary>
    public class WindowBlinds : MonoBehaviour
    {
        [Tooltip("Slats from bottom to top. Their local Y when closed is read on Awake.")]
        public List<Transform> slats = new List<Transform>();
        [Tooltip("Local Y of the top slat once open (just under the head rail).")]
        public float stackTopY = 2.26f;
        public float stackGap = 0.01f;
        public float openSeconds = 2.4f;

        private float[] closedY;
        private float openness;
        private float target;
        private bool ready;

        /// <summary>0 = closed, 1 = fully open.</summary>
        public float Openness => openness;
        public bool IsOpen => target >= 1f;

        private void Awake() => Init();

        private void Init()
        {
            if (ready) return;
            ready = true;
            closedY = new float[slats.Count];
            for (int i = 0; i < slats.Count; i++) closedY[i] = slats[i].localPosition.y;
        }

        /// <summary>Opens or closes the blinds, instantly or over <see cref="openSeconds"/>.</summary>
        public void SetOpen(bool open, bool instant)
        {
            Init();
            // only heard when they are seen going up
            if (open && !instant && openness < 1f) GameAudio.Blinds();
            target = open ? 1f : 0f;
            if (instant)
            {
                openness = target;
                Apply();
            }
        }

        private void Update()
        {
            if (Mathf.Approximately(openness, target)) return;
            openness = Mathf.MoveTowards(openness, target, Time.unscaledDeltaTime / Mathf.Max(0.01f, openSeconds));
            Apply();
        }

        private void Apply()
        {
            float k = Mathf.SmoothStep(0f, 1f, openness);
            int n = slats.Count;
            for (int i = 0; i < n; i++)
            {
                if (slats[i] == null) continue;
                float openY = stackTopY - (n - 1 - i) * stackGap;
                // lower slats travel further, so the stack gathers from the bottom up like a real blind
                Vector3 p = slats[i].localPosition;
                p.y = Mathf.Lerp(closedY[i], openY, k);
                slats[i].localPosition = p;
            }
        }
    }
}
