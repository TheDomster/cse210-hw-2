public class Swimming : Activity
{
    private int _numLaps;

    public Swimming(string activityDate, int lengthMinutes, int numLaps) : base(activityDate, lengthMinutes)
    {
        _numLaps = numLaps;
    }

    public override double GetDistance()
    {
        return _numLaps * 50.0 / 1000.0;
    }

    public override double GetSpeed()
    {
        return (GetDistance() / GetLengthMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / GetDistance();
    }

    public override string GetName()
    {
        return "Swimming";
    }
}

