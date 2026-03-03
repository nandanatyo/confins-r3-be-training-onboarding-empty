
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

        public DbSet<Room> Rooms { get; set; }
        public DbSet<RoomType> RoomTypes { get; set; }
        public DbSet<Guest> Guests { get; set; }
        public DbSet<Reservation> Reservations { get; set; }
        public DbSet<RoomService> RoomServices { get; set; }
        public DbSet<Payment> Payments { get; set; }
        public DbSet<MasterSequence> MasterSequences { get; set; }
        public DbSet<RefZipCode> RefZipCodes { get; set; }
        // Everytime a table is made in the code then we need to specify it here [The name should be the table name as well 

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.RoomTypes)
                    .WithMany(x => x.Rooms)
                    .HasForeignKey(x => x.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_ROOM_TYPE");
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Guests)
                    .WithMany(x => x.Reservations)
                    .HasForeignKey(x => x.GuestId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_RESERVATION_GUEST");
            });

            modelBuilder.Entity<Reservation>()
                .HasOne(x => x.Rooms)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");

            modelBuilder.Entity<RoomService>(entity =>
            {
                entity.HasOne(x => x.Reservations)
                    .WithMany(x => x.RoomServices)
                    .HasForeignKey(x => x.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_SERVICE_RESERVATION");
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(x => x.Reservations)
                    .WithOne(x => x.Payments)
                    .HasForeignKey<Payment>(x => x.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PAYMENT_RESERVATION");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.ConnectedRoom)
                    .WithMany(x => x.ConnectedRooms)
                    .HasForeignKey(x => x.ConnectedRoomId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_CONNECTED_ROOM");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
