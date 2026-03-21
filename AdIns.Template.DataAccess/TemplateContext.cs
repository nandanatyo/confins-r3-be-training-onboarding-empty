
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
        public virtual DbSet<Book> Book { get; set; }
        public virtual DbSet<LoanHeader> LoanHeader { get; set; }
        public virtual DbSet<LoanDetail> LoanDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(d => d.LoanHeaders)
                    .WithMany(p => p.LoanDetails)
                    .HasForeignKey(d => d.LoanHeaderId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_LOANDETAIL_LOANHEADER");
            });
            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(d => d.Books)
                    .WithMany(p => p.LoanDetails)
                    .HasForeignKey(d => d.BookId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_LOANDETAIL_BOOK");
            });
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
