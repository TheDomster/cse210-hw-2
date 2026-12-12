using System;

class Program
{
    static void Main(string[] args) // This is a method that serves as the entry point to create exercise activities and print each summary polymorphically
    {
<<<<<<< HEAD
        List<Activity> fitnessLog = new List<Activity>(); // This is a behavior that creates a polymorphic list to store different Activity objects

        Running runSession = new Running("13 Sep 2026", 30, 6.0); // This is a behavior that creates a Running, Cycling, and Swimming activity instance
        Cycling cycleSession = new Cycling("14 Aug 2026", 30, 30.0);
        Swimming swimSession = new Swimming("05 Feb 2026", 30, 40);

        fitnessLog.Add(runSession); // This is a behavior that adds all three activity objects to the fitnessLog list
        fitnessLog.Add(cycleSession);
        fitnessLog.Add(swimSession);

        foreach (Activity item in fitnessLog) // This is a behavior that loops through every Activity and prints its polymorphic summary
        {
            Console.WriteLine(item.GetSummary());
        }
=======
        Console.WriteLine("Hello Foundation4 World!");
>>>>>>> 5acc926a694bc609696f683e347eb67abf6fde17
    }
}
