public class Lecture : Event
{
    private string _speakerName;
    private int _maxCapacity;

    public Lecture(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string speakerName, int maxCapacity)
        : base("Lecture", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _speakerName = speakerName;
        _maxCapacity = maxCapacity;
    }

    public string GetFullMessage() 
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nSpeaker: {_speakerName}\nCapacity: {_maxCapacity}"; 
    }
}

