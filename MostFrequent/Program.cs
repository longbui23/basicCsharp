using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter numbers (space separated): ");
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        Dictionary<int, int> freq = new Dictionary<int, int>();
        int maxFreq = 0;
        int mostFrequent = arr[0];

        foreach (int num in arr)
        {
            if (!freq.ContainsKey(num))
                freq[num] = 1;
            else
                freq[num]++;

            if (freq[num] > maxFreq)
            {
                maxFreq = freq[num];
                mostFrequent = num;
            }
        }

        Console.WriteLine($"The number {mostFrequent} is the most frequent (occurs {maxFreq} times)");
    }
}
