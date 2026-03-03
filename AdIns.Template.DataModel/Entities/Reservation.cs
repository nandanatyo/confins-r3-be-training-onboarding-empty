using AdIns.DataModel;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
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

        //FK
        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        //FK
        [Column("ROOM_ID")]
        [Required]
        public long RoomId { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDateTime { get; set; }

        [Column("CHECK_OUT_DT")]
        public DateTime? CheckOutDateTime { get; set; }

        [Column("TOTAL_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal TotalPrice { get; set; }

        //Inverse Property
        //Guest
        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Reservations))]
        public virtual Guest Guests { get; set; }

        //Room
        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.Reservations))]
        public virtual Room Rooms { get; set; }

        //Room Service
        [InverseProperty(nameof(RoomService.Reservations))]
        public virtual ICollection<RoomService> RoomServices { get; set; }

        //Payment
        [InverseProperty(nameof(Payment.Reservations))]
        public virtual Payment Payments { get; set; }
    }
}
