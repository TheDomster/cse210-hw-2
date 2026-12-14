public class Cycling : Activity
{
    private double _kph;

    public Cycling(string activityDate, int lengthMinutes, double kph) : base(activityDate, lengthMinutes)
    {
        _kph = kph;
    }

    public override double GetDistance()
    {
        return (_kph * GetLengthMinutes()) / 60;
    }

    public override double GetSpeed()
    {
        return _kph;
    }

    public override double GetPace()
    {
        return 60 / _kph;
    }

    public override string GetName()
    {
        return "Cycling";
    }
}

