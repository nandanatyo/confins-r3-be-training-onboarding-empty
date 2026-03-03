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

        [Required]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Required]
        [Column("SERVICE_DESCR")]
        [StringLength(200)]
        public string ServiceDescr { get; set; }

        [Required]
        [Column("SERVICE_PRICE", TypeName = "decimal(17,2)")]
        public decimal ServicePrice { get; set; }

        [Required]
        [Column("SERVICE_DT", TypeName = "timestamp")]
        public DateTime ServiceDt { get; set; }

        [ForeignKey("ReservationId")]
        public virtual Reservation Reservation { get; set; }
    }
}
