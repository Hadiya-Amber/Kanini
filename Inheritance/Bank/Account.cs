using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bank
{
    internal class Account
    {
        private string AccountNumber;
        private decimal balance;
        private string OwnerName;

        public Account(string AccountNumber, string OwnerName)
        {
            this.AccountNumber = AccountNumber;
            balance = 0;
            this.OwnerName = OwnerName;
        }

        public void deposit(decimal amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited : ${amount}");
                Console.WriteLine($"Account balance : ${balance}");

            }
            else
            {
                Console.WriteLine("Invalid deposit amount");
            }
        }

        public void withdraw(decimal amount)
        {
            if (amount > 0 && amount <= balance)
            {
                balance -= amount;
                Console.WriteLine($"Withdrew : ${amount}");
            }
            else
            {
                Console.WriteLine("Insufficient balance");
            }
        }

        public void balanceAmount()
        {
            Console.WriteLine($"Account Balance : ${balance}");
        }
    }
}
