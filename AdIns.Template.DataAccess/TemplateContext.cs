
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
        public virtual DbSet<LoanDetail> LoanDetail { get; set; }
        public virtual DbSet<LoanHeader> LoanHeader { get; set; }

        public virtual DbSet<MasterSequence> MasterSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();

            modelBuilder.Entity<LoanDetail>(entity =>
            {
                entity.HasOne(x => x.Loan_Detail_Loan_Header)
                    .WithMany(x => x.Loan_Header_Loan_Details)
                    .HasForeignKey(x => x.LoanHeaderId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_LOAN_DETAIL_LOAN_HEADER");

                entity.HasOne(x => x.Loan_Detail_Book)
                    .WithMany(x => x.Book_Loan_Details)
                    .HasForeignKey(x => x.BookId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_LOAN_DETAIL_BOOK");
            });
        }

    }
}
