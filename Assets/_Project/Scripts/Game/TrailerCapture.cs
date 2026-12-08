using System.Collections;
using System.Collections.Generic;
using System.IO;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Video;

namespace EchoChamber
{
    /// <summary>
    /// Dev tool for the promo and demo videos: flies the main camera along a shot from a JSON shot list
    /// (docs/videos/*_shots.json) and writes every frame at a fixed frame rate to Recordings/&lt;list&gt;/&lt;shot&gt;/.
    /// The Cinemachine brain is switched off while a shot runs and switched back on afterwards.
    /// Driven from the Unity MCP (script eval); nothing in the game calls it.
    /// </summary>
    [DefaultExecutionOrder(10000)]
    public class TrailerCapture : MonoBehaviour
    {
        [System.Serializable]
        public class Shot
        {
            public string name;
            public float seconds = 2f;
            public float[] from = new float[3];
            public float[] fromLook = new float[3];
            public float[] to = new float[3];
            public float[] toLook = new float[3];
            public float fov = 40f;
            public float toFov = -1f;
            public float roll;
            public float toRoll;
            public string ease = "inout";
            public float shake = 0.004f;
            public float preroll;
        }

        [System.Serializable]
        public class ShotList
        {
            public int fps = 30;
            public int width = 1920;
            public int height = 1080;
            public List<Shot> shots = new List<Shot>();
        }

        public static TrailerCapture Instance { get; private set; }

        public bool Busy { get; private set; }
        public string LastResult { get; private set; } = "";

        private Camera cam;
        private CinemachineBrain brain;
        private Shot current;
        private float shotTime;

        public static TrailerCapture Ensure()
        {
            if (Instance != null) return Instance;
            var go = new GameObject("TrailerCapture");
            Instance = go.AddComponent<TrailerCapture>();
            return Instance;
        }

        public static ShotList Load(string path)
        {
            return JsonUtility.FromJson<ShotList>(File.ReadAllText(path));
        }

        public static Shot Find(ShotList list, string name)
        {
            foreach (var s in list.shots) if (s.name == name) return s;
            return null;
        }

        /// <summary>Holds the camera on one moment of a shot (t from 0 to 1) and saves a still, for framing.</summary>
        public string Still(string listPath, string shotName, float t, string outPng)
        {
            var list = Load(listPath);
            var shot = Find(list, shotName);
            if (shot == null) return "no shot " + shotName;
            Begin(shot);
            Pose(shot, t * shot.seconds);
            var rt = RenderTexture.GetTemporary(list.width / 2, list.height / 2, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            WriteFrame(rt, outPng, true);
            RenderTexture.ReleaseTemporary(rt);
            return "ok";
        }

        /// <summary>Records one shot of the list; poll Busy and LastResult.</summary>
        public void Record(string listPath, string shotName, string outDir)
        {
            if (Busy) return;
            var list = Load(listPath);
            var shot = Find(list, shotName);
            if (shot == null) { LastResult = "no shot " + shotName; return; }
            StartCoroutine(RecordRoutine(list, shot, outDir));
        }

        /// <summary>Gives the camera back to Cinemachine.</summary>
        public void Release()
        {
            current = null;
            if (brain != null) brain.enabled = true;
            Time.captureFramerate = 0;
        }

        private void Begin(Shot shot)
        {
            cam = Camera.main;
            brain = cam.GetComponent<CinemachineBrain>();
            if (brain != null) brain.enabled = false;
            current = shot;
        }

        private IEnumerator RecordRoutine(ShotList list, Shot shot, string outDir)
        {
            Busy = true;
            LastResult = "recording " + shot.name;
            Begin(shot);
            if (Directory.Exists(outDir)) Directory.Delete(outDir, true);
            Directory.CreateDirectory(outDir);
            // the monitor and tablet videos follow game time while frames are written slower than real time
            var players = new List<VideoPlayer>(FindObjectsByType<VideoPlayer>());
            var modes = new List<VideoTimeUpdateMode>();
            foreach (var p in players) { modes.Add(p.timeUpdateMode); p.timeUpdateMode = VideoTimeUpdateMode.GameTime; }
            Time.captureFramerate = list.fps;
            var rt = RenderTexture.GetTemporary(list.width, list.height, 24, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
            int frames = Mathf.RoundToInt(shot.seconds * list.fps);
            int pre = Mathf.RoundToInt(shot.preroll * list.fps);
            for (int i = -pre; i < frames; i++)
            {
                shotTime = Mathf.Max(0, i) / (float)list.fps;
                yield return new WaitForEndOfFrame();
                if (i >= 0) WriteFrame(rt, Path.Combine(outDir, "f_" + i.ToString("0000") + ".jpg"), false);
            }
            RenderTexture.ReleaseTemporary(rt);
            for (int i = 0; i < players.Count; i++) if (players[i] != null) players[i].timeUpdateMode = modes[i];
            Time.captureFramerate = 0;
            current = null;
            Busy = false;
            LastResult = "done " + shot.name + " " + frames + " frames";
        }

        private void LateUpdate()
        {
            if (current != null) Pose(current, shotTime);
        }

        private void Pose(Shot s, float time)
        {
            float t = Mathf.Clamp01(time / Mathf.Max(0.01f, s.seconds));
            float k = Ease(s.ease, t);
            Vector3 p = Vector3.Lerp(V(s.from), V(s.to), k);
            Vector3 look = Vector3.Lerp(V(s.fromLook), V(s.toLook), k);
            float fov = s.toFov > 0f ? Mathf.Lerp(s.fov, s.toFov, k) : s.fov;
            float roll = Mathf.Lerp(s.roll, s.toRoll, k);
            // a little handheld drift so the shots do not feel mechanical
            float n = Time.time * 0.6f;
            Vector3 drift = new Vector3(Mathf.PerlinNoise(n, 1.3f) - 0.5f, Mathf.PerlinNoise(2.1f, n) - 0.5f, 0f) * s.shake * 2f;
            var rot = Quaternion.LookRotation((look - p).normalized, Vector3.up) * Quaternion.Euler(drift.y * 40f, drift.x * 40f, roll);
            cam.transform.SetPositionAndRotation(p, rot);
            cam.fieldOfView = fov;
        }

        private void WriteFrame(RenderTexture rt, string path, bool png)
        {
            var old = cam.targetTexture;
            cam.targetTexture = rt;
            cam.Render();
            cam.targetTexture = old;
            var prev = RenderTexture.active;
            RenderTexture.active = rt;
            var tex = new Texture2D(rt.width, rt.height, TextureFormat.RGB24, false);
            tex.ReadPixels(new Rect(0, 0, rt.width, rt.height), 0, 0);
            tex.Apply();
            RenderTexture.active = prev;
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            File.WriteAllBytes(path, png ? tex.EncodeToPNG() : tex.EncodeToJPG(95));
            Destroy(tex);
        }

        private static float Ease(string ease, float t)
        {
            switch (ease)
            {
                case "linear": return t;
                case "out": return 1f - (1f - t) * (1f - t) * (1f - t);
                case "in": return t * t * t;
                default: return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
            }
        }

        private static Vector3 V(float[] a)
        {
            return a != null && a.Length == 3 ? new Vector3(a[0], a[1], a[2]) : Vector3.zero;
        }
    }
}
