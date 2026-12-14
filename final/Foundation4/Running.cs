public class Running : Activity
{
    private double _kilometers;

    public Running(string activityDate, int lengthMinutes, double kilometers) : base(activityDate, lengthMinutes)
    {
        _kilometers = kilometers;
    }

    public override double GetDistance()
    {
        return _kilometers;
    }

    public override double GetSpeed()
    {
        return (_kilometers / GetLengthMinutes()) * 60;
    }

    public override double GetPace()
    {
        return GetLengthMinutes() / _kilometers;
    }

    public override string GetName()
    {
        return "Running";
    }
}

