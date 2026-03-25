using BankApp.Data;
using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Services
{
    public class AccountService
    {
        private readonly BankContext _context;

        public AccountService(BankContext context)
        {
            _context = context;
        }

        public async Task<Account> OpenAccountAsync(int customerId, AccountType accountType)
        {
            var customer = await _context.Customers.FindAsync(customerId);
            if (customer == null)
                throw new Exception("Customer with this ID does not exist.");
            if (customer.IsDeleted)
                throw new Exception("This customer has been deleted. Please restore first.");

            var account = new Account
            {
                CustomerId = customerId,
                AccountType = accountType,
                Status = AccountStatus.Active,
                Balance = 0,
                AccountNumber = "TEMP"
            };

            _context.Accounts.Add(account);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"DB Error: {ex.InnerException?.Message ?? ex.Message}");
            }

            account.AccountNumber = $"ACC-{account.Id:D8}";
            await _context.SaveChangesAsync();

            return account;
        }

        public async Task<Account?> GetAccountByIdAsync(int id)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Include(a => a.Customer)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<List<Account>> GetAccountsByCustomerIdAsync(int customerId)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.CustomerId == customerId)
                .ToListAsync();
        }

        public async Task CloseAccountAsync(int accountId)
        {
            var account = await _context.Accounts.FindAsync(accountId);
            if (account == null)
                throw new Exception("Account not found.");
            if (account.Balance != 0)
                throw new Exception("Account balance must be zero before closing.");
            if (account.Status == AccountStatus.Closed)
                throw new Exception("Account is already closed.");

            account.Status = AccountStatus.Closed;
            account.ClosedAt = DateTime.UtcNow;
            await _context.SaveChangesAsync();
        }

        public async Task<List<Account>> GetAccountsAboveBalanceAsync(decimal threshold)
        {
            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.Balance > threshold && a.Status == AccountStatus.Active)
                .ToListAsync();
        }

        public async Task<List<Account>> GetInactiveAccountsAsync()
        {
            var cutoff = DateTime.UtcNow.AddDays(-90);
            return await _context.Accounts
                .AsNoTracking()
                .Where(a => a.Status == AccountStatus.Active &&
                       !a.Transactions.Any(t => t.OccurredAt >= cutoff))
                .ToListAsync();
        }
    }
}