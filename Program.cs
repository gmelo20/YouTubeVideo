using System;
using System.Collections.Generic;

namespace YouTubeVideos
{
    class Program
    {
        static void Main(string[] args)
        {
            // Create a list to hold all videos
            List<Video> videos = new List<Video>();

            // Create video 1
            Video video1 = new Video("C# Basics", "John Doe", 600);
            video1.Comments.Add(new Comment("Alice", "Great tutorial!"));
            video1.Comments.Add(new Comment("Bob", "Very helpful, thanks."));
            video1.Comments.Add(new Comment("Charlie", "I learned a lot."));
            videos.Add(video1);

            // Create video 2
            Video video2 = new Video("Object Oriented Programming", "Jane Smith", 1200);
            video2.Comments.Add(new Comment("David", "Clear explanation."));
            video2.Comments.Add(new Comment("Eve", "This made OOP click for me."));
            video2.Comments.Add(new Comment("Frank", "Awesome content!"));
            video2.Comments.Add(new Comment("Grace", "Please make more videos."));
            videos.Add(video2);

            // Create video 3
            Video video3 = new Video("Advanced C#", "Emily Johnson", 1800);
            video3.Comments.Add(new Comment("Henry", "Challenging but worth it."));
            video3.Comments.Add(new Comment("Ivy", "I need to watch this again."));
            video3.Comments.Add(new Comment("Jack", "Excellent deep dive."));
            videos.Add(video3);

            // Create video 4 (optional)
            Video video4 = new Video("Design Patterns", "Michael Brown", 2400);
            video4.Comments.Add(new Comment("Karen", "Finally understand patterns."));
            video4.Comments.Add(new Comment("Leo", "Very practical examples."));
            video4.Comments.Add(new Comment("Mia", "This will help my projects."));
            videos.Add(video4);

            // Display each video and its comments
            foreach (Video video in videos)
            {
                Console.WriteLine($"Title: {video.Title}");
                Console.WriteLine($"Author: {video.Author}");
                Console.WriteLine($"Duration: {video.DurationSeconds} seconds");
                Console.WriteLine($"Number of comments: {video.GetCommentCount()}");
                Console.WriteLine("Comments:");
                foreach (Comment comment in video.Comments)
                {
                    Console.WriteLine($"  {comment.CommenterName}: {comment.Text}");
                }
                Console.WriteLine(); // blank line between videos
            }
        }
    }
}