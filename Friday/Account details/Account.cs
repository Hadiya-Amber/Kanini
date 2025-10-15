using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Account_details
{
    public class Account
    {
        private int id;
        private string accountType;
        private double balance;

        public Account() { }

        public Account(int id, string accountType, double balance)
        {
            this.id = id;
            this.accountType = accountType;
            this.balance = balance;
        }

        public bool Withdraw(double amount)
        {
            if (amount <= balance)
            {
                balance -= amount;
                return true;
            }
            else
            {
                return false;
            }
        }

        public void ShowDetails()
        {
            Console.WriteLine($"Account ID: {id}");
            Console.WriteLine($"Account Type: {accountType}");
            Console.WriteLine($"Current Balance: {balance}");
        }
    }
}
