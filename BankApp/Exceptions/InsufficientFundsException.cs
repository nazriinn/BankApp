using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Exceptions
{
    public class InsufficientFundsException : Exception
    {
        public InsufficientFundsException(decimal amount, decimal balance)
            : base($"Insufficient funds. Tried to withdraw {amount:C}, but balance is {balance:C}.")
        {
        }
    }
}
