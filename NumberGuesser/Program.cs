using System;

class Program
{
    public static void Main()
    {
        int correctNumber = new Random().Next(3) + 1;
        int guessedNumber;

        while (true)
        {
            Console.Write("Guess the Number: ");
            guessedNumber = int.Parse(Console.ReadLine());

            if (guessedNumber == correctNumber)
            {
                Console.WriteLine("That's True");
                break;
            }
            else if (guessedNumber < correctNumber)
            {
                Console.WriteLine("Higher!");
            }
            else
            {
                Console.WriteLine("Lower!");
            }
        }
    }
}
