using UnityEngine;
using UnityEngine.Video;

namespace EchoChamber
{
    /// <summary>
    /// Points a VideoPlayer at a feed clip. Web builds cannot play VideoClip assets, so there the player streams
    /// the same file from StreamingAssets/Videos/&lt;clip name&gt;.mp4 (BuildScript copies the clips there for web builds).
    /// </summary>
    public static class VideoClipSource
    {
        public const string StreamingFolder = "Videos";

        public static void Assign(VideoPlayer player, VideoClip clip)
        {
#if UNITY_WEBGL && !UNITY_EDITOR
            player.source = VideoSource.Url;
            player.url = Application.streamingAssetsPath + "/" + StreamingFolder + "/" + clip.name + ".mp4";
#else
            player.source = VideoSource.VideoClip;
            player.clip = clip;
#endif
        }
    }
}
