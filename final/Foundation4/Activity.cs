public abstract class Activity
{
    private string _activityDate;
    private int _lengthMinutes;

    public Activity(string activityDate, int lengthMinutes)
    {
        _activityDate = activityDate;
        _lengthMinutes = lengthMinutes;
    }

    public int GetLengthMinutes()
    {
        return _lengthMinutes;
    }

    public abstract double GetDistance();

    public abstract double GetSpeed();

    public abstract double GetPace();

    public abstract string GetName();

    public string GetSummary()
    {
        return $"{_activityDate} {GetName()} ({_lengthMinutes} min): Distance {GetDistance()} km, Speed: {GetSpeed()} kph, Pace: {GetPace()} min per km";
    }
}

