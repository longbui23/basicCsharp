using System;
using System.Linq;

class Program
{
    static void Main()
    {
        Console.Write("Enter array elements (space separated): ");
        int[] arr = Console.ReadLine()
            .Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Select(int.Parse)
            .ToArray();

        Console.Write("Enter number of rotations: ");
        int k = int.Parse(Console.ReadLine());

        int n = arr.Length;
        int[] sum = new int[n];

        for (int r = 1; r <= k; r++)
        {
            for (int i = 0; i < n; i++)
            {
                int newIndex = (i + r) % n;
                sum[newIndex] += arr[i];
            }
        }

        Console.WriteLine("Sum array after rotations:");
        Console.WriteLine(string.Join(" ", sum));
    }
}
