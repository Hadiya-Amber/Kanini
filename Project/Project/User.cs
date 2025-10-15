using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class User:Person,IPrintable
    {
        public string Email {  get; set; }
        public List<Trip> BookedTrips { get; set; } = new List<Trip>();

        public User(int id,string name, string email):base(id,name) {
        Email = email;
        }

        public override void displayInfo()
        {
            Console.WriteLine($"User ID: {Id}, Name: {Name}");
        }

        public void printDetails()
        {
            Console.WriteLine($"[User] ID: {Id}, Name: {Name}, Email: {Email}");
            Console.WriteLine("Booked Trips:");
            foreach (var trip in BookedTrips)
            {
                Console.WriteLine($"  - {trip.Source} to {trip.Destination} on {trip.TravelDate.ToShortDateString()}");
            }
        }
    }

        
}
