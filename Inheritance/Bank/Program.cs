
namespace Bank {
    internal class Program
    {
        private static void Main(string[] args)
        {
            Console.WriteLine("Enter account number : ");
            string accountNumber = Console.ReadLine();
            Console.WriteLine("Enter owner name : ");
            string ownerName = Console.ReadLine();

            Account ac =new Account(accountNumber,ownerName);
            Console.WriteLine("Enter amount to deposit");
            decimal deposit=Convert.ToDecimal(Console.ReadLine());
            Console.WriteLine("Enter amount to withdraw");
            decimal withdraw=Convert.ToDecimal(Console.ReadLine());

            ac.deposit(deposit);
            ac.withdraw(withdraw);
            ac.balanceAmount();
        }
    }
}