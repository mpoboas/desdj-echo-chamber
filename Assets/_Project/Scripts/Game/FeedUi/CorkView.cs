using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

namespace EchoChamber
{
    /// <summary>
    /// Paper cards pinned on the cork board: what each neighbour likes from the start and, once the blinds are open,
    /// what they fear and what winds them up.
    /// </summary>
    public class CorkView
    {
        private VisualElement cards;
        public Func<string, Texture2D> FaceFor;

        public void Build(VisualElement parent, Texture2D cork)
        {
            var root = new VisualElement();
            root.AddToClassList("cork-root");
            if (cork != null) root.style.backgroundImage = new StyleBackground(cork);
            parent.Add(root);
            var title = new Label("O QUE SEI DO BAIRRO");
            title.AddToClassList("cork-title");
            root.Add(title);
            cards = new VisualElement();
            cards.AddToClassList("cork-cards");
            root.Add(cards);
        }

        public void Render(IReadOnlyList<FeedProfile> people, bool feelings)
        {
            cards.Clear();
            for (int i = 0; i < people.Count; i++)
            {
                var p = people[i];
                var card = Add(cards, "cork-card");
                card.style.rotate = new Rotate(((i * 37) % 5 - 2) * 0.8f);
                Add(card, "cork-pin");

                var head = Add(card, "cork-head");
                var face = Add(head, "cork-face");
                var tex = FaceFor != null ? FaceFor(p.key) : null;
                if (tex != null) face.style.backgroundImage = new StyleBackground(tex);
                head.Add(Text(p.name, "cork-name"));

                Field(card, "GOSTA DE", Interests(p), "cork-value");
                if (!feelings) continue;
                Field(card, "MEDO", p.fear, "cork-value--feel");
                Field(card, "IRRITA-SE COM", p.trigger, "cork-value--feel");
            }
        }

        private static string Interests(FeedProfile p)
        {
            var names = new List<string>();
            foreach (var i in p.interests) names.Add(FeedLabels.Theme(i));
            return string.Join(", ", names);
        }

        private static void Field(VisualElement card, string label, string value, string cls)
        {
            card.Add(Text(label, "cork-label"));
            var v = Text(value ?? "", "cork-value");
            v.AddToClassList(cls);
            card.Add(v);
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
    }
}
