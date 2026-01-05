using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Loans.Models
{
    public class CustomerApplication
    {
        [Key]
        [StringLength(50)]
        public string CustomerId { get; set; } = string.Empty;

        //[Required]
        //[StringLength(50)]
        //public string CustomerId { get; set; } = string.Empty; // Will be referenced as a Foreign Key

        [Required]
        [StringLength(100)]
        public string FullName { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Date)]
        public string DateOfBirth { get; set; } = string.Empty;

        [Required]
        [StringLength(10)]
        public string Gender { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MaritalStatus { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        [StringLength(100)]
        public string Email { get; set; } = string.Empty;

        [Required]
        [StringLength(200)]
        public string Residential { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string Phone { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string EmploymentStatus { get; set; } = string.Empty;

        [StringLength(100)]
        public string EmployerName { get; set; } = string.Empty;

        [Required]
        [StringLength(20)]
        public string MonthlyIncome { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string BankAccount { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string IdentificationNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(30)]
        public string IdType { get; set; } = string.Empty;

        [Required]
        [StringLength(100)]
        public string NextOfKin { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string RelationshipOfKin { get; set; } = string.Empty;

        [Required]
        [Phone]
        [StringLength(20)]
        public string PhoneNumberOfKin { get; set; } = string.Empty;
    }
}
