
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
            modelBuilder.Entity<Guest>();
            modelBuilder.Entity<MasterSequence>();
            modelBuilder.Entity<Payment>(e =>
            {
                e.HasOne(x => x.Reservation)
                .WithOne(x => x.Payment)
                .HasForeignKey<Payment>(x => x.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_PAYMENT_RESERVATION");
                e.HasIndex(x => x.ReservationId)
                .IsUnique();
            });
            modelBuilder.Entity<RefZipCode>();
            modelBuilder.Entity<Reservation>(e =>
            {
                e.HasOne(x => x.Reserver)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.GuestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_GUEST");
                e.HasOne(x => x.Room)
                .WithMany(x => x.Reservations)
                .HasForeignKey(x => x.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");
            });
            modelBuilder.Entity<Room>(e => {
                e.HasOne(x => x.Room_Type)
                .WithMany(x => x.Rooms)
                .HasForeignKey(x => x.RoomTypeId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_ROOM_TYPE");
                e.HasMany(x => x.ConnectedRooms)
                .WithOne(x => x.MasterRoom)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_CONNECTED_ROOM");
            });
            modelBuilder.Entity<RoomService>(e =>
            {
                e.HasOne(x => x.Reservation)
                .WithMany(x => x.Services)
                .HasForeignKey(x => x.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_SERVICE_RESERVATION");
            });
            modelBuilder.Entity<RoomType>();
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

    }
}
