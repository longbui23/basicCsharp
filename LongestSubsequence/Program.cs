using System;
using System.Collections.Generic;

class Program
{
    static void Main()
    {
        Console.Write("Enter array elements (space separated): ");
        int[] arr = Array.ConvertAll(Console.ReadLine().Split(), int.Parse);

        Dictionary<int, int> currentSeq = new Dictionary<int, int>();
        int maxCount = 0;
        int maxValue = arr[0];
        int currentCount = 1;

        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] == arr[i - 1])
                currentCount++;
            else
                currentCount = 1;

            if (!currentSeq.ContainsKey(arr[i]))
                currentSeq[arr[i]] = currentCount;
            else
                currentSeq[arr[i]] = currentCount;

            if (currentCount > maxCount)
            {
                maxCount = currentCount;
                maxValue = arr[i];
            }
        }

        for (int i = 0; i < maxCount; i++)
            Console.Write(maxValue + " ");
        Console.WriteLine();
    }
}
