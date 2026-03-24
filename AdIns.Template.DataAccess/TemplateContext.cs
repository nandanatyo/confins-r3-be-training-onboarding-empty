
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using DocumentFormat.OpenXml.Wordprocessing;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 
        public DbSet<Employee> Employee { get; set; }
        public DbSet<EmployeeFamily> EmployeeFamily { get; set; }
        public DbSet<EmployeeHistory> EmployeeHistory { get; set; }
        public DbSet<EmpTaxScheme> EmpTaxScheme { get; set; }
        public DbSet<RefTaxScheme> RefTaxScheme { get; set; }
        public DbSet<Office> Office { get; set; }
        public DbSet<RefFamilyRelation> RefFamilyRelation { get; set; }
        public DbSet<RefZipCode> RefZipCode { get; set; }
        public DbSet<MasterSequence> MasterSequence { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
            ConfigureRelationships(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Office>()
                .HasOne(r => r.OfficeParent)
                .WithMany(r => r.ChildOffices)
                .HasForeignKey(r => r.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Office>()
                .HasOne(r => r.RefZipCode)
                .WithMany(r => r.Offices)
                .HasForeignKey(r => r.RefZipCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(r => r.Office)
                .WithMany(r => r.Employees)
                .HasForeignKey(r => r.OfficeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Employee>()
                .HasOne(r => r.RefZipCode)
                .WithMany(r => r.Employees)
                .HasForeignKey(r => r.RefZipCodeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmpTaxScheme>()
                .HasOne(r => r.Employee)
                .WithMany(r => r.EmpTaxSchemes)
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<EmpTaxScheme>()
                .HasOne(r => r.RefTaxScheme)
                .WithMany(r => r.EmpTaxSchemes)
                .HasForeignKey(r => r.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict);
            
            modelBuilder.Entity<EmployeeFamily>()
                .HasOne(r => r.Employee)
                .WithMany(r => r.EmployeeFamilies)
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<EmployeeFamily>()
                .HasOne(r => r.RefFamilyRelation)
                .WithMany(r => r.EmployeeFamilies)
                .HasForeignKey(r => r.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<EmployeeHistory>()
                .HasOne(r => r.Employee)
                .WithMany(r => r.EmployeeHistories)
                .HasForeignKey(r => r.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict);

        }
    }
}
