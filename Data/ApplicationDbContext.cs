using CompanyMasterAPI.Models;
using Microsoft.EntityFrameworkCore;

namespace CompanyMasterAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Company> Companies { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Company>(entity =>
            {
                entity.ToTable("Companies");
                entity.HasKey(e => e.CompanyId);
                entity.Property(e => e.CompanyId).ValueGeneratedOnAdd();
                entity.Property(e => e.CompanyName).IsRequired().HasMaxLength(200);
                entity.Property(e => e.CompanyLogo).HasMaxLength(500);
                entity.Property(e => e.CompanySeal).HasMaxLength(500);
                entity.Property(e => e.CompanyPhoneNumber).HasMaxLength(20);
                entity.Property(e => e.CompanyEmailId).HasMaxLength(100);
                entity.Property(e => e.SupportEmail).HasMaxLength(100);
                entity.Property(e => e.BillingEmail).HasMaxLength(100);
                entity.Property(e => e.CompanyAddress).HasMaxLength(500);
                entity.Property(e => e.Pincode).HasMaxLength(10);
                entity.Property(e => e.Website).HasMaxLength(200);
                entity.Property(e => e.GSTNumber).HasMaxLength(15);
                entity.Property(e => e.PANNumber).HasMaxLength(10);
                entity.Property(e => e.BankName).HasMaxLength(100);
                entity.Property(e => e.BankAccountNumber).HasMaxLength(50);
                entity.Property(e => e.IFSCCode).HasMaxLength(11);
                entity.Property(e => e.BranchName).HasMaxLength(100);
                entity.Property(e => e.AuthorizedSignatoryName).HasMaxLength(100);
                entity.Property(e => e.AuthorizedSignatureImage).HasMaxLength(500);
                entity.Property(e => e.CreatedDate).IsRequired();
                entity.Property(e => e.IsActive).HasDefaultValue(true);
            });
        }
    }
}
