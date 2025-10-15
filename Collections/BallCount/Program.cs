using BallCount;

namespace BallCount
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter the number of overs");
            int overs = int.Parse(Console.ReadLine());

            PlayerBO player = new PlayerBO();
            player.AddOversDetails(overs);
            Console.WriteLine($"Balls Bowled : {player.GetNoOfBallaBowled()}");
        }
    }
}