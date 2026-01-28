using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics
{
    internal class ReverseNumber
    {
       
            public static int Reverse(int num)
            {
                int rev = 0;
                while (num > 0)
                {
                    rev = rev * 10 + num % 10;
                    num /= 10;
                }
                return rev;
            }
        }
    }


