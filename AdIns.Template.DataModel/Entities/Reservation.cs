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
            Reservation_Payment = new HashSet<Payment>();
            Reservation_RoomService = new HashSet<RoomService>();
        }

        [Key]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Column("GUEST_ID")]
        [Required]
        public long GuestId { get; set; }

        [Column("ROOM_ID")]
        [Required]
        public long RoomId { get; set; }

        [Column("RESERVATION_NO")]
        [Required, StringLength(13)]
        public string ReservationNo { get; set; }

        [Column("CHECK_IN_DT")]
        [Required]
        public DateTime CheckInDt { get; set; }

        [Column("CHECK_OUT_DT")]
        [Required]
        public DateTime CheckOutDt { get; set; }

        [Column("TOTAL_PRICE")]
        [Required]
        public decimal TotalPrice { get; set; }

        //Inverse Properties
        //InverseProperty Guest - Reservation
        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.Guest_Reservation))]
        public virtual Guest Reservation_Guest { get; set; }

        //InverseProperty Room - Reservation 
        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.Room_Reservation))]
        public virtual Room Reservation_Room { get; set; }

        //InverseProperty Reservation - Payment
        [InverseProperty(nameof(Payment.Payment_Reservation))]
        public virtual ICollection<Payment> Reservation_Payment { get; set; }

        //InverseProperty Reservation - RoomService
        [InverseProperty(nameof(RoomService.RoomService_Reservation))]
        public virtual ICollection<RoomService> Reservation_RoomService { get; set; }
    }
}
