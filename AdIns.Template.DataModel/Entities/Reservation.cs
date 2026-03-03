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
    public class Reservation : BaseEntity
    {
        //Relationship
        public Reservation()
        {
            ReservationRoomServices = new HashSet<RoomService>();
        }

        //Entity
        [Key]
        [Column("RESERVATION_ID")]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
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

        [Column("TOTAL_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal TotalPrice { get; set; }

        //inverse property
        [InverseProperty(nameof(Payment.PaymentReservation))]
        public virtual Payment ReservationPayment { get; set; }

        [ForeignKey(nameof(GuestId))]
        [InverseProperty(nameof(Guest.GuestReservations))]
        public virtual Guest ReservationGuest { get; set; }

        [ForeignKey(nameof(RoomId))]
        [InverseProperty(nameof(Room.RoomReservations))]
        public virtual Room ReservationRoom { get; set; }

        [InverseProperty(nameof(RoomService.RoomServiceReservation))]
        public virtual ICollection<RoomService> ReservationRoomServices { get; set; }
    }
}
