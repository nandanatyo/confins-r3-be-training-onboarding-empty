using AdIns.DataModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOMSERVICE")]
    public partial class RoomService : BaseEntity
    {
        [Key]
        [Column("SERVICE_ID")]
        public long ServiceID { get; set; }

        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationID { get; set; }

        [Column("SERVICE_DESCR")]
        [Required]
        [StringLength(200)]
        public string ServiceDescr { get; set; }

        [Column("SERVICE_PRICE", TypeName = "numeric(17,2)")]
        [Required]
        public decimal ServicePrice { get; set; }

        [Column("SERVICE_DT")]
        [Required]
        public DateTime ServiceDT { get; set; }

        [ForeignKey(nameof(ReservationID))]
        [InverseProperty("RoomServices")]
        public virtual Reservation Reservation { get; set; }
    }
}