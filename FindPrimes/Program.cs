using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter start number: ");
        int startNum = int.Parse(Console.ReadLine());

        Console.Write("Enter end number: ");
        int endNum = int.Parse(Console.ReadLine());

        List<int> primes = new List<int>();

        for (int i = startNum; i <= endNum; i++)
        {
            if (i < 2) continue;
            bool isPrime = true;

            for (int j = 2; j * j <= i; j++)
            {
                if (i % j == 0)
                {
                    isPrime = false;
                    break;
                }
            }

            if (isPrime)
                primes.Add(i);
        }

        Console.WriteLine("Prime numbers in range:");
        Console.WriteLine(string.Join(", ", primes));
    }
}
