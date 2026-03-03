using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using AdIns.DataModel;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOM_SERVICE")]
    public partial class RoomService: BaseEntity
	{
		[Key]
		[Column("SERVICE_ID")]
		public long ServiceId { get; set; }

        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }

        [Column("SERVICE_DESCRIPTION")]
        [Required, StringLength(200)]
        public string ServiceDescription { get; set; }

        [Column("SERVICE_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal ServicePrice { get; set; }

        [Column("SERVICE_DT")]
        [Required]
        public DateTime ServiceDt { get; set; }

        [ForeignKey(nameof(ReservationId))]
        [InverseProperty(nameof(Reservation.RoomServices))]
        public virtual Reservation Reservations { get; set; }
    }
}

