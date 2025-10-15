using SolidPrinciples.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples
{
    public class OrderProcessor
    {
        private readonly IDatabaseService _dbService;
        private readonly IEmailService _emailService;

        public OrderProcessor(IDatabaseService dbService, IEmailService emailService)
        {
            _dbService = dbService;
            _emailService = emailService;
        }

        public void ProcessOrder(IOrders order, double amount)
        {
            Console.WriteLine("Order processing started...");

            order.PlaceOrder(amount);
            _dbService.SaveOrder();
            _emailService.SendConfirmation();

            Console.WriteLine("Order processing completed.");
        }

       
    }
}
