using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    internal class Positive
    {
        public static void negative()
        {
            Console.WriteLine("Enter a number");
            int num = int.Parse(Console.ReadLine());

            if (num > 10)
            {
                Console.WriteLine("The given number is positive");
            }
            else if (num < 10)
            {
                Console.WriteLine("The given number is negative");
            }
            else
            {
                Console.WriteLine("The given number is zero");
            }
        }
  
    }
}
