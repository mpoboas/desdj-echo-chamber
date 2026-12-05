using System;
using System.Collections.Generic;

namespace EchoChamber
{
    [Serializable]
    public class FeedContent
    {
        public List<FeedPost> posts = new List<FeedPost>();
        public List<FeedProfile> profiles = new List<FeedProfile>();
        public FeedTutorial tutorial = new FeedTutorial();
        public List<FeedFinal> finals = new List<FeedFinal>();

        public FeedFinal Final(Ending ending)
        {
            string id = ending.ToString().ToLowerInvariant();
            return finals.Find(f => f.id == id);
        }
        public List<FeedCommentPool> commentPools = new List<FeedCommentPool>();
        public FeedDialogue dialogue = new FeedDialogue();
        public List<FeedStoryDay> story = new List<FeedStoryDay>();

        public FeedStoryDay Story(int day)
        {
            foreach (var s in story)
                if (s.day == day) return s;
            return null;
        }

        /// <summary>True for posts that belong to the story and are never drawn at random.</summary>
        public bool IsStoryPost(int id)
        {
            foreach (var s in story)
                if (s.posts.Contains(id)) return true;
            return false;
        }

        public List<string> Pool(string key)
        {
            foreach (var p in commentPools)
                if (p.key == key) return p.lines;
            return null;
        }

        public FeedProfile FindProfile(string name)
        {
            foreach (var p in profiles)
                if (p.name == name || p.name.EndsWith(" " + name)) return p;
            return null;
        }
    }
}
