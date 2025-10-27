using System;

class Program
{
    public static void Main()
    {
        int hour = DateTime.Now.Hour;

        string greeting = hour switch
        {
            >= 5 and < 12 => "Good Morning",
            >= 12 and < 17 => "Good Afternoon",
            >= 17 and < 21 => "Good Evening",
            _ => "Good Night"  
        };

        Console.WriteLine(greeting);
    }
}
