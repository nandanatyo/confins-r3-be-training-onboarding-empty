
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
        public virtual DbSet<Category> Categories { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<RefAddr> RefAddr { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
        public virtual DbSet<OrderH> OrderH{ get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<RefIdentityType> RefIdentityType { get; set; }
        public virtual DbSet<RefBank> RefBank { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {

            //Product ->Category
            modelBuilder.Entity<Product>(entity =>
            {
                entity.HasOne(x => x.Categories)
                .WithMany(x => x.Products)
                .HasForeignKey(k => k.CategoryId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            //OrderD ->Product
            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.Products)
                .WithMany(x => x.Product_Order_D)
                .HasForeignKey(k => k.ProductId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_CATEGORY");
            });

            //OrderD -> OrderH
            modelBuilder.Entity<OrderD>(entity =>
            {
                entity.HasOne(x => x.Order_H_Ids)
                .WithMany(x => x.OrderH_Order_D)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_D_ORDER_H");
            });

            //OrderH->Cust
            modelBuilder.Entity<OrderH>(entity =>
            {
                entity.HasOne(x => x.OrderH_Custs)
                .WithMany(x => x.OrderH_CustId)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ORDER_H_CUST");
            });

            //Shipping -> OrderH
            modelBuilder.Entity<Shipping>(entity =>
            {
                entity.HasOne(x => x.Shipping_OrderHIds)
                .WithMany(x => x.OrderH_Shipping)
                .HasForeignKey(k => k.OrderHId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SHIPPING_ORDER_H");
            });


            //CustAddr -> Cust
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.CustAddr_Cust)
                .WithMany(x => x.Cust_CustAddr)
                .HasForeignKey(k => k.CustId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUSTADDR_CUST");
            });

            //CustAddr->RefAddr
            modelBuilder.Entity<CustAddr>(entity =>
            {
                entity.HasOne(x => x.CustAddr_ReffAddr)
                .WithMany(x => x.ReffAddr_CustAddr)
                .HasForeignKey(k => k.ReffAddrId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUSTADDR_REFADDR");
            });

            //Cust -> RefIdentityType
            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.RefIdentityType_Cust)
                .WithMany(x => x.Cust_RefIdentityType)
                .HasForeignKey(k => k.RefIdentityTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_CUST_REFF_IDENTITY_TYPE");
            });

            

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
