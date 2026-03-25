using BankApp.Models.Enums;
using BankApp.Services;

namespace BankApp.UI
{
    public class AccountMenu
    {
        private readonly AccountService _accountService;

        public AccountMenu(AccountService accountService)
        {
            _accountService = accountService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("ACCOUNT MANAGEMENT");
                ConsoleHelper.PrintMenuItem("1", "Open New Account");
                ConsoleHelper.PrintMenuItem("2", "View Account by ID");
                ConsoleHelper.PrintMenuItem("3", "List Accounts by Customer");
                ConsoleHelper.PrintMenuItem("4", "Close Account");
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintMenuItem("0", "Back");
                ConsoleHelper.PrintPrompt("Select an option");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": await OpenAccountAsync(); break;
                    case "2": await ViewAccountAsync(); break;
                    case "3": await ListAccountsAsync(); break;
                    case "4": await CloseAccountAsync(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintError("Invalid option!");
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        private async Task OpenAccountAsync()
        {
            ConsoleHelper.PrintHeader("OPEN NEW ACCOUNT");

            int customerId;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out customerId))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            Console.WriteLine();
            ConsoleHelper.PrintMenuItem("1", "Checking");
            ConsoleHelper.PrintMenuItem("2", "Savings");
            ConsoleHelper.PrintPrompt("Account Type");
            var typeInput = Console.ReadLine();
            var accountType = typeInput == "2" ? AccountType.Savings : AccountType.Checking;

            try
            {
                var account = await _accountService.OpenAccountAsync(customerId, accountType);
                ConsoleHelper.PrintSuccess("Account opened successfully!");
                Console.WriteLine();
                ConsoleHelper.PrintInfo("Account ID", account.Id.ToString());
                ConsoleHelper.PrintInfo("Account Number", account.AccountNumber);
                ConsoleHelper.PrintInfo("Type", account.AccountType.ToString());
                ConsoleHelper.PrintInfo("Status", account.Status.ToString());
                ConsoleHelper.PrintInfo("Balance", $"{account.Balance:C}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task ViewAccountAsync()
        {
            ConsoleHelper.PrintHeader("VIEW ACCOUNT");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Account ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var account = await _accountService.GetAccountByIdAsync(id);
            if (account == null)
            {
                ConsoleHelper.PrintError("Account not found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintInfo("Account ID", account.Id.ToString());
                ConsoleHelper.PrintInfo("Account Number", account.AccountNumber);
                ConsoleHelper.PrintInfo("Customer", account.Customer.FullName);
                ConsoleHelper.PrintInfo("Type", account.AccountType.ToString());
                ConsoleHelper.PrintInfo("Balance", $"{account.Balance:C}");
                ConsoleHelper.PrintInfo("Status", account.Status.ToString());
                ConsoleHelper.PrintInfo("Opened At", account.OpenedAt.ToString("yyyy-MM-dd"));
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task ListAccountsAsync()
        {
            ConsoleHelper.PrintHeader("ACCOUNTS BY CUSTOMER");

            int customerId;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out customerId))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var accounts = await _accountService.GetAccountsByCustomerIdAsync(customerId);
            if (accounts.Count == 0)
            {
                ConsoleHelper.PrintError("No accounts found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var a in accounts)
                {
                    ConsoleHelper.PrintInfo("Account ID", a.Id.ToString());
                    ConsoleHelper.PrintInfo("Account Number", a.AccountNumber);
                    ConsoleHelper.PrintInfo("Type", $"{a.AccountType} | Balance: {a.Balance:C} | {a.Status}");
                    ConsoleHelper.PrintDivider();
                }
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task CloseAccountAsync()
        {
            ConsoleHelper.PrintHeader("CLOSE ACCOUNT");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Account ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            try
            {
                await _accountService.CloseAccountAsync(id);
                ConsoleHelper.PrintSuccess("Account closed successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }
    }
}