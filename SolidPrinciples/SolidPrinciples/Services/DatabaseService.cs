using SolidPrinciples.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SolidPrinciples.Services
{
    public class DatabaseService : IDatabaseService
    {
        public void SaveOrder()
        {
            Console.WriteLine("Order saved to database.");
        }
    }
}
