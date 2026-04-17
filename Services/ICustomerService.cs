using CustomerManagement.DTOs;
using CustomerManagement.Models;

namespace CustomerManagement.Services
{
    public interface ICustomerService
    {
        Task<IEnumerable<Customer>> GetCustomersByUserAsync(string username);
        Task<Customer> AddCustomerAsync(string username, CustomerDto dto);
        Task UpdateCustomerAsync(string username, int id, CustomerDto dto);
        Task  DeleteCustomerAsync(string username, int id);
    }
}
