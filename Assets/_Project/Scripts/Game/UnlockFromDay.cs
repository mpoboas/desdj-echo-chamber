using UnityEngine;

namespace EchoChamber
{
    /// <summary>Keeps its children hidden until the career reaches <see cref="day"/> (e.g. the cork board on day 3).</summary>
    public class UnlockFromDay : MonoBehaviour
    {
        [Min(1)] public int day = 3;

        private bool shown = true;

        private void Start()
        {
            SetShown(false);
        }

        private void Update()
        {
            var game = FeedGameController.Instance;
            bool on = game != null && game.Career != null && game.Career.Day >= day;
            if (on != shown) SetShown(on);
        }

        private void SetShown(bool on)
        {
            shown = on;
            foreach (Transform c in transform) c.gameObject.SetActive(on);
        }
    }
}
