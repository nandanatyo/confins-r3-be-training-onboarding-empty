using AdIns.DataModel;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using NPOI.POIFS.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdIns.Template.DataModel.Entities
{
    [Table("ROOMSERVICE")]
    public partial class RoomService : BaseEntity
    {
       
        //Entity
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

        //declare fk RESERVATION_ID (one too one)

        [ForeignKey(nameof(ReservationID))]
        [InverseProperty("RoomServices")]
        public virtual Reservation Reservation { get; set; }

    }
}