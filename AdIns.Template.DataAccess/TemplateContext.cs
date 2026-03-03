
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using VaultSharp.V1.SecretsEngines.Identity;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        public virtual DbSet<Guest> Guest { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        public virtual DbSet<RefZipCode> RefZipCode { get; set; }
        public virtual DbSet<Reservation> Reservation { get; set; }
        public virtual DbSet<Room> Room { get; set; }
        public virtual DbSet<RoomService> RoomService { get; set; }
        public virtual DbSet<RoomType> RoomType { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            // GUEST (1) - (M) RESERVATION
            modelBuilder.Entity<Reservation>(entity =>
                {
                    entity.HasOne(r => r.Guests)
                   .WithMany(g => g.Reservations)
                   .HasForeignKey(r => r.GuestID)
                   .OnDelete(DeleteBehavior.Restrict)
                   .HasConstraintName("FK_RESERVATION_GUEST");
                });

            // ROOM (1) - (M) RESERVATION
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(r => r.Reservations)
               .WithMany(rm => rm.Rooms)
               .HasForeignKey(r => r.RoomID)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("FK_RESERVATION_ROOM");
            });

            // RESERVATION (1) - (1) PAYMENT
            modelBuilder.Entity<Payment>(static entity =>
            {
                entity.HasOne(p => p.Reservations)
               .WithOne(r => r.Payments)
               .HasForeignKey<Payment>(p => p.ReservationID)
               .OnDelete(DeleteBehavior.Restrict)
               .HasConstraintName("FK_PAYMENT_RESERVATION");
            });

            modelBuilder.Entity<Payment>()
                .HasIndex(p => p.ReservationID)
                .IsUnique();

            // RESERVATION (1) - (M) ROOMSERVICE
            modelBuilder.Entity<RoomService>(entity =>
                {
                    entity.HasOne(rs => rs.Reservation)
                    .WithMany(r => r.RoomServices)
                    .HasForeignKey(rs => rs.ReservationID)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOMSERVICE_RESERVATION");
                });

            // ROOMTYPE (1) - (M) ROOM
            modelBuilder.Entity<Room>(entity =>
            {
            entity.HasOne(r => r.RoomTypes)
            .WithMany(rt => rt.Rooms)
            .HasForeignKey(r => r.RoomTypeID)
            .OnDelete(DeleteBehavior.Restrict)
            .HasConstraintName("FK_ROOM_ROOMTYPE");
            });

            // ROOM SELF REFERENCE
            modelBuilder.Entity<Room>(entity =>
            { 
                entity.HasOne(r => r.ConnectedRoom)
                .WithMany(r => r.ConnectedRooms)
                .HasForeignKey(r => r.ConnectedRoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_CONNECTED");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
