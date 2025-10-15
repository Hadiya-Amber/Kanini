using SolidPrinciples.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.Orders
{
    public class PickupOrder : IOrders
    {
        public void PlaceOrder(double amount)
        {
            Console.WriteLine("Pickup order placed.");
        }
    }
}
