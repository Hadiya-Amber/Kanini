using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Bus:IPrintable
    {
        public string BusNumber;
        public string Operator;
        public int TotalSeats;

        public Bus(string busNumber, string Operator, int totalSeats)
        {
            BusNumber = busNumber;
            Operator = Operator;
            TotalSeats = totalSeats;
        }

        public void printDetails()
        {
            Console.WriteLine($"[Bus] Number: {BusNumber}, Operator: {Operator}, Total Seats: {TotalSeats}");
        }
    }
}
