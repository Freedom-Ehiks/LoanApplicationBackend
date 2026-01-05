using Loans.Models;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Wize.DTOs
{
    public class LoanApplicationDto
    {
        public int LoanId { get; set; }
        public string? CustomerId { get; set; }
        public string? FullName { get; set; }
        public decimal LoanAmount { get; set; }
        public string? LoanPurpose { get; set; }
        public string? RepaymentPlan { get; set; }
        public string? Duration { get; set; }
        public string? LoanStatus { get; set; }
        public string? ApprovalStatus { get; set; }
        public DateTime LoanDate { get; set; }
    }
}
