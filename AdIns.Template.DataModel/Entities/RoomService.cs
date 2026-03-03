using AdIns.DataModel;
using Org.BouncyCastle.Crypto.Engines;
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
        //Relationship


        //Entity
        [Key]
        [Column("SERVICE_ID")]
        [Required]
        public long ServiceId { get; set; }


        //Add FK RESERVATION_ID
        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }
        [ForeignKey(nameof(ReservationId))]
        

        [Column("SERVICE_DESCR")]
        [Required]
        [StringLength(200)]
        public string ServiceDescr { get; set; }


        [Column("SERVICE_PRICE")]
        [Required]
        public decimal ServicePrice { get; set; }


        [Column("SERVICE_DT")]
        [Required]
        public DateTime ServiceDt { get; set; }

        //Inverse Property
        [InverseProperty(nameof(Reservation.RoomServices))]
        public virtual Reservation Reservations { get; set; }
    }
}
