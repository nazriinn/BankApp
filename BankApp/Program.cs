using BankApp.Data;
using BankApp.Services;
using BankApp.UI;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var configuration = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json")
    .Build();

var connectionString = configuration.GetConnectionString("DefaultConnection");

var options = new DbContextOptionsBuilder<BankContext>()
    .UseSqlServer(connectionString)
    .Options;

await using var context = new BankContext(options);
await context.Database.MigrateAsync();

var customerService = new CustomerService(context);
var accountService = new AccountService(context);
var transactionService = new TransactionService(context);

var customerMenu = new CustomerMenu(customerService);
var accountMenu = new AccountMenu(accountService);
var transactionMenu = new TransactionMenu(transactionService, accountService);

var menuHandler = new MenuHandler(customerMenu, accountMenu, transactionMenu);
await menuHandler.RunAsync();
