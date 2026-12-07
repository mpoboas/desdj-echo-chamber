using System;
using System.Collections.Generic;

namespace EchoChamber
{
    /// <summary>The story of one day: the posts that always come out, in this order, and the newspaper piece.</summary>
    [Serializable]
    public class FeedStoryDay
    {
        public int day;
        public List<int> posts = new List<int>();
        public string headline;
        public string article;
    }
}
