using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowChico.ToolKit.Helpers
{
    public static class RomanNumbers
    {
        public static Dictionary<string, int> romanToNumbersDictionary = new() {
            {  "I",    1}, 
            { "IV",    4}, 
            {  "V",    5}, 
            { "IX",    9}, 
            {  "X",   10}, 
            { "XL",   40}, 
            {  "L",   50}, 
            { "XC",   90}, 
            {  "C",  100}, 
            { "CD",  400}, 
            {  "D",  500}, 
            { "CM",  900}, 
            {  "M", 1000}
        };

        public static Dictionary<char, int> romanSimbolsToNumbersDictionary = new()
            {
                { 'I', 1 },
                { 'V', 5 },
                { 'X', 10 },
                { 'L', 50 },
                { 'C', 100 },
                { 'D', 500 },
                { 'M', 1000 }
            };

        public static string IntToRoman(long num)
        {
            string romanResult = "";
            foreach (var item in romanToNumbersDictionary.Reverse())
            {
                if (num <= 0) break;
                while (num >= item.Value)
                {
                    romanResult += item.Key;
                    num -= item.Value;
                }
            }
            return romanResult;
        }

        public static long RomanToInt(string s)
        {
            long sum = 0;
            for (int i = 0; i < s.Length; i++)
            {
                char currentRomanChar = s[i];
                romanSimbolsToNumbersDictionary.TryGetValue(currentRomanChar, out int num);
                if (i + 1 < s.Length && romanSimbolsToNumbersDictionary[s[i + 1]] > romanSimbolsToNumbersDictionary[currentRomanChar])
                {
                    sum -= num;
                }
                else
                {
                    sum += num;
                }
            }
            return sum;
        }
    }
}
