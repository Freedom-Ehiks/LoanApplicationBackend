using AutoMapper;
using Loans.Models;
using Microsoft.EntityFrameworkCore;
using Wize.DataContext;
using Wize.DTOs;
using Wize.Interface;

namespace Wize.Services
{
    public class CustomerAppliationService:ICustomerApplicationService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<LoanApplicationService> _logger;

        public CustomerAppliationService(AppDbContext context, IMapper mapper, ILogger<LoanApplicationService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<CustomerDetailsDto>> GetCustomerDetailsAsync()
        {
            try
            {
                var customer = await _context.Customers.
                    AsNoTracking()
                    .OrderBy(x => x.FullName)
                    .ThenBy(x => x.CustomerId)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CustomerDetailsDto>>(customer);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error fetching all Customers applications.");
                throw;
            }
        }

        public async Task<IEnumerable<CustomerApplicationDto>> GetCustomerApplicationAsync()
        {
            try
            {
                var customer = await _context.Customers
                    .AsNoTracking()
                    .OrderBy(x => x.FullName)
                     .ThenBy(x => x.CustomerId)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<CustomerApplicationDto>>(customer);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error Fetching All Customers Application");
                throw;
            }
        }

        public async Task<IEnumerable<CustomerDetailsDto>> GetDetailsByIdAsync(string customerid)
        {
            try
            {
                var customer = await _context.Customers
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.CustomerId == customerid);

                return _mapper.Map<IEnumerable<CustomerDetailsDto>>(customer);
            }
            catch (Exception ex) 
            {
                _logger.LogError(ex, "Error fETCHING cUSTOMER dETIALS bY Id");
                throw;
            }
        }

        public async Task<CustomerApplicationDto?> AddCustomerAsync(CustomerApplicationDto customerDto)
        {
            try
            {
                var customerExists = await _context.Customers
                    .AnyAsync(c => c.Email == customerDto.Email);

                if (customerExists)
                {
                    _logger.LogWarning($"Customer with email {customerDto.Email} already exists.");
                    return null;
                }

                // 1. Map DTO to Customer entity and save it first
                var customerEntity = _mapper.Map<CustomerApplication>(customerDto);
                await _context.Customers.AddAsync(customerEntity);
                await _context.SaveChangesAsync();

                // 2. Now create the LoanApplication referencing the created customer
                var loanEntity = new LoanApplication
                {
                    CustomerId = customerEntity.CustomerId,
                    // Add any additional loan properties here if needed
                };
                await _context.Loans.AddAsync(loanEntity);
                await _context.SaveChangesAsync();

                // 3. Optionally map back the customer to return
                var resultDto = _mapper.Map<CustomerApplicationDto>(customerEntity);

                _logger.LogInformation($"Customer created successfully with ID {customerEntity.CustomerId}.");
                return resultDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating customer and loan application.");
                throw;
            }
        }


        public async Task<bool> UpdateCustomerAsync(CustomerApplicationDto customer)
        {
            try
            {
                var existingCustomer = await _context.Customers
                    .FirstOrDefaultAsync(x => x.CustomerId == customer.CustomerId);

                if (existingCustomer == null)
                {
                    _logger.LogWarning($"Loan with Customer ID {customer.CustomerId} not found.");
                    return false;
                }

                _mapper.Map(customer, existingCustomer);  // Ensure you're mapping properties correctly.
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan for Customer ID {customer.CustomerId} updated successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan for customer ID.");
                throw;
            }
        }

        public async Task<bool> DeleteCustomerAsync(string Customerid)
        {
            try
            {
                var customer = await _context.Customers.FindAsync(Customerid);
                if (customer == null)
                {
                    _logger.LogWarning($"Loan with ID {Customerid} not found.");
                    return false;
                }

                _context.Customers.Remove(customer);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan with ID {Customerid} deleted successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting loan with ID {Customerid}.");
                throw;
            }
        }
    }
}
