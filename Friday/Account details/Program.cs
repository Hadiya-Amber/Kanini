namespace Account_details
{
    internal class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("Enter account ID:");
            int id = int.Parse(Console.ReadLine());

            Console.WriteLine("Enter account type:");
            string accountType = Console.ReadLine();

            Console.WriteLine("Enter account balance:");
            double balance = double.Parse(Console.ReadLine());

            Account ac = new Account(id, accountType, balance);

            Console.WriteLine("Enter amount to withdraw:");
            double amount = double.Parse(Console.ReadLine());

            if (ac.Withdraw(amount))
            {
                Console.WriteLine("Withdrawal successful.");
                ac.ShowDetails();
            }
            else
            {
                Console.WriteLine("Insufficient balance.");
            }
        }
    }
}