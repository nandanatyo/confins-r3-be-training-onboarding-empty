using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("RESERVATION")]
    public class Reservation
    {
        // 1-1 payment x
        // 1-m room_service x
        // m-1 guest x
        // m-1 room x
        public Reservation()
        {
            this.Services = new HashSet<RoomService>();
        }

        [Column("RESERVATION_ID")]
        [Key]
        public long ReservationId { get; set; }

        [Column("RESERVATION_ID_NO")]
        [Required, StringLength(13)]
        public string ReservationIdNo { get; set;}

        [Column("GUEST_ID")]
        public long GuestId { get; set; }

        [Column("ROOM_ID")]
        public long RoomId { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDt { get; set; }

        [Column("CHECK_OUT_DT")]
        [AllowNull]
        public DateTime? CheckOutDt { get; set; }

        [Column("TOTAL_PRICE", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal TotalPrice { get; set; }

        [InverseProperty(nameof(Entities.Payment.Reservation))]
        public virtual Payment Payment { get; set; }

        [InverseProperty(nameof(RoomService.Reservation))]
        public virtual ICollection<RoomService> Services { get; set; }

        [InverseProperty(nameof(Guest.Reservations))]
        [ForeignKey(nameof(Reservation.GuestId))]
        public virtual Guest Reserver { get; set; }

        [InverseProperty(nameof(Entities.Room.Reservations))]
        [ForeignKey(nameof(RoomId))]
        public virtual Room Room { get; set; }
    }
}
