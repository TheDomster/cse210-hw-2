public class Cycling : Activity
{
    private double _kph; // This is an attribute that stores the cycling speed in kilometers per hour

    public Cycling(string activityDate, int lengthMinutes, double kph) : base(activityDate, lengthMinutes) // This is a constructor that passes date and length to Activity and sets the cycling speed
    {
        _kph = kph; // This is a behavior that assigns the kph speed attribute
    }

    public override double GetDistance() // This is a method that calculates the cycling distance in kilometers
    {
        return (_kph * GetLengthMinutes()) / 60; // This is a behavior that multiplies speed by duration in hours to compute distance
    }

    public override double GetSpeed() // This is a method that returns the cycling speed in kilometers per hour
    {
        return _kph; // This is a behavior that retrieves and returns _kph
    }

    public override double GetPace() // This is a method that calculates the cycling pace in minutes per kilometer
    {
        return 60 / _kph; // This is a behavior that divides 60 minutes by the kph speed to compute pace
    }

    public override string GetName() // This is a method that returns the display name of this activity type
    {
        return "Cycling"; // This is a behavior that returns the string "Cycling"
    }
}

