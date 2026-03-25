using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BankApp.Data;
using BankApp.Exceptions;
using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class TransactionService
    {
        private readonly BankContext _context;

        public TransactionService(BankContext context)
        {
            _context = context;
        }

        public async Task DepositAsync(int accountId, decimal amount, string? description = null)
        {
            if (amount <= 0) throw new Exception("Deposit amount must be greater than 0.");

            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) throw new Exception("Account not found.");
            if (account.Status == AccountStatus.Closed)
                throw new AccountClosedException(account.AccountNumber);

            account.Balance += amount;

            _context.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Type = TransactionType.Deposit,
                Amount = amount,
                BalanceAfter = account.Balance,
                Description = description,
                OccurredAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task WithdrawAsync(int accountId, decimal amount, string? description = null)
        {
            if (amount <= 0) throw new Exception("Withdrawal amount must be greater than 0.");

            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null) throw new Exception("Account not found.");
            if (account.Status == AccountStatus.Closed)
                throw new AccountClosedException(account.AccountNumber);
            if (account.Balance < amount)
                throw new InsufficientFundsException(amount, account.Balance);

            account.Balance -= amount;

            _context.Transactions.Add(new Transaction
            {
                AccountId = accountId,
                Type = TransactionType.Withdrawal,
                Amount = amount,
                BalanceAfter = account.Balance,
                Description = description,
                OccurredAt = DateTime.UtcNow
            });

            await _context.SaveChangesAsync();
        }

        public async Task TransferAsync(int fromAccountId, int toAccountId, decimal amount)
        {
            if (amount <= 0) throw new Exception("Transfer amount must be greater than 0.");

            var fromAccount = await _context.Accounts.FindAsync(fromAccountId);
            var toAccount = await _context.Accounts.FindAsync(toAccountId);

            if (fromAccount == null || toAccount == null)
                throw new Exception("One or both accounts not found.");
            if (fromAccount.Status == AccountStatus.Closed)
                throw new AccountClosedException(fromAccount.AccountNumber);
            if (toAccount.Status == AccountStatus.Closed)
                throw new AccountClosedException(toAccount.AccountNumber);
            if (fromAccount.Balance < amount)
                throw new InsufficientFundsException(amount, fromAccount.Balance);
            if (fromAccount.CustomerId != toAccount.CustomerId)
                throw new Exception("Transfers are only allowed between accounts of the same customer.");

            await using var tx = await _context.Database.BeginTransactionAsync();
            try
            {
                fromAccount.Balance -= amount;
                toAccount.Balance += amount;

                _context.Transactions.Add(new Transaction
                {
                    AccountId = fromAccountId,
                    Type = TransactionType.Transfer,
                    Amount = amount,
                    BalanceAfter = fromAccount.Balance,
                    Description = $"Transfer to account {toAccount.AccountNumber}",
                    OccurredAt = DateTime.UtcNow,
                    RelatedAccountId = toAccountId
                });

                _context.Transactions.Add(new Transaction
                {
                    AccountId = toAccountId,
                    Type = TransactionType.Transfer,
                    Amount = amount,
                    BalanceAfter = toAccount.Balance,
                    Description = $"Transfer from account {fromAccount.AccountNumber}",
                    OccurredAt = DateTime.UtcNow,
                    RelatedAccountId = fromAccountId
                });

                await _context.SaveChangesAsync();
                await tx.CommitAsync();
            }
            catch
            {
                await tx.RollbackAsync();
                throw;
            }
        }

        public async Task<List<Transaction>> GetTransactionHistoryAsync(int accountId)
        {
            return await _context.Transactions
                .AsNoTracking()
                .Where(t => t.AccountId == accountId)
                .OrderByDescending(t => t.OccurredAt)
                .ToListAsync();
        }

        public async Task<(decimal totalDeposits, decimal totalWithdrawals, decimal netChange)> GetSummaryAsync(int accountId)
        {
            var transactions = await _context.Transactions
                .AsNoTracking()
                .Where(t => t.AccountId == accountId)
                .ToListAsync();

            var totalDeposits = transactions.Where(t => t.Type == TransactionType.Deposit).Sum(t => t.Amount);
            var totalWithdrawals = transactions.Where(t => t.Type == TransactionType.Withdrawal).Sum(t => t.Amount);
            var netChange = totalDeposits - totalWithdrawals;

            return (totalDeposits, totalWithdrawals, netChange);
        }

        public async Task<List<Account>> GetTop5AccountsByDepositsAsync()
        {
            var cutoff = DateTime.UtcNow.AddDays(-30);

            var topAccountIds = await _context.Transactions
                .AsNoTracking()
                .Where(t => t.Type == TransactionType.Deposit && t.OccurredAt >= cutoff)
                .GroupBy(t => t.AccountId)
                .OrderByDescending(g => g.Sum(t => t.Amount))
                .Take(5)
                .Select(g => g.Key)
                .ToListAsync();

            return await _context.Accounts
                .AsNoTracking()
                .Where(a => topAccountIds.Contains(a.Id))
                .ToListAsync();
        }
    }
}