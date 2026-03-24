
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using AdIns.DataModel;
using System.Linq;
using AdIns.Template.DataModel;
using System.Collections.Generic;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }

        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamily { get; set; }
        public virtual DbSet<EmployeeHistory> EmployeeHistory { get; set; }
        public virtual DbSet<Office> Office { get; set; }
        public virtual DbSet<RefZipcode> RefZipcode { get; set; }
        public virtual DbSet<RefFamilyRelation> RefFamilyRelation { get; set; }
        public virtual DbSet<RefTaxScheme> RefTaxScheme { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxScheme { get; set; }

        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // OFFICE -> REF_ZIPCODE
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Offices)
                .HasForeignKey(k => k.RefZipcodeId)
                .HasConstraintName("FK_OFFICE_REFZIPCODE");
            });

            // OFFICE Parent Child (Self Reference)
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.ParentOffice)
                .WithMany(x => x.ChildOffices)
                .HasForeignKey(k => k.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");
            });

            // EMPLOYEE -> OFFICE
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Offices)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.OfficeId)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
            });

            // EMPLOYEE -> REF_ZIPCODE
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.RefZipcodeId)
                .HasConstraintName("FK_EMPLOYEE_REFZIPCODE");
            });

            // EMPLOYEE_FAMILY -> EMPLOYEE
            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(k => k.EmployeeId)
                .HasConstraintName("FK_EMPLOYEEFAMILY_EMPLOYEE");
            });

            // EMPLOYEE_FAMILY -> REF_FAMILY_RELATION
            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.RefFamilyRelations)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(k => k.RefFamilyRelationId)
                .HasConstraintName("FK_EMPLOYEEFAMILY_REFFAMILY");
            });

            // EMPLOYEE_HISTORY -> EMPLOYEE
            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeHistories)
                .HasForeignKey(k => k.EmployeeId)
                .HasConstraintName("FK_EMPLOYEEHISTORY_EMPLOYEE");
            });

            // EMP_TAX_SCHEME -> EMPLOYEE
            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeTaxSchemes)
                .HasForeignKey(k => k.EmployeeId)
                .HasConstraintName("FK_EMPTAX_EMPLOYEE");
            });

            // EMP_TAX_SCHEME -> REF_TAX_SCHEME
            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.RefTaxSchemes)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(k => k.RefTaxSchemeId)
                .HasConstraintName("FK_EMPTAX_REFTAX");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
