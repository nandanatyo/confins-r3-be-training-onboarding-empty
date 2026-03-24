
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
        public virtual DbSet<RefZipcode> RefZipcode { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_REF_ZIPCODE");
            });

            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Offices)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.RefTaxSchemes)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(k => k.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_REF_TAX_SCHEME");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.RefZipcodes)
                .WithMany(x => x.Offices)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_REF_ZIPCODE");
            });

            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmployeeHistories)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_HISTORY_EMPLOYEE");
            });

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.RefFamilyRelations)
                .WithMany(x => x.Families)
                .HasForeignKey(k => k.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_REF_FAMILY_RELATION");
            });
            
            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.Families)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_EMPLOYEE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.ParentOffices)
                .WithMany(x => x.ChildOffices)
                .HasForeignKey(k => k.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.Employees)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_EMPLOYEE");
            });
        }

    }
}
