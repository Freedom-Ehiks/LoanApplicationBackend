using Microsoft.AspNetCore.Mvc;
using Wize.DTOs;
using Wize.Interface;

namespace Wize.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CustomerApplicationController : ControllerBase
    {
        private readonly ICustomerApplicationService _customerService;
        private readonly ILogger<CustomerApplicationController> _logger;

        public CustomerApplicationController(ICustomerApplicationService customerService, ILogger<CustomerApplicationController> logger)
        {
            _customerService = customerService;
            _logger = logger;
        }

        [HttpGet("details")]
        public async Task<IActionResult> GetCustomerDetails()
        {
            var result = await _customerService.GetCustomerDetailsAsync();
            return Ok(result);
        }

        [HttpGet("applications")]
        public async Task<IActionResult> GetAllApplications()
        {
            var result = await _customerService.GetCustomerApplicationAsync();
            return Ok(result);
        }

        [HttpGet("details/{customerId}")]
        public async Task<IActionResult> GetDetailsById(string customerId)
        {
            var result = await _customerService.GetDetailsByIdAsync(customerId);
            if (result == null)
            {
                return NotFound($"Customer with ID {customerId} not found.");
            }
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> AddCustomer([FromBody] CustomerApplicationDto customerDto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = await _customerService.AddCustomerAsync(customerDto);
            if (result == null)
                return Conflict("Customer with the same email already exists.");

            return CreatedAtAction(nameof(GetDetailsById), new { customerId = result.CustomerId }, result);
        }

        [HttpPut("{customerId}")]
        public async Task<IActionResult> UpdateCustomer(string customerId, [FromBody] CustomerApplicationDto customerDto)
        {
            if (customerDto.CustomerId != customerId)
                return BadRequest("Customer ID mismatch.");

            var updated = await _customerService.UpdateCustomerAsync(customerDto);
            if (!updated)
                return NotFound($"Customer with ID {customerId} not found.");

            return NoContent();
        }

        [HttpDelete("{customerId}")]
        public async Task<IActionResult> DeleteCustomer(string customerId)
        {
            var deleted = await _customerService.DeleteCustomerAsync(customerId);
            if (!deleted)
                return NotFound($"Customer with ID {customerId} not found.");

            return Ok($"Customer with ID {customerId} deleted.");
        }
    }
}
