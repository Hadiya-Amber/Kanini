using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
class salary
        {
            public static void Run()
            {
                int hra = 0;
                int da = 0;
                Console.WriteLine("Enter basic salary: ");
                int basic = int.Parse(Console.ReadLine());
                if (basic <= 10000)
                {
                    hra = basic * 20 / 100;
                    da = basic * 80 / 100;
                }
                else if (basic <= 20000)
                {
                    hra = basic * 25 / 100;
                    da = basic * 90 / 100;
                }
                else
                {
                    hra = basic * 30 / 100;
                    da = basic * 95 / 100;
                }

                int gross = basic + hra + da;
                Console.WriteLine($"Gross Salary: {gross}");
            }

        }
    }

