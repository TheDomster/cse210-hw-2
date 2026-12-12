public class Lecture : Event
{
    private string _speakerName; // This is an attribute that stores the name of the lecture's speaker
    private int _maxCapacity; // This is an attribute that stores the maximum seating capacity of the lecture

    public Lecture(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string speakerName, int maxCapacity) // This is a constructor that passes shared details to Event and initializes lecture-specific fields
        : base("Lecture", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _speakerName = speakerName; // This is a behavior that assigns the speaker name and maximum capacity attributes
        _maxCapacity = maxCapacity;
    }

    public string GetFullMessage() // This is a method that returns the full details message for a Lecture event
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nSpeaker: {_speakerName}\nCapacity: {_maxCapacity}"; // This is a behavior that combines the standard event details with the event type, speaker, and capacity
    }
}

