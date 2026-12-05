using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>Digital desk clock with the hour of the working day. Cosmetic.</summary>
    public class DeskClockView : MonoBehaviour
    {
        public TMP_Text digits;

        public void Show(string time)
        {
            if (digits != null && digits.text != time) digits.text = time;
        }
    }
}
