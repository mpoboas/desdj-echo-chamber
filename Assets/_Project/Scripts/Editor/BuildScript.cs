using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build.Reporting;
using UnityEngine;

namespace EchoChamber.Editor
{
    /// <summary>
    /// Release builds for Windows (x64) and macOS (Universal: Intel and Apple Silicon).
    /// Menu: Echo Chamber/Build/... Command line:
    /// Unity -batchmode -quit -projectPath . -executeMethod EchoChamber.Editor.BuildScript.BuildAll
    /// Output in Builds/Windows/EchoChamber.exe and Builds/macOS/EchoChamber.app.
    /// Uses the scenes enabled in Build Settings; release builds, so the F1 dev menu is not included.
    /// </summary>
    public static class BuildScript
    {
        public const string Version = "1.0.0";
        const string WindowsPath = "Builds/Windows/EchoChamber.exe";
        const string MacPath = "Builds/macOS/EchoChamber.app";
        const string WebPath = "Builds/Web";
        const string VideoSource = "Assets/_Project/Art/Videos";
        const string StreamingVideos = "Assets/StreamingAssets/" + EchoChamber.VideoClipSource.StreamingFolder;

        [MenuItem("Echo Chamber/Build/Windows", false, 300)]
        public static void BuildWindows() => Finish(Build(BuildTarget.StandaloneWindows64, WindowsPath));

        [MenuItem("Echo Chamber/Build/macOS", false, 301)]
        public static void BuildMac() => Finish(Build(BuildTarget.StandaloneOSX, MacPath));

        /// <summary>
        /// Web build for the showcase site (website/public/play). Video clips are copied to StreamingAssets for the
        /// build (web players stream them by URL, see VideoClipSource) and removed again afterwards.
        /// </summary>
        [MenuItem("Echo Chamber/Build/Web", false, 302)]
        public static void BuildWeb()
        {
            PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
            PlayerSettings.WebGL.decompressionFallback = true; // works on any static host, no special headers
            PlayerSettings.WebGL.dataCaching = true;
            PlayerSettings.WebGL.nameFilesAsHashes = false;
            PlayerSettings.WebGL.template = "APPLICATION:Minimal";

            bool createdStreaming = !Directory.Exists("Assets/StreamingAssets");
            Directory.CreateDirectory(StreamingVideos);
            foreach (string mp4 in Directory.GetFiles(VideoSource, "*.mp4"))
                File.Copy(mp4, Path.Combine(StreamingVideos, Path.GetFileName(mp4)), true);
            AssetDatabase.Refresh();
            bool ok;
            try { ok = Build(BuildTarget.WebGL, WebPath, BuildTargetGroup.WebGL); }
            finally
            {
                FileUtil.DeleteFileOrDirectory(StreamingVideos);
                FileUtil.DeleteFileOrDirectory(StreamingVideos + ".meta");
                if (createdStreaming)
                {
                    FileUtil.DeleteFileOrDirectory("Assets/StreamingAssets");
                    FileUtil.DeleteFileOrDirectory("Assets/StreamingAssets.meta");
                }
                AssetDatabase.Refresh();
            }
            Finish(ok);
        }

        [MenuItem("Echo Chamber/Build/All", false, 320)]
        public static void BuildAll()
        {
            bool ok = Build(BuildTarget.StandaloneWindows64, WindowsPath);
            ok &= Build(BuildTarget.StandaloneOSX, MacPath);
            Finish(ok);
        }

        static bool Build(BuildTarget target, string path, BuildTargetGroup group = BuildTargetGroup.Standalone)
        {
            PlayerSettings.bundleVersion = Version;
            PlayerSettings.fullScreenMode = FullScreenMode.FullScreenWindow;
            PlayerSettings.defaultIsNativeResolution = true;
            PlayerSettings.resizableWindow = true;
            PlayerSettings.runInBackground = true;
            if (target == BuildTarget.StandaloneOSX)
                EditorUserBuildSettings.SetPlatformSettings("Standalone", "OSXUniversal", "Architecture", "x64ARM64");

            string[] scenes = EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
            string full = Path.GetFullPath(path);
            if (Directory.Exists(full)) Directory.Delete(full, true);
            string dir = target == BuildTarget.WebGL ? full : Path.GetDirectoryName(full);
            if (Directory.Exists(dir)) Directory.Delete(dir, true);
            Directory.CreateDirectory(dir);

            var options = new BuildPlayerOptions
            {
                scenes = scenes,
                locationPathName = path,
                target = target,
                targetGroup = group,
                options = BuildOptions.None
            };
            BuildReport report = BuildPipeline.BuildPlayer(options);
            var summary = report.summary;
            Debug.Log($"[BuildScript] {target}: {summary.result}, {summary.totalSize / (1024 * 1024)} MB, " +
                      $"{summary.totalErrors} errors, {summary.totalWarnings} warnings, {summary.totalTime.TotalSeconds:F0} s -> {full}");

            // Debug symbols Unity puts next to the player; not part of the game.
            foreach (string extra in Directory.GetDirectories(dir, "*_DoNotShip").Concat(Directory.GetDirectories(dir, "*_ButDontShipItWithYourGame")))
                Directory.Delete(extra, true);

            // A missing platform module can fail in post-processing while the summary still says Succeeded.
            bool exists = target == BuildTarget.StandaloneOSX ? Directory.Exists(full)
                : target == BuildTarget.WebGL ? File.Exists(Path.Combine(full, "index.html")) : File.Exists(full);
            if (!exists) Debug.LogError($"[BuildScript] {target}: player not found at {full}");
            return summary.result == BuildResult.Succeeded && exists;
        }

        static void Finish(bool ok)
        {
            if (Application.isBatchMode) EditorApplication.Exit(ok ? 0 : 1);
        }
    }
}
