using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KnowChico.ToolKit.Helpers
{// Extension methods must be defined in a static class.

    public static class FixedString
    {
        public static string Replicate(this String str, int timesReplicate = 2)
        {
            if (timesReplicate <= 0)
                return "";
            string res = str;
            for (int i = 0; i < timesReplicate; i++)
                res += str;
            return res;
        }

        public static string Right(this String str, int length = 1)
        {
            return str.Substring( (length > str.Length) ? 0 : (str.Length - length), (length > str.Length) ? str.Length : length);
        }
        public static string ReplaceFixed(this String str, string replacement, int start, int length = -1, bool paddinRight = false, string pad = " ")
        {
            if (start + length > replacement.Length) replacement = paddinRight ?
                                                                    (pad.Replicate(length - replacement.Length - 1) + replacement).Substring(0,length):
                                                                    (replacement + pad.Replicate(start + length - replacement.Length)).Substring(0, length);
            if (length < 0) length = replacement.Length;
            if (length > str.Length) length = replacement.Length;
            if (start + length > str.Length) length = str.Length - start;
            return str.Remove(start, length).Insert(start, replacement.Substring(0, length)).Substring(0,str.Length);
        }

        public static string ForceFixedString(this string str,int length = -1,string pad = " ")
        {
            if (length < 0) length = str.Length;
            return pad.Replicate(length).ReplaceFixed(str, 0, length);
        }

        public static string ForPath(this string str, int length = -1, string pad = " ")
        {
            string newStr = str;
            string invalid = new string(Path.GetInvalidFileNameChars()) + new string(Path.GetInvalidPathChars());
            foreach (char c in invalid)
                newStr = newStr.Replace(c, '.');
            if (length < 0) 
                length = newStr.Length;
            else if (length > newStr.Length)
                length = newStr.Length;
            return newStr.Replace(' ', '_').Substring(0,length);
        }


        public static int WordCount(this String str)
        {
            return str.Split(new char[] { ' ', '.', '?' }, StringSplitOptions.RemoveEmptyEntries).Length;
        }
    }
}
