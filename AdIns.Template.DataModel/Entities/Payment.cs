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
    public partial class Payment: BaseEntity
    {
        [Key]
        [Column("PAYMENT_ID")]

        public long PaymentId { get; set; }

        [Column("PAYMENT_DT")]
        [Required]

        public DateTime PaymentDt { get; set; }

        [Column("PAYMENT_AMT", TypeName ="decimal(17,2)")]
        [Required]

        public decimal PaymentAmt { get; set; }

        [Column("PAYMENT_METHOD")]
        [Required]
        [StringLength(10)]

        public string PaymentMethod { get; set; }

        [Column("RESERVATION_ID")]

        public long ReservationId { get; set; }

        // Inverse property
        [ForeignKey(nameof(ReservationId))]

        [InverseProperty(nameof(Reservation.Payments))]

        public virtual Reservation Reservations { get; set; }

    }
}
