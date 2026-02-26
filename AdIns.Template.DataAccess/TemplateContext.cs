
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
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
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<Wishlist> Wishlist{ get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }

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
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });

            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.RefIdentityTypes)
                .WithMany(x => x.Custs)
                .HasForeignKey(k => k.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPE");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_CUST");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.RefAddrs)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(k => k.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_REF_ADDR");
            });

            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.OrderHs)
                .WithMany(x => x.OrderDs)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });

            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.OrderHs)
                .WithOne(x => x.Shippings)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });

            modelBuilder.Entity<OrderH>(entity =>
            {
                entity.HasOne(x => x.Shippings)
                .WithOne(x => x.OrderHs)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_H_SHIPPING");
            });


            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUST");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Products)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
