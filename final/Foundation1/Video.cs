public class Video
{
    public string _videoTitle;
    public string _creator;
    public int _durationSeconds;
    public List<Comment> _commentList = new List<Comment>();

    public int CountComments()
    {
        return _commentList.Count;
    }

    public void ShowSummary()
    {
        Console.WriteLine($"Video Title: {_videoTitle}\nVideo Author: {_creator}\nVideo Length: {_durationSeconds} seconds\nNumber of Comments: {CountComments()}"); // This is a behavior that prints the video title, author, duration, and number of comments
    }

    public void ShowAllComments()
    {
        Console.WriteLine();
        Console.WriteLine("Comments:");

        foreach (Comment item in _commentList)
        {
            item.Show();
        }
    }
}

