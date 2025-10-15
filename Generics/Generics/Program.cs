namespace Generics
{
    internal class Program
    {
        static void Main(string[] args)
        {
            BusBooking<Bus> bookingService = new BusBooking<Bus>();

            bookingService.Add(new Bus { 
                BusId = 1, Operator = "KSRTC", Route = "Bangalore to Mysore", Fare = 300 });
            bookingService.Add(new Bus { 
                BusId = 2, Operator = "VRL", Route = "Bangalore to Goa", Fare = 900 });

            Console.WriteLine("All Bus Bookings:");
            foreach (var bus in bookingService.GetAll())
            {
                Console.WriteLine($"BusID: {bus.BusId}, Operator: {bus.Operator}, Route: {bus.Route}, Fare: {bus.Fare}");
            }
        }
    }
}
