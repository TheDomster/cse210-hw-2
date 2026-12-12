public class Event
{
    private string _type; // This is an attribute that stores the type of event (Lecture, Reception, or Outdoor Gathering)
    private string _eventTitle; // This is an attribute that stores the title of the event
    private string _eventDescription; // This is an attribute that stores a description of the event
    private string _eventDate; // This is an attribute that stores the date of the event
    private string _eventTime; // This is an attribute that stores the time of the event
    private Address _location; // This is an attribute that stores the Address object where the event takes place

    public Event(string type, string eventTitle, string eventDescription, string eventDate, string eventTime, Address location) // This is a constructor that initializes the shared base attributes for an event
    {
        _type = type; // This is a behavior that assigns all shared event details from the constructor parameters
        _eventTitle = eventTitle;
        _eventDescription = eventDescription;
        _eventDate = eventDate;
        _eventTime = eventTime;
        _location = location;
    }

    public string GetTypeName() // This is a method that returns the event's type name
    {
        return _type; // This is a behavior that retrieves and returns _type for use by derived classes
    }

    public string GetStandardMessage() // This is a method that returns the standard marketing message containing common event details
    {
        return $"Title: {_eventTitle}\nDescription: {_eventDescription}\nDate: {_eventDate}\nTime: {_eventTime}\nAddress:\n{_location.GetFullAddress()}"; // This is a behavior that formats and returns the title, description, date, time, and full address
    }

    public string GetShortMessage() // This is a method that returns the short marketing summary of the event
    {
        return $"Event Type: {_type}\nTitle: {_eventTitle}\nDate: {_eventDate}"; // This is a behavior that formats and returns the event type, title, and date
    }
}

