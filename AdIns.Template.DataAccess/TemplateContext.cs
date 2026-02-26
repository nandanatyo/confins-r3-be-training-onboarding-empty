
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
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
            
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Product>(e =>
            {
                e.HasOne(x => x.Category)
                .WithMany(x => x.Products)
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
                // naming constraint FK_[model]_[hasone]
                // column fk sama kayak hasone
            });
            modelBuilder.Entity<Category>(e =>
            {
                e.HasOne(x => x.ParentCategory)
                .WithMany(x => x.ChildCategories)
                .HasForeignKey(x => x.ParentId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CATEGORY_PARENT");
            });
            modelBuilder.Entity<Cust>(e =>
            {
                e.HasOne(x => x.RefIdentityType)
                .WithMany(x => x.Custs)
                .HasForeignKey(x => x.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPE");
            });
            modelBuilder.Entity<CustAddr>(e =>
            {
                e.HasOne(x => x.Customer)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(x => x.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_CUST");
                e.HasOne(x => x.RefAddress)
                .WithMany(x => x.CustAddrs)
                .HasForeignKey(x => x.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_ADDR_REF_ADDR");
            });
            modelBuilder.Entity<Wishlist>(e =>
            {
                e.HasOne(x => x.Customer)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(x => x.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_CUSTOMER");
                e.HasOne(x => x.Product)
                .WithMany(x => x.Wishlists)
                .HasForeignKey(x => x.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });
            modelBuilder.Entity<Shipping>(e =>
            {
                e.HasOne(x => x.OrderH)
                .WithMany(x => x.Shippings)   
                .HasForeignKey(x => x.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });
            modelBuilder.Entity<OrderD>(e =>
            {
                e.HasOne(x => x.OrderH)
                .WithMany(x => x.OrderDs)
                .HasForeignKey(x => x.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });
            modelBuilder.Entity<OrderH>();
            modelBuilder.Entity<MasterSequence>();
            modelBuilder.Entity<RefIdentityType>();
            modelBuilder.Entity<RefBank>();
            modelBuilder.Entity<RefAddr>();
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
