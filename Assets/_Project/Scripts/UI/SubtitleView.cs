using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// Stack of short captions at the bottom of the screen (boss phone calls, radio, hints).
    /// Layout and style live in Prefabs/UI/Subtitles.prefab; this only spawns the item template.
    /// Lifetimes use scaled time, so captions freeze while the game is paused.
    /// </summary>
    public class SubtitleView : MonoBehaviour
    {
        public enum Style
        {
            Normal,
            Radio,
            Hint,
            Alarm
        }

        public static SubtitleView Instance { get; private set; }

        [SerializeField] private RectTransform stack;
        [SerializeField] private SubtitleItem template;
        [SerializeField] private int maxVisible = 3;

        [Header("Style")]
        [SerializeField] private Color normalColor = new Color(1f, 0.71f, 0.28f);
        [SerializeField] private Color radioColor = new Color(0.3f, 0.49f, 1f);
        [SerializeField] private Color hintColor = new Color(0.18f, 0.7f, 0.49f);
        [SerializeField] private Color alarmColor = new Color(1f, 0.31f, 0.545f);
        [SerializeField] private Color strokeColor = new Color(1f, 1f, 1f, 0.10f);
        [SerializeField] private string boldColorHex = "#FFB547";

        [Header("Portraits")]
        [SerializeField] private List<SpeakerPortrait> portraits = new List<SpeakerPortrait>();

        private class Item
        {
            public GameObject go;
            public float until;
        }

        private readonly List<Item> items = new List<Item>();

        private void Awake()
        {
            Instance = this;
            if (template != null) template.gameObject.SetActive(false);
        }

        public static void Say(string who, string text, Style style = Style.Normal, float seconds = 5.2f)
        {
            if (Instance != null) Instance.Add(who, text, style, seconds);
        }

        private Color ColorFor(Style style)
        {
            switch (style)
            {
                case Style.Radio: return radioColor;
                case Style.Hint: return hintColor;
                case Style.Alarm: return alarmColor;
                default: return normalColor;
            }
        }

        private Sprite PortraitFor(string who, Style style)
        {
            foreach (var p in portraits)
                if (p.Matches(who)) return p.For(style);
            return null;
        }

        /// <summary>
        /// Shows one dialogue line that stays until the next call (phone calls, click to continue).
        /// The portrait is picked by speaker and mood; an empty mood uses the neutral portrait.
        /// </summary>
        public void ShowLine(string who, string text, string mood, string footer = null)
        {
            Clear();
            Sprite face = null;
            foreach (var p in portraits)
                if (p.Matches(who)) { face = p.For(mood); break; }
            string body = string.IsNullOrEmpty(footer) ? text : text + "\n<size=70%><alpha=#88>" + footer + "</size>";
            Spawn(who, body, Style.Normal, face, float.PositiveInfinity);
        }

        /// <summary>Removes every caption on screen.</summary>
        public void Clear()
        {
            foreach (var i in items) Destroy(i.go);
            items.Clear();
        }

        private void Add(string who, string text, Style style, float seconds)
        {
            Spawn(who, text, style, PortraitFor(who, style), seconds);
        }

        private void Spawn(string who, string text, Style style, Sprite face, float seconds)
        {
            var item = Instantiate(template, stack, false);
            item.name = "Subtitle";
            item.gameObject.SetActive(true);
            item.transform.SetAsLastSibling();
            string body = text.Replace("<b>", "<color=" + boldColorHex + "><b>").Replace("</b>", "</b></color>");
            item.Set(who.ToUpperInvariant(), ColorFor(style), body, face,
                style == Style.Alarm ? alarmColor : strokeColor);
            items.Add(new Item { go = item.gameObject, until = Time.time + seconds });
            while (items.Count > maxVisible)
            {
                Destroy(items[0].go);
                items.RemoveAt(0);
            }
        }

        private void Update()
        {
            for (int i = items.Count - 1; i >= 0; i--)
            {
                if (Time.time >= items[i].until)
                {
                    Destroy(items[i].go);
                    items.RemoveAt(i);
                }
            }
        }
    }
}
