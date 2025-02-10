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
    [Table("ROOM_SERVICE")]
    public partial class RoomService : BaseEntity
    {
        [Key]
        [Column("SERVICE_ID")]
        public long ServiceId { get; set; }

        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }

        [Column("SERVICE_DESCR")]
        [Required, StringLength(200)]
        public string ServiceDescr { get; set; }

        [Column("SERVICE_PRICE")]
        [Required]
        public decimal ServicePrice { get; set; }

        [Column("SERVICE_DT")]
        public DateTime ServiceDt { get; set; }

        //Inverse Properties
        //InverseProperty Reservation - RoomService
        [ForeignKey(nameof(ReservationId))]
        [InverseProperty(nameof(Reservation.Reservation_RoomService))]
        public virtual Reservation RoomService_Reservation { get; set; }
    }
}
