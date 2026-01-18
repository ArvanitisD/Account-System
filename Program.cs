using Account__System;
using System;

namespace AccountSystem
{
    class Program
    {
        static void Main()
        {
            Console.WriteLine("Welcome to the Accounting System 1.0.\n");

            IAccount accountA = new CheckingAcount("Account A", 0m);
            IAccount accountB = new PremiumAccount("Account B", 0m);

            while (true)
            {
                Console.WriteLine("\nChoose an option:");
                Console.WriteLine("1. View account balances");
                Console.WriteLine("2. Deposit money");
                Console.WriteLine("3. Transfer money");
                Console.WriteLine("4. Calculate & apply interest");
                Console.WriteLine("5. Exit");

                Console.Write("Your choice: ");
                string choice = Console.ReadLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            PrintBalances(accountA, accountB);
                            break;

                        case "2":
                            DepositMenu(accountA, accountB);
                            break;

                        case "3":
                            TransferMenu(accountA, accountB);
                            break;

                        case "4":
                            ApplyInterest(accountA, accountB);
                            break;

                        case "5":
                            Console.WriteLine("Goodbye!");
                            return;

                        default:
                            Console.WriteLine("Invalid option. Try again.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error: {ex.Message}");
                }
            }
        }


        static void PrintBalances(IAccount a, IAccount b)
        {
            a.PrintAccountInfo();
            b.PrintAccountInfo();
        }

        static void DepositMenu(IAccount a, IAccount b)
        {
            IAccount account = SelectAccount(a, b);

            Console.Write("Enter amount to deposit: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            account.Deposit(amount);
            Console.WriteLine("Deposit successful.");
        }

        static void TransferMenu(IAccount a, IAccount b)
        {
            Console.WriteLine("Select FROM account:");
            IAccount from = SelectAccount(a, b);

            Console.WriteLine("Select TO account:");
            IAccount to = SelectAccount(a, b);

            if (from == to)
            {
                Console.WriteLine("Cannot transfer to the same account.");
                return;
            }

            Console.Write("Enter amount to transfer: ");
            decimal amount = decimal.Parse(Console.ReadLine());

            TransferService.Transfer(from, to, amount);
            Console.WriteLine("Transfer successful.");
        }

        static void ApplyInterest(IAccount a, IAccount b)
        {
            Console.Write("Enter interest rate (%): ");
            decimal rate = decimal.Parse(Console.ReadLine());

            decimal interestA = a.CalculateInterest(rate);
            decimal interestB = b.CalculateInterest(rate);

            Console.WriteLine($"Account A interest: {interestA:0.00}");
            Console.WriteLine($"Account B interest: {interestB:0.00}");

            a.Deposit(interestA);
            b.Deposit(interestB);

            Console.WriteLine("Interest applied successfully.");
        }

        static IAccount SelectAccount(IAccount a, IAccount b)
        {
            Console.WriteLine("1. Account A");
            Console.WriteLine("2. Account B");
            Console.Write("Choice: ");

            string input = Console.ReadLine();

            return input == "1" ? a : b;
        }
    }
}
