using System;
using System.Text;

class Program
{
    static void Main()
    {
        Console.WriteLine("Enter text:");
        string input = Console.ReadLine();

        // Define separators (punctuation and spaces)
        char[] separators = { '.', ',', ':', ';', '=', '(', ')', '&', '[', ']', '"', '\'', '\\', '/', '!', '?', ' ' };

        List<string> words = new List<string>();
        StringBuilder currentWord = new StringBuilder();

        //Extract words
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

        // Find palindromes
        HashSet<string> palindromes = new HashSet<string>();
        foreach (string word in words)
        {
            string lowerWord = word.ToLower();
            if (IsPalindrome(lowerWord))
            {
                palindromes.Add(word); 
            }
        }

        // Sort palindromes
        List<string> sortedPalindromes = new List<string>(palindromes);
        sortedPalindromes.Sort(StringComparer.Ordinal);

        // Step 4: Print
        Console.WriteLine(string.Join(", ", sortedPalindromes));
    }

    static bool IsPalindrome(string s)
    {
        int left = 0, right = s.Length - 1;
        while (left < right)
        {
            if (s[left] != s[right])
                return false;
            left++;
            right--;
        }
        return true;
    }
}
