using System;
using System.IO;
using UnityEditor;
using UnityEditor.Recorder;
using UnityEditor.Recorder.Encoder;
using UnityEditor.Recorder.Input;
using UnityEngine;

namespace EchoChamber.Editor
{
    /// <summary>
    /// Records the Game View to an MP4 (1920x1080, 30 fps, with audio) while in Play Mode.
    /// Menu: Echo Chamber/Record Gameplay (Ctrl/Cmd+Shift+R) toggles recording; leaving Play Mode stops it.
    /// Files go to Recordings/gameplay/ at the project root (ignored by git).
    /// </summary>
    [InitializeOnLoad]
    public static class GameplayRecorder
    {
        const string MenuPath = "Echo Chamber/Record Gameplay %#r";
        const int Width = 1920;
        const int Height = 1080;
        const float Fps = 30f;

        static RecorderController controller;
        static string currentFile;

        static GameplayRecorder()
        {
            EditorApplication.playModeStateChanged += state =>
            {
                if (state == PlayModeStateChange.ExitingPlayMode) Stop();
            };
        }

        public static bool IsRecording => controller != null && controller.IsRecording();

        [MenuItem(MenuPath, false, 200)]
        static void Toggle()
        {
            if (IsRecording) Stop();
            else Start();
        }

        [MenuItem(MenuPath, true)]
        static bool ToggleValidate()
        {
            Menu.SetChecked(MenuPath, IsRecording);
            return EditorApplication.isPlaying;
        }

        public static void Start()
        {
            if (!EditorApplication.isPlaying || IsRecording) return;

            string dir = Path.Combine(Directory.GetParent(Application.dataPath).FullName, "Recordings", "gameplay");
            Directory.CreateDirectory(dir);
            currentFile = Path.Combine(dir, "gameplay_" + DateTime.Now.ToString("yyyyMMdd_HHmmss"));

            var movie = ScriptableObject.CreateInstance<MovieRecorderSettings>();
            movie.name = "Gameplay";
            movie.Enabled = true;
            movie.EncoderSettings = new CoreEncoderSettings
            {
                Codec = CoreEncoderSettings.OutputCodec.MP4,
                EncodingQuality = CoreEncoderSettings.VideoEncodingQuality.High
            };
            movie.CaptureAlpha = false;
            movie.CaptureAudio = true;
            movie.ImageInputSettings = new GameViewInputSettings { OutputWidth = Width, OutputHeight = Height };
            movie.OutputFile = currentFile;

            var settings = ScriptableObject.CreateInstance<RecorderControllerSettings>();
            settings.AddRecorderSettings(movie);
            settings.SetRecordModeToManual();
            settings.FrameRate = Fps;
            settings.FrameRatePlayback = FrameRatePlayback.Constant;
            settings.CapFrameRate = true;

            controller = new RecorderController(settings);
            controller.PrepareRecording();
            if (controller.StartRecording())
                Debug.Log("[GameplayRecorder] Recording to " + currentFile + ".mp4");
            else
            {
                Debug.LogError("[GameplayRecorder] Could not start recording.");
                controller = null;
            }
        }

        public static void Stop()
        {
            if (!IsRecording) return;
            controller.StopRecording();
            controller = null;
            Debug.Log("[GameplayRecorder] Saved " + currentFile + ".mp4");
        }
    }
}
