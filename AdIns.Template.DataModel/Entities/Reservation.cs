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
        //constructor 1 to many ke ROOM, ROOM_SERVICE
        public Reservation()
        {
            RoomServices = new HashSet<RoomService>();
            Payments = new HashSet<Payment>();
            //Rooms = new HashSet<Room>();
        }

        [Key]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Column("RESERVATION_ID_NO")]
        [Required]
        [StringLength(15)]
        public string ReservationIdNo { get; set; }

        //foreign key table GUEST
        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        //foreign key table ROOM
        [Column("ROOM_ID")]
        [Required]
        public long RoomId { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDt { get; set; }

        [Column("CHECK_OUT_DT")]
        public DateTime? CheckOutDt { get; set; }

        [Column("TOTAL_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal TotalPrice { get; set; }
        //inverse property
        [InverseProperty(nameof(RoomService.Reservations))]
        public virtual ICollection<RoomService> RoomServices { get; set; }


        // inverse ke table GUEST
        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Reservations))]
        public virtual Guest Guests { get; set; }

        // inverse ke table ROOM
        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.Reservations))]
        public virtual Room Rooms { get; set; }

        //inverse ke table PAYMENT
        [InverseProperty(nameof(Payment.Reservations))]
        public virtual ICollection<Payment> Payments { get; set; }

    }
}
