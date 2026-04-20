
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
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(o => o.ParentOffice)
                .WithMany(c => c.ChildrenOffices)
                .HasForeignKey(k => k.OfficeParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_PARENT");
            });
            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasOne(z => z.OfficeZipcode)
                .WithMany(o => o.ZipcodeOffices)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_ZIPCODE");
            });
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(o => o.EmpsOffice)
                .WithMany(e => e.OfficeEmployees)
                .HasForeignKey(k => k.OfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_OFFICE");
            });
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasOne(z => z.EmpsZipcode)
                .WithMany(e => e.ZipcodeEmployees)
                .HasForeignKey(k => k.RefZipcodeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_ZIPCODE");
            });
            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(fr => fr.FamilyRelation)
                .WithMany(ef => ef.EmpFamilyRelations)
                .HasForeignKey(k => k.RefFamilyRelationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_REF_FAMILY_RELATION");
            });
            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                entity.HasOne(e => e.EmpFamily)
                .WithMany(ef => ef.EmployeeFamilies)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_FAMILY_EMPLOYEE");
            });
            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                entity.HasOne(e => e.EmpHistory)
                .WithMany(eh => eh.EmployeeHistories)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMPLOYEE_HISTORY_EMPLOYEE");
            });
            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(e => e.EmployeeTaxScheme)
                .WithMany(ets => ets.EmpTaxSchemes)
                .HasForeignKey(k => k.EmployeeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_EMPLOYEE");
            });
            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasOne(rts => rts.TaxationScheme)
                .WithMany(ets => ets.TaxSchemes)
                .HasForeignKey(k => k.RefTaxSchemeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_EMP_TAX_SCHEME_REF_TAX_SCHEME");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
