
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
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Category> Category { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // Define relationship yang dari inverse properties
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(a => a.Categories)
                .WithMany(a => a.Products)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
            });
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(a => a.ParentCategories)
                .WithMany(a => a.ChildCategories)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });
            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(a => a.RefIdentityTypes)
                .WithMany(a => a.Customer)
                .HasForeignKey(a => a.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_IDENTITY_TYPE_ID");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(a => a.CustomerId)
                .WithMany(a => a.CustAddress)
                .HasForeignKey(a => a.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ID");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(a => a.CustomerId)
                .WithMany(a => a.CustAddress)
                .HasForeignKey(a => a.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ID");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
