
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public partial class TemplateContext : BaseDbContext
    {
        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 
        public virtual DbSet<RefProvDistrict> RefProvDistrict { get; set; }
        public virtual DbSet<RefZipCode> RefZipCode { get; set; }
        public virtual DbSet<RefUser> RefUser { get; set; }
        public virtual DbSet<RefCurr> RefCurr { get; set; }
        public virtual DbSet<RefRole> RefRole { get; set; }
        public virtual DbSet<RefUserOfRole> RefUserOfRoles { get; set; }
        public virtual DbSet<WorkingHourSchmH> WorkingHourSchmH { get; set; }
        public virtual DbSet<WorkingHourSchmD> WorkingHourSchmD { get; set; }
        public virtual DbSet<HolidaySchmH> HolidaySchmH { get; set; }
        public virtual DbSet<HolidaySchmD> HolidaySchmD { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            #region Cascade On Delete
            var cascadeFKs = modelBuilder.Model.GetEntityTypes()
                .SelectMany(t => t.GetForeignKeys())
                .Where(fk => !fk.IsOwnership && fk.DeleteBehavior == DeleteBehavior.Cascade);
            foreach (var fk in cascadeFKs)
                fk.DeleteBehavior = DeleteBehavior.Restrict;
            #endregion

            //               Nama dari tabel fk
            modelBuilder.Entity<RefZipCode>(entity =>
            {
                // One RefProvDistrict has many RefZipCodes -> get from the virtual one
                entity.HasOne(x => x.RefProvDistricts)
                .WithMany( p => p.RefZipCodes )
                .HasForeignKey( k => k.RefProvDistrictId )
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("FK_REF_PROV_DISTRICT_REF_ZIPCODE");

            });

            modelBuilder.Entity<RefProvDistrict>(entity =>
            {
                entity.HasOne(x => x.RefProvDistrictParents)
                .WithMany(p => p.RefProvDistricts)
                .HasForeignKey(d => d.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_PROV_DISTRICT_PARENT");
            });
           
            modelBuilder.Entity<RefUserOfRole>(entity =>
            {
                entity.HasOne(x => x.RefUsers)
                .WithMany(p => p.RefUserOfRoles_RefUser)
                .HasForeignKey(k => k.RefUserId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_USER_REF_USER_OF_ROLE");

                entity.HasOne(x => x.RefRoles)
                .WithMany(p => p.RefUserOfRoles_RefRole)
                .HasForeignKey(k => k.RefRoleId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_ROLE_REF_USER_OF_ROLE");
            });

            modelBuilder.Entity<WorkingHourSchmD>(entity =>
            {
                entity.HasOne(x => x.WorkingHourSchmHs)
                .WithMany( p => p.WorkingHourSchmDs)
                .HasForeignKey(k => k.WorkingHourSchmHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WORKING_HOUR_SCHM_H_WORKING_HOUR_SCHM_D");
            });

            modelBuilder.Entity<RefMaster>(entity =>
            {
                entity.HasOne(x => x.RefMasterTypes)
                .WithMany(p => p.RefMasters)
                .HasForeignKey(k => k.RefMasterTypeCode)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_MASTER_TYPE_REF_MASTER");
            });

            modelBuilder.Entity<HolidaySchmD>(entity => { 
                entity.HasOne(x => x.HolidaySchmHs)
                .WithMany(p => p.HolidaySchmDs)
                .HasForeignKey(k => k.HolidaySchmHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_HOLIDAY_SCHM_H_HOLIDAY_SCHM_D");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
