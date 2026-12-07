using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// All game audio but the phone bell, synthesised in code (the Unity AI audio generator is not available in this
    /// account): the desk one-shots and the cars passing outside, muffled until the player goes to the window.
    /// </summary>
    public class ProceduralAudio : MonoBehaviour
    {
        private const int Rate = Synth.Rate;
        private const int TrafficSeconds = 24;

        public AudioMix mix = new AudioMix();

        private readonly Dictionary<string, AudioClip> clips = new Dictionary<string, AudioClip>();
        private AudioSource effects, traffic;
        private AudioLowPassFilter muffle;
        private Synth synth;

        private void Awake()
        {
            synth = new Synth(77);
            BuildClips();
            effects = gameObject.AddComponent<AudioSource>();
            effects.playOnAwake = false;
            effects.spatialBlend = 0f;
            // its own object, so the low-pass filter only touches the traffic
            var street = new GameObject("Traffic");
            street.transform.SetParent(transform, false);
            traffic = street.AddComponent<AudioSource>();
            traffic.clip = Synth.Clip("traffic", Traffic());
            traffic.loop = true;
            traffic.spatialBlend = 0f;
            traffic.volume = 0f;
            muffle = street.AddComponent<AudioLowPassFilter>();
            muffle.cutoffFrequency = mix.insideCutoff;
            GameAudio.Hook = PlayOneShot;
        }

        private void OnDestroy()
        {
            if (GameAudio.Hook == (Action<string>)PlayOneShot) GameAudio.Hook = null;
        }

        public void PlayOneShot(string id)
        {
            if (clips.TryGetValue(id, out var clip)) effects.PlayOneShot(clip, Volume(id));
        }

        private float Volume(string id)
        {
            switch (id)
            {
                case "post": return mix.post;
                case "button": return mix.button;
                case "lever": return mix.lever;
                case "flip": return mix.flip;
                case "blinds": return mix.blinds;
                default: return 1f;
            }
        }

        private void Update()
        {
            // silent on the title menu: the street is only heard once a game has started
            var game = FeedGameController.Instance;
            if (game == null || game.Career == null) return;
            if (!traffic.isPlaying) traffic.Play();
            var view = CameraRig.Instance != null ? CameraRig.Instance.Current : ViewId.Home;
            // the Window view (blinds still down, or the camera turning to them) is still inside the office:
            // the street only opens up in the Street view, which is the way out of it
            bool atWindow = view == ViewId.Street;
            float k = 1f - Mathf.Exp(-mix.blendSpeed * Time.unscaledDeltaTime);
            float volume = GameAudio.Muted ? 0f : atWindow ? mix.trafficAtWindow : mix.trafficInside;
            traffic.volume = Mathf.Lerp(traffic.volume, volume, k);
            // blended on a logarithmic scale, which is how pitch is heard
            float cutoff = atWindow ? mix.windowCutoff : mix.insideCutoff;
            muffle.cutoffFrequency = Mathf.Exp(Mathf.Lerp(Mathf.Log(muffle.cutoffFrequency), Mathf.Log(cutoff), k));
        }

        // -------------------------------------------------------------- synthesis

        private void BuildClips()
        {
            // a single desk bell strike
            var s = Synth.Buffer(1.2f);
            Synth.Ping(s, 0f, 1320f, 0.4f, 0.28f);
            Synth.Ping(s, 0f, 3300f, 0.15f, 0.12f);
            Synth.Ping(s, 0f, 5280f, 0.08f, 0.05f);
            Store("post", s);

            // a plastic push button: down, then the spring back
            s = Synth.Buffer(0.2f);
            synth.Knock(s, 0f, 0.7f, 2200f, 0.012f);
            Synth.Ping(s, 0f, 190f, 0.5f, 0.025f);
            synth.Knock(s, 0.09f, 0.35f, 3200f, 0.008f);
            Store("button", s);

            // a ratchet while the arm comes down, then the heavy stop
            s = Synth.Buffer(0.6f);
            for (int i = 0; i < 6; i++) synth.Knock(s, i * 0.035f, 0.35f, 1500f, 0.01f);
            synth.Knock(s, 0.24f, 0.9f, 500f, 0.04f);
            Synth.Ping(s, 0.24f, 85f, 0.6f, 0.08f);
            Synth.Ping(s, 0.24f, 640f, 0.12f, 0.12f);
            Store("lever", s);

            // a plastic card flicking over on its hinge
            s = Synth.Buffer(0.12f);
            synth.Knock(s, 0f, 0.5f, 3800f, 0.008f);
            synth.Knock(s, 0.045f, 0.8f, 2600f, 0.012f);
            Synth.Ping(s, 0.045f, 420f, 0.2f, 0.02f);
            Store("flip", s);

            // slats going up for as long as WindowBlinds takes to open: cord rattle that slows down, then a clack
            s = Synth.Buffer(2.7f);
            for (float t = 0f; t < 2.35f; t += 0.045f + 0.035f * (t / 2.35f) + synth.Range(0f, 0.012f))
            {
                synth.Knock(s, t, synth.Range(0.2f, 0.45f), synth.Range(1800f, 3400f), 0.014f);
                synth.Knock(s, t + 0.012f, 0.15f, 700f, 0.03f);
            }
            synth.Knock(s, 2.4f, 0.7f, 900f, 0.05f);
            Store("blinds", s);
        }

        /// <summary>A seamless loop: a low city rumble with a few cars passing, each one swelling and fading.</summary>
        private float[] Traffic()
        {
            int n = Rate * TrafficSeconds;
            int fade = Rate;
            var rumble = new float[n + fade];
            float lp = 0f;
            for (int i = 0; i < rumble.Length; i++)
            {
                lp += (synth.Range(-1f, 1f) - lp) * 0.04f;
                rumble[i] = lp * 0.5f;
            }
            var o = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i < fade ? (float)i / fade : 1f;
                o[i] = rumble[i] * t + (i < fade ? rumble[n + i] * (1f - t) : 0f);
            }

            float[] passes = { 1.5f, 6.5f, 9f, 14f, 19.5f, 22.5f };
            foreach (float at in passes)
            {
                float width = synth.Range(0.8f, 1.4f), loud = synth.Range(0.5f, 1f), engine = synth.Range(70f, 110f);
                int half = Mathf.RoundToInt(width * 2.5f * Rate);
                float tyres = 0f;
                for (int i = -half; i < half; i++)
                {
                    float t = (float)i / Rate;
                    float env = Mathf.Exp(-t * t / (width * width) * 2f);
                    // tyres get brighter as the car comes closest; the engine drops in pitch as it leaves
                    tyres += (synth.Range(-1f, 1f) - tyres) * (0.08f + 0.35f * env);
                    float pitch = engine * (1f - 0.08f * (float)Math.Tanh(t * 2f));
                    float hum = Mathf.Sin(2f * Mathf.PI * pitch * t) + 0.5f * Mathf.Sin(4f * Mathf.PI * pitch * t);
                    int j = ((Mathf.RoundToInt(at * Rate) + i) % n + n) % n;
                    o[j] += (tyres * 0.9f + hum * 0.12f) * env * loud;
                }
            }
            return o;
        }

        private void Store(string id, float[] samples)
        {
            clips[id] = Synth.Clip(id, samples);
        }
    }
}
