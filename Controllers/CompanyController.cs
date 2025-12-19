using CompanyMasterAPI.DTOs;
using CompanyMasterAPI.Services;
using Microsoft.AspNetCore.Mvc;

namespace CompanyMasterAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CompanyController : ControllerBase
    {
        private readonly ICompanyService _companyService;
        private readonly IWebHostEnvironment _environment;
        private readonly ILogger<CompanyController> _logger;

        public CompanyController(
            ICompanyService companyService,
            IWebHostEnvironment environment,
            ILogger<CompanyController> logger)
        {
            _companyService = companyService;
            _environment = environment;
            _logger = logger;
        }

        // GET: api/company
        [HttpGet]
        public async Task<ActionResult<IEnumerable<CompanyDto>>> GetCompanies([FromQuery] string? search = null)
        {
            try
            {
                var companies = await _companyService.GetAllCompaniesAsync(search);
                return Ok(companies);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving companies");
                return StatusCode(500, "An error occurred while retrieving companies");
            }
        }

        // GET: api/company/5
        [HttpGet("{id}")]
        public async Task<ActionResult<CompanyDto>> GetCompany(int id)
        {
            try
            {
                var company = await _companyService.GetCompanyByIdAsync(id);
                if (company == null)
                {
                    return NotFound($"Company with ID {id} not found");
                }
                return Ok(company);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving company {CompanyId}", id);
                return StatusCode(500, "An error occurred while retrieving the company");
            }
        }

        // POST: api/company
        [HttpPost]
        public async Task<ActionResult<CompanyDto>> CreateCompany([FromForm] IFormCollection form)
        {
            try
            {
                var createDto = new CreateCompanyDto
                {
                    CompanyName = form["companyName"].ToString(),
                    CompanyPhoneNumber = form["companyPhoneNumber"].ToString(),
                    CompanyEmailId = form["companyEmailId"].ToString(),
                    SupportEmail = form["supportEmail"].ToString(),
                    BillingEmail = form["billingEmail"].ToString(),
                    CompanyAddress = form["companyAddress"].ToString(),
                    Pincode = form["pincode"].ToString(),
                    Website = form["website"].ToString(),
                    GSTNumber = form["gstNumber"].ToString(),
                    PANNumber = form["panNumber"].ToString(),
                    BankName = form["bankName"].ToString(),
                    BankAccountNumber = form["bankAccountNumber"].ToString(),
                    IFSCCode = form["ifscCode"].ToString(),
                    BranchName = form["branchName"].ToString(),
                    AuthorizedSignatoryName = form["authorizedSignatoryName"].ToString(),
                    IsActive = form["isActive"].ToString() != "false"
                };

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var company = await _companyService.CreateCompanyAsync(createDto);

                // Handle file uploads
                await HandleFileUploads(company.CompanyId, form.Files);

                // Reload company with updated file paths
                company = await _companyService.GetCompanyByIdAsync(company.CompanyId);

                return CreatedAtAction(nameof(GetCompany), new { id = company.CompanyId }, company);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating company");
                return StatusCode(500, "An error occurred while creating the company");
            }
        }

        // PUT: api/company/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCompany(int id, [FromForm] IFormCollection form)
        {
            try
            {
                var updateDto = new UpdateCompanyDto
                {
                    CompanyName = form["companyName"].ToString(),
                    CompanyPhoneNumber = form["companyPhoneNumber"].ToString(),
                    CompanyEmailId = form["companyEmailId"].ToString(),
                    SupportEmail = form["supportEmail"].ToString(),
                    BillingEmail = form["billingEmail"].ToString(),
                    CompanyAddress = form["companyAddress"].ToString(),
                    Pincode = form["pincode"].ToString(),
                    Website = form["website"].ToString(),
                    GSTNumber = form["gstNumber"].ToString(),
                    PANNumber = form["panNumber"].ToString(),
                    BankName = form["bankName"].ToString(),
                    BankAccountNumber = form["bankAccountNumber"].ToString(),
                    IFSCCode = form["ifscCode"].ToString(),
                    BranchName = form["branchName"].ToString(),
                    AuthorizedSignatoryName = form["authorizedSignatoryName"].ToString(),
                    IsActive = form["isActive"].ToString() != "false"
                };

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var company = await _companyService.UpdateCompanyAsync(id, updateDto);
                if (company == null)
                {
                    return NotFound($"Company with ID {id} not found");
                }

                // Handle file uploads
                await HandleFileUploads(id, form.Files);

                // Reload company with updated file paths
                company = await _companyService.GetCompanyByIdAsync(id);

                return Ok(company);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating company {CompanyId}", id);
                return StatusCode(500, "An error occurred while updating the company");
            }
        }

        // DELETE: api/company/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCompany(int id)
        {
            try
            {
                var result = await _companyService.DeleteCompanyAsync(id);
                if (!result)
                {
                    return NotFound($"Company with ID {id} not found");
                }
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting company {CompanyId}", id);
                return StatusCode(500, "An error occurred while deleting the company");
            }
        }

        private async Task HandleFileUploads(int companyId, IFormFileCollection files)
        {
            if (files == null || files.Count == 0) return;

            var uploadsPath = Path.Combine(_environment.WebRootPath, "uploads", "companies", companyId.ToString());
            Directory.CreateDirectory(uploadsPath);

            string? logoPath = null;
            string? sealPath = null;
            string? signaturePath = null;

            foreach (var file in files)
            {
                if (file.Length > 0)
                {
                    // Use the form field name to identify the file type
                    var fieldName = file.Name.ToLower();
                    var savedPath = await SaveFile(file, uploadsPath, fieldName);
                    
                    if (fieldName == "companylogo")
                    {
                        logoPath = savedPath;
                    }
                    else if (fieldName == "companyseal")
                    {
                        sealPath = savedPath;
                    }
                    else if (fieldName == "authorizedsignature")
                    {
                        signaturePath = savedPath;
                    }
                }
            }

            // Update file paths in database
            if (logoPath != null || sealPath != null || signaturePath != null)
            {
                await _companyService.UpdateCompanyFilePathsAsync(companyId, logoPath, sealPath, signaturePath);
            }
        }

        private async Task<string> SaveFile(IFormFile file, string uploadsPath, string prefix)
        {
            var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".pdf" };
            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();

            if (!allowedExtensions.Contains(extension))
            {
                throw new ArgumentException($"File type {extension} is not allowed");
            }

            var fileName = $"{prefix}_{DateTime.UtcNow:yyyyMMddHHmmss}{extension}";
            var filePath = Path.Combine(uploadsPath, fileName);
            var relativePath = $"/uploads/companies/{Path.GetFileName(uploadsPath)}/{fileName}";

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return relativePath;
        }

    }
}
