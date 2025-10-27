using System;
using System.Collections.Generic;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter a sentence:");
        string input = Console.ReadLine();

        char[] separators = { '.', ',', ':', ';', '=', '(', ')', '&', '[', ']', '"', '\'', '\\', '/', '!', '?', ' ' };

        // Step 1: Extract words
        List<string> words = new List<string>();
        StringBuilder currentWord = new StringBuilder();

        foreach (char c in input)
        {
            if (Array.Exists(separators, sep => sep == c))
            {
                if (currentWord.Length > 0)
                {
                    words.Add(currentWord.ToString());
                    currentWord.Clear();
                }
            }
            else
            {
                currentWord.Append(c);
            }
        }
        if (currentWord.Length > 0)
        {
            words.Add(currentWord.ToString());
        }

        words.Reverse();

        StringBuilder result = new StringBuilder();
        int wordIndex = 0;
        currentWord.Clear();

        for (int i = 0; i < input.Length; i++)
        {
            if (Array.Exists(separators, sep => sep == input[i]))
            {
                result.Append(input[i]); 
            }
            else
            {
                string word = words[wordIndex++];
                if (word.Length > 0)
                {
                    string transformed = char.ToUpper(word[0]) + (word.Length > 1 ? word.Substring(1) : "");
                    result.Append(transformed);
                }
                while (i + 1 < input.Length && !Array.Exists(separators, sep => sep == input[i + 1]))
                {
                    i++;
                }
            }
        }

        Console.WriteLine("\nTransformed sentence:");
        Console.WriteLine(result.ToString());
    }
}
