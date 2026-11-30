using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>One neighbour card on the cork board, authored as a template in Prefabs/Room/CorkBoard.prefab.</summary>
    public class CorkCard : MonoBehaviour
    {
        [SerializeField] private Image portrait;
        [SerializeField] private Image shoulders;
        [SerializeField] private Image pin;
        [SerializeField] private TMP_Text nameText;
        [SerializeField] private TMP_Text trait;
        [SerializeField] private TMP_Text traitDesc;
        [SerializeField] private TMP_Text noNotes;
        [SerializeField] private RectTransform chips;
        [SerializeField] private GameObject chipTemplate;
        [SerializeField] private int maxChips = 6;

        [Header("Style")]
        [SerializeField] private Color knownTraitColor = new Color(0.698f, 0.227f, 0.384f);
        [SerializeField] private Color unknownTraitColor = new Color(0.604f, 0.569f, 0.494f);
        [SerializeField] private Color emptyPinColor = new Color(0.604f, 0.569f, 0.494f);

        public void Set(Neighbour n)
        {
            Color col = ReactionStyle.Hex(n.Data.color);
            portrait.color = col;
            shoulders.color = Color.Lerp(col, Color.black, 0.15f);
            nameText.text = n.Name;

            if (n.TraitKnown)
            {
                trait.text = n.Data.traitLabel.ToUpperInvariant();
                trait.color = knownTraitColor;
                traitDesc.text = Texts.TraitDescription(n.Trait, n.Data.traitLabel);
                traitDesc.gameObject.SetActive(true);
            }
            else
            {
                trait.text = "traço: ?";
                trait.color = unknownTraitColor;
                traitDesc.gameObject.SetActive(false);
            }

            for (int i = chips.childCount - 1; i >= 0; i--)
            {
                var c = chips.GetChild(i).gameObject;
                if (c == chipTemplate) continue;
                c.SetActive(false);
                Destroy(c);
            }
            chipTemplate.SetActive(false);
            int start = Mathf.Max(0, n.Notes.Count - maxChips);
            for (int k = start; k < n.Notes.Count; k++)
            {
                var note = n.Notes[k];
                var chip = Instantiate(chipTemplate, chips, false);
                chip.name = "Chip";
                chip.SetActive(true);
                chip.GetComponent<Image>().color = ReactionStyle.CategoryColor(note.Category);
                chip.GetComponentInChildren<TMP_Text>().text = ReactionStyle.Glyph(note.Kind) + (note.Strong ? "!" : "");
            }
            noNotes.gameObject.SetActive(n.Notes.Count == 0);

            var last = n.Notes.Count > 0 ? n.Notes[n.Notes.Count - 1] : null;
            pin.color = last != null ? ReactionStyle.Color(last.Kind) : emptyPinColor;
        }
    }
}
