using SolidPrinciples.Interfaces;
using SolidPrinciples.Orders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples
{
    public static class OrderFactory
    {
        public static IOrders GetOrder(string type)
        {
            return type.ToLower() switch
            {
                "online" => new OnlineOrder(),
                "store" => new StoreOrder(),
                "pickup" => new PickupOrder(),
                _ => throw new ArgumentException("Invalid order type")
            };
        }
    }
}
