// Student: Dominic Emilio Clemence
// Class: CSE210 Section A3
// Assignment: Final - Foundation 4 - Exercise Tracking - Polymorphism

using System;

class Program
{
    static void Main(string[] args)
    {
        List<Activity> fitnessLog = new List<Activity>();

        Running runSession = new Running("01 Apr 2026", 30, 6.0);
        Cycling cycleSession = new Cycling("01 Jul 2026", 30, 30.0);
        Swimming swimSession = new Swimming("01 Oct 2026", 30, 40);

        fitnessLog.Add(runSession);
        fitnessLog.Add(cycleSession);
        fitnessLog.Add(swimSession);

        foreach (Activity item in fitnessLog)
        {
            Console.WriteLine(item.GetSummary());
        }
    }
}
