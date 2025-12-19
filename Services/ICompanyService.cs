using CompanyMasterAPI.DTOs;

namespace CompanyMasterAPI.Services
{
    public interface ICompanyService
    {
        Task<IEnumerable<CompanyDto>> GetAllCompaniesAsync(string? searchTerm = null);
        Task<CompanyDto?> GetCompanyByIdAsync(int id);
        Task<CompanyDto> CreateCompanyAsync(CreateCompanyDto createDto);
        Task<CompanyDto?> UpdateCompanyAsync(int id, UpdateCompanyDto updateDto);
        Task<bool> DeleteCompanyAsync(int id);
        Task<bool> UpdateCompanyFilePathsAsync(int id, string? companyLogo, string? companySeal, string? authorizedSignature);
    }
}
