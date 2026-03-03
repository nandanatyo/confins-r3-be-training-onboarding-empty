using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("RESERVATION")]
    public partial class Reservation : BaseEntity
    {
        // Relationship
        public Reservation()
        {
            Reservation_RoomServices = new HashSet<RoomService>();
        }
        // Entity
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
        public long RoomId  { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDt { get; set; }

        [Column("CHECK_OUT_DT")]
        [AllowNull]
        public DateTime? CheckOutDt { get; set; }

        [Column("TOTAL_PRICE", TypeName ="decimal(17,2)")]
        [Required]
        public decimal TotalPrice { get; set; }

        // Inverse Property
        [InverseProperty(nameof(RoomService.RoomService_Reservation))]
        public virtual ICollection<RoomService> Reservation_RoomServices { get; set; }

        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Guest_Reservation))]
        public virtual Guest Reservation_Guest { get; set; }

        [InverseProperty(nameof(Payment.Payment_Reservation))]
        public virtual Payment Reservation_Payment { get; set; }

        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.Room_Reservations))]
        public virtual Room Reservation_Room { get; set; }
    }
}
