using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// The coloured circle under each neighbour the player knows from the app, and their name under the mouse.
    /// Everyone else in the street is an unnamed extra.
    /// </summary>
    public class StreetPeople : MonoBehaviour
    {
        [Serializable]
        public class Known
        {
            public string key;
            public GameObject ring;
        }

        public List<Known> known = new List<Known>();

        /// <summary>Shows the circles of the neighbours who are in the app on this day.</summary>
        public void Show(ICollection<string> keys)
        {
            foreach (var k in known)
                if (k.ring != null) k.ring.SetActive(keys.Contains(k.key));
        }

        /// <summary>Name of the app neighbour under a screen point, or null.</summary>
        public string NameAt(Camera cam, Vector2 screenPos)
        {
            string name = null;
            float nearest = float.MaxValue;
            foreach (var k in known)
            {
                // not in the app yet, or inside a building: nothing to point at
                if (k.ring == null || !k.ring.activeInHierarchy) continue;
                if (!ScreenArea(cam, k.ring.transform.parent, out var area) || !area.Contains(screenPos)) continue;
                // people close together overlap: the one whose middle is closest to the mouse wins
                var off = screenPos - area.center;
                float distance = new Vector2(off.x / area.width, off.y / area.height).sqrMagnitude;
                if (distance >= nearest) continue;
                nearest = distance;
                name = k.key;
            }
            return name;
        }

        /// <summary>Screen rectangle around the body and its circle (they have no collider to pick).</summary>
        private static bool ScreenArea(Camera cam, Transform body, out Rect area)
        {
            area = Rect.zero;
            var renderers = body.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return false;
            var b = renderers[0].bounds;
            foreach (var r in renderers) b.Encapsulate(r.bounds);
            var min = new Vector2(float.MaxValue, float.MaxValue);
            var max = new Vector2(float.MinValue, float.MinValue);
            for (int i = 0; i < 8; i++)
            {
                var corner = b.center + Vector3.Scale(b.extents,
                    new Vector3((i & 1) == 0 ? -1f : 1f, (i & 2) == 0 ? -1f : 1f, (i & 4) == 0 ? -1f : 1f));
                var p = cam.WorldToScreenPoint(corner);
                if (p.z <= 0f) return false;
                min = Vector2.Min(min, p);
                max = Vector2.Max(max, p);
            }
            area = Rect.MinMaxRect(min.x, min.y, max.x, max.y);
            return true;
        }
    }
}
