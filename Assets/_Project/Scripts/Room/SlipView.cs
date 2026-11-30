using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// A printed post slip (Prefabs/Room/Slip.prefab): a thin paper box with a world-space canvas on top. Handles the print reveal
    /// (blank paper cover shrinking line by line), the stamp mark, and move animations.
    /// </summary>
    public class SlipView : MonoBehaviour
    {
        public const float CanvasW = 640f;
        public const float CanvasH = 460f;
        public const float PaperW = 0.5f;
        public const float PaperD = 0.36f;
        public const int PrintLines = 12;

        private static int seq;

        public PostData Post { get; private set; }
        public string Author { get; private set; }
        public int Id { get; private set; }
        public DecisionMode? Mark { get; private set; }
        public bool Decided;
        public bool Imposed { get; private set; }
        public bool Moving { get; private set; }

        [Header("Authored in Prefabs/Room/Slip.prefab")]
        [SerializeField] private Image header;
        [SerializeField] private TMP_Text category;
        [SerializeField] private TMP_Text postId;
        [SerializeField] private TMP_Text author;
        [SerializeField] private TMP_Text revenue;
        [SerializeField] private TMP_Text body;
        [SerializeField] private TMP_Text footer;
        [SerializeField] private TMP_Text ink;
        [SerializeField] private GameObject imposedTag;
        [SerializeField] private RectTransform cover;
        [SerializeField] private RectTransform markRoot;
        [SerializeField] private Image markBorder;
        [SerializeField] private TMP_Text markText;

        [Header("Style")]
        [SerializeField] private Color mutedColor = new Color(0.541f, 0.51f, 0.439f);
        [SerializeField] private Color warnColor = new Color(0.784f, 0.204f, 0.31f);
        [SerializeField] private Color observedColor = new Color(0.698f, 0.227f, 0.384f);
        [SerializeField] private Color amplifyColor = new Color(0.122f, 0.616f, 0.42f);
        [SerializeField] private Color hideColor = new Color(0.784f, 0.204f, 0.31f);
        [SerializeField] private Color normalColor = new Color(0.357f, 0.392f, 0.471f);
        [SerializeField] private float coverInset = 27f;

        /// <summary>Instantiates the slip prefab and fills it with a post.</summary>
        public static SlipView Create(SlipView prefab, PostData post, string author, Transform parent)
        {
            var s = Instantiate(prefab, parent, false);
            s.name = "Slip";
            s.Init(post, author);
            return s;
        }

        private void Init(PostData post, string by)
        {
            Post = post;
            Author = by;
            Id = ++seq;
            header.color = ReactionStyle.CategoryColor(post.category);
            category.text = ReactionStyle.CategoryLabel(post.category).ToUpperInvariant();
            postId.text = "POST #" + Id.ToString("000");
            author.text = "de: " + by;
            revenue.text = "";
            body.text = post.text;
            footer.text = "";
            ink.text = "";
            imposedTag.SetActive(false);
            markRoot.gameObject.SetActive(false);
            SetReveal(1f);
        }

        /// <summary>Shows how many OCULTAR stamps are left this turn.</summary>
        public void SetInk(int left)
        {
            ink.text = Imposed ? "imposto: não se oculta" : left > 0 ? $"tinta OCULTAR: {left}" : "sem tinta OCULTAR";
            ink.color = Imposed || left <= 0 ? warnColor : mutedColor;
        }

        /// <summary>Marks the slip as imposed by the boss (stamp OCULTAR is not allowed).</summary>
        public void SetImposed()
        {
            Imposed = true;
            imposedTag.SetActive(true);
        }

        public void SetEstimates(int est, string patternOrNull)
        {
            revenue.text = $"rende ≈ {est} € · ampl. ≈ {Mathf.RoundToInt(est * 2.2f)} €";
            footer.text = patternOrNull != null ? "observado: " + patternOrNull : "efeito no bairro: ? (observa quem o lê)";
            footer.color = patternOrNull != null ? observedColor : mutedColor;
        }

        /// <summary>0 = blank paper, 1 = fully printed.</summary>
        public void SetReveal(float reveal)
        {
            float y = Mathf.Floor(CanvasH * Mathf.Clamp01(reveal));
            cover.anchoredPosition = new Vector2(coverInset, -y);
            cover.sizeDelta = new Vector2(CanvasW - 2f * coverInset, CanvasH - y);
            cover.gameObject.SetActive(reveal < 1f);
        }

        public void SetMark(DecisionMode mode)
        {
            Mark = mode;
            Color col;
            string txt;
            switch (mode)
            {
                case DecisionMode.Amplify: col = amplifyColor; txt = "AMPLIFICAR"; break;
                case DecisionMode.Hide: col = hideColor; txt = "OCULTAR"; break;
                case DecisionMode.Normal: col = normalColor; txt = "NORMAL"; break;
                default: col = mutedColor; txt = "AUTO"; break;
            }
            markBorder.color = col;
            markText.color = col;
            markText.text = txt;
            markRoot.gameObject.SetActive(true);
        }

        private static float Ease(float t)
        {
            return t < 0.5f ? 2f * t * t : 1f - Mathf.Pow(-2f * t + 2f, 2f) / 2f;
        }

        public void MoveTo(Vector3 pos, Quaternion rot, float duration, float arc, float scaleTo, Action done)
        {
            StopAllCoroutines();
            StartCoroutine(MoveRoutine(pos, rot, duration, arc, scaleTo, done));
        }

        private IEnumerator MoveRoutine(Vector3 pos, Quaternion rot, float duration, float arc, float scaleTo, Action done)
        {
            Moving = true;
            Vector3 p0 = transform.position;
            Quaternion q0 = transform.rotation;
            float s0 = transform.localScale.x;
            float t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime / Mathf.Max(0.01f, duration);
                float k = Ease(Mathf.Clamp01(t));
                Vector3 p = Vector3.Lerp(p0, pos, k);
                p.y += Mathf.Sin(k * Mathf.PI) * arc;
                transform.position = p;
                transform.rotation = Quaternion.Slerp(q0, rot, k);
                if (scaleTo >= 0f) transform.localScale = Vector3.one * Mathf.Lerp(s0, scaleTo, k);
                yield return null;
            }
            Moving = false;
            done?.Invoke();
        }
    }
}
