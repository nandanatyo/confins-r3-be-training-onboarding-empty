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
        //Relationship
        public Reservation()
        {
            RoomServices = new HashSet<RoomService>();
        }

        //Entity
        [Key]
        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }


        [Column("RESERVATION_ID_NO")]
        [Required]
        [StringLength(13)]
        public string ReservationIdNo { get; set; }


        //Add FK GUEST_ID
        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }
        [ForeignKey(nameof(GuestId))]


        //Add FK ROOM_ID
        [Column("ROOM_ID")]
        [Required]
        public long RoomId { get; set; }
        [ForeignKey(nameof(RoomId))]


        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDt { get; set; }


        [Column("CHECK_OUT_DT")]
        public DateTime? CheckOutDt { get; set; }


        [Column("TOTAL_PRICE")]
        [Required]
        public decimal TotalPrice { get; set; }

        //Inverse Property
        [InverseProperty(nameof(RoomService.Reservations))] 
        public virtual ICollection<RoomService> RoomServices { get; set; }


        [InverseProperty(nameof(Guest.Reservations))]
        public virtual Guest Guests { get; set; }


        [InverseProperty(nameof(Room.Reservations))]
        public virtual Room Rooms { get; set; }


        [InverseProperty(nameof(Payment.Reservations))]
        public virtual Payment Payments { get; set; }

    }
}
