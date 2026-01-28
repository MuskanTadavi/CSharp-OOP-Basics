using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics
{
    internal class Factorial
    {
       
            public static int Calculate(int n)
            {
                int fact = 1;
                for (int i = 1; i <= n; i++)
                    fact *= i;

                return fact;
            }
        }
    }


