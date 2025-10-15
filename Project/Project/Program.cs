using Project;
using System;
using System.Collections.Generic;


namespace BusBookingPlatform
{
   
    class Program
    {
        public delegate void BookingNotifier(string message);
        static void ShowNotification(string msg)
        {
            Console.WriteLine($"\n[Notification] {msg}");
        }
        static void Main(string[] args)
        {

            BookingNotifier notify = ShowNotification;

            Dictionary<string, Bus> busMap = new Dictionary<string, Bus>();

            var user1 = new User(1, "Alice", "alice@example.com");
            var user2 = new User(2, "Bob", "bob@example.com");

            //var bus1 = new Bus("KA01AB1234", "KSRTC", 1);
            var bus1 = new Bus("KA01AB1234", "KSRTC", 2);
            busMap[bus1.BusNumber] = bus1;

            var trip1 = new Trip(101, "Bangalore", "Mysore", new DateTime(2025, 7, 10), bus1);

            var userRepo = new Items<User>();
            var tripRepo = new Items<Trip>();

            userRepo.Add(user1);
            userRepo.Add(user2);

            tripRepo.Add(trip1);

            trip1.BookUser(user1); // success
            trip1.BookUser(user2);// goes to queue
            //trip1.BookUser(null);


            notify("Trips processed successfully!");

            Console.WriteLine("\n=== USERS ===");
            userRepo.DisplayAll();

            Console.WriteLine("\n=== TRIPS ===");
            tripRepo.DisplayAll();

            Console.WriteLine("\n=== BUS LOOKUP ===");
            if (busMap.ContainsKey("KA01AB1234"))
                busMap["KA01AB1234"].printDetails();
        
    }
    }
}
