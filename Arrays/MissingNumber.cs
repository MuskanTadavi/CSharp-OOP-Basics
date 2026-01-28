using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.Array
{
    internal class MissingNumber
    {
        
            public static int Find(int[] arr)
            {
                int n = arr.Length + 1;
                int total = n * (n + 1) / 2;
                return total - arr.Sum();
            }
        }
    }


