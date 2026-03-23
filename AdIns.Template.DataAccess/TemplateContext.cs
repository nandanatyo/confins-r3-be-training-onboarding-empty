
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
        public virtual DbSet<RefZipCode> RefZipCode { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(e => e.Office)
                    .WithMany(o => o.Employees)
                    .HasForeignKey(e => e.OfficeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_EMPLOYEE_OFFICE");
                entity.HasOne(e => e.RefZipCode)
                    .WithMany(z => z.Employees)
                    .HasForeignKey(e => e.RefZipCodeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_EMPLOYEE_REFZIPCODE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(o => o.RefZipCode)
                      .WithMany(z => z.Offices)
                      .HasForeignKey(o => o.RefZipCodeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_OFFICE_REFZIPCODE");

                entity.HasOne(o => o.ParentOffice)
                      .WithMany(o => o.ChildOffices)
                      .HasForeignKey(o => o.OfficeParentId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_OFFICE_PARENTOFFICE");
            });

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(ef => ef.Employee)
                      .WithMany(e => e.EmployeeFamilies)
                      .HasForeignKey(ef => ef.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_EMPLOYEEFAMILY_EMPLOYEE");

                entity.HasOne(ef => ef.RefFamilyRelation)
                      .WithMany(rfr => rfr.EmployeeFamilies)
                      .HasForeignKey(ef => ef.RefFamilyRelationId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_EMPLOYEEFAMILY_REFFAMILYRELATION");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(ets => ets.Employee)
                      .WithMany(e => e.EmpTaxSchemes)
                      .HasForeignKey(ets => ets.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_EMPTAXSCHEME_EMPLOYEE");

                entity.HasOne(ets => ets.RefTaxScheme)
                      .WithMany(rts => rts.EmpTaxSchemes)
                      .HasForeignKey(ets => ets.RefTaxSchemeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_EMPTAXSCHEME_REFTAXSCHEME");
            });

            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(eh => eh.Employee)
                      .WithMany(e => e.EmployeeHistories)
                      .HasForeignKey(eh => eh.EmployeeId)
                      .OnDelete(DeleteBehavior.Restrict)
                      .HasConstraintName("FK_EMPLOYEEHISTORY_EMPLOYEE");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
