using Loans.Models;
using Wize.DTOs;

namespace Wize.Interface
{
    public interface ILoanApplicationService
    {
        Task<IEnumerable<LoanApplicationDto>> GetAllAsync();
        Task<LoanApplicationDto?> GetByCustomerIdAsync(string customerId);
        Task<IEnumerable<LoanApplicationDto>> GetByWeekAsync(DateTime dateTime);
        Task<IEnumerable<LoanApplicationDto>> GetByDateAsync(DateTime dateTime);
        Task<LoanApplyDto?> CreateAsync(LoanApplyDto loanDto);
        Task<bool> UpdateAsync(LoanApplication loanDto);
        Task<bool> UpdateAsyncCustomerId(LoanApplication loanDto);
        Task<bool> DeleteAsync(int id);
    }
}
