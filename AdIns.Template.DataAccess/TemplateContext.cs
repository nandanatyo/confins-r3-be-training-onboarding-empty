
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
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<FoodOrder> FoodOrder { get; set; }
        public virtual DbSet<RefFood> RefFood { get; set; }
        public virtual DbSet<CustDiscount> CustDiscount { get; set; }
        public virtual DbSet<Reseller> Reseller { get; set; }

        public virtual DbSet<RefDocument> RefDocument { get; set; }
        public virtual DbSet<OrderConsumables> OrderConsumables { get; set; }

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
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Cust_Addrs)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_CUST");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Ref_Addrs)
                .WithMany(x => x.CustAddrRef)
                .HasForeignKey(k => k.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_REF_ADDR");
            });

            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.Ref_Identity_Types)
                .WithMany(x => x.Cust_Ref_Identity_Type)
                .HasForeignKey(k => k.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPES");
            });
            modelBuilder.Entity<OrderH>(entity =>
            {
                entity.HasOne(x => x.Order_H_Custs)
                .WithMany(x => x.Cust_Orders_H)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_H_ID_CUST");
            });

            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.Shipping_Order_H)
                .WithMany(x => x.Order_H_Shipping)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Wishlist_Custs)
                .WithMany(x => x.Cust_Wishlists)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUST");
            });

            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Wishlist_Products)
                .WithMany(x => x.Product_Wishlists)
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });

            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.Order_D_Products)
                .WithMany(x => x.Product_Order_D)
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_PRODUCT");
            });

            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.Order_D_Order_H)
                .WithMany(x => x.Order_H_Order_D)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });

            modelBuilder.Entity<CustDiscount>(entity =>
            {
                entity.HasOne(x => x.CustDiscount_Cust)
                .WithMany(x => x.Cust_CustDiscount)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_DISCOUNT_CUST");
            });
            modelBuilder.Entity<Reseller>(entity =>
            {
                entity.HasOne(x => x.Reseller_Cust)
                .WithMany(x => x.Cust_Reseller)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESELLER_CUST");
            });
            modelBuilder.Entity<Reseller>(entity =>
            {
                entity.HasOne(x => x.Reseller_RefDocument)
                .WithMany(x => x.RefDocument_Reseller)
                .HasForeignKey(k => k.RefDocumentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESELLER_REF_DOCUMENT");
            });


            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
