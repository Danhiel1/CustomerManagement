using CustomerManagement.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace CustomerManagement.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomersController : ControllerBase
    {
        private readonly ICustomerService _customerService;
        public CustomersController(ICustomerService customerService)
        {
            _customerService = customerService;
        }
        [HttpGet]
        public async Task<IActionResult> GetCustomers()
        {
            var username = User.Identity.Name;
            var customers = await _customerService.GetCustomersByUserAsync(username);
            return Ok(customers);
        }
        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] DTOs.CustomerDto dto)
        {
            var username = User.Identity.Name;
            var customer = await _customerService.AddCustomerAsync(username, dto);
            return Ok(customer);
        }
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCustomer(int id, [FromBody] DTOs.CustomerDto dto)
        {
            var username = User.Identity.Name;
            await _customerService.UpdateCustomerAsync(username, id, dto);
            return NoContent();
        }
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCustomer(int id)
        {
            var username = User.Identity.Name;
            await _customerService.DeleteCustomerAsync(username, id);
            return NoContent();
        }
    }
}
