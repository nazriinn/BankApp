using BankApp.Models;
using BankApp.Models.Enums;
using Microsoft.EntityFrameworkCore;

namespace BankApp.Data
{
    public class BankContext : DbContext
    {
        public BankContext(DbContextOptions<BankContext> options) : base(options) { }

        public DbSet<Customer> Customers { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Transaction> Transactions { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ===== CUSTOMER =====
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);
                entity.Property(c => c.FullName).IsRequired().HasMaxLength(150);
                entity.Property(c => c.NationalId).IsRequired().HasMaxLength(20);
                entity.Property(c => c.Email).IsRequired().HasMaxLength(100);
                entity.Property(c => c.Phone).IsRequired().HasMaxLength(20);
                entity.Property(c => c.DateOfBirth).IsRequired();
                entity.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
                entity.Property(c => c.IsDeleted).HasDefaultValue(false);

                entity.HasIndex(c => c.NationalId).IsUnique();
                entity.HasIndex(c => c.Email).IsUnique();

                // ✅ Soft Delete Global Filter
                entity.HasQueryFilter(c => !c.IsDeleted);
            });

            // ===== ACCOUNT =====
            modelBuilder.Entity<Account>(entity =>
            {
                entity.HasKey(a => a.Id);
                entity.Property(a => a.AccountNumber).IsRequired().HasMaxLength(20);
                entity.Property(a => a.AccountType).HasConversion<string>().IsRequired();
                entity.Property(a => a.Balance).HasColumnType("decimal(18,2)").HasDefaultValue(0);
                entity.Property(a => a.Status).HasConversion<string>().IsRequired();
                entity.Property(a => a.OpenedAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasIndex(a => a.AccountNumber).IsUnique();

                entity.HasOne(a => a.Customer)
                      .WithMany(c => c.Accounts)
                      .HasForeignKey(a => a.CustomerId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== TRANSACTION =====
            modelBuilder.Entity<Transaction>(entity =>
            {
                entity.HasKey(t => t.Id);
                entity.Property(t => t.Type).HasConversion<string>().IsRequired();
                entity.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(t => t.BalanceAfter).HasColumnType("decimal(18,2)").IsRequired();
                entity.Property(t => t.Description).HasMaxLength(255);
                entity.Property(t => t.OccurredAt).HasDefaultValueSql("GETUTCDATE()");

                entity.HasOne(t => t.Account)
                      .WithMany(a => a.Transactions)
                      .HasForeignKey(t => t.AccountId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(t => t.RelatedAccount)
                      .WithMany()
                      .HasForeignKey(t => t.RelatedAccountId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ===== SEED DATA =====
            modelBuilder.Entity<Customer>().HasData(
                new Customer
                {
                    Id = 1,
                    FullName = "John Smith",
                    NationalId = "AZE000000001",
                    Email = "john@bank.com",
                    Phone = "0501234567",
                    DateOfBirth = new DateTime(1985, 5, 15),
                    CreatedAt = new DateTime(2024, 1, 1),
                    IsDeleted = false
                },
                new Customer
                {
                    Id = 2,
                    FullName = "Sara Johnson",
                    NationalId = "AZE000000002",
                    Email = "sara@bank.com",
                    Phone = "0559876543",
                    DateOfBirth = new DateTime(1990, 8, 22),
                    CreatedAt = new DateTime(2024, 1, 1),
                    IsDeleted = false
                },
                new Customer
                {
                    Id = 3,
                    FullName = "Ali Mammadov",
                    NationalId = "AZE000000003",
                    Email = "ali@bank.com",
                    Phone = "0701112233",
                    DateOfBirth = new DateTime(1978, 3, 10),
                    CreatedAt = new DateTime(2024, 1, 1),
                    IsDeleted = false
                }
            );

            modelBuilder.Entity<Account>().HasData(
                new Account
                {
                    Id = 1,
                    AccountNumber = "ACC-00000001",
                    CustomerId = 1,
                    AccountType = AccountType.Checking,
                    Balance = 1500.00m,
                    Status = AccountStatus.Active,
                    OpenedAt = new DateTime(2024, 1, 15)
                },
                new Account
                {
                    Id = 2,
                    AccountNumber = "ACC-00000002",
                    CustomerId = 1,
                    AccountType = AccountType.Savings,
                    Balance = 5000.00m,
                    Status = AccountStatus.Active,
                    OpenedAt = new DateTime(2024, 1, 15)
                },
                new Account
                {
                    Id = 3,
                    AccountNumber = "ACC-00000003",
                    CustomerId = 2,
                    AccountType = AccountType.Checking,
                    Balance = 2500.00m,
                    Status = AccountStatus.Active,
                    OpenedAt = new DateTime(2024, 2, 1)
                },
                new Account
                {
                    Id = 4,
                    AccountNumber = "ACC-00000004",
                    CustomerId = 3,
                    AccountType = AccountType.Savings,
                    Balance = 10000.00m,
                    Status = AccountStatus.Active,
                    OpenedAt = new DateTime(2024, 2, 10)
                },
                new Account
                {
                    Id = 5,
                    AccountNumber = "ACC-00000005",
                    CustomerId = 3,
                    AccountType = AccountType.Checking,
                    Balance = 750.00m,
                    Status = AccountStatus.Active,
                    OpenedAt = new DateTime(2024, 3, 1)
                }
            );
        }
    }
}