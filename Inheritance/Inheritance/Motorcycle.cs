using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Inheritance
{
    public class Motorcycle:Vehicle
    {
        public Motorcycle(string make,string model, int year) : base(make, model, year)
        {
        }

        public override void GetInfo()
        {
            base.GetInfo();
        }
    }
}
