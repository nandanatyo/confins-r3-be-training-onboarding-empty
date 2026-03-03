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
    [Table("PAYMENT")]
    public partial class Payment : BaseEntity
    {
        [Key]
        [Column("PAYMENT_ID")]
        public long PaymentId { get; set; }

        [Required]
        [Column("RESERVATION_ID")]
        public long ReservationId { get; set; }

        [Required]
        [Column("PAYMENT_DT", TypeName = "timestamp")]
        public DateTime PaymentDt { get; set; }

        [Required]
        [Column("PAYMENT_AMT", TypeName = "decimal(17,2)")]
        public decimal PaymentAmt { get; set; }

        [Required]
        [Column("PAYMENT_METHOD")]
        [StringLength(10)]
        public string PaymentMethod { get; set; }

        [ForeignKey("ReservationId")]
        public virtual Reservation Reservation { get; set; }
    }
}
