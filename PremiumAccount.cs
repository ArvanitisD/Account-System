using System;
using System.Collections.Generic;
using System.Text;

namespace Account__System
{
    public class PremiumAccount : IAccount
    {
        public string Id { get; set; }
        public decimal Balance { get; set; }
        public PremiumAccount(string id, decimal balance)
        {
            Id = id;
            Balance = balance;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Deposit amount must be positive");
            }
            Balance += amount;
        }
        public void Withdraw(decimal amount)
        {
            if (amount <= 0)
            {
                throw new ArgumentException("Withdrawal amount must be positive");
            }
            if (amount > Balance)
            {
                throw new InvalidOperationException("Insufficient funds");
            }
            Balance -= amount;
        }
        public decimal CalculateInterest(decimal interestRate)
        {
            if (interestRate < 0)
            {
                throw new ArgumentException("Interest rate cannot be negative");
            }
            // Premium accounts earn 1.5 times the normal interest rate
            return Balance * (interestRate / 100) * 1.5m;
        }
        public void PrintAccountInfo() 
        {
            Console.WriteLine($"Premium Account ID: {Id}, Balance: {Balance:0.00}");
        }

    }
}
