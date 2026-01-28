using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.Array
{
    internal class FindDuplicates
    {
        
            public static void Print(int[] arr)
            {
                var set = new HashSet<int>();
                foreach (int n in arr)
                    if (!set.Add(n))
                        Console.WriteLine(n);
            }
        }
    }


