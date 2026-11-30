using UnityEngine;
using UnityEngine.UI;

namespace EchoChamber
{
    /// <summary>
    /// Minimal helpers for UI that is genuinely data-driven geometry (the final report chart).
    /// Everything else is authored in prefabs under Assets/_Project/Prefabs.
    /// </summary>
    public static class UiFactory
    {
        public static RectTransform Rect(string name, Transform parent)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            return go.GetComponent<RectTransform>();
        }

        public static Image Image(Transform parent, Color color, string name = "Image", Sprite sprite = null)
        {
            var r = Rect(name, parent);
            var img = r.gameObject.AddComponent<Image>();
            img.color = color;
            img.sprite = sprite;
            img.raycastTarget = false;
            return img;
        }
    }
}
