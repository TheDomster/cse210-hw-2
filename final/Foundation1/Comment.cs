public class Comment
{
    public string _authorName;
    public string _message;

    public void Show()
    {
        Console.WriteLine($"{_authorName}: {_message}");
    }
}

