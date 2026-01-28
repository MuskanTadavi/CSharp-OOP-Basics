using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics
{
     class Fibonacci
    {
        
        public static void Print(int n)
            {
                int a = 0, b = 1;
                for (int i = 0; i < n; i++)
                {
                    Console.Write(a + " ");
                    int temp = a + b;
                    a = b;
                    b = temp;
                }
                Console.WriteLine();
            }
      }
 }



