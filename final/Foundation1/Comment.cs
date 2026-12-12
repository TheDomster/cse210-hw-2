public class Comment
{
    public string _authorName; // This is an attribute that stores the name of the person who wrote the comment
    public string _message; // This is an attribute that stores the text of the comment

    public void Show() // This is a method that displays the comment's author and message
    {
        Console.WriteLine($"{_authorName}: {_message}"); // This is a behavior that prints the formatted comment to the console
    }
}

