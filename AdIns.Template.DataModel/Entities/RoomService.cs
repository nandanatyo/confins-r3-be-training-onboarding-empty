using AdIns.DataModel;
using Org.BouncyCastle.Bcpg;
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
        //entity
        [Key]
        [Column("SERVICE_ID")]
        public long ServiceId { get; set; }

        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }

        [Column("SERVICE_DESCR")]
        [Required]
        [StringLength(200)]
        public string ServiceDescr { get; set; }

        [Column("SERVICE_PRICE", TypeName = "decimal(17,2)")]
        [Required]
        public decimal ServicePrice { get; set; }

        [Column("SERVICE_DT")]
        [Required]
        public DateTime ServiceDt { get; set; }

        //inverse property

        //inverse ke RESERVATION
        [ForeignKey(nameof(ReservationId))]
        [InverseProperty(nameof(Reservation.RoomServices))]

        public virtual Reservation Reservations { get; set; }
    }
}
