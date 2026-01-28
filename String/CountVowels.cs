using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.String
{
    internal class CountVowels
    {
            public static int Count(string input)
            {
                int count = 0;
                foreach (char c in input.ToLower())
                    if ("aeiou".Contains(c))
                        count++;

                return count;
            }
        }
    }


