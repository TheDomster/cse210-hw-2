public class Swimming : Activity
{
    private int _numLaps; // This is an attribute that stores the number of 50-meter swimming laps completed

    public Swimming(string activityDate, int lengthMinutes, int numLaps) : base(activityDate, lengthMinutes) // This is a constructor that passes date and length to Activity and sets the lap count
    {
        _numLaps = numLaps; // This is a behavior that assigns the number of laps attribute
    }

    public override double GetDistance() // This is a method that calculates the total swimming distance in kilometers
    {
        return _numLaps * 50.0 / 1000.0; // This is a behavior that converts the number of 50-meter laps into kilometers
    }

    public override double GetSpeed() // This is a method that calculates the swimming speed in kilometers per hour
    {
        return (GetDistance() / GetLengthMinutes()) * 60; // This is a behavior that divides swimming distance by duration in minutes and multiplies by 60
    }

    public override double GetPace() // This is a method that calculates the swimming pace in minutes per kilometer
    {
        return GetLengthMinutes() / GetDistance(); // This is a behavior that divides duration in minutes by the total swimming distance
    }

    public override string GetName() // This is a method that returns the display name of this activity type
    {
        return "Swimming"; // This is a behavior that returns the string "Swimming"
    }
}

