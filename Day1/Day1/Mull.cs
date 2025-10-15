using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace Day1
{
    internal class Mull
    {
        public static void table()
        {
            Console.WriteLine("Enter the number for which multiplication table to be displayed");
            int num = int.Parse(Console.ReadLine());

            for (int i = 1; i <= 10; i++)
            {
                Console.WriteLine(num + " " + "*" + i + " " + "=" + " " + (num * i));
            }
        }
    }
}
