
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using AdIns.Template.DataModel.Entities;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 
        
        // Step 1
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Category> Category { get; set; }

        public virtual DbSet<Ref_Addr> Ref_Addr { get; set; }
        public virtual DbSet<Ref_Bank> Ref_Bank { get; set; }
        public virtual DbSet<Cust_Addr> Cust_Addr { get; set; }
        public virtual DbSet<Ref_Identity_Type> Ref_Identity_Type { get; set; }

        public virtual DbSet<Order_D> Order_D { get; set; }
        public virtual DbSet<Order_H> Order_H { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }
        public virtual DbSet<Master_Sequence> Master_Sequence { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // Step 2
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(x => x.Categories)
                .WithMany(x => x.Products)
                .HasForeignKey(k => k.Category_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(x => x.ParentCategories)
                .WithMany(x => x.ChildCategories)
                .HasForeignKey(k => k.Parent_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });

            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.Identity_Types)
                .WithMany(x => x.Custs)
                .HasForeignKey(k => k.Ref_Identity_Type_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPE");
            });

            modelBuilder.Entity<Cust_Addr>(entity =>
            {
                entity.HasOne(x=>x.Ref_Addrs)
                .WithMany(x=>x.Cust_Addrs)
                .HasForeignKey(k=>k.Ref_Addr_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_REF_ADDR");
            });

            modelBuilder.Entity<Cust_Addr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Cust_Addrs)
                .HasForeignKey(k => k.Cust_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_CUST");
            });

            modelBuilder.Entity<Order_D>(entity =>
            {
                entity.HasOne(x => x.Order_Hs)
                .WithMany(x => x.Order_Ds)
                .HasForeignKey(k => k.Order_H_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });

            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.Order_Hs)
                .WithMany(x => x.Shippings)
                .HasForeignKey(k => k.Order_H_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(k => k.Cust_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUST");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Products)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(k => k.Product_Id)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
