using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>The tablet behind the board: the post that is about to be sent (clip, author and text).</summary>
    public class TabletView
    {
        private VisualElement root, post, empty, video, overlay;
        private Label author, text, waiting, emptyText;

        public void Build(VisualElement parent)
        {
            root = Add(parent, "tab-root");

            post = Add(root, "tab-post");
            var clip = Add(post, "tab-clip");
            video = Add(clip, "tab-video");
            overlay = Add(clip, "tab-overlay");
            var side = Add(post, "tab-side");
            side.Add(Text("PRÓXIMO POST", "tab-eyebrow"));
            author = Text("", "tab-author");
            side.Add(author);
            text = Text("", "tab-text");
            side.Add(text);
            waiting = Text("", "tab-waiting");
            side.Add(waiting);

            empty = Add(root, "tab-empty");
            emptyText = Text("", "tab-empty-text");
            empty.Add(emptyText);
            Clear("À espera de posts");
        }

        private static VisualElement Add(VisualElement parent, string cls)
        {
            var e = new VisualElement();
            e.AddToClassList(cls);
            parent.Add(e);
            return e;
        }

        private static Label Text(string value, string cls)
        {
            var l = new Label(value);
            l.AddToClassList(cls);
            return l;
        }

        public void SetVideo(RenderTexture rt)
        {
            video.style.backgroundImage = new StyleBackground(Background.FromRenderTexture(rt));
            video.style.backgroundSize = new StyleBackgroundSize(new BackgroundSize(BackgroundSizeType.Cover));
        }

        public void Show(FeedPost p, Texture2D overlayTexture)
        {
            empty.style.display = DisplayStyle.None;
            post.style.display = DisplayStyle.Flex;
            author.text = p.author;
            text.text = p.text;
            overlay.style.backgroundImage = overlayTexture != null ? new StyleBackground(overlayTexture) : new StyleBackground(StyleKeyword.None);
        }

        /// <summary>How many more posts are queued behind the one on screen.</summary>
        public void SetWaiting(int more)
        {
            string s = more <= 0 ? "" : more == 1 ? "+1 post à espera" : "+" + more + " posts à espera";
            if (waiting.text != s) waiting.text = s;
        }

        public void Clear(string message)
        {
            post.style.display = DisplayStyle.None;
            empty.style.display = DisplayStyle.Flex;
            emptyText.text = message;
        }
    }
}
