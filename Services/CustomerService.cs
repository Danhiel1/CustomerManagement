using CustomerManagement.DTOs;
using CustomerManagement.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;

namespace CustomerManagement.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly AppDbContext _context;
        private readonly IMemoryCache _cache;
        public CustomerService(AppDbContext context, IMemoryCache cache)
        {
            _context = context;
            _cache = cache;
        }
        async Task<Customer> ICustomerService.AddCustomerAsync(string username, CustomerDto dto)
        {
            var customer = new Customer
            {
                CustomerName = dto.CustomerName,
                Location = dto.Location,
                Contact = dto.Contact,
                Username = username
            };
            _context.Customers.Add(customer);
            await _context.SaveChangesAsync();
            _cache.Remove($"customers_{username}");
            return customer;
        }

        async Task ICustomerService.DeleteCustomerAsync(string username, int id)
        {
            var customer = _context.Customers.FirstOrDefault(c => c.CustomerId == id && c.Username == username);
            if (customer != null)
            {
                _context.Customers.Remove(customer);
                _context.SaveChangesAsync();
                _cache.Remove($"customers_{username}");
            }
        }

        async Task<IEnumerable<Customer>> ICustomerService.GetCustomersByUserAsync(string username)
        {
            string cacheKey = $"customers_{username}";
            if (!_cache.TryGetValue(cacheKey, out IEnumerable<Customer> customers))
            {
                customers = await _context.Customers.Where(c => c.Username == username).ToListAsync();
                _cache.Set(cacheKey, customers, TimeSpan.FromMinutes(30));
            }
            return customers;
        }

        async Task ICustomerService.UpdateCustomerAsync(string username, int id, CustomerDto dto)
        {
          var customer = await _context.Customers.FirstOrDefaultAsync(c => c.CustomerId == id && c.Username == username);
            if (customer != null)
            {
                customer.CustomerName = dto.CustomerName;
                customer.Location = dto.Location;
                customer.Contact = dto.Contact;
                await _context.SaveChangesAsync();
                _cache.Remove($"customers_{username}");
            }
        }
    }
}
