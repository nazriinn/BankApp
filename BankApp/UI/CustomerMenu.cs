using BankApp.Models;
using BankApp.Services;

namespace BankApp.UI
{
    public class CustomerMenu
    {
        private readonly CustomerService _customerService;

        public CustomerMenu(CustomerService customerService)
        {
            _customerService = customerService;
        }

        public async Task RunAsync()
        {
            while (true)
            {
                ConsoleHelper.PrintHeader("CUSTOMER MANAGEMENT");
                ConsoleHelper.PrintMenuItem("1", "Add New Customer");
                ConsoleHelper.PrintMenuItem("2", "View Customer by ID");
                ConsoleHelper.PrintMenuItem("3", "Search Customer by Name");
                ConsoleHelper.PrintMenuItem("4", "Update Contact Info");
                ConsoleHelper.PrintMenuItem("5", "Delete Customer");
                ConsoleHelper.PrintMenuItem("6", "List All Customers");
                ConsoleHelper.PrintMenuItem("7", "Restore Deleted Customer");
                ConsoleHelper.PrintDivider();
                ConsoleHelper.PrintMenuItem("0", "Back");
                ConsoleHelper.PrintPrompt("Select an option");

                var input = Console.ReadLine();
                switch (input)
                {
                    case "1": await AddCustomerAsync(); break;
                    case "2": await ViewCustomerAsync(); break;
                    case "3": await SearchCustomerAsync(); break;
                    case "4": await UpdateContactAsync(); break;
                    case "5": await DeleteCustomerAsync(); break;
                    case "6": await ListCustomersAsync(); break;
                    case "7": await RestoreCustomerAsync(); break;
                    case "0": return;
                    default:
                        ConsoleHelper.PrintError("Invalid option!");
                        Thread.Sleep(800);
                        break;
                }
            }
        }

        private async Task AddCustomerAsync()
        {
            ConsoleHelper.PrintHeader("ADD NEW CUSTOMER");

            ConsoleHelper.PrintPrompt("Full Name");
            var fullName = Console.ReadLine()!;

            ConsoleHelper.PrintPrompt("National ID");
            var nationalId = Console.ReadLine()!;

            string email;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Email");
                email = Console.ReadLine()!;
                if (!string.IsNullOrWhiteSpace(email) && email.Contains('@') && email.Contains('.'))
                    break;
                ConsoleHelper.PrintError("Invalid email! Example: example@mail.com");
            }

            string phone;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Phone (min 10 digits)");
                phone = Console.ReadLine()!;
                if (phone.Length >= 10 && phone.All(char.IsDigit))
                    break;
                ConsoleHelper.PrintError("Phone must be at least 10 digits and contain only numbers!");
            }

