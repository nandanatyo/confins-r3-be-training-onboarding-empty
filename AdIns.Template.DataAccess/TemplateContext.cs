
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<Product> Products { get; set; }
        public virtual DbSet<Category> Category { get; set; }

        public virtual DbSet<CustAddr> CustAddr { get; set; }

        public virtual DbSet<RefAddr> RefAddr { get; set; }

        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }

        public virtual DbSet<OrderH> OrderHs { get; set; }
        public virtual DbSet<OrderD> OrderDs { get; set; }
        public virtual DbSet<Shipping> Shippings { get; set; }
        public virtual DbSet<Wishlist> Wishlists { get; set; }
        public virtual DbSet<MasterSequence> MasterSequences { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {// relationship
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
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.RefAddrs)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(k => k.ReffAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_ADDR");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ID");
            });

            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.ReffIndentityTypes)
                .WithMany(x => x.Custs)
                .HasForeignKey(k => k.ReffIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_REF_IDENTITY_TYPE_ID");
            });

            modelBuilder.Entity<OrderH>(entity =>
            {
                entity.HasOne(x => x.Cust)
                .WithMany()
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_H_CUST");
            });

            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.OrderH)
                .WithMany(x => x.OrderDs)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });

            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_PRODUCT");
            });

            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.OrderH)
                .WithMany(x => x.Shippings)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Cust)
                .WithMany()
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUST");

                entity.HasOne(x => x.Product)
                .WithMany()
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
