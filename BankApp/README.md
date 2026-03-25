# 🏦 Bank Account Management System

A console-based Bank Account Management System built with .NET 8, Entity Framework Core 8, and Microsoft SQL Server.

## 📋 Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- [Microsoft SQL Server](https://www.microsoft.com/en-us/sql-server/sql-server-downloads) (LocalDB or Developer Edition)
- [Visual Studio 2022](https://visualstudio.microsoft.com/)

## ⚙️ Configuration

1. Open `appsettings.json`
2. Update the connection string with your SQL Server instance:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=BankAppDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

## 🗄️ Running Migrations

Open **Package Manager Console** in Visual Studio and run:
```powershell
Update-Database
```

This will automatically create the database and seed it with sample data.

## 🚀 Running the Application

1. Open the solution in Visual Studio
2. Press **F5** or click **Run**
3. The console application will start with the main menu

## 📁 Project Structure
```
BankApp/
├── Data/           → DbContext and Migrations
├── Models/         → Entity classes
│   └── Enums/      → AccountType, AccountStatus, TransactionType
├── Services/       → Business logic
├── UI/             → Console menus
├── Exceptions/     → Custom exceptions
└── Program.cs      → Entry point
```

## ✨ Features

- ✅ Customer Management (Create, View, Search, Update, Delete, Restore)
- ✅ Account Management (Open, Close, View, List)
- ✅ Transactions (Deposit, Withdraw, Transfer)
- ✅ Transaction History & Summary
- ✅ Reports (Balance Threshold, Top 5, Inactive Accounts)
- ✅ Soft Delete with Global Query Filter
- ✅ Seed Data (3 customers, 5 accounts)
- ✅ Custom Exceptions (InsufficientFunds, AccountClosed)