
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
        public virtual DbSet<Book> Book {  get; set; }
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
                entity.HasOne(x => x.Books)
                .WithMany(x => x.LoanDetails)
                .HasForeignKey(k => k.BookId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LOANDETAIL_BOOK");
            });


            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(x => x.LoanHeaders)
                .WithMany(x => x.LoanDetails)
                .HasForeignKey(k => k.LoanHeaderId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_LOANDETAIL_LOANHEADER");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
