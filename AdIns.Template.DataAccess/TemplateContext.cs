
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
        public virtual DbSet<EmployeeHistory> EmployeeHistories { get; set; }
        public virtual DbSet<EmployeeFamily> EmployeeFamilies { get; set; }
        public virtual DbSet<EmpTaxScheme> EmpTaxSchemes { get; set; }

        public virtual DbSet<Office> Offices { get; set; }

        public virtual DbSet<RefZipcode> RefZipcodes { get; set; }
        public virtual DbSet<RefFamilyRelation> RefFamilyRelations { get; set; }
        public virtual DbSet<RefTaxScheme> RefTaxSchemes { get; set; }

        public virtual DbSet<MasterSequence> MasterSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // RELATIONSHIP
            modelBuilder.Entity<Employee>(entity =>
            {
                // Employee → Office
                entity.HasOne(x => x.Offices)
                    .WithMany(x => x.Employees)
                    .HasForeignKey(x => x.OfficeId)
                    .OnDelete(DeleteBehavior.SetNull)
                    .HasConstraintName("FK_EMPLOYEE_OFFICE");

                // Employee → RefZipcode
                entity.HasOne(x => x.RefZipcodes)
                    .WithMany(x => x.Employees)
                    .HasForeignKey(x => x.RefZipcodeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_EMPLOYEE_ZIPCODE");
            });

            modelBuilder.Entity<Office>(entity =>
            {
                // Self relation (Parent - Child)
                entity.HasOne(x => x.ParentOffice)
                    .WithMany(x => x.ChildOffices)
                    .HasForeignKey(x => x.OfficeParentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_OFFICE_PARENT");

                // Office → RefZipcode
                entity.HasOne(x => x.RefZipcodes)
                    .WithMany(x => x.Offices)
                    .HasForeignKey(x => x.RefZipcodeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_OFFICE_ZIPCODE");
            });

            modelBuilder.Entity<EmployeeFamily>(entity =>
            {
                // Employee → EmployeeFamily
                entity.HasOne(x => x.Employees)
                    .WithMany(x => x.EmployeeFamilies)
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_EMP_FAMILY_EMPLOYEE");

                // RefFamilyRelation → EmployeeFamily
                entity.HasOne(x => x.RefFamilyRelations)
                    .WithMany(x => x.EmployeeFamilies)
                    .HasForeignKey(x => x.RefFamilyRelationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_EMP_FAMILY_RELATION");
            });

            modelBuilder.Entity<EmployeeHistory>(entity =>
            {
                // Employee → EmployeeHistory
                entity.HasOne(x => x.Employees)
                    .WithMany(x => x.EmployeeHistories)
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_EMP_HISTORY_EMPLOYEE");
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                // Employees → EmpTaxScheme
                entity.HasOne(x => x.Employees)
                    .WithMany(x => x.EmpTaxSchemes)
                    .HasForeignKey(x => x.EmployeeId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_EMP_TAX_EMPLOYEE");

                // RefTaxScheme → EmpTaxScheme
                entity.HasOne(x => x.RefTaxSchemes)
                    .WithMany(x => x.EmpTaxSchemes)
                    .HasForeignKey(x => x.RefTaxSchemeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_EMP_TAX_REF");
            });

            // CONSTRAINT
            modelBuilder.Entity<Employee>(entity =>
            {
                entity.HasIndex(x => x.EmployeeCode).IsUnique();
                entity.HasIndex(x => x.KtpNo).IsUnique();
            });

            modelBuilder.Entity<Office>(entity =>
            {
                entity.HasIndex(x => x.OfficeCode).IsUnique();
            });

            modelBuilder.Entity<MasterSequence>(entity =>
            {
                entity.HasIndex(x => x.MasterSeqCode).IsUnique();
            });

            modelBuilder.Entity<EmpTaxScheme>(entity =>
            {
                entity.HasIndex(x => new { x.EmployeeId, x.RefTaxSchemeId })
                    .IsUnique();
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
