using AutoMapper;
using Loans.Models;
using Microsoft.EntityFrameworkCore;
using Wize.DataContext;
using Wize.DTOs;
using Wize.Interface;
using Microsoft.Extensions.Logging;

namespace Wize.Services
{
    public class LoanApplicationService : ILoanApplicationService
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;
        private readonly ILogger<LoanApplicationService> _logger;

        public LoanApplicationService(AppDbContext context, IMapper mapper, ILogger<LoanApplicationService> logger)
        {
            _context = context;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<IEnumerable<LoanApplicationDto>> GetAllAsync()
        {
            try
            {
                var loans = await _context.Loans
                    .AsNoTracking()
                    .OrderBy(x => x.FullName)
                    .ThenBy(x => x.CustomerId)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<LoanApplicationDto>>(loans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching all loan applications.");
                throw;
            }
        }

        public async Task<LoanApplicationDto?> GetByCustomerIdAsync(string customerId)
        {
            try
            {
                var loan = await _context.Loans
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.CustomerId == customerId);

                return _mapper.Map<LoanApplicationDto>(loan);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching loan for customer ID: {customerId}");
                throw;
            }
        }

        public async Task<IEnumerable<LoanApplicationDto>> GetByWeekAsync(DateTime dateTime)
        {
            try
            {
                var startOfWeek = dateTime.Date.AddDays(-(int)dateTime.DayOfWeek + (int)DayOfWeek.Monday);
                var endOfWeek = startOfWeek.AddDays(6);

                var loans = await _context.Loans
                    .AsNoTracking()
                    .Where(x => x.LoanDate.Date >= startOfWeek && x.LoanDate.Date <= endOfWeek)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<LoanApplicationDto>>(loans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching loans for the specified week.");
                throw;
            }
        }

        public async Task<IEnumerable<LoanApplicationDto>> GetByDateAsync(DateTime dateTime)
        {
            try
            {
                var loans = await _context.Loans
                    .AsNoTracking()
                    .Where(x => x.LoanDate == dateTime)
                    .ToListAsync();

                return _mapper.Map<IEnumerable<LoanApplicationDto>>(loans);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error fetching loans for the specified date: {dateTime.ToShortDateString()}");
                throw;
            }
        }

        public async Task<LoanApplyDto?> CreateAsync(LoanApplyDto loanDto)
        {
            try
            {
                var customerExist = await _context.Customers
                    .AnyAsync(x => x.CustomerId == loanDto.CustomerId);

                if (!customerExist)
                {
                    _logger.LogWarning($"Customer with ID {loanDto.CustomerId} does not exist.");
                    return null;
                }

                var loanApplication = _mapper.Map<LoanApplication>(loanDto);
                await _context.Loans.AddAsync(loanApplication);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan application created successfully for customer {loanDto.CustomerId}.");
                return loanDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating loan application.");
                throw;
            }
        }

        public async Task<bool> UpdateAsync(LoanApplication loanDto)
        {
            try
            {
                var existingLoan = await _context.Loans.FindAsync(loanDto.LoanId);
                if (existingLoan == null)
                {
                    _logger.LogWarning($"Loan with ID {loanDto.LoanId} not found.");
                    return false;
                }

                _mapper.Map(loanDto, existingLoan);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan with ID {loanDto.LoanId} updated successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan application.");
                throw;
            }
        }

        public async Task<bool> UpdateAsyncCustomerId(LoanApplication loanDto)
        {
            try
            {
                var existingLoan = await _context.Loans
                    .FirstOrDefaultAsync(x => x.CustomerId == loanDto.CustomerId);

                if (existingLoan == null)
                {
                    _logger.LogWarning($"Loan with Customer ID {loanDto.CustomerId} not found.");
                    return false;
                }

                _mapper.Map(loanDto, existingLoan);  // Ensure you're mapping properties correctly.
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan for Customer ID {loanDto.CustomerId} updated successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating loan for customer ID.");
                throw;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var loan = await _context.Loans.FindAsync(id);
                if (loan == null)
                {
                    _logger.LogWarning($"Loan with ID {id} not found.");
                    return false;
                }

                _context.Loans.Remove(loan);
                await _context.SaveChangesAsync();

                _logger.LogInformation($"Loan with ID {id} deleted successfully.");
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error deleting loan with ID {id}.");
                throw;
            }
        }
    }
}
