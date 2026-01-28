using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.Array
{
    internal class SecondLargest
    {
      
            public static int Find(int[] arr)
            {
                int first = int.MinValue, second = int.MinValue;

                foreach (int n in arr)
                {
                    if (n > first)
                    {
                        second = first;
                        first = n;
                    }
                    else if (n > second && n != first)
                        second = n;
                }
                return second;
            }
        }
    }


