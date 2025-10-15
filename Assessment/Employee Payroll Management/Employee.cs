using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Employee_Payroll_Management
{
    abstract class Employee
    {
        public int Id;
        public string Name;
        public float BasicSalary;
        public float Bonus;
        public float NetSalary;

        public abstract float CalculateSalary(int id,string name,float basicSalary);
        public abstract float CalculateBonus(float salary, int criteria);

    }
}
