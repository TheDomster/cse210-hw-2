public class Event
{
    private string _type;
    private string _eventTitle;
    private string _eventDescription;
    private string _eventDate;
    private string _eventTime;
    private Address _location;

    public Event(string type, string eventTitle, string eventDescription, string eventDate, string eventTime, Address location)
    {
        _type = type;
        _eventTitle = eventTitle;
        _eventDescription = eventDescription;
        _eventDate = eventDate;
        _eventTime = eventTime;
        _location = location;
    }

    public string GetTypeName()
    {
        return _type;
    }

    public string GetStandardMessage()
    {
        return $"Title: {_eventTitle}\nDescription: {_eventDescription}\nDate: {_eventDate}\nTime: {_eventTime}\nAddress:\n{_location.GetFullAddress()}"; // This is a behavior that formats and returns the title, description, date, time, and full address
    }

    public string GetShortMessage()
    {
        return $"Event Type: {_type}\nTitle: {_eventTitle}\nDate: {_eventDate}";
    }
}

