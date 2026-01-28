using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics
{
    class Palindrome
    {
     
            public static bool IsPalindrome(int num)
            {
                int original = num, rev = 0;

                while (num > 0)
                {
                    rev = rev * 10 + num % 10;
                    num /= 10;
                }
                return original == rev;
            }
        }
    }


