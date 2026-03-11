using AdIns.DataModel;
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
    public partial class Reservation : BaseEntity
    {
        public Reservation()
        {
            RoomServices = new HashSet<RoomService>();
        }

        [Key]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Column("RESERVATION_ID_NO")]
        [Required]
        [StringLength(13)]
        public string ReservationIdNo { get; set; }

        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        [Column("ROOM_ID")]
        [Required]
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

        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.ReservationRooms))]
        public virtual Room ReservedRooms { get; set; }

        [InverseProperty(nameof(RoomService.RoomServiceReservation))]
        public virtual ICollection<RoomService> RoomServices { get; set; }

        [InverseProperty(nameof(Payment.PaymentReservation))]
        public virtual Payment ReservationPayment { get; set; }

        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Reservations))]
        public virtual Guest Guests { get; set; }
    }
}
