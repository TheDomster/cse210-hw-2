public class Video
{
    public string _videoTitle; // This is an attribute that stores the title of the video
    public string _creator; // This is an attribute that stores the author or creator of the video
    public int _durationSeconds; // This is an attribute that stores the length of the video in seconds
    public List<Comment> _commentList = new List<Comment>(); // This is an attribute that stores the list of comments on the video

    public int CountComments() // This is a method that returns the total number of comments on the video
    {
        return _commentList.Count; // This is a behavior that counts and returns how many comments are in _commentList
    }

    public void ShowSummary() // This is a method that displays the video's details and comment count
    {
        Console.WriteLine($"Video Title: {_videoTitle}\nVideo Author: {_creator}\nVideo Length: {_durationSeconds} seconds\nNumber of Comments: {CountComments()}"); // This is a behavior that prints the video title, author, duration, and number of comments
    }

    public void ShowAllComments() // This is a method that displays every comment associated with the video
    {
        Console.WriteLine(); // This is a behavior that prints a blank line and section header before listing comments
        Console.WriteLine("Comments:");

        foreach (Comment item in _commentList) // This is a behavior that loops through each comment and prints it
        {
            item.Show();
        }
    }
}

