using System.Collections.Generic;

namespace YouTubeVideos
{
    public class Video
    {
        public string Title { get; set; }
        public string Author { get; set; }
        public int DurationSeconds { get; set; }
        public List<Comment> Comments { get; set; }

        public Video(string title, string author, int durationSeconds)
        {
            Title = title;
            Author = author;
            DurationSeconds = durationSeconds;
            Comments = new List<Comment>();
        }

        public int GetCommentCount()
        {
            return Comments.Count;
        }
    }
}