using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.Exception
{
    internal class ExceptionDemo
    {
        
            public static void Divide(int a, int b)
            {
                try
                {
                    int result = a / b;
                    Console.WriteLine(result);
                }
                catch (DivideByZeroException ex)
                {
                    Console.WriteLine(ex.Message);
                }
                finally
                {
                    Console.WriteLine("Execution completed");
                }
            }
        }

    
}
