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
    public class RoomService
    {
        // m-1 reservation x

        [Column("SERVICE_ID")]
        [Key]
        public long ServiceId { get; set; }

        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Column("SERVICE_DESCR")]
        [Required, StringLength(200)]
        public string ServiceDescr { get; set; }

        [Column("SERVICE_PRICE", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal ServicePrice { get; set; }

        [Column("SERVICE_DT")]
        [Required]
        public DateTime ServiceDt { get; set;}
        
        [InverseProperty(nameof(Entities.Reservation.Services))]
        [ForeignKey(nameof(RoomService.ReservationId))]
        public virtual Reservation Reservation { get; set; }
    }
}
