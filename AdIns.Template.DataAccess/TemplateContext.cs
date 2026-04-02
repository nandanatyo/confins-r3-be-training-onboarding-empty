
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
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
