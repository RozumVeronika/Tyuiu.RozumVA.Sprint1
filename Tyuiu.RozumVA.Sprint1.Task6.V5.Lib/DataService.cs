using System;
using System.Linq;
using tyuiu.cources.programming.interfaces.Sprint1;

namespace Tyuiu.RozumVA.Sprint1.Task6.V5.Lib
{
    public class DataService : ISprint1Task6V5
    {
        public string CheckSymmetricalWords(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return string.Empty;
            }

            char[] separators = new char[] { ' ', '\t', '\r', '\n', ',', '.', '!', '?', ';', ':', '"', '(', ')' };
            string[] words = value.Split(separators, StringSplitOptions.RemoveEmptyEntries);

            var resultWords = words
                .Select(w => w.Trim('.', ',', '!', '?', ';', ':', '"', '(', ')'))
                .Where(w => w.Length > 1 && IsPalindrome(w));

            return string.Join(" ", resultWords);
        }

        private bool IsPalindrome(string word)
        {
            string lower = word.ToLower();
            char[] chars = lower.ToCharArray();
            Array.Reverse(chars);
            return lower == new string(chars);
        }
    }
}