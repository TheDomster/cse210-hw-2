public class Reception : Event
{
    private string _rsvpContact; // This is an attribute that stores the RSVP email address for the reception

    public Reception(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string rsvpContact) // This is a constructor that passes shared details to Event and sets the RSVP contact email
        : base("Reception", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _rsvpContact = rsvpContact; // This is a behavior that assigns the RSVP contact attribute
    }

    public string GetFullMessage() // This is a method that returns the full details message for a Reception event
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nRSVP Email: {_rsvpContact}"; // This is a behavior that combines the standard event details with the event type and RSVP email
    }
}

