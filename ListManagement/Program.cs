using System;
using System.Collections.Generic;

class Program
{
    public static void Main()
    {
        List<string> items = new List<string>();

        while (true)
        {
            Console.WriteLine("Enter command (+ item, - item, or -- to clear):");
            string? input = Console.ReadLine();

            if (string.IsNullOrEmpty(input))
                continue;

            if (input.StartsWith("--"))
            {
                items.Clear();
                Console.WriteLine("List Cleared!");
            }
            else if (input.StartsWith('+'))
            {
                string itemToAdd = input.Substring(1).Trim();
                items.Add(itemToAdd);
                Console.WriteLine($"Added: {itemToAdd}");
            }
            else if (input.StartsWith('-'))
            {
                string itemToRemove = input.Substring(1).Trim();
                if (items.Remove(itemToRemove))
                    Console.WriteLine($"Removed: {itemToRemove}");
                else
                    Console.WriteLine($"{itemToRemove} not found in the list.");
            }
            else
            {
                Console.WriteLine("Invalid Command!");
            }

            Console.WriteLine("Current List:");
            if (items.Count == 0)
                Console.WriteLine("(empty)");
            else
                foreach (var item in items)
                    Console.WriteLine(item);

            Console.WriteLine();
        }
    }
}