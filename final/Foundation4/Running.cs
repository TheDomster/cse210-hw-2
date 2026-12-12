public class Running : Activity
{
    private double _kilometers; // This is an attribute that stores the distance run in kilometers

    public Running(string activityDate, int lengthMinutes, double kilometers) : base(activityDate, lengthMinutes) // This is a constructor that passes date and length to Activity and sets the distance run
    {
        _kilometers = kilometers; // This is a behavior that assigns the kilometers attribute
    }

    public override double GetDistance() // This is a method that returns the running distance in kilometers
    {
        return _kilometers; // This is a behavior that retrieves and returns _kilometers
    }

    public override double GetSpeed() // This is a method that calculates the running speed in kilometers per hour
    {
        return (_kilometers / GetLengthMinutes()) * 60; // This is a behavior that divides distance by minutes and multiplies by 60 to compute kph
    }

    public override double GetPace() // This is a method that calculates the running pace in minutes per kilometer
    {
        return GetLengthMinutes() / _kilometers; // This is a behavior that divides duration in minutes by kilometers run
    }

    public override string GetName() // This is a method that returns the display name of this activity type
    {
        return "Running"; // This is a behavior that returns the string "Running"
    }
}

