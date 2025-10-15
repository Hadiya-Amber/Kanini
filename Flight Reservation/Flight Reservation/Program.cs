using System;
using System.Data;
using System.Data.SqlClient;

namespace FlightReservationApp
{
    class Program
    {
        static string connectionString = @"Server=LAPTOP-R68LUJKV\SQLEXPRESS;Database=Flight_Reservations;Integrated Security=True;TrustServerCertificate=True";

        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n-------Flight Reservation Menu-----------");
                Console.WriteLine("1. Add Flight");
                Console.WriteLine("2. View All Flights");
                Console.WriteLine("3. Update Flight");
                Console.WriteLine("4. Delete Flight");
                Console.WriteLine("5. Search Flights by Destination");
                Console.WriteLine("6. Count Total Flights");
                Console.WriteLine("7. Exit");
                Console.Write("Enter choice: ");
                if (!int.TryParse(Console.ReadLine(), out int choice)) continue;

                switch (choice)
                {
                    case 1: AddFlight(); break;
                    case 2: ViewAllFlights(); break;
                    case 3: UpdateFlight(); break;
                    case 4: DeleteFlight(); break;
                    case 5: SearchFlights(); break;
                    case 6: CountFlights(); break;
                    case 7: return;
                    default: Console.WriteLine("Invalid choice."); break;
                }
            }
        }

        static void AddFlight()
        {
            Console.Write("Flight Number: ");
            string number = Console.ReadLine();
            Console.Write("Airline name: ");
            string airline = Console.ReadLine();
            Console.Write("Source: ");
            string origin = Console.ReadLine();
            Console.Write("Destination: ");
            string destination = Console.ReadLine();
            Console.Write("Date (yyyy-mm-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.Write("Seats Available: ");
            int seats = int.Parse(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_InsertFlight", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlightNumber", number);
                cmd.Parameters.AddWithValue("@AirlineName", airline);
                cmd.Parameters.AddWithValue("@Source", origin);
                cmd.Parameters.AddWithValue("@Destination", destination);
                cmd.Parameters.AddWithValue("@DepartureDate", date);
                cmd.Parameters.AddWithValue("@SeatCount", seats);
                con.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Flight added successfully.");
            }
        }

        static void ViewAllFlights()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_GetAllFlights", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n---------All Flights---------");
                    Console.WriteLine("ID\tNumber\tAirline\tSource\tDestination\tDate\tSeats");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["FlightID"]}\t{reader["FlightNumber"]}\t{reader["AirlineName"]}\t{reader["Source"]}\t{reader["Destination"]}\t{reader["DepartureDate"]:yyyy-MM-dd}\t{reader["SeatCount"]}");
                    }
                }
            }
        }

        static void UpdateFlight()
        {
            Console.Write("Enter Flight ID to update: ");
            int flightId = int.Parse(Console.ReadLine());
            Console.Write("New Flight Number: ");
            string number = Console.ReadLine();
            Console.Write("New Airline Name: ");
            string airline = Console.ReadLine();
            Console.Write("New Source: ");
            string origin = Console.ReadLine();
            Console.Write("New Destination: ");
            string destination = Console.ReadLine();
            Console.Write("New Date (yyyy-mm-dd): ");
            DateTime date = DateTime.Parse(Console.ReadLine());
            Console.Write("New Seats Available: ");
            int seats = int.Parse(Console.ReadLine());

            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_UpdateFlight", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlightID", flightId);
                cmd.Parameters.AddWithValue("@FlightNumber", number);
                cmd.Parameters.AddWithValue("@AirlineName", airline);
                cmd.Parameters.AddWithValue("@Source", origin);
                cmd.Parameters.AddWithValue("@Destination", destination);
                cmd.Parameters.AddWithValue("@DepartureDate", date);
                cmd.Parameters.AddWithValue("@SeatCount", seats);
                con.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Flight updated successfully.");
            }
        }

        static void DeleteFlight()
        {
            Console.Write("Enter Flight ID to delete: ");
            int flightId = int.Parse(Console.ReadLine());
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_DeleteFlight", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@FlightID", flightId);
                con.Open();
                cmd.ExecuteNonQuery();
                Console.WriteLine("✅ Flight deleted successfully.");
            }
        }

        static void SearchFlights()
        {
            Console.Write("Enter Destination to search: ");
            string destination = Console.ReadLine();
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_SearchFlight", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Destination", destination);
                con.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("\n---------Search Results---------");
                    Console.WriteLine("ID\tNumber\tAirline\tSource\tDestination\tDate\tSeats");
                    while (reader.Read())
                    {
                        Console.WriteLine($"{reader["FlightID"]}\t{reader["FlightNumber"]}\t{reader["AirlineName"]}\t{reader["Source"]}\t{reader["Destination"]}\t{reader["DepartureDate"]:yyyy-MM-dd}\t{reader["SeatCount"]}");
                    }
                }
            }
        }

        static void CountFlights()
        {
            using (SqlConnection con = new SqlConnection(connectionString))
            using (SqlCommand cmd = new SqlCommand("sp_CountFlights", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                SqlParameter outputParam = new SqlParameter("@TotalFlights", SqlDbType.Int)
                {
                    Direction = ParameterDirection.Output
                };
                cmd.Parameters.Add(outputParam);
                con.Open();
                cmd.ExecuteNonQuery();
                int count = (int)cmd.Parameters["@TotalFlights"].Value;
                Console.WriteLine($"📊 Total Flights: {count}");
            }
        }
    }
}
