using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace CompanyMasterAPI.Models
{
    public class Company
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int CompanyId { get; set; }

        [Required]
        [StringLength(200)]
        public string CompanyName { get; set; } = string.Empty;

        [StringLength(500)]
        public string? CompanyLogo { get; set; }

        [StringLength(500)]
        public string? CompanySeal { get; set; }

        [StringLength(20)]
        public string? CompanyPhoneNumber { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? CompanyEmailId { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? SupportEmail { get; set; }

        [StringLength(100)]
        [EmailAddress]
        public string? BillingEmail { get; set; }

        [StringLength(500)]
        public string? CompanyAddress { get; set; }

        [StringLength(10)]
        public string? Pincode { get; set; }

        [StringLength(200)]
        [Url]
        public string? Website { get; set; }

        [StringLength(15)]
        public string? GSTNumber { get; set; }

        [StringLength(10)]
        public string? PANNumber { get; set; }

        [StringLength(100)]
        public string? BankName { get; set; }

        [StringLength(50)]
        public string? BankAccountNumber { get; set; }

        [StringLength(11)]
        public string? IFSCCode { get; set; }

        [StringLength(100)]
        public string? BranchName { get; set; }

        [StringLength(100)]
        public string? AuthorizedSignatoryName { get; set; }

        [StringLength(500)]
        public string? AuthorizedSignatureImage { get; set; }

        public DateTime CreatedDate { get; set; } = DateTime.UtcNow;

        public DateTime? ModifiedDate { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
