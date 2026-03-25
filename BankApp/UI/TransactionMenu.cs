using BankApp.Services;

namespace BankApp.UI
{
    public class TransactionMenu
    {
        private readonly TransactionService _transactionService;
        private readonly AccountService _accountService;

        public TransactionMenu(TransactionService transactionService, AccountService accountService)
        {
            _transactionService = transactionService;
            _accountService = accountService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("TRANSACTIONS");
                ConsoleHelper.PrintMenuItem("1", "Deposit");
                ConsoleHelper.PrintMenuItem("2", "Withdraw");
                ConsoleHelper.PrintMenuItem("3", "Transfer");
                ConsoleHelper.PrintMenuItem("4", "Transaction History");
                ConsoleHelper.PrintMenuItem("5", "Account Summary");
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintMenuItem("0", "Back");
                ConsoleHelper.PrintPrompt("Select an option");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": await DepositAsync(); break;
                    case "2": await WithdrawAsync(); break;
                    case "3": await TransferAsync(); break;
                    case "4": await HistoryAsync(); break;
                    case "5": await SummaryAsync(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintError("Invalid option!");
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        public async Task RunReportsAsync()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("REPORTS");
                ConsoleHelper.PrintMenuItem("1", "Accounts Above Balance Threshold");
                ConsoleHelper.PrintMenuItem("2", "Top 5 Accounts by Deposits (Last 30 Days)");
                ConsoleHelper.PrintMenuItem("3", "Inactive Accounts (Last 90 Days)");
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintMenuItem("0", "Back");
                ConsoleHelper.PrintPrompt("Select an option");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": await AboveThresholdAsync(); break;
                    case "2": await Top5Async(); break;
                    case "3": await InactiveAsync(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintError("Invalid option!");
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        private async Task DepositAsync()
        {
            ConsoleHelper.PrintHeader("DEPOSIT");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Account ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            decimal amount;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Amount");
                if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                    break;
                ConsoleHelper.PrintError("Invalid amount! Must be greater than 0.");
            }

            ConsoleHelper.PrintPrompt("Description (Enter to skip)");
            var desc = Console.ReadLine();

            try
            {
                await _transactionService.DepositAsync(id, amount, desc);
                var account = await _accountService.GetAccountByIdAsync(id);
                ConsoleHelper.PrintSuccess("Deposit successful!");
                Console.WriteLine();
                ConsoleHelper.PrintInfo("Deposited Amount", $"{amount:C}");
                ConsoleHelper.PrintInfo("New Balance", $"{account!.Balance:C}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task WithdrawAsync()
        {
            ConsoleHelper.PrintHeader("WITHDRAW");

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
                ConsoleHelper.PressAnyKey();
                return;
            }

            Console.WriteLine();
            ConsoleHelper.PrintInfo("Current Balance", $"{account.Balance:C}");
            Console.WriteLine();

            decimal amount;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Amount");
                if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                    break;
                ConsoleHelper.PrintError("Invalid amount! Must be greater than 0.");
            }

            ConsoleHelper.PrintPrompt("Description (Enter to skip)");
            var desc = Console.ReadLine();

            try
            {
                await _transactionService.WithdrawAsync(id, amount, desc);
                var updated = await _accountService.GetAccountByIdAsync(id);
                ConsoleHelper.PrintSuccess("Withdrawal successful!");
                Console.WriteLine();
                ConsoleHelper.PrintInfo("Withdrawn Amount", $"{amount:C}");
                ConsoleHelper.PrintInfo("Remaining Balance", $"{updated!.Balance:C}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task TransferAsync()
        {
            ConsoleHelper.PrintHeader("TRANSFER");

            int fromId;
            while (true)
            {
                ConsoleHelper.PrintPrompt("From Account ID");
                if (int.TryParse(Console.ReadLine(), out fromId))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var fromAccount = await _accountService.GetAccountByIdAsync(fromId);
            if (fromAccount == null)
            {
                ConsoleHelper.PrintError("Account not found.");
                ConsoleHelper.PressAnyKey();
                return;
            }

            Console.WriteLine();
            ConsoleHelper.PrintInfo("From Account Balance", $"{fromAccount.Balance:C}");
            Console.WriteLine();

            int toId;
            while (true)
            {
                ConsoleHelper.PrintPrompt("To Account ID");
                if (int.TryParse(Console.ReadLine(), out toId))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            decimal amount;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Amount");
                if (decimal.TryParse(Console.ReadLine(), out amount) && amount > 0)
                    break;
                ConsoleHelper.PrintError("Invalid amount! Must be greater than 0.");
            }

            try
            {
                await _transactionService.TransferAsync(fromId, toId, amount);
                var updatedFrom = await _accountService.GetAccountByIdAsync(fromId);
                var updatedTo = await _accountService.GetAccountByIdAsync(toId);
                ConsoleHelper.PrintSuccess("Transfer successful!");
                Console.WriteLine();
                ConsoleHelper.PrintInfo("Transferred Amount", $"{amount:C}");
                ConsoleHelper.PrintInfo("From Account Balance", $"{updatedFrom!.Balance:C}");
                ConsoleHelper.PrintInfo("To Account Balance", $"{updatedTo!.Balance:C}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task HistoryAsync()
        {
            ConsoleHelper.PrintHeader("TRANSACTION HISTORY");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Account ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var transactions = await _transactionService.GetTransactionHistoryAsync(id);
            if (transactions.Count == 0)
            {
                ConsoleHelper.PrintError("No transactions found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var t in transactions)
                {
                    ConsoleHelper.PrintInfo("Date", t.OccurredAt.ToString("yyyy-MM-dd HH:mm"));
                    ConsoleHelper.PrintInfo("Type", t.Type.ToString());
                    ConsoleHelper.PrintInfo("Amount", $"{t.Amount:C}");
                    ConsoleHelper.PrintInfo("Balance After", $"{t.BalanceAfter:C}");
                    if (!string.IsNullOrWhiteSpace(t.Description))
                        ConsoleHelper.PrintInfo("Description", t.Description);
                    ConsoleHelper.PrintDivider();
                }
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task SummaryAsync()
        {
            ConsoleHelper.PrintHeader("ACCOUNT SUMMARY");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Account ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var (deposits, withdrawals, net) = await _transactionService.GetSummaryAsync(id);
            Console.WriteLine();
            ConsoleHelper.PrintInfo("Total Deposits", $"{deposits:C}");
            ConsoleHelper.PrintInfo("Total Withdrawals", $"{withdrawals:C}");
            ConsoleHelper.PrintInfo("Net Balance Change", $"{net:C}");
            ConsoleHelper.PressAnyKey();
        }

        private async Task AboveThresholdAsync()
        {
            ConsoleHelper.PrintHeader("ACCOUNTS ABOVE THRESHOLD");

            decimal threshold;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Threshold amount");
                if (decimal.TryParse(Console.ReadLine(), out threshold) && threshold >= 0)
                    break;
                ConsoleHelper.PrintError("Invalid amount!");
            }

            var accounts = await _accountService.GetAccountsAboveBalanceAsync(threshold);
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
                    ConsoleHelper.PrintInfo("Balance", $"{a.Balance:C}");
                    ConsoleHelper.PrintDivider();
                }
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task Top5Async()
        {
            ConsoleHelper.PrintHeader("TOP 5 ACCOUNTS BY DEPOSITS");
            var accounts = await _transactionService.GetTop5AccountsByDepositsAsync();
            if (accounts.Count == 0)
            {
                ConsoleHelper.PrintError("No data found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var a in accounts)
                {
                    ConsoleHelper.PrintInfo("Account ID", a.Id.ToString());
                    ConsoleHelper.PrintInfo("Account Number", a.AccountNumber);
                    ConsoleHelper.PrintInfo("Balance", $"{a.Balance:C}");
                    ConsoleHelper.PrintDivider();
                }
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task InactiveAsync()
        {
            ConsoleHelper.PrintHeader("INACTIVE ACCOUNTS (90 DAYS)");
            var accounts = await _accountService.GetInactiveAccountsAsync();
            if (accounts.Count == 0)
            {
                ConsoleHelper.PrintError("No inactive accounts found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var a in accounts)
                {
                    ConsoleHelper.PrintInfo("Account ID", a.Id.ToString());
                    ConsoleHelper.PrintInfo("Account Number", a.AccountNumber);
                    ConsoleHelper.PrintInfo("Balance", $"{a.Balance:C}");
                    ConsoleHelper.PrintDivider();
                }
            }
            ConsoleHelper.PressAnyKey();
        }
    }
}