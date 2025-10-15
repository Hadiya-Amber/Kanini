using System;
using System.Collections.Generic;
internal class Program
    {
        static Dictionary<string, List<string>> groupMembers = new Dictionary<string, List<string>>()
    {
        {"Gold", new List<string> {"Tom", "Harry"}},
        {"Silver", new List<string> {"Sam", "Peter"}},
        {"Platinum", new List<string> {"Steve", "Brian"}}
    };

        static void Main()
        {
            Console.WriteLine("Group Name: ");
            string group = Console.ReadLine();

            Console.WriteLine("Member Name: ");
            string member = Console.ReadLine();

        if (groupMembers.ContainsKey(group))
        {
            groupMembers[group].Add(member);
            Console.WriteLine($"All members of {group}:");
            foreach (string name in groupMembers[group])
            {
                Console.WriteLine(name);
            }
        }

        else
            {
                Console.WriteLine("Invalid Group Name");
            }
        }
    }
