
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
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // Define relationship yang dari inverse properties
            // Product
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(a => a.Categories)
                .WithMany(a => a.Products)
                .HasForeignKey(a => a.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            // Category
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(a => a.ParentCategories)
                .WithMany(a => a.ChildCategories)
                .HasForeignKey(a => a.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });

            // Cust
            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(a => a.RefIdentityTypes)
                .WithMany(a => a.Customer)
                .HasForeignKey(a => a.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUSTOMER_REF_IDENTITY_TYPE");
            });

            // CustAddr
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(a => a.Customer)
                .WithMany(a => a.CustAddress)
                .HasForeignKey(a => a.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_CUSTOMER");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(a => a.RefAddress)
                .WithMany(a => a.CustAddress)
                .HasForeignKey(a => a.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_REF_ADDR");
            });

            // Wishlist
            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(a => a.Products)
                .WithMany(a => a.Wishlists)
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });
            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(a => a.Customer)
                .WithMany(a => a.Wishlists)
                .HasForeignKey(a => a.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUSTOMER");
            });

            // Order D
            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(a => a.OrderHeader)
                .WithMany(a => a.OrderDetail)
                .HasForeignKey(a => a.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });
            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(a => a.Products)
                .WithMany(a => a.OrderDetail)
                .HasForeignKey(a => a.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_PRODUCT");
            });

            // Order H
            modelBuilder.Entity<OrderH>(entity =>
            {
                entity.HasOne(a => a.Customer)
                .WithMany(a => a.OrderHeader)
                .HasForeignKey(a => a.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_H_CUSTOMER");
            });

            // Shipping
            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(a => a.OrderHeader)
                .WithMany(a => a.Shippings)
                .HasForeignKey(a => a.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
