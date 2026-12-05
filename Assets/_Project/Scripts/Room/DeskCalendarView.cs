using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>Desk calendar with the current day of the first working week. Cosmetic.</summary>
    public class DeskCalendarView : MonoBehaviour
    {
        public TMP_Text weekday;
        public TMP_Text number;
        public string[] weekdays = { "SEGUNDA", "TERÇA", "QUARTA", "QUINTA", "SEXTA" };

        public void Show(int day)
        {
            if (number != null) number.text = day.ToString();
            if (weekday != null && weekdays.Length > 0) weekday.text = weekdays[Mathf.Clamp(day - 1, 0, weekdays.Length - 1)];
        }
    }
}
