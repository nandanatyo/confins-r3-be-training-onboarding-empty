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
    public class Payment
    {
        // 1-1 reservation x

        [Column("PAYMENT_ID")]
        [Key]
        public long PaymentId { get; set; }

        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Column("PAYMENT_DT")]
        [Required]
        public DateTime PaymentDt { get; set;}
        
        [Column("PAYMENT_AMT", TypeName = "decimal(17, 2)")]
        [Required]
        public decimal PaymentAmt { get; set; }

        [Column("PAYMENT_METHOD")]
        [Required, StringLength(10)]
        public string PaymentMethod { get; set; }

        [InverseProperty(nameof(Entities.Reservation.Payment))]
        [ForeignKey(nameof(Payment.ReservationId))]
        public virtual Reservation Reservation { get; set; }
    }
}
