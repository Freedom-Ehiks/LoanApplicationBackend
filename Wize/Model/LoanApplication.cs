using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loans.Models
{
    public class LoanApplication
    {
        [Key]
        public int LoanId { get; set; } // Primary Key

        [Required]
        [ForeignKey(nameof(CustomerApplication))]
        [StringLength(50)]
        public string CustomerId { get; set; } = string.Empty;

        [Required] 
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Loan amount must be greater than 0.")]
        public decimal LoanAmount { get; set; }

        [Required]
        [StringLength(200)]
        public string LoanPurpose { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RepaymentPlan { get; set; } = string.Empty;

        [StringLength(50)]
        public string? RepaymentGroup { get; set; }

        [Required]
        [StringLength(20)]
        public string Duration { get; set; } = string.Empty;

        [StringLength(300)]
        public string? CollateralDetails { get; set; }

        [StringLength(300)]
        public string? CreditHistory { get; set; }

        [StringLength(50)]
        public string? LoanStatus { get; set; }

        [StringLength(50)]
        public string? LoanType { get; set; }

        [StringLength(50)]
        public string? ApprovalStatus { get; set; }

        [StringLength(100)]
        public string? ApprovedBy { get; set; }

        [DataType(DataType.Date)]
        public string? ApprovedDate { get; set; }

        [StringLength(50)]
        public string? DisbursementStatus { get; set; }

        [StringLength(100)]
        public string? DisbursedBy { get; set; }

        [DataType(DataType.Date)]
        public string? DisbursementDate { get; set; }

        [Required]
        public DateTime LoanDate { get; set; } = DateTime.Now;

        // Navigation property
        public CustomerApplication CustomerApplication { get; set; } = null!;
    }
}
