using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking; // Penting untuk ValueComparer
using System;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {
        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options) { }

        // Sinkronkan nama DbSet dengan tipe datanya agar tidak bingung
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<Ref_Addr> Ref_Addr { get; set; }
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
            // 1. Relasi Product & Category
            modelBuilder.Entity<Product>(entity => {
                entity.HasOne(x => x.Categories)
                    .WithMany(x => x.Products)
                    .HasForeignKey(k => k.CategoryId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            // 2. Relasi Self-Reference Category
            modelBuilder.Entity<Category>(entity => {
                entity.HasOne(x => x.ParentCategories)
                    .WithMany(x => x.ChildCategories)
                    .HasForeignKey(k => k.ParentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CATEGORY_PARENT");
            });

            // 3. Relasi Cust & RefIdentityType
            modelBuilder.Entity<Cust>(entity => {
                entity.HasOne(x => x.RefIdentityTypes)
                    .WithMany(x => x.Customers)
                    .HasForeignKey(k => k.Ref_Identity_Type_Id)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CUSTOMERS_REFIDENTITYTYPE");
            });

            // 4. Relasi CustAddr ke Cust dan RefAddr
            modelBuilder.Entity<CustAddr>(entity => {
                entity.HasOne(x => x.Customers)
                    .WithMany(x => x.CustAddrs)
                    .HasForeignKey(k => k.Cust_ID)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CUSTADDR_CUST");

                entity.HasOne(x => x.RefAddrs)
                    .WithMany(x => x.CustAddrs)
                    .HasForeignKey(k => k.Ref_Addr_Id)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CUSTADDR_REFADDR");
            });

            // Tambahkan relasi OrderH, OrderD, Wishlist di sini sesuai entitasnya masing-masing...

            // --- SOLUSI WARNING ROWVERSION ---
            var byteArrayComparer = new ValueComparer<byte[]>(
                (c1, c2) => c1.SequenceEqual(c2),
                c => c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),
                c => c.ToArray());

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                foreach (var property in entityType.GetProperties())
                {
                    if (property.Name == "RowVersion" && property.ClrType == typeof(byte[]))
                    {
                        property.SetValueComparer(byteArrayComparer);
                    }
                }
            }
            // ---------------------------------

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }
    }
}