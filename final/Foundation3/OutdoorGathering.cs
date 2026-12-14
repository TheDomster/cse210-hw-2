public class OutdoorGathering : Event
{
    private string _weatherStatement;

    public OutdoorGathering(string eventTitle, string eventDescription, string eventDate, string eventTime, Address location, string weatherStatement) // This is a constructor that passes shared details to Event and sets the weather statement
        : base("Outdoor Gathering", eventTitle, eventDescription, eventDate, eventTime, location)
    {
        _weatherStatement = weatherStatement;
    }

    public string GetFullMessage()
    {
        return $"{GetStandardMessage()}\nEvent Type: {GetTypeName()}\nWeather Forecast: {_weatherStatement}";
    }
}

