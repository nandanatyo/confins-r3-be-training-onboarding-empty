
using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;
using RabbitMQ.Client;
using System.Linq;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {

        public TemplateContext(DbContextOptions<TemplateContext> options) : base(options)
        {
        }
        public virtual DbSet<MasterSequence> MasterSequences { get; set; }
        public virtual DbSet<RefZipcode> RefZipcodes { get; set; }
        public virtual DbSet<RoomType> RoomTypes { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<Reservation> Reservations { get; set; }
        public virtual DbSet<Guest> Guests { get; set; }
        public virtual DbSet<RoomService> RoomServices { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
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
                .HasForeignKey(k => k.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_ROOM_TYPE");
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Rooms)
                .WithMany(x => x.Reservations)
                .HasForeignKey(k => k.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");
            });
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Guests)
                .WithMany(x => x.Reservations)
                .HasForeignKey(k => k.GuestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_GUEST");
            });

            modelBuilder.Entity<RoomService>(entity =>
              {
                  entity.HasOne(x => x.Reservations)
                  .WithMany(x => x.RoomServices)
                  .HasForeignKey(k => k.ReservationId)
                  .OnDelete(DeleteBehavior.Restrict)
                  .HasConstraintName("FK_ROOM_SERVICE_RESERVATION");
              });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(x => x.Reservations)
                .WithMany(x => x.Payments)
                .HasForeignKey(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAYMENT_RESERVATION");

            });
        }
    }
}
