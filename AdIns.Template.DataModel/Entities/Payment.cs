using AdIns.DataModel;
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
    [Table("PAYMENT")]
    public partial class Payment : BaseEntity

    {
        //Entity
        [Key]
        [Column("PAYMENT_ID")]
        public long PaymentID { get; set; }

        [ForeignKey("RESERVATION_ID")]
        [Required]
        public long ReservationID { get; set; }

        [Column("PAYMENT_DT")]
        [Required]
        public DateTime PaymentDT { get; set; }

        [Column("PAYMENT_AMT", TypeName = "numeric(17,2)")]
        [Required]
        public decimal PaymentAmt { get; set; }

        [Column("PAYMENT_METHOD")]
        [Required]
        [StringLength(10)]
        public string PaymentMethod { get; set; }

        //declare fk RESERVATION_ID (one too one)

        [ForeignKey(nameof(ReservationID))]
        [InverseProperty(nameof(Reservation.Payments))]
        public virtual Reservation Reservations { get; set; }

        //Inverse property
    }
}