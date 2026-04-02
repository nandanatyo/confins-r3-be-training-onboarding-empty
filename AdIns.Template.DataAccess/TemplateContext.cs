
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using DocumentFormat.OpenXml.Wordprocessing;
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
        public virtual DbSet<OfficeBankAcc> OfficeBankAcc { get; set; }
        public virtual DbSet<OthTrxH> OthTrxH { get; set; }
        public virtual DbSet<OthTrxD> OthTrxD { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefCurr> RefCurr { get; set; }
        public virtual DbSet<RefOffice> RefOffice { get; set; }
        public virtual DbSet<RefPaymentAlloc> RefPaymentAlloc { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<RefMaster> RefMaster { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<OfficeBankAcc>(e =>
            {
                e.HasOne(x => x.RefOffices)
                .WithMany(x => x.OfficeBankAccs)
                .HasForeignKey(x => x.RefOfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_BANK_ACC_REF_OFFICE");

                e.HasOne(x => x.RefCurrs)
                .WithMany(x => x.OfficeBankAccs)
                .HasForeignKey(x => x.RefCurrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_BANK_ACC_REF_CURR");

                e.HasOne(x => x.RefBanks)
                .WithMany(x => x.OfficeBankAccs)
                .HasForeignKey(x => x.RefBankId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OFFICE_BANK_ACC_REF_BANK");
            });

            modelBuilder.Entity<OthTrxH>(e =>
            {
                e.HasOne(x => x.OfficeBankAccs)
                .WithMany(x => x.OthTrxHs)
                .HasForeignKey(x => x.OfficeBankAccId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTH_TRX_H_OFFICE_BANK_ACC");

                e.HasOne(x => x.RefCurrs)
                .WithMany(x => x.OthTrxHs)
                .HasForeignKey(x => x.RefCurrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTH_TRX_H_REF_CURR");
            });

            modelBuilder.Entity<OthTrxD>(e =>
            {
                e.HasOne(x => x.OthTrxHs)
                .WithMany(x => x.OthTrxDs)
                .HasForeignKey(x => x.OthTrxHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTH_TRX_D_OTH_TRX_H");

                e.HasOne(x => x.RefOffices)
                .WithMany(x => x.OthTrxDs)
                .HasForeignKey(x => x.RefOfficeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTH_TRX_D_REF_OFFICE");

                e.HasOne(x => x.RefPaymentAllocs)
                .WithMany(x => x.OthTrxDs)
                .HasForeignKey(x => x.RefPaymentAllocId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_OTH_TRX_D_REF_PAYMENT_ALLOC");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
