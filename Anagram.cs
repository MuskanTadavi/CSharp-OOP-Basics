using System;

namespace CSharp_OOP_Basics
{
    public class Anagram   // 👈 make it public if calling from Program.cs
    {
        public static bool IsAnagram(string s1, string s2)
        {
            char[] a = s1.ToLower().ToCharArray();
            char[] b = s2.ToLower().ToCharArray();

            System.Array.Sort(a);
            System.Array.Sort(b);

            return new string(a) == new string(b);
        }

    }
}
