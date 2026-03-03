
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
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }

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
            modelBuilder.Entity<Product>( entity =>
            {
                entity.HasOne(x => x.Categories)
                .WithMany(x => x.Products)
                .HasForeignKey(k=> k.CategoryId)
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
                entity.HasOne(x => x.RefIdentityType)
                .WithMany(x => x.Customers)
                .HasForeignKey(k => k.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REF_IDENTITY_TYPE");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.Customer)
                .WithMany(x => x.CustAddresses)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUSTADDR_CUST");
            });

            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.RefAddr)
                .WithMany(x => x.CustAddresses)
                .HasForeignKey(k => k.RefAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUSTADDR_REFADDR");
            });



            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
