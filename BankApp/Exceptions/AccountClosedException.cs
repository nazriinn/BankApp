using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BankApp.Exceptions
{
    public class AccountClosedException : Exception
    {
        public AccountClosedException(string accountNumber)
            : base($"Account {accountNumber} is closed and cannot perform transactions.")
        {
        }
    }
}
