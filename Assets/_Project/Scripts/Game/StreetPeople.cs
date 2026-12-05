using System;
using System.Collections.Generic;
using UnityEngine;

namespace EchoChamber
{
    /// <summary>
    /// The coloured circle under each neighbour the player knows from the app. Everyone else in the street
    /// is an unnamed extra.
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
    }
}
