using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Payroll_Management
{
    internal class PermanentEmployee:Employee
    {
        public int Pf;
        public override float CalculateSalary(int id, string name, float basicSalary)
        {
            Id=id;
            Name=name;
            BasicSalary=basicSalary;
            Console.WriteLine("Enter Pf : ");
            Pf=int.Parse(Console.ReadLine());
            NetSalary = BasicSalary - Pf;
            Bonus=CalculateBonus(BasicSalary,Pf);
            return NetSalary;
        }
        public override float CalculateBonus(float salary, int pf)
        {
            if (pf < 1000) return salary * 0.10f;
            else if (pf < 1500) return salary * 0.115f;
            else if (pf < 1800) return salary * 0.12f;
            else return salary * 0.15f;
        }
        public void Display()
        {
            Console.WriteLine("The details are : ");
            Console.WriteLine($"Employee Id : {Id}\nEmployee Name : {Name}\nBasic Salary : {BasicSalary}");
            Console.WriteLine($"Pf : {Pf}\nBonus : {Bonus}\nNet Salary : {NetSalary}");
        }
    }
}
