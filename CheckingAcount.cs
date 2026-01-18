using System;
using System.Collections.Generic;
using System.Text;

namespace Account__System
{
    public class CheckingAcount : IAccount
    {
        // Properties
        public string Id { get; private set; }
        public decimal Balance { get; private set; }
        // Constructor
        public CheckingAcount(string id, decimal startingBalance)
        {
            Id = id;
            Balance = startingBalance;
        }
        // Methods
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
            return Balance * (interestRate / 100);
        }
        public void PrintAccountInfo()
        {
            Console.WriteLine($"Checking Account ID: {Id}, Balance: {Balance:0.00}");
        }
    }
}
