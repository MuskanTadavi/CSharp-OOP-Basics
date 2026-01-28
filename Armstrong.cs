using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics
{
    internal class Armstrong
    {
       
            public static bool IsArmstrong(int num)
            {
                int sum = 0, temp = num;

                while (temp > 0)
                {
                    int d = temp % 10;
                    sum += d * d * d;
                    temp /= 10;
                }
                return sum == num;
            }
        }
    }


