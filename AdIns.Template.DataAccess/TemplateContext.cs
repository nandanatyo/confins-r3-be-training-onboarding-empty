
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
        public virtual DbSet<RefZipCcde> RefZipcode {  get; set; }
        public virtual DbSet<Room> Room { get; set; }
        public virtual DbSet<Reservation> Reservation { get; set; }
        public virtual DbSet<Guest> Guest { get; set; }
        public virtual DbSet<Payment> Payment { get; set; }
        public virtual DbSet<RoomService> RoomService {  get; set; }
        public virtual DbSet<RoomType> RoomType { get; set; }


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
                .HasConstraintName("FK_ROOM_ROOMTYPE");
            });


            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Rooms)
                .WithMany(x => x.Reservations)
                .HasForeignKey(k => k.RoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_ROOM");
            });


            modelBuilder.Entity<RoomService>(entity =>
            {
                entity.HasOne(x => x.Reservations)
                .WithMany(x => x.RoomServices)
                .HasForeignKey(k => k.ReservationId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOMSERVICE_RESERVATION");
            });


            modelBuilder.Entity<Reservation>(entity =>
            {
                entity.HasOne(x => x.Guests)
                .WithMany(x => x.Reservations)
                .HasForeignKey(k => k.GuestId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_RESERVATION_GUEST");
            });


            modelBuilder.Entity<Room>(entity =>
            {
                entity.HasOne(x => x.ParentConnectedRoom)
                .WithMany(x => x.ConnectedRoom)
                .HasForeignKey(k => k.ConnectedRoomId)
                .OnDelete(DeleteBehavior.Restrict)
                .HasConstraintName("FK_ROOM_PARENT");

            });


                modelBuilder.Entity<Payment>(entity =>
                {
                    entity.HasOne(x => x.Reservations)
                    .WithOne(x => x.Payments)
                    .HasForeignKey<Payment>(k => k.ReservationId)
                    .OnDelete(DeleteBehavior.Restrict)
                    .HasConstraintName("FK_PAYMENT_RESERVATION");


                });

                modelBuilder.ApplyPostgreDataType();
                modelBuilder.ApplySnakeCaseNamingConvention();
            }

    }
}
