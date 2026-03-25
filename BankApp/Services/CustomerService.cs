using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BankApp.Data;
using BankApp.Models;
using Microsoft.EntityFrameworkCore;


namespace BankApp.Services
{
    public class CustomerService
    {
        private readonly BankContext _context;

        public CustomerService(BankContext context)
        {
            _context = context;
        }

        public async Task<Customer> CreateCustomerAsync(string fullName, string nationalId, string email, string phone, DateTime dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                throw new Exception("Full name cannot be empty.");
            if (string.IsNullOrWhiteSpace(nationalId))
                throw new Exception("National ID cannot be empty.");
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new Exception("Invalid email address.");
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
                throw new Exception("Phone number must be at least 10 digits.");
            if (dateOfBirth > DateTime.UtcNow.AddYears(-18))
                throw new Exception("Customer must be at least 18 years old.");

            var exists = await _context.Customers
                .AnyAsync(c => c.NationalId == nationalId || c.Email == email);
            if (exists)
                throw new Exception("A customer with this National ID or Email already exists.");

            var customer = new Customer
            {
                FullName = fullName,
                NationalId = nationalId,
                Email = email,
                Phone = phone,
                DateOfBirth = dateOfBirth
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            return customer;
        }

        public async Task<Customer?> GetCustomerByIdAsync(int id)
        {
            return await _context.Customers
                .AsNoTracking()
                .Include(c => c.Accounts)
                .FirstOrDefaultAsync(c => c.Id == id && !c.IsDeleted);
        }

        public async Task<List<Customer>> SearchCustomersByNameAsync(string name)
        {
            return await _context.Customers
                .AsNoTracking()
                .Where(c => c.FullName.Contains(name) && !c.IsDeleted)
                .ToListAsync();
        }

        public async Task<List<Customer>> GetAllActiveCustomersAsync(int page = 1, int pageSize = 10)
        {
            return await _context.Customers
                .AsNoTracking()
                .Where(c => !c.IsDeleted)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task UpdateContactInfoAsync(int id, string email, string phone)
        {
            if (string.IsNullOrWhiteSpace(email) || !email.Contains("@"))
                throw new Exception("Invalid email address.");
            if (string.IsNullOrWhiteSpace(phone) || phone.Length < 10)
                throw new Exception("Phone number must be at least 10 digits.");

            var customer = await _context.Customers.FindAsync(id);
            if (customer == null || customer.IsDeleted)
                throw new Exception("Customer not found.");

            var exists = await _context.Customers
                .AnyAsync(c => c.Email == email && c.Id != id);
            if (exists)
                throw new Exception("This email is already in use.");

            customer.Email = email;
            customer.Phone = phone;
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null || customer.IsDeleted)
                throw new Exception("Customer not found.");

            customer.IsDeleted = true;
            await _context.SaveChangesAsync();
        }
        public async Task RestoreCustomerAsync(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                throw new Exception("Customer not found.");
            if (!customer.IsDeleted)
                throw new Exception("Customer is already active.");

            customer.IsDeleted = false;
            await _context.SaveChangesAsync();
        }
    }
}