namespace Collections
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter the flight number");
            string flightNo=Console.ReadLine();
            Console.WriteLine(Flight.flightStatus(flightNo));
        }
    }
}