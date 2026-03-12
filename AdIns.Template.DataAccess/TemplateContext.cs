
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
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }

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
                .HasConstraintName("FK_CUST_REFIDENTITY");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Custs)
                .WithMany(x => x.Addresses)
                .HasForeignKey(k => k.CustId)
                .HasConstraintName("FK_CUSTADDR_CUST");
            });
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.RefAddresses)
                .WithMany(x => x.CustAddresses)
                .HasForeignKey(k => k.RefAddrId)
                .HasConstraintName("FK_CUSTADDR_REFADDR");
            });
            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.OrderHs)
                .WithMany(x => x.Shippings)
                .HasForeignKey(k => k.OrderHId)
                .HasConstraintName("FK_SHIPPING_ORDERH");
            });
            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.OrderHs)
                .WithMany(x => x.OrderDs)
                .HasForeignKey(k => k.OrderHId)
                .HasConstraintName("FK_ORDERD_ORDERH");
            });
            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Wishlist_Custs)
                .WithMany(x => x.Custs_Wishlist)
                .HasForeignKey(k => k.CustId)
                .HasConstraintName("FK_WISHLIST_CUST");
            });
            modelBuilder.Entity<Wishlist>(entity =>
            {
                entity.HasOne(x => x.Wishlist_Products)
                .WithMany(x => x.Products_Wishlist)
                .HasForeignKey(k => k.ProductId)
                .HasConstraintName("FK_WISHLIST_PRODUCT");
            });
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
