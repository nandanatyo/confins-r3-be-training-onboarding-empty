<<<<<<< Updated upstream
﻿using AdIns.DataAccess;
=======
﻿

using AdIns.DataAccess;

>>>>>>> Stashed changes
using AdIns.DataAccess.Extensions;

using AdIns.Template.DataModel.Entities;

using Microsoft.EntityFrameworkCore;
<<<<<<< Updated upstream
using Microsoft.EntityFrameworkCore.ChangeTracking;
using System;
=======

>>>>>>> Stashed changes
using System.Linq;

namespace AdIns.Template.DataAccess.Context

{

    public class TemplateContext : BaseDbContext

    {
        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options) { }

<<<<<<< Updated upstream
        public virtual DbSet<Cust> Cust { get; set; }
        public virtual DbSet<Product> Product { get; set; }
        public virtual DbSet<Category> Category { get; set; }
        public virtual DbSet<CustAddr> CustAddr { get; set; }
        public virtual DbSet<RefAddr> Ref_Addr { get; set; }
        public virtual DbSet<OrderH> OrderH { get; set; }
        public virtual DbSet<OrderD> OrderD { get; set; }
        public virtual DbSet<Shipping> Shipping { get; set; }
        public virtual DbSet<Wishlist> Wishlist { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public DbSet<Product> Products { get; set; }
=======
        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)

        {

        }

        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        public virtual DbSet<Guest> Guest { get; set; }

        public virtual DbSet<MasterSequence> MasterSequence { get; set; }

        public virtual DbSet<Payment> Payment { get; set; }

        public virtual DbSet<Reservation> Reservation { get; set; }

        public virtual DbSet<Room> Room { get; set; }

        public virtual DbSet<RoomService> RoomService { get; set; }

        public virtual DbSet<RoomType> RoomType { get; set; }
>>>>>>> Stashed changes

        protected override void OnModelCreating(ModelBuilder modelBuilder)

        {

            OnModelPostgreSQLCreating(modelBuilder);

        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
<<<<<<< Updated upstream
        {
            // Product → Category
            modelBuilder.Entity<Product>(entity =>
            {
                //entity.HasOne(x => x.Categories)
                //    .WithMany(x => x.Products)
                //    .HasForeignKey(k => k.CategoryId)
                //    .OnDelete(DeleteBehavior.Restrict)
                //    .HasConstraintName("FK_PRODUCT_CATEGORY");
            });

            // Self reference Category (Parent-Child)
            modelBuilder.Entity<Category>(entity =>
            {
                entity.HasOne(x => x.ParentCategories)
                    .WithMany(x => x.ChildCategories)
                    .HasForeignKey(k => k.ParentId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CATEGORY_PARENT");
            });

            // Cust → RefIdentityType
            modelBuilder.Entity<Cust>(entity =>
            {
                entity.HasOne(x => x.RefIdentityTypes)
                    .WithMany(x => x.Customers)
                    .HasForeignKey(k => k.RefIdentityTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_CUSTOMERS_REFIDENTITYTYPE");
            });

            // CustAddr relations
            modelBuilder.Entity<CustAddr>(entity =>
            {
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

            // --- FIX RowVersion Comparer (Null Safe) ---
            var byteArrayComparer = new ValueComparer<byte[]>(
                (c1, c2) =>
                    (c1 == null && c2 == null) ||
                    (c1 != null && c2 != null && c1.SequenceEqual(c2)),

                c => c == null
                    ? 0
                    : c.Aggregate(0, (a, v) => HashCode.Combine(a, v.GetHashCode())),

                c => c == null ? null : c.ToArray()
            );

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
=======

        {

            modelBuilder.Entity<Reservation>(entity =>

            {

                entity.HasOne(x => x.Rooms)

                .WithMany(x => x.Reservations)

                .HasForeignKey(k => k.RoomID)

                .OnDelete(DeleteBehavior.Restrict)

                .HasConstraintName("FK_RESERVATION_ROOM");

            });

            modelBuilder.Entity<Room>(entity =>

            {

                entity.HasOne(x => x.ParentRooms)

                .WithMany(x => x.ConnectedRooms)

                .HasForeignKey(k => k.ConnectedRoomId)

                .OnDelete(DeleteBehavior.Restrict)

                .HasConstraintName("FK_ROOM_PARENT");

            });
>>>>>>> Stashed changes

            modelBuilder.ApplyPostgreDataType();

            modelBuilder.ApplySnakeCaseNamingConvention();

        }
    }
<<<<<<< Updated upstream
}
=======

}

>>>>>>> Stashed changes
