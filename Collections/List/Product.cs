using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace List
{
    internal class Product
    {
        public string productName;
        public string serialNumber;
        public DateTime purchaseDate;
        public double cost;

        public Product(string productName, string serialNumber, DateTime purchaseDate, double cost)
        {
            this.productName = productName;
            this.serialNumber = serialNumber;
            this.purchaseDate = purchaseDate;
            this.cost = cost;
        }

        public override string ToString() {
            return String.Format("{0,-15}{1,-15}{2,-15}{3,-15}", productName, serialNumber, purchaseDate.ToString("dd-MM-yyyy"), cost);
        }
    }
}
