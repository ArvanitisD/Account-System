using System;
using System.Collections.Generic;
using System.Text;

namespace Account__System
{
    public static class TransferService 
    {
        public static void Transfer(IAccount from, IAccount to, decimal amount)
        {
            if (from == null || to == null)
            {
                throw new ArgumentNullException("Account cannot be null");
            }
            from.Withdraw(amount);
            to.Deposit(amount);
        }
    }
}
