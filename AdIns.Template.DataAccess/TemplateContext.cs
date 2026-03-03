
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
        public virtual DbSet<Guest> Guests { get; set; }
        public virtual DbSet<Reservation> Reservations { get; set; }
        public virtual DbSet<Room> Rooms { get; set; }
        public virtual DbSet<RoomType> RoomTypes { get; set; }
        public virtual DbSet<Payment> Payments { get; set; }
        public virtual DbSet<RoomService> RoomServices { get; set; }
        public virtual DbSet<RefZipcode> RefZipcodes { get; set; }
        public virtual DbSet<MasterSequence> MasterSequences { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            OnModelPostgreSQLCreating(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Reservation_Guest)
                    .WithMany(x => x.Guest_Reservations)
                    .HasForeignKey(k => k.GuestId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_RESERVATION_GUEST");
            });


            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Reservation_Room)
                    .WithMany(x => x.Room_Reservations)
                    .HasForeignKey(k => k.RoomId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_RESERVATION_ROOM");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.Room_RoomType)
                    .WithMany(x => x.RoomType_Rooms)
                    .HasForeignKey(k => k.RoomTypeId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_ROOM_TYPE");
            });

            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.ConnectedRoom)
                    .WithMany()
                    .HasForeignKey(k => k.ConnectedRoomId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_CONNECTED_ROOM");
            });


            modelBuilder.Entity<Payment>(entity =>
            {
                entity.HasOne(x => x.Payment_Reservation)
                    .WithOne(x => x.Reservation_Payment)
                    .HasForeignKey<Payment>(k => k.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PAYMENT_RESERVATION");
            });

    
            modelBuilder.Entity<RoomService>(entity =>
            {
                entity.HasOne(x => x.RoomService_Reservation)
                    .WithMany(x => x.Reservation_RoomServices)
                    .HasForeignKey(k => k.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_ROOM_SERVICE_RESERVATION");
            });

            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
