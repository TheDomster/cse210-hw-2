public class Reception : Event
{
    private string _rsvpContact;

    public Reception(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string rsvpContact)
        : base("Reception", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _rsvpContact = rsvpContact;
    }

    public string GetFullMessage()
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nRSVP Email: {_rsvpContact}";
    }
}

