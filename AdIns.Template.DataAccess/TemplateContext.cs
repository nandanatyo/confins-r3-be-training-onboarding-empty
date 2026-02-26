using AdIns.DataAccess;
using AdIns.Template.DataModel.Entities;
using AdIns.DataAccess.Extensions;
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

        public virtual DbSet<Cust> Cust {  get; set; }
        public virtual DbSet<Product> Product { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(x => x.Categories)
                .WithMany(x => x.Products)
                .HasForeignKey(k => k.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(x => x.ParentCategories)
                .WithMany(x => x.ChildCategories)
                .HasForeignKey(k => k.ParentId)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });

            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.RefIdendityTypes)
                .WithMany(x => x.Custs)
                .HasForeignKey(k => k.RefIdendityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPES");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Addresses)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_CUST_ADDR");

                entity.HasOne(x => x.RefAddresses)
                .WithMany(x => x.CustAddresses)
                .HasForeignKey(k => k.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_ADDR_CUST_ADDR");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
