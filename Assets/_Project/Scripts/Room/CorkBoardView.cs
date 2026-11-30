using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// The cork board (Prefabs/Room/CorkBoard.prefab): 14 neighbour cards that fill up with what the player has noted.
    /// Starts empty ("traço: ?", "sem observações"), shows discovered traits, reaction chips and red strings for relations.
    /// Layout and style live in the prefab; this only places card and string templates.
    /// </summary>
    public class CorkBoardView : MonoBehaviour
    {
        [SerializeField] private RectTransform cards;
        [SerializeField] private RectTransform strings;
        [SerializeField] private CorkCard cardTemplate;
        [SerializeField] private Image stringTemplate;
        [SerializeField] private TMP_Text percent;

        [Header("Grid (canvas units, top-left origin)")]
        [SerializeField] private Vector2 origin = new Vector2(40f, 72f);
        [SerializeField] private Vector2 spacing = new Vector2(210f, 228f);
        [SerializeField] private Vector2 cardSize = new Vector2(200f, 200f);
        [SerializeField] private int columns = 5;
        [SerializeField] private float stringWidth = 4f;
        [SerializeField] private float tiltDegrees = 2f;

        private readonly List<CorkCard> spawned = new List<CorkCard>();
        private int lastVersion = -1;
        private float timer;

        private void OnEnable()
        {
            GameManager.SimulationCreated += ResetBoard;
        }

        private void OnDisable()
        {
            GameManager.SimulationCreated -= ResetBoard;
        }

        private void Awake()
        {
            cardTemplate.gameObject.SetActive(false);
            stringTemplate.gameObject.SetActive(false);
        }

        private void ResetBoard()
        {
            lastVersion = -1;
        }

        private Vector2 CardPos(int i)
        {
            return new Vector2(origin.x + (i % columns) * spacing.x, origin.y + (i / columns) * spacing.y);
        }

        private void Update()
        {
            timer -= Time.deltaTime;
            if (timer > 0f) return;
            timer = 0.4f;
            var gm = GameManager.Instance;
            if (gm == null || gm.Sim == null) return;
            if (gm.Sim.Discovery.Version == lastVersion) return;
            lastVersion = gm.Sim.Discovery.Version;
            Rebuild(gm.Sim);
        }

        private void Rebuild(GameSimulation sim)
        {
            percent.text = Mathf.RoundToInt(sim.Understanding * 100f) + "% percebido";
            var ns = sim.Neighbours;

            // red strings between related neighbours (under the cards)
            for (int i = strings.childCount - 1; i >= 0; i--)
            {
                var c = strings.GetChild(i).gameObject;
                if (c == stringTemplate.gameObject) continue;
                c.SetActive(false);
                Destroy(c);
            }
            foreach (string key in sim.Discovery.RelationKeys)
            {
                var parts = key.Split('-');
                int a = int.Parse(parts[0]), b = int.Parse(parts[1]);
                Vector2 pa = CardPos(a) + new Vector2(cardSize.x / 2f, 10f);
                Vector2 pb = CardPos(b) + new Vector2(cardSize.x / 2f, 10f);
                var line = Instantiate(stringTemplate, strings, false);
                line.name = "String";
                line.gameObject.SetActive(true);
                var r = line.rectTransform;
                r.anchorMin = r.anchorMax = new Vector2(0f, 1f);
                r.pivot = new Vector2(0.5f, 0.5f);
                Vector2 d = pb - pa;
                r.anchoredPosition = new Vector2((pa.x + pb.x) / 2f, -(pa.y + pb.y) / 2f);
                r.sizeDelta = new Vector2(d.magnitude, stringWidth);
                r.localRotation = Quaternion.Euler(0f, 0f, -Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg);
            }

            // cards are spawned once and refreshed in place
            while (spawned.Count < ns.Count)
            {
                int i = spawned.Count;
                var card = Instantiate(cardTemplate, cards, false);
                card.gameObject.SetActive(true);
                var r = (RectTransform)card.transform;
                Vector2 p = CardPos(i);
                r.anchorMin = r.anchorMax = new Vector2(0f, 1f);
                r.pivot = new Vector2(0.5f, 0.5f);
                r.sizeDelta = cardSize;
                r.anchoredPosition = new Vector2(p.x + cardSize.x / 2f, -(p.y + cardSize.y / 2f));
                r.localRotation = Quaternion.Euler(0f, 0f, -((i * 37) % 7 - 3) / 3f * tiltDegrees);
                spawned.Add(card);
            }
            for (int i = 0; i < spawned.Count; i++)
            {
                bool used = i < ns.Count;
                spawned[i].gameObject.SetActive(used);
                if (!used) continue;
                spawned[i].name = "Card_" + ns[i].Name;
                spawned[i].Set(ns[i]);
            }
        }
    }
}
