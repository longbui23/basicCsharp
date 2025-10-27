using System;

class Program
{
    public static void Main()
    {
        Console.Write("Enter your birth date (yyyy-mm-dd): ");
        DateTime birthDate = DateTime.Parse(Console.ReadLine());

        // Calculate age in days
        DateTime today = DateTime.Today;
        int daysOld = (today - birthDate).Days;
        Console.WriteLine($"You are {daysOld} days old.");

        // Calculate days until next 10,000-day anniversary
        int daysToNextAnniversary = 10000 - (daysOld % 10000);
        DateTime nextAnniversary = today.AddDays(daysToNextAnniversary);
        Console.WriteLine($"Your next 10,000-day anniversary is on {nextAnniversary:yyyy-MM-dd}.");
    }
}
