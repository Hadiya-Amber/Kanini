using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Vehicle
    {
        public string make;
        public string model;
        public int year;

        public Vehicle(string make, string model, int year)
        {
            this.make = make;
            this.model = model;
            this.year = year;
        }

        public virtual void GetInfo()
        {
            //Console.WriteLine(make);
            //Console.WriteLine(model);
            //Console.WriteLine(year);
        }
    }
}
