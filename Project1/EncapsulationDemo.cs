using System;

namespace OOPDemo
{
    public class BankAccount
    {
        private double balance;    // private field → encapsulation

        public void Deposit(double amount)
        {
            if (amount > 0)
            {
                balance += amount;
                Console.WriteLine($"Deposited: {amount}");
            }
        }

        public double GetBalance()   // controlled access
        {
            return balance;
        }
    }

    public class EncapsulationDemo
    {
        public void Run()
        {
            BankAccount acc = new BankAccount();
            acc.Deposit(500);

            Console.WriteLine("Current Balance: " + acc.GetBalance());
        }
    }
}
