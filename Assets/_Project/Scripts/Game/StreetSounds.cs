using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Gives a voice to what is on the street: each neighbour of the app whose signal can be seen, and each event.
    /// It only follows what the street already shows, and says nothing before the blinds are open.
    /// </summary>
    public class StreetSounds : MonoBehaviour
    {
        private class Emitter
        {
            public AudioSource source;
            public AudioLowPassFilter muffle;
            public float next, level, volume;
            public bool live;
        }

        public AudioMix mix = new AudioMix();

        private readonly Dictionary<string, Emitter> emitters = new Dictionary<string, Emitter>();
        private Dictionary<string, AudioClip> clips;
        private StreetView street;
        private bool outside;

        private void Awake()
        {
            clips = StreetClips.Build();
        }

        private void Update()
        {
            foreach (var e in emitters.Values) e.live = false;
            var game = FeedGameController.Instance;
            bool audible = game != null && game.Career != null && !game.EndingShot
                && game.blinds != null && game.blinds.IsOpen && !GameAudio.Muted;
            var rig = CameraRig.Instance;
            outside = rig != null && rig.Current == ViewId.Street;
            if (audible && GameManager.Instance != null && GameManager.Instance.Sim != null)
            {
                Signals(game);
                Events(GameManager.Instance.Sim, game.cam);
            }
            float k = 1f - Mathf.Exp(-mix.blendSpeed * Time.deltaTime);
            foreach (var e in emitters.Values)
            {
                e.level = Mathf.Lerp(e.level, e.live ? 1f : 0f, k);
                e.source.volume = e.level * e.volume;
                if (!e.live && e.level < 0.02f) e.source.Stop();
            }
        }

        /// <summary>The signals are small, close-up sounds: only out in the street.</summary>
        private void Signals(FeedGameController game)
        {
            if (!outside || game.streetPeople == null) return;
            foreach (var k in game.streetPeople.known)
            {
                // not in the app yet
                if (k.ring == null || !k.ring.activeSelf) continue;
                var body = k.ring.GetComponentInParent<NeighbourAgent>(true);
                var n = body != null ? body.State : null;
                if (n == null) continue;
                bool shown = body.visual.gameObject.activeInHierarchy;
                var at = body.transform.position;
                switch (n.Signal)
                {
                    case FeedSignal.StaysHome:
                        if (!shown) Cue(k.key, "home", game.cam, at, 11f, mix.signals);
                        break;
                    case FeedSignal.AvoidsNeighbour:
                        if (shown && body.Pose == RigPose.Mode.Walk && n.Action == ActionKind.Casa)
                            Cue(k.key, "avoid", game.cam, at, 6f, mix.signals);
                        break;
                    case FeedSignal.GoesToCafe:
                        if (shown && n.Place == PlaceId.Cafe) Cue(k.key, "cafe", game.cam, at, 12f, mix.signals);
                        break;
                    case FeedSignal.VisitsAndSmiles:
                        if (shown && (body.Pose == RigPose.Mode.Wave || body.Pose == RigPose.Mode.Chat))
                            Cue(k.key, "greet", game.cam, at, 12f, mix.signals);
                        break;
                }
                // whoever started it, one voice per quarrel is enough: the clip already has both
                if (shown && body.Pose == RigPose.Mode.Argue && n.Signal == FeedSignal.ArguesInSquare)
                    Cue(k.key, "argue", game.cam, at, 3f, mix.signals);
            }
        }

        /// <summary>The events can be heard, muffled, from the office; the loud ones matter most there.</summary>
        private void Events(GameSimulation sim, Camera cam)
        {
            if (street == null) street = FindFirstObjectByType<StreetView>();
            if (street == null) return;
            if (!sim.Rings.MerceariaOpen) Cue("grocery", "shutter", cam, Of(street.merceariaShutter), 14f, mix.events);
            if (sim.Street.BookshopClosed) Cue("bookshop", "padlock", cam, Of(street.livrariaShutter), 12f, mix.events);
            if (sim.Street.BookshopResists) Cue("bookshop", "resist", cam, Of(street.livrariaShutter), 10f, mix.events);
            if (sim.Street.FundPoster && street.fundPoster != null)
                Cue("fund", "poster", cam, street.fundPoster.transform.position, 9f, mix.events);
            if (sim.Street.Protest) Cue("protest", "protest", cam, Vector3.zero, 4.5f, mix.events);
            if (sim.Rings.PoliceOnStreet && street.police != null) Cue("police", "siren", cam, street.police.position, 7f, mix.events);
            if (sim.Street.SquareFull) Cue("square", "crowd", cam, Vector3.zero, 11f, mix.square);
        }

        private static Vector3 Of(Transform t)
        {
            return t != null ? t.position : Vector3.zero;
        }

        /// <summary>Keeps one sound alive this frame: it repeats every <paramref name="every"/> seconds or so.</summary>
        private void Cue(string who, string id, Camera cam, Vector3 at, float every, float volume)
        {
            string key = who + ":" + id;
            if (!emitters.TryGetValue(key, out var e))
            {
                var go = new GameObject("Sound_" + key);
                go.transform.SetParent(transform, false);
                e = new Emitter { source = go.AddComponent<AudioSource>(), muffle = go.AddComponent<AudioLowPassFilter>() };
                e.source.playOnAwake = false;
                e.source.spatialBlend = 0f;
                // so they do not all start on the same frame
                e.next = Time.time + Random.Range(0.1f, 1.5f);
                emitters[key] = e;
            }
            e.live = true;
            e.volume = outside ? volume : volume * mix.eventsInside;
            e.muffle.cutoffFrequency = outside ? mix.windowCutoff : mix.insideCutoff;
            // heard from where it is on the screen
            e.source.panStereo = outside && cam != null ? Mathf.Clamp(cam.WorldToViewportPoint(at).x * 2f - 1f, -1f, 1f) * 0.7f : 0f;
            if (Time.time < e.next || e.source.isPlaying) return;
            // a slightly different pitch each time, so it does not sound like a loop
            e.source.clip = clips[id];
            e.source.pitch = Random.Range(0.94f, 1.06f);
            e.source.Play();
            e.next = Time.time + every * Random.Range(0.85f, 1.25f);
        }
    }
}