            DateTime dob;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Date of Birth (yyyy-MM-dd)");
                if (DateTime.TryParseExact(Console.ReadLine(), "yyyy-MM-dd",
                    System.Globalization.CultureInfo.InvariantCulture,
                    System.Globalization.DateTimeStyles.None, out dob))
                    break;
                ConsoleHelper.PrintError("Invalid date! Use format: yyyy-MM-dd (example: 1995-06-15)");
            }

            try
            {
                var customer = await _customerService.CreateCustomerAsync(fullName, nationalId, email, phone, dob);
                ConsoleHelper.PrintSuccess($"Customer created successfully! ID: {customer.Id}");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task ViewCustomerAsync()
        {
            ConsoleHelper.PrintHeader("VIEW CUSTOMER");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                ConsoleHelper.PrintError("Customer not found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintInfo("ID", customer.Id.ToString());
                ConsoleHelper.PrintInfo("Full Name", customer.FullName);
                ConsoleHelper.PrintInfo("National ID", customer.NationalId);
                ConsoleHelper.PrintInfo("Email", customer.Email);
                ConsoleHelper.PrintInfo("Phone", customer.Phone);
                ConsoleHelper.PrintInfo("Date of Birth", customer.DateOfBirth.ToString("yyyy-MM-dd"));
                ConsoleHelper.PrintInfo("Accounts", customer.Accounts.Count.ToString());
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task SearchCustomerAsync()
        {
            ConsoleHelper.PrintHeader("SEARCH CUSTOMER");
            ConsoleHelper.PrintPrompt("Name");
            var name = Console.ReadLine()!;

            var customers = await _customerService.SearchCustomersByNameAsync(name);
            if (customers.Count == 0)
            {
                ConsoleHelper.PrintError("No customers found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var c in customers)
                    ConsoleHelper.PrintInfo($"[{c.Id}] {c.FullName}", $"{c.Email} | {c.Phone}");
                ConsoleHelper.PrintDivider();
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task UpdateContactAsync()
        {
            ConsoleHelper.PrintHeader("UPDATE CONTACT INFO");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            var customer = await _customerService.GetCustomerByIdAsync(id);
            if (customer == null)
            {
                ConsoleHelper.PrintError("Customer not found.");
                ConsoleHelper.PressAnyKey();
                return;
            }

            Console.WriteLine();
            ConsoleHelper.PrintInfo("Current Email", customer.Email);
            ConsoleHelper.PrintInfo("Current Phone", customer.Phone);
            Console.WriteLine();

            string email;
            while (true)
            {
                ConsoleHelper.PrintPrompt("New Email (Enter to keep current)");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    email = customer.Email;
                    break;
                }
                if (input.Contains('@') && input.Contains('.'))
                {
                    email = input;
                    break;
                }
                ConsoleHelper.PrintError("Invalid email! Example: example@mail.com");
            }

            string phone;
            while (true)
            {
                ConsoleHelper.PrintPrompt("New Phone (Enter to keep current)");
                var input = Console.ReadLine();
                if (string.IsNullOrWhiteSpace(input))
                {
                    phone = customer.Phone;
                    break;
                }
                if (input.Length >= 10 && input.All(char.IsDigit))
                {
                    phone = input;
                    break;
                }
                ConsoleHelper.PrintError("Phone must be at least 10 digits and contain only numbers!");
            }

            try
            {
                await _customerService.UpdateContactInfoAsync(id, email, phone);
                ConsoleHelper.PrintSuccess("Contact info updated successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task DeleteCustomerAsync()
        {
            ConsoleHelper.PrintHeader("DELETE CUSTOMER");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            try
            {
                await _customerService.SoftDeleteCustomerAsync(id);
                ConsoleHelper.PrintSuccess("Customer deleted successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task ListCustomersAsync()
        {
            ConsoleHelper.PrintHeader("ALL ACTIVE CUSTOMERS");

            int page;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Page number");
                if (int.TryParse(Console.ReadLine(), out page) && page > 0)
                    break;
                ConsoleHelper.PrintError("Invalid page number!");
            }

            var customers = await _customerService.GetAllActiveCustomersAsync(page);
            if (customers.Count == 0)
            {
                ConsoleHelper.PrintError("No customers found.");
            }
            else
            {
                Console.WriteLine();
                ConsoleHelper.PrintDivider();
                foreach (var c in customers)
                    ConsoleHelper.PrintInfo($"[{c.Id}] {c.FullName}", $"{c.Email} | {c.Phone}");
                ConsoleHelper.PrintDivider();
            }
            ConsoleHelper.PressAnyKey();
        }

        private async Task RestoreCustomerAsync()
        {
            ConsoleHelper.PrintHeader("RESTORE CUSTOMER");

            int id;
            while (true)
            {
                ConsoleHelper.PrintPrompt("Customer ID");
                if (int.TryParse(Console.ReadLine(), out id))
                    break;
                ConsoleHelper.PrintError("Invalid ID! Please enter a number.");
            }

            try
            {
                await _customerService.RestoreCustomerAsync(id);
                ConsoleHelper.PrintSuccess("Customer restored successfully!");
            }
            catch (Exception ex)
            {
                ConsoleHelper.PrintError(ex.Message);
            }
            ConsoleHelper.PressAnyKey();
        }
    }
}