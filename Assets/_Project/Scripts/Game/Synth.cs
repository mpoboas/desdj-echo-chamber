using UnityEngine;

namespace EchoChamber
{
    /// <summary>The few building blocks every synthesised sound is made of. Seeded, so a sound is always the same.</summary>
    public class Synth
    {
        public const int Rate = 22050;

        private readonly System.Random rng;

        public Synth(int seed)
        {
            rng = new System.Random(seed);
        }

        public static float[] Buffer(float seconds)
        {
            return new float[Mathf.RoundToInt(seconds * Rate)];
        }

        public float Range(float min, float max)
        {
            return min + (float)rng.NextDouble() * (max - min);
        }

        /// <summary>A struck tone that dies away.</summary>
        public static void Ping(float[] s, float at, float freq, float vol, float decay)
        {
            int start = Mathf.RoundToInt(at * Rate);
            for (int i = start; i < s.Length; i++)
            {
                float t = (float)(i - start) / Rate;
                s[i] += Mathf.Sin(2f * Mathf.PI * freq * t) * vol * Mathf.Exp(-t / decay) * Mathf.Min(1f, t * 1000f);
            }
        }

        /// <summary>A short hit of noise around one frequency.</summary>
        public void Knock(float[] s, float at, float vol, float freq, float decay)
        {
            var filter = new BandPass(freq, 1f);
            int start = Mathf.RoundToInt(at * Rate);
            int end = Mathf.Min(s.Length, start + Mathf.RoundToInt(decay * 5f * Rate));
            for (int i = start; i < end; i++)
                s[i] += filter.Next(Range(-1f, 1f) * Mathf.Exp(-(float)(i - start) / Rate / decay)) * vol;
        }

        /// <summary>
        /// One syllable of a voice without words: a buzzing tone through two vowel resonances, the pitch gliding
        /// from <paramref name="from"/> to <paramref name="to"/>.
        /// </summary>
        public void Voice(float[] s, float at, float length, float from, float to, float vol)
        {
            var low = new BandPass(Range(450f, 800f), 5f);
            var high = new BandPass(Range(1100f, 1900f), 6f);
            int start = Mathf.RoundToInt(at * Rate);
            int n = Mathf.RoundToInt(length * Rate);
            float phase = 0f;
            for (int i = 0; i < n && start + i < s.Length; i++)
            {
                float u = (float)i / n;
                phase += Mathf.Lerp(from, to, u) / Rate;
                float buzz = 2f * (phase - Mathf.Floor(phase)) - 1f + Range(-0.15f, 0.15f);
                float env = Mathf.Sin(Mathf.PI * u);
                s[start + i] += (low.Next(buzz) + 0.7f * high.Next(buzz)) * env * vol * 2.5f;
            }
        }

        /// <summary>Normalised to the same peak, so the volumes in AudioMix compare like with like.</summary>
        public static AudioClip Clip(string name, float[] samples)
        {
            float peak = 0.0001f;
            foreach (float v in samples) peak = Mathf.Max(peak, Mathf.Abs(v));
            for (int i = 0; i < samples.Length; i++) samples[i] *= 0.8f / peak;
            var clip = AudioClip.Create(name, samples.Length, 1, Rate, false);
            clip.SetData(samples, 0);
            return clip;
        }

        /// <summary>RBJ band-pass filter.</summary>
        private struct BandPass
        {
            private readonly float b0, a1, a2;
            private float x1, x2, y1, y2;

            public BandPass(float freq, float q)
            {
                float w0 = 2f * Mathf.PI * freq / Rate;
                float alpha = Mathf.Sin(w0) / (2f * q);
                b0 = alpha / (1f + alpha);
                a1 = -2f * Mathf.Cos(w0) / (1f + alpha);
                a2 = (1f - alpha) / (1f + alpha);
                x1 = x2 = y1 = y2 = 0f;
            }

            public float Next(float x)
            {
                float y = b0 * (x - x2) - a1 * y1 - a2 * y2;
                x2 = x1;
                x1 = x;
                y2 = y1;
                y1 = y;
                return y;
            }
        }
    }
}
