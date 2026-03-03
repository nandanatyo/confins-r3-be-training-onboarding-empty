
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

        public virtual DbSet<MasterSequence> MasterSequence { get; set; }
        public virtual DbSet<RefZipcode> RefZipcode { get; set; }
        public virtual DbSet<Guest> Guest   { get; set; }
        public virtual DbSet<Room> Room { get; set; }
        public virtual DbSet<RoomType> RoomType { get; set; }
        public virtual DbSet<RoomService> RoomService { get; set; }
        public virtual DbSet<Reservation> Reservation { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Reservation_Guest)
                .WithMany(x => x.Guest_Reservation)
                .HasForeignKey(k => k.GuestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_GUEST");
            });

            modelBuilder.Entity<RoomService>(entity =>
            {
                entity.HasOne(x => x.RoomService_Reservation)
                .WithMany(x => x.Reservation_RoomServices)
                .HasForeignKey(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_SERVICE_RESERVATION");
            });

            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(x => x.Payment_Reservation)
                .WithOne(x => x.Reservation_Payment)
                .HasForeignKey<Payment>(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAYMENT_RESERVATION");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.Room_RoomType)
                .WithMany(x => x.RoomType_Rooms)
                .HasForeignKey(k => k.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_ROOM_TYPE");
            });

            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Reservation_Room)
                .WithMany(x => x.Room_Reservations)
                .HasForeignKey(k => k.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");
            });

            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
