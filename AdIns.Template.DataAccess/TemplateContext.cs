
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
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Office> Office { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamily { get; set; }
        public virtual DbSet<Employee> Employee { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxScheme { get; set; }
        public virtual DbSet<EmployeeHistory> EmployeeHistory { get; set; }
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
                entity.HasOne(x => x.RefFamilyRelations)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(fk => fk.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_REF_FAMILY_RELATION");
            });


            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(fk => fk.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_EMPLOYEE");
            });


            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeHistories)
                .HasForeignKey(fk => fk.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_HISTORY_EMPLOYEE");
            });


            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Offices)
                .WithMany(x => x.Employees)
                .HasForeignKey(fk => fk.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
            });


            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(fk => fk.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_EMPLOYEE");
            });


            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Employees)
                .HasForeignKey(fk => fk.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_REF_ZIPCODE");
            });


            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.RefTaxSchemes)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(fk => fk.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_REF_TAX_SCHEME");
            });


            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.ParentOffice)
                .WithMany(x => x.ChildOffice)
                .HasForeignKey(fk => fk.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");
            });


            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Offices)
                .HasForeignKey(fk => fk.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_REF_ZIPCODE");
            });


            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
