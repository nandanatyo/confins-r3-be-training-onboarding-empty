using AdIns.DataAccess;
using AdIns.DataAccess.Extensions;
using AdIns.Template.DataModel.Entities;
using Microsoft.EntityFrameworkCore;

namespace AdIns.Template.DataAccess.Context
{
    public class TemplateContext : BaseDbContext
    {
        public TemplateContext(DbContextOptions<TemplateContext> options)
            : base(options)
        {
        }

        // 🔹 Register All Tables
        public DbSet<Guest> Guest { get; set; }
        public DbSet<Room> Room { get; set; }
        public DbSet<RoomType> RoomType { get; set; }
        public DbSet<Reservation> Reservation { get; set; }
        public DbSet<Payment> Payment { get; set; }
        public DbSet<RoomService> RoomService { get; set; }
        public DbSet<RefZipcode> RefZipcode { get; set; }
        public DbSet<MasterSequence> MasterSequence { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            OnModelPostgreSQLCreating(modelBuilder);
            ConfigureRelationships(modelBuilder);
        }

        protected void OnModelPostgreSQLCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyPostgreDataType();
            modelBuilder.ApplySnakeCaseNamingConvention();
        }

        private void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // Room Self Join (ConnectedRoom)
            modelBuilder.Entity<Room>()
                .HasOne(r => r.ConnectedRoom)
                .WithMany(r => r.ConnectedRooms)
                .HasForeignKey(r => r.ConnectedRoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Room - Reservation (One to One)
            modelBuilder.Entity<Room>()
                .HasOne(r => r.Reservation)
                .WithOne(r => r.Room)
                .HasForeignKey<Reservation>(r => r.RoomId)
                .OnDelete(DeleteBehavior.Restrict);

            // Reservation -  Guest (Many to One)
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Guest)
                .WithMany(g => g.Reservations)
                .HasForeignKey(r => r.GuestId)
                .OnDelete(DeleteBehavior.Restrict);

            // Payment - Reservation (Many to One)
            modelBuilder.Entity<Reservation>()
                .HasOne(r => r.Payment)
                .WithOne(p => p.Reservation)
                .HasForeignKey<Payment>(p => p.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);

            // RoomService - Reservation (Many to One)
            modelBuilder.Entity<RoomService>()
                .HasOne(rs => rs.Reservation)
                .WithMany(r => r.RoomServices)
                .HasForeignKey(rs => rs.ReservationId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}