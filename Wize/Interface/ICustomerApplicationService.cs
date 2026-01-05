using Wize.DTOs;

namespace Wize.Interface
{
    public interface ICustomerApplicationService
    {
        public Task<IEnumerable<CustomerDetailsDto>> GetCustomerDetailsAsync();
        public Task<IEnumerable<CustomerApplicationDto>> GetCustomerApplicationAsync();
        public Task<IEnumerable<CustomerDetailsDto>> GetDetailsByIdAsync(string customerid);
        public Task<CustomerApplicationDto?> AddCustomerAsync(CustomerApplicationDto customer);
        public Task<bool> UpdateCustomerAsync(CustomerApplicationDto customer);
        public Task<bool> DeleteCustomerAsync(string Customerid);
    }
}
