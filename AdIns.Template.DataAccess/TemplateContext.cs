using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {
        public TemplateContext(DbContextOptions<TemplateContext> options)
            : base(options)
        {
        }

        // 🔹 Register Tables
        public virtual DbSet<Book> Books { get; set; }
        public virtual DbSet<LoanHeader> LoanHeaders { get; set; }
        public virtual DbSet<LoanDetail> LoanDetails { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // 🔥 RELATIONSHIP (ADINS STYLE)

            modelBuilder.Entity<LoanDetail>(entity =>
            {
                // LoanDetail -> LoanHeader
                entity.HasOne(x => x.LoanHeader)
                    .WithMany(x => x.LoanDetails)
                    .HasForeignKey(k => k.LoanHeaderId)
                    .OnDelete(DeleteBehavior.Cascade)
                    .HasConstraintName("FK_LOAN_DETAIL_HEADER");

                // LoanDetail -> Book
                entity.HasOne(x => x.Book)
                    .WithMany(x => x.LoanDetails)
                    .HasForeignKey(k => k.BookId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_LOAN_DETAIL_BOOK");
            });

            // 🔥 APPLY DEFAULT CONFIG
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }
    }
}