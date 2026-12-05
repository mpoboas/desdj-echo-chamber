using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// The "Quem é quem" board in front of the tablet: one flip card per neighbour (up = gets the post), a lamp that
    /// is lit while the neighbour is on the phone, the button that raises or lowers everyone and the send lever.
    /// Only presentation and board state; the controller decides what the clicks do.
    /// </summary>
    public class GuessBoardView : MonoBehaviour
    {
        [System.Serializable]
        public class Slot
        {
            public string key;
            public Transform pivot;
            [Tooltip("Paper and face: hidden while the card is down, so only its yellow back shows.")]
            public GameObject front;
            public Renderer lamp;
            public TMP_Text label;
            [HideInInspector] public bool present;
            [HideInInspector] public bool raised;
            [HideInInspector] public float angle;
        }

        public List<Slot> slots = new List<Slot>();
        public Material lampOn;
        public Material lampOff;
        public Transform leverArm;
        public Transform button;
        public float upAngle = -12f;
        public float downAngle = -88f;
        public float flipSpeed = 420f;
        public float leverRest = -28f;
        public float leverPulled = 34f;
        public float leverSeconds = 0.55f;

        private float leverTime = -1f;
        private float pressTime = -1f;
        private Vector3 buttonHome;

        private void Awake()
        {
            if (button != null) buttonHome = button.localPosition;
            foreach (var s in slots)
            {
                s.angle = downAngle;
                if (s.pivot != null) s.pivot.localRotation = Quaternion.Euler(s.angle, 0f, 0f);
                if (s.front != null) s.front.SetActive(false);
            }
        }

        /// <summary>Shows the card of a neighbour who uses the app today and hides the others.</summary>
        public void SetPresent(int i, bool present)
        {
            var s = slots[i];
            s.present = present;
            if (!present) s.raised = false;
            if (s.pivot != null) s.pivot.gameObject.SetActive(present);
            if (s.label != null) s.label.gameObject.SetActive(present);
            if (!present) SetLamp(i, false);
        }

        public void SetRaised(int i, bool raised)
        {
            if (i >= 0 && i < slots.Count && slots[i].present) slots[i].raised = raised;
        }

        public void Toggle(int i)
        {
            if (i >= 0 && i < slots.Count) SetRaised(i, !slots[i].raised);
        }

        /// <summary>Side button: raises everyone, or lowers everyone when all are already up.</summary>
        public void ToggleAll()
        {
            bool allUp = true;
            foreach (var s in slots) if (s.present && !s.raised) allUp = false;
            for (int i = 0; i < slots.Count; i++) SetRaised(i, !allUp);
            pressTime = 0f;
        }

        public void LowerAll()
        {
            foreach (var s in slots) s.raised = false;
        }

        public void SetLamp(int i, bool on)
        {
            var r = slots[i].lamp;
            var m = on ? lampOn : lampOff;
            if (r != null && r.sharedMaterial != m) r.sharedMaterial = m;
        }

        public void PullLever() => leverTime = 0f;

        private void Update()
        {
            foreach (var s in slots)
            {
                if (s.pivot == null) continue;
                float target = s.raised ? upAngle : downAngle;
                if (Mathf.Approximately(s.angle, target)) continue;
                s.angle = Mathf.MoveTowards(s.angle, target, flipSpeed * Time.deltaTime);
                s.pivot.localRotation = Quaternion.Euler(s.angle, 0f, 0f);
                if (s.front != null) s.front.SetActive(s.angle > (upAngle + downAngle) / 2f);
            }
            if (leverArm != null)
            {
                float a = leverRest;
                if (leverTime >= 0f)
                {
                    leverTime += Time.deltaTime;
                    float k = leverTime / leverSeconds;
                    if (k >= 1f) leverTime = -1f;
                    else a = Mathf.Lerp(leverRest, leverPulled, Mathf.Sin(k * Mathf.PI));
                }
                leverArm.localRotation = Quaternion.Euler(a, 0f, 0f);
            }
            if (button != null && pressTime >= 0f)
            {
                pressTime += Time.deltaTime;
                float k = pressTime / 0.2f;
                if (k >= 1f) { pressTime = -1f; button.localPosition = buttonHome; }
                else button.localPosition = buttonHome + Vector3.down * (Mathf.Sin(k * Mathf.PI) * 0.01f);
            }
        }
    }
}
