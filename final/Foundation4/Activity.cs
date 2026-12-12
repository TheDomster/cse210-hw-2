public abstract class Activity
{
    private string _activityDate; // This is an attribute that stores the date the exercise activity took place
    private int _lengthMinutes; // This is an attribute that stores the duration of the exercise activity in minutes

    public Activity(string activityDate, int lengthMinutes) // This is a constructor that initializes the shared date and duration attributes
    {
        _activityDate = activityDate; // This is a behavior that assigns the activity date and length in minutes
        _lengthMinutes = lengthMinutes;
    }

    public int GetLengthMinutes() // This is a method that returns the activity duration in minutes
    {
        return _lengthMinutes; // This is a behavior that retrieves and returns _lengthMinutes for derived classes to use in calculations
    }

    public abstract double GetDistance(); // This is a method that requires derived classes to calculate and return the activity distance in kilometers

    public abstract double GetSpeed(); // This is a method that requires derived classes to calculate and return the activity speed in kph

    public abstract double GetPace(); // This is a method that requires derived classes to calculate and return the activity pace in minutes per kilometer

    public abstract string GetName(); // This is a method that requires derived classes to return the name of the activity type

    public string GetSummary() // This is a method that produces a formatted summary string using polymorphic calculations
    {
        return $"{_activityDate} {GetName()} ({_lengthMinutes} min): Distance {GetDistance()} km, Speed: {GetSpeed()} kph, Pace: {GetPace()} min per km"; // This is a behavior that combines the date, activity name, duration, distance, speed, and pace into one summary line
    }
}

