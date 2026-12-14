// Student: Dominic Emilio Clemence
// Class: CSE210 Section A3
// Assignment: Final - Foundation 3 - Event Planning - Inheritance

using System;

class Program
{
    static void Main(string[] args)
    {
        Address newYorkLocation = new Address("123 Main Street", "New York", "NY", "USA");
        Lecture twainLecture = new Lecture(
            "Steamboat Piloting and River Navigation",
            "An engaging lecture on steering riverboats, reading shifting currents, and life along the water.",
            "September 15, 2026",
            "1:00 PM - 3:00 PM",
            newYorkLocation,
            "Mark Twain",
            120
        );

        Address londonLocation = new Address("456 Oak Avenue", "London", "Greater London", "United Kingdom");
        Reception christieReception = new Reception(
            "Agatha Christie Apothecary Guild Reception",
            "An evening reception honoring Agatha Christie's career as a hospital pharmacist and apothecary dispenser.",
            "October 22, 2026",
            "6:30 PM - 9:30 PM",
            londonLocation,
            "rsvp@christieapothecary.org"
        );

        Address mexicoCityLocation = new Address("789 Park Boulevard", "Mexico City", "CDMX", "Mexico");
        OutdoorGathering marquezGathering = new OutdoorGathering(
            "Gabriel Garcia Marquez Outdoor Press and Journalism Festival",
            "An open-air gathering celebrating Gabriel Garcia Marquez's years as a newspaper reporter and foreign correspondent.",
            "November 8, 2026",
            "4:00 PM - 7:00 PM",
            mexicoCityLocation,
            "Mild and sunny, 70F with a gentle breeze"
        );

        Console.WriteLine("--- Lecture ---");
        Console.WriteLine("Standard Details:");
        Console.WriteLine(twainLecture.GetStandardMessage());
        Console.WriteLine();
        Console.WriteLine("Full Details:");
        Console.WriteLine(twainLecture.GetFullMessage());
        Console.WriteLine();
        Console.WriteLine("Short Description:");
        Console.WriteLine(twainLecture.GetShortMessage());
        Console.WriteLine();

        Console.WriteLine("--- Reception ---");
        Console.WriteLine("Standard Details:");
        Console.WriteLine(christieReception.GetStandardMessage());
        Console.WriteLine();
        Console.WriteLine("Full Details:");
        Console.WriteLine(christieReception.GetFullMessage());
        Console.WriteLine();
        Console.WriteLine("Short Description:");
        Console.WriteLine(christieReception.GetShortMessage());
        Console.WriteLine();

        Console.WriteLine("--- Outdoor Gathering ---");
        Console.WriteLine("Standard Details:");
        Console.WriteLine(marquezGathering.GetStandardMessage());
        Console.WriteLine();
        Console.WriteLine("Full Details:");
        Console.WriteLine(marquezGathering.GetFullMessage());
        Console.WriteLine();
        Console.WriteLine("Short Description:");
        Console.WriteLine(marquezGathering.GetShortMessage());
    }
}
