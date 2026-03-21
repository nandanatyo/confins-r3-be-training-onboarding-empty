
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
        public DbSet<Book> BOOK { get; set; }
        public DbSet<LoanHeader> LOAN_HEADER { get; set; }
        public DbSet<LoanDetail> LOAN_DETAIL { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<LoanDetail>()       
            .HasOne(ld => ld.LoanDetail_LoanHeader)
            .WithMany(lh => lh.LoanHeader_LoanDetails)
            .HasForeignKey(ld => ld.LoanHeaderId)
            .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<LoanDetail>()
                .HasOne(ld => ld.LoanDetail_Book)
                .WithMany(b => b.Book_LoanDetails)
                .HasForeignKey(ld => ld.BookId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
