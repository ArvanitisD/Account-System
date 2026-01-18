using System;

namespace Account__System
{
    public interface IAccount
    {
        string Id { get; }
        decimal Balance { get; }

        void Deposit(decimal amount);
        void Withdraw(decimal amount);
        decimal CalculateInterest(decimal interestRate);
        void PrintAccountInfo();

    }
}
