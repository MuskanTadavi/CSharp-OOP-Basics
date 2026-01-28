using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.String
{
    internal class FirstNonRepeatingChar
    {
       
            public static char Find(string s)
            {
                var dict = new Dictionary<char, int>();

                foreach (char c in s)
                    dict[c] = dict.ContainsKey(c) ? dict[c] + 1 : 1;

                foreach (char c in s)
                    if (dict[c] == 1)
                        return c;

                return '\0';
            }
        }
    }


