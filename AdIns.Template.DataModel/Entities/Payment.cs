using AdIns.DataModel;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdIns.Template.DataModel.Entities
{
    [Table("PAYMENT")]
    public partial class Payment : BaseEntity
    {
        [Key]
        [Column("PAYMENT_ID")]
        public long PaymentId { get; set; }

        [Column("RESERVATION_ID")]
        [Required]
        public long ReservationId { get; set; }

        [Column("PAYMENT_DT")]
        [Required]
        public DateTime PaymentDt { get; set; }

        [Column("PAYMENT_AMT")]
        [Required]
        public decimal PaymentAmt { get; set; }

        [Column("PAYMENT_METHOD")]
        [Required, StringLength(100)]
        public string PaymentMethod { get; set; }

        [ForeignKey(nameof(ReservationId))]
        [InverseProperty(nameof(Reservation.Reservation_Payment))]
        public virtual Reservation Payment_Reservation { get; set; }
    }
}