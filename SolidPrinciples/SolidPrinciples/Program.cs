using System;
using SolidPrinciples.Interfaces;
using SolidPrinciples.Services;
using SolidPrinciples;

namespace SolidPrinciples
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Enter order type (Online / Store / Pickup): ");
            string input = Console.ReadLine();

            try
            {
                IOrders order = OrderFactory.GetOrder(input);

                IDatabaseService dbService = new DatabaseService();
                IEmailService emailService = new EmailService();
                OrderProcessor processor = new OrderProcessor(dbService, emailService);

                processor.ProcessOrder(order, 999.99);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
