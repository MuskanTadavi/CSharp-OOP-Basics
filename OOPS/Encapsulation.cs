using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CSharp_OOP_Basics.OOPS
{
    internal class Encapsulation
    {
      
            private decimal balance;

            public decimal Balance
            {
                get => balance;
                set
                {
                    if (value >= 0)
                        balance = value;
                }
            }
        }
    }


