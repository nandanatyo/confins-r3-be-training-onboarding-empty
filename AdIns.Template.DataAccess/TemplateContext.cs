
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

        public virtual DbSet<RefFamilyRelation> RefFamilyRelation { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamily { get; set; }
        public virtual DbSet<EmployeeHistory> EmployeeHistory { get; set; }
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Office> Office { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxScheme { get; set; }
        public virtual DbSet<RefTaxScheme> RefTaxScheme { get; set; }
        public virtual DbSet<RefZipcode> RefZipcode { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.EmployeeFamily_Employee)
                .WithMany(x => x.Employee_EmployeeFamily)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_EMPLOYEE");
            });

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.EmployeeFamily_RefFamilyRelation)
                .WithMany(x => x.RefFamilyRelation_EmployeeFamily)
                .HasForeignKey(k => k.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_REF_FAMILY_RELATION");
            });

            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(x => x.EmployeeHistory_Employee)
                .WithMany(x => x.Employee_EmployeeHistory)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_HISTORY_EMPLOYEE");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Employee_Office)
                .WithMany(x => x.Office_Employee)
                .HasForeignKey(k => k.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Employee_RefZipcode)
                .WithMany(x => x.RefZipcode_Employee)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_REF_ZIPCODE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.Office_RefZipcode)
                .WithMany(x => x.RefZipcode_Office)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_REF_ZIPCODE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.ParentOffice)
                .WithMany(x => x.ChildOffice)
                .HasForeignKey(k => k.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.EmpTaxScheme_Employee)
                .WithMany(x => x.Employee_EmpTaxScheme)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_EMPLOYEE");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.EmpTaxScheme_RefTaxScheme)
                .WithMany(x => x.RefTaxScheme_EmpTaxScheme)
                .HasForeignKey(k => k.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_REF_TAX_SCHEME");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }
    }
}
