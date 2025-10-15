

namespace Game
{
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter a game");
            string game=Console.ReadLine();
            Console.WriteLine("Enter the maximum number of players");
            int players=int.Parse(Console.ReadLine());          
           
            Console.WriteLine("Enter a game that has time limit");
            string name2=Console.ReadLine();
            Console.WriteLine("Enter the maximum number of players");
            int player2=int.Parse(Console.ReadLine());
            Console.WriteLine("Enter the time limit in minutes");
            int time2=int.Parse(Console.ReadLine());
            Game game1 = new Game(game, players);
            Console.WriteLine(game1);
            GameWithTimeLimit gl = new GameWithTimeLimit(name2,player2,time2);
            Console.WriteLine(gl);

            
        }
    }
}