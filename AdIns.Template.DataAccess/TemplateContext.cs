
using AdIns.DataAccess;
using AdIns.Template.DataModel.Entities;
using AdIns.DataAccess.Extensions;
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
        public virtual DbSet<Guest> Guest { get; set; }
        public virtual DbSet<Reservation> Reservation { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        public virtual DbSet<RoomService> RoomService { get; set; }
        public virtual DbSet<Room> Room { get; set; }
        public virtual DbSet<RoomType> RoomType { get; set; }
        public virtual DbSet<RefZipcode> RefZipcode { get; set; }
        public virtual DbSet<MasterSequence> MasterSequence { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(x => x.PaymentReservation)
                .WithOne(x => x.ReservationPayment)
                .HasForeignKey<Reservation>(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_PAYMENT");
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.ReservationGuest)
                .WithMany(x => x.GuestReservations)
                .HasForeignKey(k => k.GuestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_GUEST_RESERVATION");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.RoomReservation)
                .WithMany(x => x.ReservationRooms)
                .HasForeignKey(k => k.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");

                entity.HasOne(x => x.RoomRoomType)
                .WithMany(x => x.RoomTypeRooms)
                .HasForeignKey(k => k.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_TYPE_ROOM");
            });

            modelBuilder.Entity<RoomService>(entity =>
            {
                entity.HasOne(x => x.RoomServiceReservation)
                .WithMany(x => x.ReservationRoomServices)
                .HasForeignKey(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM_SERVICE");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
