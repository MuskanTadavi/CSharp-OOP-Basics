using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.Arrays
{
    internal class RemoveDuplicates
    {
       
            public static int[] Remove(int[] arr)
            {
                return arr.Distinct().ToArray();
            }
        }

    }

