namespace BankApp.UI
{
    public class MenuHandler
    {
        private readonly CustomerMenu _customerMenu;
        private readonly AccountMenu _accountMenu;
        private readonly TransactionMenu _transactionMenu;

        public MenuHandler(CustomerMenu customerMenu, AccountMenu accountMenu, TransactionMenu transactionMenu)
        {
            _customerMenu = customerMenu;
            _accountMenu = accountMenu;
            _transactionMenu = transactionMenu;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("BANK ACCOUNT MANAGEMENT SYSTEM");
                ConsoleHelper.PrintMenuItem("1", "Customer Management");
                ConsoleHelper.PrintMenuItem("2", "Account Management");
                ConsoleHelper.PrintMenuItem("3", "Transactions");
                ConsoleHelper.PrintMenuItem("4", "Reports");
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintMenuItem("0", "Exit");
                ConsoleHelper.PrintPrompt("Select an option");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": await _customerMenu.RunAsync(); break;
                    case "2": await _accountMenu.RunAsync(); break;
                    case "3": await _transactionMenu.RunAsync(); break;
                    case "4": await _transactionMenu.RunReportsAsync(); break;
                    case "0":
                        ConsoleHelper.PrintSuccess("Goodbye! Have a great day!");
                        Thread.Sleep(1000);
                        return;
                    default:
                        ConsoleHelper.PrintError("Invalid option!");
                        Thread.Sleep(800);
                        break;
                }
            }
        }
    }
}