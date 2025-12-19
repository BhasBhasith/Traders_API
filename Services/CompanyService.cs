using CompanyMasterAPI.Data;
using CompanyMasterAPI.DTOs;
using CompanyMasterAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyMasterAPI.Services
{
    public class CompanyService : ICompanyService
    {
        private readonly ApplicationDbContext _context;

        public CompanyService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync(string? searchTerm = null)
        {
            var query = _context.Companies.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                searchTerm = searchTerm.ToLower();
                query = query.Where(c =>
                    c.CompanyName.ToLower().Contains(searchTerm) ||
                    (c.GSTNumber != null && c.GSTNumber.ToLower().Contains(searchTerm)) ||
                    (c.PANNumber != null && c.PANNumber.ToLower().Contains(searchTerm))
                );
            }

            var companies = await query.OrderByDescending(c => c.CreatedDate).ToListAsync();

            return companies.Select(c => new CompanyDto
            {
                CompanyId = c.CompanyId,
                CompanyName = c.CompanyName,
                CompanyLogo = c.CompanyLogo,
                CompanySeal = c.CompanySeal,
                CompanyPhoneNumber = c.CompanyPhoneNumber,
                CompanyEmailId = c.CompanyEmailId,
                SupportEmail = c.SupportEmail,
                BillingEmail = c.BillingEmail,
                CompanyAddress = c.CompanyAddress,
                Pincode = c.Pincode,
                Website = c.Website,
                GSTNumber = c.GSTNumber,
                PANNumber = c.PANNumber,
                BankName = c.BankName,
                BankAccountNumber = c.BankAccountNumber,
                IFSCCode = c.IFSCCode,
                BranchName = c.BranchName,
                AuthorizedSignatoryName = c.AuthorizedSignatoryName,
                AuthorizedSignatureImage = c.AuthorizedSignatureImage,
                CreatedDate = c.CreatedDate,
                ModifiedDate = c.ModifiedDate,
                IsActive = c.IsActive
            });
        }

        public async Task<CompanyDto?> GetCompanyByIdAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return null;

            return new CompanyDto
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                CompanyLogo = company.CompanyLogo,
                CompanySeal = company.CompanySeal,
                CompanyPhoneNumber = company.CompanyPhoneNumber,
                CompanyEmailId = company.CompanyEmailId,
                SupportEmail = company.SupportEmail,
                BillingEmail = company.BillingEmail,
                CompanyAddress = company.CompanyAddress,
                Pincode = company.Pincode,
                Website = company.Website,
                GSTNumber = company.GSTNumber,
                PANNumber = company.PANNumber,
                BankName = company.BankName,
                BankAccountNumber = company.BankAccountNumber,
                IFSCCode = company.IFSCCode,
                BranchName = company.BranchName,
                AuthorizedSignatoryName = company.AuthorizedSignatoryName,
                AuthorizedSignatureImage = company.AuthorizedSignatureImage,
                CreatedDate = company.CreatedDate,
                ModifiedDate = company.ModifiedDate,
                IsActive = company.IsActive
            };
        }

        public async Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto)
        {
            var company = new Company
            {
                CompanyName = createDto.CompanyName,
                CompanyPhoneNumber = createDto.CompanyPhoneNumber,
                CompanyEmailId = createDto.CompanyEmailId,
                SupportEmail = createDto.SupportEmail,
                BillingEmail = createDto.BillingEmail,
                CompanyAddress = createDto.CompanyAddress,
                Pincode = createDto.Pincode,
                Website = createDto.Website,
                GSTNumber = createDto.GSTNumber,
                PANNumber = createDto.PANNumber,
                BankName = createDto.BankName,
                BankAccountNumber = createDto.BankAccountNumber,
                IFSCCode = createDto.IFSCCode,
                BranchName = createDto.BranchName,
                AuthorizedSignatoryName = createDto.AuthorizedSignatoryName,
                CreatedDate = DateTime.UtcNow,
                IsActive = createDto.IsActive
            };

            _context.Companies.Add(company);
            await _context.SaveChangesAsync();

            return new CompanyDto
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                CompanyLogo = company.CompanyLogo,
                CompanySeal = company.CompanySeal,
                CompanyPhoneNumber = company.CompanyPhoneNumber,
                CompanyEmailId = company.CompanyEmailId,
                SupportEmail = company.SupportEmail,
                BillingEmail = company.BillingEmail,
                CompanyAddress = company.CompanyAddress,
                Pincode = company.Pincode,
                Website = company.Website,
                GSTNumber = company.GSTNumber,
                PANNumber = company.PANNumber,
                BankName = company.BankName,
                BankAccountNumber = company.BankAccountNumber,
                IFSCCode = company.IFSCCode,
                BranchName = company.BranchName,
                AuthorizedSignatoryName = company.AuthorizedSignatoryName,
                AuthorizedSignatureImage = company.AuthorizedSignatureImage,
                CreatedDate = company.CreatedDate,
                ModifiedDate = company.ModifiedDate,
                IsActive = company.IsActive
            };
        }

        public async Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto updateDto)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return null;

            company.CompanyName = updateDto.CompanyName;
            company.CompanyPhoneNumber = updateDto.CompanyPhoneNumber;
            company.CompanyEmailId = updateDto.CompanyEmailId;
            company.SupportEmail = updateDto.SupportEmail;
            company.BillingEmail = updateDto.BillingEmail;
            company.CompanyAddress = updateDto.CompanyAddress;
            company.Pincode = updateDto.Pincode;
            company.Website = updateDto.Website;
            company.GSTNumber = updateDto.GSTNumber;
            company.PANNumber = updateDto.PANNumber;
            company.BankName = updateDto.BankName;
            company.BankAccountNumber = updateDto.BankAccountNumber;
            company.IFSCCode = updateDto.IFSCCode;
            company.BranchName = updateDto.BranchName;
            company.AuthorizedSignatoryName = updateDto.AuthorizedSignatoryName;
            company.ModifiedDate = DateTime.UtcNow;
            company.IsActive = updateDto.IsActive;

            await _context.SaveChangesAsync();

            return new CompanyDto
            {
                CompanyId = company.CompanyId,
                CompanyName = company.CompanyName,
                CompanyLogo = company.CompanyLogo,
                CompanySeal = company.CompanySeal,
                CompanyPhoneNumber = company.CompanyPhoneNumber,
                CompanyEmailId = company.CompanyEmailId,
                SupportEmail = company.SupportEmail,
                BillingEmail = company.BillingEmail,
                CompanyAddress = company.CompanyAddress,
                Pincode = company.Pincode,
                Website = company.Website,
                GSTNumber = company.GSTNumber,
                PANNumber = company.PANNumber,
                BankName = company.BankName,
                BankAccountNumber = company.BankAccountNumber,
                IFSCCode = company.IFSCCode,
                BranchName = company.BranchName,
                AuthorizedSignatoryName = company.AuthorizedSignatoryName,
                AuthorizedSignatureImage = company.AuthorizedSignatureImage,
                CreatedDate = company.CreatedDate,
                ModifiedDate = company.ModifiedDate,
                IsActive = company.IsActive
            };
        }

        public async Task<bool> DeleteCompanyAsync(int id)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return false;

            // Soft delete
            company.IsActive = false;
            company.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }

        public async Task<bool> UpdateCompanyFilePathsAsync(int id, string? companyLogo, string? companySeal, string? authorizedSignature)
        {
            var company = await _context.Companies.FindAsync(id);
            if (company == null) return false;

            if (!string.IsNullOrEmpty(companyLogo))
                company.CompanyLogo = companyLogo;
            
            if (!string.IsNullOrEmpty(companySeal))
                company.CompanySeal = companySeal;
            
            if (!string.IsNullOrEmpty(authorizedSignature))
                company.AuthorizedSignatureImage = authorizedSignature;

            company.ModifiedDate = DateTime.UtcNow;
            await _context.SaveChangesAsync();

            return true;
        }
    }
}
