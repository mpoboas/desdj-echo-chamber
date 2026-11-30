using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>One caption card (speaker, text, optional portrait), authored as a template in the Subtitles prefab.</summary>
    public class SubtitleItem : MonoBehaviour
    {
        [SerializeField] private TMP_Text who;
        [SerializeField] private TMP_Text body;
        [SerializeField] private GameObject portraitRoot;
        [SerializeField] private Image portrait;
        [SerializeField] private Image stroke;

        public void Set(string speaker, Color speakerColor, string text, Sprite face, Color strokeColor)
        {
            who.text = speaker;
            who.color = speakerColor;
            body.text = text;
            if (portraitRoot != null) portraitRoot.SetActive(face != null);
            if (portrait != null) portrait.sprite = face;
            if (stroke != null) stroke.color = strokeColor;
        }
    }
}
