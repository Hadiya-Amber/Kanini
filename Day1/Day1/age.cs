using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Day1
{
    internal class age
    {
            public static void Voting()
            {
                Console.Write("Enter Person ID: ");
                int id = int.Parse(Console.ReadLine());

                Console.Write("Enter Name: ");
                string name = Console.ReadLine();

                Console.Write("Enter Age: ");
                int age = int.Parse(Console.ReadLine());
                if (age >= 18)
                    Console.WriteLine($"{name} with ID {id} is eligible to vote");
                else
                    Console.WriteLine($"{name} with ID {id} is not eligible to vote");
            }

        }
    }
    


