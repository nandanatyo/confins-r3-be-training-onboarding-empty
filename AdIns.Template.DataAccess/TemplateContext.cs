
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
        public virtual DbSet<LoanHeader> LoanHeader { get; set; }
        public virtual DbSet<LoanDetail> LoanDetail { get; set; }
        public virtual DbSet<Book> Book { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(x => x.LoanHeader)
                .WithMany(x => x.LoanDetails)
                .HasForeignKey(k => k.LoanHeaderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LOAN_DETAIL_LOAN_HEADER");
            });

            // LOAN_DETAIL → BOOK (Many to One)
            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(x => x.Book)
                .WithMany(x => x.LoanDetails)
                .HasForeignKey(k => k.BookId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LOAN_DETAIL_BOOK");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }
    }
}
