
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
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamilies { get; set; }
        public virtual DbSet<EmployeeHistory> EmployeeHistories { get; set; }
        public virtual DbSet<Office> Offices { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxSchemes { get; set; }

        public virtual DbSet<RefZipcode> RefZipcodes { get; set; }
        public virtual DbSet<RefTaxScheme> RefTaxSchemes { get; set; }
        public virtual DbSet<RefFamilyRelation> RefFamilyRelations { get; set; }

        public virtual DbSet<MasterSequence> MasterSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(x => x.Office)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");

                entity.HasOne(x => x.RefZipcode)
                .WithMany(x => x.Employees)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_ZIPCODE");
            });

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(x => x.Employee)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_FAMILY_EMPLOYEE");

                entity.HasOne(x => x.RefFamilyRelation)
                .WithMany(x => x.EmployeeFamilies)
                .HasForeignKey(k => k.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_FAMILY_RELATION");
            });

            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(x => x.Employee)
                .WithMany(x => x.EmployeeHistories)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_HISTORY_EMPLOYEE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(x => x.ParentOffice)
                .WithMany(x => x.ChildOffices)
                .HasForeignKey(k => k.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");

                entity.HasOne(x => x.RefZipcode)
                .WithMany(x => x.Offices)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_ZIPCODE");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(x => x.Employee)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_EMPLOYEE");

                entity.HasOne(x => x.RefTaxScheme)
                .WithMany(x => x.EmpTaxSchemes)
                .HasForeignKey(k => k.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME");
            });

            modelBuilder.Entity<Employee>()
                .Property(e => e.EmployeeStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Employee>()
                .Property(e => e.ContractStatus)
                .HasConversion<string>();

            modelBuilder.Entity<Employee>()
                .Property(e => e.AssignedStatus)
                .HasConversion<string>();

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
