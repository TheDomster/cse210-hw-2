public class OutdoorGathering : Event
{
    private string _weatherStatement; // This is an attribute that stores the expected weather forecast for the outdoor gathering

    public OutdoorGathering(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string weatherStatement) // This is a constructor that passes shared details to Event and sets the weather statement
        : base("Outdoor Gathering", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _weatherStatement = weatherStatement; // This is a behavior that assigns the weather forecast attribute
    }

    public string GetFullMessage() // This is a method that returns the full details message for an Outdoor Gathering event
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nWeather Forecast: {_weatherStatement}"; // This is a behavior that combines the standard event details with the event type and weather forecast
    }
}

