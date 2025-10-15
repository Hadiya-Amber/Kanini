using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Payroll_Management
{
    internal class TemporaryEmployee:Employee
    {
        public int DailyWages;
        public int NoOfDays;

        public override float CalculateSalary(int id, string name, float basicSalary)
        {
            Id = id;
            Name = name;
            Console.WriteLine("Enter daily wages : ");
            DailyWages=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter No. of days worked");
            NoOfDays = int.Parse(Console.ReadLine());
            NetSalary=DailyWages*NoOfDays;
            Bonus = CalculateBonus(NetSalary, DailyWages);
            return NetSalary;
        }
        public override float CalculateBonus(float salary, int dailyWage)
        {
            if (dailyWage < 1000) return salary * 0.15f;
            else if (dailyWage < 1500) return salary * 0.12f;
            else if (dailyWage < 1750) return salary * 0.11f;
            else return salary * 0.08f;
        }
        public void display()
        {
            Console.WriteLine($"\nEmployee Id : {Id}\nEmployee Name : {Name}");
            Console.WriteLine($"Daily Wages : {DailyWages}\nNo. of days worked : {NoOfDays}");
            Console.WriteLine($"Bonus : {Bonus}\nNet Salary : {NetSalary}");
        }
    }
}
