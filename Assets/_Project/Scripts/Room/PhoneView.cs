using UnityEngine;

namespace EchoChamber
{
    /// <summary>Rotary phone handset that rattles and rings (synthesised bell) while a call is waiting.</summary>
    public class PhoneView : MonoBehaviour
    {
        public Transform handset;
        [Range(0f, 1f)] public float volume = 0.35f;

        public static PhoneView Instance { get; private set; }

        private float ring;
        private Vector3 home;
        private AudioSource bell;

        private void Awake()
        {
            Instance = this;
            if (handset != null) home = handset.localPosition;
            bell = gameObject.AddComponent<AudioSource>();
            bell.playOnAwake = false;
            bell.loop = true;
            bell.spatialBlend = 0f;
            bell.clip = MakeBell();
        }

        public void Ring(float seconds)
        {
            ring = seconds;
        }

        /// <summary>One second of double bell followed by one second of silence.</summary>
        private static AudioClip MakeBell()
        {
            const int rate = 22050;
            var data = new float[rate * 2];
            for (int i = 0; i < rate; i++)
            {
                float t = i / (float)rate;
                bool burst = t < 0.4f || (t >= 0.5f && t < 0.9f);
                if (!burst) continue;
                float hammer = Mathf.Repeat(t * 22f, 1f);
                float env = Mathf.Exp(-hammer * 3f);
                data[i] = (Mathf.Sin(t * 2f * Mathf.PI * 1180f) + 0.6f * Mathf.Sin(t * 2f * Mathf.PI * 1530f)) * env * 0.4f;
            }
            var clip = AudioClip.Create("PhoneBell", data.Length, 1, rate, false);
            clip.SetData(data, 0);
            return clip;
        }

        private void Update()
        {
            bool ringing = ring > 0f;
            if (bell != null)
            {
                bell.volume = GameAudio.Muted ? 0f : volume;
                if (ringing && !bell.isPlaying) bell.Play();
                else if (!ringing && bell.isPlaying) bell.Stop();
            }
            if (handset == null) return;
            if (ringing)
            {
                ring -= Time.deltaTime;
                Vector3 p = home;
                p.y += Mathf.Abs(Mathf.Sin(Time.time * 33f)) * 0.02f;
                handset.localPosition = p;
                handset.localRotation = Quaternion.Euler(0f, 0f, Mathf.Sin(Time.time * 40f) * 0.08f * Mathf.Rad2Deg);
            }
            else
            {
                handset.localPosition = home;
                handset.localRotation = Quaternion.identity;
            }
        }
    }
}
