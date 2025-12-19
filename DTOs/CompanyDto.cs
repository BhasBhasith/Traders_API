namespace CompanyMasterAPI.DTOs
{
    public class CompanyDto
    {
        public int CompanyId { get; set; }
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyLogo { get; set; }
        public string? CompanySeal { get; set; }
        public string? CompanyPhoneNumber { get; set; }
        public string? CompanyEmailId { get; set; }
        public string? SupportEmail { get; set; }
        public string? BillingEmail { get; set; }
        public string? CompanyAddress { get; set; }
        public string? Pincode { get; set; }
        public string? Website { get; set; }
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? BranchName { get; set; }
        public string? AuthorizedSignatoryName { get; set; }
        public string? AuthorizedSignatureImage { get; set; }
        public DateTime CreatedDate { get; set; }
        public DateTime? ModifiedDate { get; set; }
        public bool IsActive { get; set; }
    }

    public class CreateCompanyDto
    {
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyPhoneNumber { get; set; }
        public string? CompanyEmailId { get; set; }
        public string? SupportEmail { get; set; }
        public string? BillingEmail { get; set; }
        public string? CompanyAddress { get; set; }
        public string? Pincode { get; set; }
        public string? Website { get; set; }
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? BranchName { get; set; }
        public string? AuthorizedSignatoryName { get; set; }
        public bool IsActive { get; set; } = true;
    }

    public class UpdateCompanyDto
    {
        public string CompanyName { get; set; } = string.Empty;
        public string? CompanyPhoneNumber { get; set; }
        public string? CompanyEmailId { get; set; }
        public string? SupportEmail { get; set; }
        public string? BillingEmail { get; set; }
        public string? CompanyAddress { get; set; }
        public string? Pincode { get; set; }
        public string? Website { get; set; }
        public string? GSTNumber { get; set; }
        public string? PANNumber { get; set; }
        public string? BankName { get; set; }
        public string? BankAccountNumber { get; set; }
        public string? IFSCCode { get; set; }
        public string? BranchName { get; set; }
        public string? AuthorizedSignatoryName { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
