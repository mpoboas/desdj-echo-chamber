using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>The sounds of the street signals and events: recordings where there are some, otherwise synthesised.</summary>
    public static class StreetClips
    {
        public static Dictionary<string, AudioClip> Build()
        {
            var synth = new Synth(31);
            var clips = new Dictionary<string, AudioClip>();
            void Add(string id, float[] samples) => clips[id] = Synth.Clip(id, samples);

            // ---- signals ----

            // stays home: a door slams and the key turns twice
            var s = Synth.Buffer(1.3f);
            synth.Knock(s, 0f, 1f, 220f, 0.07f);
            Synth.Ping(s, 0f, 75f, 0.7f, 0.12f);
            synth.Knock(s, 0.55f, 0.35f, 2600f, 0.015f);
            synth.Knock(s, 0.8f, 0.45f, 2100f, 0.02f);
            Add("home", s);

            // argues: two voices cutting across each other, high and fast
            s = Synth.Buffer(2.4f);
            for (float t = 0f; t < 2.1f; t += synth.Range(0.13f, 0.22f))
            {
                bool second = (int)(t / 0.65f) % 2 == 1;
                float pitch = (second ? 230f : 150f) * synth.Range(0.9f, 1.35f);
                synth.Voice(s, t, synth.Range(0.12f, 0.2f), pitch * 1.15f, pitch * 0.9f, synth.Range(0.7f, 1f));
            }
            Add("argue", s);

            // avoids: an annoyed "hmpf" and steps hurrying away
            s = Synth.Buffer(1.8f);
            synth.Voice(s, 0f, 0.3f, 190f, 110f, 0.9f);
            float vol = 0.8f;
            for (float t = 0.4f; t < 1.6f; t += 0.22f, vol *= 0.8f)
            {
                synth.Knock(s, t, vol, 900f, 0.012f);
                Synth.Ping(s, t, 120f, vol * 0.4f, 0.03f);
            }
            Add("avoid", s);

            // visits and smiles: a bright hello going up, then a laugh
            s = Synth.Buffer(1.6f);
            synth.Voice(s, 0f, 0.18f, 240f, 280f, 0.8f);
            synth.Voice(s, 0.22f, 0.3f, 300f, 390f, 0.9f);
            for (int i = 0; i < 4; i++) synth.Voice(s, 0.75f + i * 0.16f, 0.11f, 360f - i * 25f, 300f - i * 25f, 0.8f - i * 0.12f);
            Add("greet", s);

            // ---- events ----

            // grocery shut: a metal shutter rattling down and hitting the ground
            s = Synth.Buffer(2f);
            for (float t = 0f; t < 1.3f; t += 0.05f - 0.02f * (t / 1.3f))
            {
                synth.Knock(s, t, synth.Range(0.3f, 0.5f), synth.Range(900f, 1600f), 0.02f);
                Synth.Ping(s, t, synth.Range(300f, 340f), 0.08f, 0.04f);
            }
            synth.Knock(s, 1.35f, 1f, 400f, 0.09f);
            Synth.Ping(s, 1.35f, 98f, 0.8f, 0.2f);
            Add("shutter", s);

            // bookshop closed: a chain and padlock knocking against the door
            s = Synth.Buffer(1.8f);
            for (float t = 0f; t < 0.5f; t += synth.Range(0.05f, 0.1f))
                Synth.Ping(s, t, synth.Range(1300f, 2600f), synth.Range(0.15f, 0.3f), 0.05f);
            synth.Knock(s, 0.7f, 0.9f, 700f, 0.03f);
            Synth.Ping(s, 0.7f, 520f, 0.35f, 0.3f);
            Add("padlock", s);

            // bookshop resists: the doorbell of the shop and a few people clapping
            s = Synth.Buffer(3f);
            Synth.Ping(s, 0f, 1568f, 0.5f, 0.35f);
            Synth.Ping(s, 0.22f, 1245f, 0.5f, 0.45f);
            for (float t = 0.8f; t < 2.6f; t += synth.Range(0.04f, 0.11f))
                synth.Knock(s, t, synth.Range(0.2f, 0.5f), synth.Range(1200f, 2400f), 0.012f);
            Add("resist", s);

            // protest: a crowd shouting a three-beat chant, with claps
            s = Synth.Buffer(4f);
            for (int round = 0; round < 2; round++)
            {
                float start = round * 2f;
                for (int beat = 0; beat < 3; beat++)
                {
                    float t = start + beat * 0.38f;
                    float length = beat == 2 ? 0.55f : 0.28f;
                    for (int person = 0; person < 6; person++)
                    {
                        float pitch = synth.Range(130f, 280f) * (beat == 2 ? 1.2f : 1f);
                        synth.Voice(s, t + synth.Range(0f, 0.04f), length, pitch, pitch * 0.93f, 0.35f);
                    }
                    synth.Knock(s, t, 0.5f, 1500f, 0.015f);
                }
            }
            Add("protest", s);

            // police: a two-tone siren
            s = Synth.Buffer(2.4f);
            float phase = 0f;
            for (int i = 0; i < s.Length; i++)
            {
                float t = (float)i / Synth.Rate;
                phase += (t % 1.2f < 0.6f ? 960f : 720f) / Synth.Rate;
                s[i] = (Mathf.Sin(phase * 2f * Mathf.PI) + 0.35f * Mathf.Sin(phase * 6f * Mathf.PI)) * 0.5f
                    * Mathf.Min(1f, Mathf.Min(t, 2.4f - t) * 20f);
            }
            Add("siren", s);

            // fund poster: a big sheet of paper slapping in the wind
            s = Synth.Buffer(1.6f);
            foreach (float at in new[] { 0f, 0.14f, 0.24f, 0.75f, 0.86f })
                synth.Knock(s, at, synth.Range(0.5f, 1f), synth.Range(500f, 1100f), 0.035f);
            Add("poster", s);

            // recordings in Audio/Resources/Sounds, named after the sound: the cafe and the full square (see
            // CREDITS.md). One with the same name as a synthesised sound takes its place
            foreach (var recording in Resources.LoadAll<AudioClip>("Sounds")) clips[recording.name] = recording;

            return clips;
        }
    }
}
