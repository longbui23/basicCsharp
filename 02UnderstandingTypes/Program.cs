using System;

class Program
{
    static void Main()
    {
        string centuryInput;
        int century;

        while (true)
        {
            Console.WriteLine("Input Centuries: ");
            centuryInput = Console.ReadLine();

            if (!string.IsNullOrEmpty(centuryInput) && int.TryParse(centuryInput, out century))
            {
                break;
            }

            Console.WriteLine("Invalid input!");
        }

        long years = century * 100L;
        long days = (long)(years * 365);
        long hours = days * 24;
        long minutes = hours * 60;
        long seconds = minutes * 60;
        long milliseconds = seconds * 1000;
        long microseconds = milliseconds * 1000;
        long nanoseconds = microseconds * 1000;

        Console.WriteLine($"{century} centuries = {years} years = {days} days = {hours} hours = {minutes} minutes = {seconds} seconds = {milliseconds} milliseconds = {microseconds} microseconds = {nanoseconds} nanoseconds");
    }
}


/* -------------------------------------- PRINT DATA TYPES -------------------------------------------------------------
class Program
{
    static void Main()
    {
        Type[] types = {
            typeof(sbyte), typeof(byte), typeof(short), typeof(ushort),
            typeof(int), typeof(uint), typeof(long), typeof(ulong),
            typeof(float), typeof(double), typeof(decimal)
        };

        foreach (var t in types)
        {
            Console.WriteLine($"{t.Name}:");
            Console.WriteLine($"+ bytes: {Marshal.SizeOf(t)}");

            var minProp = t.GetField("MinValue");
            var maxProp = t.GetField("MaxValue");

            // Print MinValue and MaxValue directly
            Console.WriteLine($"+ min_value: {minProp}");
            Console.WriteLine($"+ max_value: {maxProp}");
            Console.WriteLine();
        }
    }
}
*/