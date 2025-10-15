namespace Interface
{
    public class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter the letter found in the paper");
            string letter=Console.ReadLine().Trim().ToUpper();

            IOpenable item;


            if (letter == "T")
            {
                item=new TreasureBox();
            }
            else if (letter == "P")
            {
                item=new Parachute();
            }
            else
            {
                Console.WriteLine("Invalid input.");
                return;
            }
            Console.WriteLine( item.OpenSesame());

        }
    }
}