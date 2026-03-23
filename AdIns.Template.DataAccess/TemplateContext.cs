
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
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
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamily { get; set; }
        public virtual DbSet<EmployeeHistory> EmployeeHistory { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxScheme { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Office> Office { get; set; }
        public virtual DbSet<RefFamilyRelation> RefFamilyRelation { get; set; }
        public virtual DbSet<RefTaxScheme> RefTaxScheme { get; set; }
        public virtual DbSet<RefZipcode> RefZipCode { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(e =>
            {
                e.HasOne(e => e.Employee_Office)
                .WithMany(e => e.Office_Employees)
                .HasForeignKey(e => e.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
                e.HasOne(e => e.Employee_RefZipcode)
                .WithMany(e => e.RefZipcode_Employees)
                .HasForeignKey(e => e.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_REFZIPCODE");
            });
            modelBuilder.Entity<EmployeeFamily>(e =>
            {
                e.HasOne(e => e.EmployeeFamily_RefFamilyRelation)
                .WithMany(e => e.RefFamilyRelation_EmployeeFamilies)
                .HasForeignKey(e => e.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEEFAMILY_REFFAMILYRELATION");
                e.HasOne(e => e.EmployeeFamily_Employee)
                .WithMany(e => e.Employee_EmployeeFamilies)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEEFAMILY_EMPLOYEE");
            });
            modelBuilder.Entity<EmployeeHistory>(e =>
            {
                e.HasOne(e => e.EmployeeHistory_Employee)
                .WithMany(e => e.Employee_EmployeeHistories)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEEHISTORY_EMPLOYEE");
            });
            modelBuilder.Entity<EmpTaxScheme>(e =>
            {
                e.HasOne(e => e.EmpTaxScheme_Employee)
                .WithMany(e => e.Employee_EmpTaxSchemes)
                .HasForeignKey(e => e.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPTAXSCHEME_EMPLOYEE");
                e.HasOne(e => e.EmpTaxScheme_RefTaxScheme)
                .WithMany(e => e.RefTaxScheme_EmpTaxSchemes)
                .HasForeignKey(e => e.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPTAXSCHEME_REFTAXSCHEME");
            });
            modelBuilder.Entity<MasterSequence>();
            modelBuilder.Entity<Office>(e =>
            {
                e.HasOne(e => e.ParentOffice)
                .WithMany(e => e.ChildOffices)
                .HasForeignKey(e => e.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PARENTOFFICE_CHILDOFFICE");
                e.HasOne(e => e.Office_RefZipcode)
                .WithMany(e => e.RefZipcode_Offices)
                .HasForeignKey(e => e.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_REFZIPCODE");
            });
            modelBuilder.Entity<RefFamilyRelation>();
            modelBuilder.Entity<RefTaxScheme>();
            modelBuilder.Entity<RefZipcode>();
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
