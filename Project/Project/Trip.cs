using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Project
{
    public class Trip:IPrintable
    {
        public int TripId;
        public string Source;
        public string Destination;
        public DateTime TravelDate;
        public Bus AssignedBus;
        public List<User> BookedUsers { get; set; } = new List<User>();
        public Queue<User> WaitingList { get; set; } = new Queue<User>();

        public Trip(int id, string src, string dest, DateTime date, Bus bus)
        {
            TripId = id;
            Source = src;
            Destination = dest;
            TravelDate = date;
            AssignedBus = bus;
        }

        public void printDetails()
        {
            Console.WriteLine($"[Trip] ID: {TripId}, {Source} → {Destination}, Date: {TravelDate.ToShortDateString()}, Bus: {AssignedBus.BusNumber}");
            Console.WriteLine($"Booked Users: {BookedUsers.Count}, Waiting: {WaitingList.Count}");
        }

        public void BookUser(User user)
        {
            try
            {
                if (user == null)
                    throw new ArgumentNullException(nameof(user), "User cannot be null");

                if (BookedUsers.Count < AssignedBus.TotalSeats)
                {
                    BookedUsers.Add(user);
                    user.BookedTrips.Add(this);
                    Console.WriteLine($"User {user.Name} successfully booked for Trip {TripId}");
                }
                else
                {
                    WaitingList.Enqueue(user);
                    Console.WriteLine($"Seats full. User {user.Name} added to waiting list.");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Booking failed: {ex.Message}");
            }
        }
    }

}

