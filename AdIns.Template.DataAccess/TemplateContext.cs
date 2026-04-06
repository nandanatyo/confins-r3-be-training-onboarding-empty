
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
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<OfficeBankAcc> OfficeBankAcc { get; set; }
        public virtual DbSet<OthTrxD> OthTrxD { get; set; }
        public virtual DbSet<OthTrxH> OthTrxH { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefCurr> RefCurr { get; set; }
        public virtual DbSet<RefMaster> RefMaster { get; set; }
        public virtual DbSet<RefOffice> RefOffice { get; set; }
        public virtual DbSet<RefPaymentAlloc> RefPaymentAlloc { get; set; }


        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<MasterSequence>();
            modelBuilder.Entity<OfficeBankAcc>(e =>
            {
                e.HasOne(x => x.OfficeBankAcc_RefOffice)
                .WithMany(x => x.RefOffice_OfficeBankAccs)
                .HasForeignKey(x => x.RefOfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICEBANKACC_REFOFFICE");
                e.HasOne(x => x.OfficeBankAcc_RefCurr)
                .WithMany(x => x.RefCurr_OfficeBankAccs)
                .HasForeignKey(x => x.RefCurrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICEBANKACC_REFCURR");
                e.HasOne(x => x.OfficeBankAcc_RefBank)
                .WithMany(x => x.RefBank_OfficeBankAccs)
                .HasForeignKey(x => x.RefBankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICEBANKACC_REFBANK");
            });
            modelBuilder.Entity<OthTrxD>(e =>
            {
                e.HasOne(x => x.OthTrxD_OthTrxH)
                .WithMany(x => x.OthTrxH_OthTrxDs)
                .HasForeignKey(x => x.OthTrxHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTHTRXD_OTHTRXH");
                e.HasOne(x => x.OthTrxD_RefPaymentAlloc)
                .WithMany(x => x.RefPaymentAlloc_OthTrxDs)
                .HasForeignKey(x => x.RefPaymentAllocId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTHTRXD_REFPAYMENTALLOC");
                e.HasOne(x => x.OthTrxD_RefOffice)
                .WithMany(x => x.RefOffice_OthTrxDs)
                .HasForeignKey(x => x.RefOfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTHTRXD_REFOFFICE");
            });
            modelBuilder.Entity<OthTrxH>(e =>
            {
                e.HasOne(x => x.OthTrxH_OfficeBankAcc)
                .WithMany(x => x.OfficeBankAcc_OthTrxHs)
                .HasForeignKey(x => x.OfficeBankAccId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTHTRXH_OFFICEBANKACC");
                e.HasOne(x => x.OthTrxH_RefCurr)
                .WithMany(x => x.RefCurr_OthTrxHs)
                .HasForeignKey(x => x.RefCurrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTHTRXH_REFCURR");
            });
            modelBuilder.Entity<RefBank>();
            modelBuilder.Entity<RefCurr>();
            modelBuilder.Entity<RefMaster>();
            modelBuilder.Entity<RefOffice>();
            modelBuilder.Entity<RefPaymentAlloc>();
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
